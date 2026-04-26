using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using krishna_arts.Data;
using krishna_arts.Models;
using krishna_arts.ViewModels;

namespace krishna_arts.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public OrdersController(ApplicationDbContext context, IServiceScopeFactory serviceScopeFactory)
        {
            _context = context;
            _serviceScopeFactory = serviceScopeFactory;
        }

        public async Task<IActionResult> Index(string? status, DateTime? date, int page = 1)
        {
            int pageSize = 20;
            var query = _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails).ThenInclude(d => d.Product)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(o => o.Status == status);

            if (date.HasValue)
                query = query.Where(o => o.CreatedDate.Date == date.Value.Date);

            var total = await query.CountAsync();
            var orders = await query.OrderByDescending(o => o.CreatedDate)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            ViewBag.FilterStatus = status;
            ViewBag.FilterDate = date?.ToString("yyyy-MM-dd");
            return View(orders);
        }

        // GET: Admin/Orders/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Users = await _context.Users.OrderBy(u => u.FullName).ToListAsync();
            ViewBag.Products = await _context.Products.Where(p => p.Stock > 0).OrderBy(p => p.Name).ToListAsync();
            return View();
        }

        // POST: Admin/Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string userId, string shippingAddress, string paymentMethod, List<int> productIds, List<int> quantities)
        {
            if (string.IsNullOrEmpty(userId) || productIds == null || !productIds.Any())
            {
                TempData["Error"] = "Please select a patron and at least one masterpiece.";
                return RedirectToAction(nameof(Create));
            }

            var order = new Order
            {
                UserId = userId,
                ShippingAddress = shippingAddress,
                PaymentMethod = paymentMethod,
                Status = "Pending",
                CreatedDate = DateTime.Now,
                IsPaid = false,
                OrderCode = "M-" + Guid.NewGuid().ToString().ToUpper().Substring(0, 8)
            };

            decimal totalAmount = 0;

            for (int i = 0; i < productIds.Count; i++)
            {
                var productId = productIds[i];
                var quantity = quantities[i];

                var product = await _context.Products.FindAsync(productId);
                if (product != null && product.Stock >= quantity)
                {
                    var detail = new OrderDetail
                    {
                        ProductId = productId,
                        Quantity = quantity,
                        Price = product.Price
                    };
                    order.OrderDetails.Add(detail);
                    totalAmount += (product.Price * quantity);

                    // Update Stock
                    product.Stock -= quantity;
                }
            }

            order.TotalAmount = totalAmount;
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Manual Order #{order.Id} has been successfully recorded in the registry.";
            return RedirectToAction(nameof(Details), new { id = order.Id });
        }

        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails).ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
            if (order == null) return NotFound();
            return View(order);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status, string? trackingNumber, string? carrier, DateTime? estimatedDeliveryDate)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                // STRICT WORKFLOW VALIDATION: Must be Shipped before Out for Delivery
                if (status == "Out for Delivery" && order.Status != "Shipped" && order.Status != "Out for Delivery")
                {
                    TempData["Error"] = "Requirement Violated: A heritage piece must be officially 'Shipped' (capturing tracking details) before it can be marked as 'Out for Delivery'.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                // Terminal State Lockdown: Prevent changes if already Delivered or Cancelled
                if (order.Status == "Delivered" || order.Status == "Cancelled")
                {
                    TempData["Error"] = $"Logistics Error: Order #{id} is already in a terminal state ({order.Status}) and cannot be modified.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                // ONE-WAY WORKFLOW VALIDATION: Prevent status regression
                if (GetStatusRank(status) < GetStatusRank(order.Status))
                {
                    TempData["Error"] = $"Heritage Protocol Violated: Order cannot be moved back from '{order.Status}' to '{status}'.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                order.Status = status;
                
                // Always sync tracking details if provided to ensure persistence
                if (!string.IsNullOrEmpty(trackingNumber)) order.TrackingNumber = trackingNumber;
                if (!string.IsNullOrEmpty(carrier)) order.Carrier = carrier;
                if (estimatedDeliveryDate.HasValue) order.EstimatedDeliveryDate = estimatedDeliveryDate;

                // Sync Payment Status: If Delivered, it must be PAID
                if (status == "Delivered") order.IsPaid = true;

                // Logical Date Alignment: Ensure arrival is after shipment
                if (order.ShippedDate == null && (status == "Shipped" || status == "Out for Delivery"))
                    order.ShippedDate = DateTime.Now;

                if (order.EstimatedDeliveryDate.HasValue && order.ShippedDate.HasValue)
                {
                    if (order.EstimatedDeliveryDate.Value.Date < order.ShippedDate.Value.Date)
                    {
                        // Auto-correct: Move arrival to at least the day of shipment
                        order.EstimatedDeliveryDate = order.ShippedDate.Value.Date.AddDays(1);
                    }
                }
                else if ((status == "Shipped" || status == "Out for Delivery") && !order.EstimatedDeliveryDate.HasValue)
                {
                    // Default logical gap
                    order.EstimatedDeliveryDate = DateTime.Now.AddDays(2);
                }

                // Trigger 20s/40s auto-completion if Shipped, Out for Delivery, or if an Est. Date is provided
                if (status == "Shipped" || status == "Out for Delivery" || estimatedDeliveryDate.HasValue)
                {
                    if (order.Status != "Delivered" && order.Status != "Cancelled")
                    {
                        // Automate background delivery (20s -> Out for Delivery, 40s -> Delivered)
                        TriggerAutomaticDelivery(order.Id);
                    }
                }
                
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Order #{id} status updated to '{order.Status}'. Tracking details synced.";
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatusAjax(int id, string status, string? trackingNumber, string? carrier, DateTime? estimatedDeliveryDate)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                // STRICT WORKFLOW VALIDATION: Must be Shipped before Out for Delivery
                if (status == "Out for Delivery" && order.Status != "Shipped" && order.Status != "Out for Delivery")
                {
                    return Json(new { success = false, message = "Logistics Error: Pieces must be 'Shipped' before they can be 'Out for Delivery'." });
                }

                // Terminal State Lockdown: Prevent changes if already Delivered or Cancelled
                if (order.Status == "Delivered" || order.Status == "Cancelled")
                {
                    return Json(new { success = false, message = $"Registry Lockdown: Order is already {order.Status} and cannot be modified." });
                }

                // ONE-WAY WORKFLOW VALIDATION: Prevent status regression
                if (GetStatusRank(status) < GetStatusRank(order.Status))
                {
                    return Json(new { success = false, message = $"Logistics Error: Order cannot be moved back from {order.Status} to {status}." });
                }

                order.Status = status;

                // Always sync tracking details if provided
                if (!string.IsNullOrEmpty(trackingNumber)) order.TrackingNumber = trackingNumber;
                if (!string.IsNullOrEmpty(carrier)) order.Carrier = carrier;
                if (estimatedDeliveryDate.HasValue) order.EstimatedDeliveryDate = estimatedDeliveryDate;

                // Sync Payment Status: If Delivered, it must be PAID
                if (status == "Delivered") order.IsPaid = true;

                // Logical Date Alignment: Ensure arrival is after shipment
                if (order.ShippedDate == null && (status == "Shipped" || status == "Out for Delivery"))
                    order.ShippedDate = DateTime.Now;

                if (order.EstimatedDeliveryDate.HasValue && order.ShippedDate.HasValue)
                {
                    if (order.EstimatedDeliveryDate.Value.Date < order.ShippedDate.Value.Date)
                    {
                        order.EstimatedDeliveryDate = order.ShippedDate.Value.Date.AddDays(1);
                    }
                }
                else if ((status == "Shipped" || status == "Out for Delivery") && !order.EstimatedDeliveryDate.HasValue)
                {
                    order.EstimatedDeliveryDate = DateTime.Now.AddDays(2);
                }

                // Trigger 20s/40s auto-completion if Shipped, Out for Delivery, or if an Est. Date is provided
                if (status == "Shipped" || status == "Out for Delivery" || estimatedDeliveryDate.HasValue)
                {
                    if (order.Status != "Delivered" && order.Status != "Cancelled")
                    {
                        // Automate background delivery (20s -> Out for Delivery, 40s -> Delivered)
                        TriggerAutomaticDelivery(order.Id);
                    }
                }

                await _context.SaveChangesAsync();
                return Json(new { success = true, message = $"Order #{id} is now {order.Status} with partner {carrier}." });
            }
            return Json(new { success = false, message = "Registry record not found." });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.Orders.Include(o => o.OrderDetails).FirstOrDefaultAsync(o => o.Id == id);
            if (order != null)
            {
                _context.OrderDetails.RemoveRange(order.OrderDetails);
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Historical record for Order #{id} has been expunged.";
            }
            return RedirectToAction(nameof(Index));
        }

        private void TriggerAutomaticDelivery(int orderId)
        {
            // Fire-and-forget multi-stage background transition
            _ = Task.Run(async () =>
            {
                try
                {
                    // Stage 1: Wait 20 seconds as requested for "Out for Delivery" transition
                    await Task.Delay(TimeSpan.FromSeconds(20));

                    using (var scope = _serviceScopeFactory.CreateScope())
                    {
                        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                        var order = await context.Orders.FindAsync(orderId);
                        
                        if (order != null && order.Status == "Shipped")
                        {
                            order.Status = "Out for Delivery";
                            await context.SaveChangesAsync();
                        }

                        // Determine the wait time for "Delivered" based on Est. Arrival
                        TimeSpan waitTime = TimeSpan.FromSeconds(40); // Default fallback

                        if (order != null && order.EstimatedDeliveryDate.HasValue)
                        {
                            var now = DateTime.Now;
                            if (order.EstimatedDeliveryDate.Value > now)
                            {
                                waitTime = order.EstimatedDeliveryDate.Value - now;
                                
                                // Cap the wait time at 24 hours for safety in simulation
                                if (waitTime > TimeSpan.FromHours(24)) waitTime = TimeSpan.FromHours(24);
                            }
                            else {
                                // Already passed? Deliver immediately or after a tiny pause
                                waitTime = TimeSpan.FromSeconds(5);
                            }
                        }

                        // Stage 2: Wait until the scheduled time (or the default gap)
                        await Task.Delay(waitTime);
                        
                        // Re-fetch to ensure we have the latest state
                        order = await context.Orders.FindAsync(orderId);
                        if (order != null && order.Status == "Out for Delivery")
                        {
                            order.Status = "Delivered";
                            order.IsPaid = true; // Confirm payment on delivery
                            await context.SaveChangesAsync();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[OrdersController] Background Fulfillment Error: {ex.Message}");
                }
            });
        }
        private int GetStatusRank(string status)
        {
            return status switch
            {
                "Pending" => 1,
                "Confirmed" => 2,
                "Shipped" => 3,
                "Out for Delivery" => 4,
                "Delivered" => 5,
                "Cancelled" => 99, // Terminal but special
                _ => 0
            };
        }
    }
}
