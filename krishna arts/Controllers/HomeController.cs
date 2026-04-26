using krishna_arts.Data;
using krishna_arts.Models;
using krishna_arts.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace krishna_arts.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var featuredProducts = await _context.Products
                .Include(p => p.Images)
                .Include(p => p.Category)
                .Where(p => p.IsFeatured)
                .OrderByDescending(p => p.Id)
                .Take(6)
                .ToListAsync();

            var viewModels = featuredProducts.Select(p => new ProductListViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                IsFeatured = p.IsFeatured,
                CategoryName = p.Category?.Name,
                PrimaryImage = p.Images.FirstOrDefault(i => i.IsPrimary)?.ImageUrl
                               ?? p.Images.FirstOrDefault()?.ImageUrl
                               ?? "/images/SAPP01AB6314_11.jpg"
            }).ToList();

            ViewBag.Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
            return View(viewModels);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrderAddress(int orderId, string newAddress)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order != null && !string.IsNullOrWhiteSpace(newAddress))
            {
                // Sync with User profile
                var userId = _userManager.GetUserId(User);
                var user = await _userManager.FindByIdAsync(userId!);
                
                string finalAddress = newAddress.Trim();
                
                // If it's a simple text update, we try to keep it compatible with our heritage format
                // but since we only have one textarea, we'll store it as provided while updating the profile.
                order.ShippingAddress = finalAddress;

                if (user != null)
                {
                    user.Address = finalAddress;
                    await _userManager.UpdateAsync(user);
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = "Shipping address updated successfully.";
            }
            return RedirectToAction("OrderConfirmed", "product", new { id = orderId });
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Faq()
        {
            return View();
        }

        public IActionResult Terms()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public async Task<IActionResult> Feedback()
        {
            try
            {
                var publishedFeedbacks = await _context.BoutiqueFeedbacks
                    .Where(f => f.IsPublished)
                    .OrderByDescending(f => f.CreatedAt)
                    .ToListAsync();

                return View(publishedFeedbacks);
            }
            catch (Exception)
            {
                // Auto-repair if the table is missing
                return RedirectToAction("RepairDatabase");
            }
        }

        public async Task<IActionResult> Heritage()
        {
            var featuredHeritage = await _context.Products
                .Include(p => p.Images)
                .Include(p => p.Category)
                .Where(p => p.IsFeatured)
                .OrderByDescending(p => p.Id)
                .Take(12)
                .ToListAsync();

            var viewModels = featuredHeritage.Select(p => new ProductListViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                CategoryName = p.Category?.Name,
                PrimaryImage = p.Images.FirstOrDefault(i => i.IsPrimary)?.ImageUrl
                               ?? p.Images.FirstOrDefault()?.ImageUrl
            }).ToList();

            return View(viewModels);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitFeedback(int rating, string comment)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Json(new { success = false, message = "Please login to share your experience." });
            }

            if (string.IsNullOrWhiteSpace(comment) || rating < 1 || rating > 5)
            {
                return Json(new { success = false, message = "Please provide a valid rating and comment." });
            }

            var user = await _userManager.GetUserAsync(User);
            var feedback = new BoutiqueFeedback
            {
                UserId = user.Id,
                UserName = user.FullName ?? User.Identity.Name,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.Now,
                IsPublished = false // Needs admin approval to show publicly
            };

            _context.BoutiqueFeedbacks.Add(feedback);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "The boutique thanks you for your exquisite feedback! Your testimonial has been received for review." });
        }

        public IActionResult Documentation()
        {
            return View();
        }

        public async Task<IActionResult> RepairDatabase()
        {
            try
            {
                // Check and add missing columns one by one to avoid errors if some already exist
                await _context.Database.ExecuteSqlRawAsync("IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[Orders]') AND name = 'Carrier') ALTER TABLE [Orders] ADD [Carrier] nvarchar(100) NULL;");
                await _context.Database.ExecuteSqlRawAsync("IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[Orders]') AND name = 'TrackingNumber') ALTER TABLE [Orders] ADD [TrackingNumber] nvarchar(100) NULL;");
                await _context.Database.ExecuteSqlRawAsync("IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[Orders]') AND name = 'EstimatedDeliveryDate') ALTER TABLE [Orders] ADD [EstimatedDeliveryDate] datetime2 NULL;");
                await _context.Database.ExecuteSqlRawAsync("IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('[Orders]') AND name = 'ShippedDate') ALTER TABLE [Orders] ADD [ShippedDate] datetime2 NULL;");
                
                // Boutique Feedback Sync
                await _context.Database.ExecuteSqlRawAsync(@"
                    IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[BoutiqueFeedbacks]') AND type in (N'U'))
                    BEGIN
                        CREATE TABLE [BoutiqueFeedbacks] (
                            [Id] int NOT NULL IDENTITY(1,1) PRIMARY KEY,
                            [UserId] nvarchar(max) NOT NULL,
                            [UserName] nvarchar(100) NOT NULL,
                            [Rating] int NOT NULL,
                            [Comment] nvarchar(max) NOT NULL,
                            [CreatedAt] datetime2 NOT NULL,
                            [IsPublished] bit NOT NULL
                        );
                    END
                ");

                // Product Reviews Table Provisioning
                await _context.Database.ExecuteSqlRawAsync(@"
                    IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Reviews]') AND type in (N'U'))
                    BEGIN
                        CREATE TABLE [Reviews] (
                            [Id] int NOT NULL IDENTITY(1,1) PRIMARY KEY,
                            [ProductId] int NOT NULL,
                            [UserId] nvarchar(max) NOT NULL,
                            [Rating] int NOT NULL,
                            [Comment] nvarchar(2000) NOT NULL,
                            [CreatedAt] datetime2 NOT NULL,
                            [IsApproved] bit NOT NULL DEFAULT 1
                        );
                    END
                ");

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                return Content("Repair failed: " + ex.Message + ". Please ensure your database is online.");
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

