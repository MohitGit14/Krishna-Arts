using krishna_arts.Data;
using krishna_arts.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Razorpay.Api;
using Microsoft.EntityFrameworkCore;

namespace krishna_arts.Controllers
{
    [Authorize]
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RazorpaySettings _razorpaySettings;
        private readonly Services.IEmailService _emailService;

        public PaymentController(
            ApplicationDbContext context, 
            UserManager<ApplicationUser> userManager,
            IOptions<RazorpaySettings> razorpaySettings,
            Services.IEmailService emailService)
        {
            _context = context;
            _userManager = userManager;
            _razorpaySettings = razorpaySettings.Value;
            _emailService = emailService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(decimal amount)
        {
            try
            {
                var client = new RazorpayClient(_razorpaySettings.KeyId, _razorpaySettings.KeySecret);

                Dictionary<string, object> options = new Dictionary<string, object>();
                options.Add("amount", (int)(amount * 100)); // Amount in paise
                options.Add("currency", "INR");
                options.Add("receipt", Guid.NewGuid().ToString());

                Razorpay.Api.Order order = client.Order.Create(options);
                
                return Json(new { 
                    success = true, 
                    orderId = order["id"].ToString(),
                    keyId = _razorpaySettings.KeyId,
                    amount = amount
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SimulateVerifyPayment([FromBody] PaymentVerificationModel model)
        {
            // Simulate 2 second 'Authentication' delay for high-fidelity feel
            await Task.Delay(2000);

            var userId = _userManager.GetUserId(User);
            var cart = await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.Items.Any())
                return Json(new { success = false, message = "Cart not found or empty" });

            // 1. Calculate final amount (matching the 5% discount logic)
            var subtotal = cart.Items.Sum(i => i.Quantity * (i.Product?.Price ?? 0));
            var finalTotal = subtotal * 0.95m;

            // 2. Generate robust Order Code
            var istNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
            var today = istNow.Date;
            var todayCount = await _context.Orders.CountAsync(o => o.CreatedDate >= today) + 1;
            var orderCode = $"ORD-{today:yyMMdd}-{todayCount:D2}";

            // 3. Create Order
            var order = new krishna_arts.Models.Order
            {
                UserId = userId!,
                TotalAmount = finalTotal,
                CreatedDate = istNow,
                PaymentMethod = string.IsNullOrEmpty(model.PaymentMethod) ? "Online" : model.PaymentMethod,
                IsPaid = true,
                OrderCode = orderCode,
                ShippingAddress = model.ShippingAddress,
                Status = "Processing",
                OrderDetails = cart.Items.Select(i => new krishna_arts.Models.OrderDetail
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Product?.Price ?? 0
                }).ToList()
            };

            _context.Orders.Add(order);

            // 4. PERSIST USER PROFILE (Matching standard checkout flow)
            var user = await _userManager.FindByIdAsync(userId!);
            if (user != null && !string.IsNullOrEmpty(model.ShippingAddress))
            {
                // Attempt to parse name and address from the built string if needed, 
                // but usually the standard Checkout flow handles the model binding better.
                // Here we just ensure we know who the order is for.
                user.Address = model.ShippingAddress; 
                await _userManager.UpdateAsync(user);
            }

            // 5. UPDATE STOCK (Sync with standard behavior)
            foreach (var item in cart.Items)
            {
                if (item.Product != null)
                {
                    item.Product.Stock -= item.Quantity;
                    if (item.Product.Stock < 0) item.Product.Stock = 0;
                }
            }

            _context.CartItems.RemoveRange(cart.Items);
            await _context.SaveChangesAsync();

            // Send Success Email
            try
            {
                if (user != null && !string.IsNullOrEmpty(user.Email))
                {
                    await _emailService.SendPaymentSuccessEmailAsync(user.Email, order.OrderCode!, order.TotalAmount, order.PaymentMethod);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not send simulate success email: {ex.Message}");
            }

            return Json(new { success = true, orderId = order.Id });
        }

        [HttpPost]
        public async Task<IActionResult> VerifyPayment([FromBody] PaymentVerificationModel model)
        {
            try
            {
                var client = new RazorpayClient(_razorpaySettings.KeyId, _razorpaySettings.KeySecret);

                Dictionary<string, string> attributes = new Dictionary<string, string>();
                attributes.Add("razorpay_payment_id", model.RazorpayPaymentId);
                attributes.Add("razorpay_order_id", model.RazorpayOrderId);
                attributes.Add("razorpay_signature", model.RazorpaySignature);

                Utils.verifyPaymentSignature(attributes);
                
                // Payment is verified, proceed to save order in DB
                var userId = _userManager.GetUserId(User)!;
                var cart = await _context.Carts
                    .Include(c => c.Items).ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null || !cart.Items.Any())
                    return Json(new { success = false, message = "Cart is empty or already processed" });

                // Heritage Online Discount
                var subtotal = cart.Items.Sum(i => i.Product?.Price * i.Quantity ?? 0);
                var finalTotal = subtotal * 0.95m;

                // Robust Order Code Generation
                var istNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                var today = istNow.Date;
                var todayCount = await _context.Orders.CountAsync(o => o.CreatedDate >= today) + 1;
                var orderCode = $"ORD-{today:yyMMdd}-{todayCount:D2}";

                var order = new Models.Order
                {
                    OrderCode = orderCode,
                    UserId = userId,
                    ShippingAddress = model.ShippingAddress,
                    TotalAmount = finalTotal,
                    PaymentMethod = "Online (Razorpay)",
                    IsPaid = true,
                    Status = "Processing",
                    CreatedDate = istNow,
                    OrderDetails = cart.Items.Select(i => new OrderDetail
                    {
                        ProductId = i.ProductId,
                        Quantity = i.Quantity,
                        Price = i.Product?.Price ?? 0
                    }).ToList()
                };

                _context.Orders.Add(order);

                // Update stock and clear cart
                foreach (var item in cart.Items)
                {
                    if (item.Product != null)
                    {
                        item.Product.Stock -= item.Quantity;
                        if (item.Product.Stock < 0) item.Product.Stock = 0;
                    }
                }

                // PERSIST USER PROFILE ADDRESS (Matching productController.cs)
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null && !string.IsNullOrEmpty(model.ShippingAddress))
                {
                    user.Address = model.ShippingAddress;
                    await _userManager.UpdateAsync(user);
                }

                _context.CartItems.RemoveRange(cart.Items);
                await _context.SaveChangesAsync();

                // Send Success Email
                try
                {
                    if (user != null && !string.IsNullOrEmpty(user.Email))
                    {
                        await _emailService.SendPaymentSuccessEmailAsync(user.Email, order.OrderCode!, order.TotalAmount, order.PaymentMethod);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Could not send success email: {ex.Message}");
                }

                return Json(new { success = true, orderId = order.Id });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "PAYMENT_FAILED: " + ex.Message });
            }
        }
    }

    public class PaymentVerificationModel
    {
        public string RazorpayPaymentId { get; set; } = string.Empty;
        public string RazorpayOrderId { get; set; } = string.Empty;
        public string RazorpaySignature { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = "Online";
    }
}
