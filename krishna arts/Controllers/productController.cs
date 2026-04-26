using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using krishna_arts.Data;
using krishna_arts.Models;
using krishna_arts.ViewModels;

namespace krishna_arts.Controllers
{
    public class productController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public productController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IServiceScopeFactory serviceScopeFactory)
        {
            _context = context;
            _userManager = userManager;
            _serviceScopeFactory = serviceScopeFactory;
        }

        // =============================================================
        // HOMEPAGE PRODUCT DATA
        // =============================================================
        public IActionResult Index() => View();

        // =============================================================
        // STOREFRONT ACTIONS (DYNAMIC & UNIFIED)
        // =============================================================
        [Route("product/NewArrivals")]
        [Route("product/NewArrivals/Index")]
        public async Task<IActionResult> NewArrivals(string? search, string? look, decimal? minPrice, decimal? maxPrice, string? sort, string[]? fabrics, string[]? colors, string[]? occasions, string[]? crafts, string[]? regions, int? minDiscount, int page = 1)
            => await GetStorefrontProducts(null, search, look, minPrice, maxPrice, sort, fabrics, colors, occasions, crafts, regions, minDiscount, page, "NewArrivals", 12, true);

        // --- THE UNIVERSAL CATEGORY ENGINE ---
        // This handles Sarees, Kurtas, Blouses, and ANY NEW CATEGORY added by Admin
        [Route("product/{categoryName}")]
        public async Task<IActionResult> Category(string categoryName, string? search, string? look, decimal? minPrice, decimal? maxPrice, string? sort, string[]? fabrics, string[]? colors, string[]? occasions, string[]? crafts, string[]? regions, int? minDiscount, int page = 1)
        {
            // Heritage Normalization: Find the category in the DB regardless of spaces or casing
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Name.Replace(" ", "").ToLower() == categoryName.ToLower() 
                                       || c.Name.ToLower() == categoryName.ToLower());
            
            if (category == null)
            {
                // Fallback for special system routes that might hit this (redirect to home if really unknown)
                if (new[] { "sale", "search", "collections", "newarrivals" }.Contains(categoryName.ToLower()))
                {
                   // Do nothing, let the specific routes below handle it if possible, 
                   // but this route should catch them if they don't match exactly.
                }
                else {
                    return RedirectToAction("Index", "Home");
                }
            }

            string targetCategory = category?.Name ?? categoryName;
            
            // We use the "Sarees" view as the base for all gallery listings as it contains the full Rajwadi filter suite
            return await GetStorefrontProducts(targetCategory, search, look, minPrice, maxPrice, sort, fabrics, colors, occasions, crafts, regions, minDiscount, page, "Sarees", 15);
        }

        [Route("product/Sale")]
        [Route("product/Sale/Index")]
        public async Task<IActionResult> Sale(string? category, string? search, string? look, decimal? minPrice, decimal? maxPrice, string? sort, string[]? fabrics, string[]? colors, string[]? occasions, string[]? crafts, string[]? regions, int? minDiscount, int page = 1)
            => await GetStorefrontProducts(category, search, look, minPrice, maxPrice, sort, fabrics, colors, occasions, crafts, regions, minDiscount, page, "Sale", 12);

        [Route("product/Collections")]
        [Route("product/Collections/Index")]
        public async Task<IActionResult> Collections(string? search, string? look, decimal? minPrice, decimal? maxPrice, string? sort, string[]? fabrics, string[]? colors, string[]? occasions, string[]? crafts, string[]? regions, int? minDiscount, int page = 1)
            => await GetStorefrontProducts(null, search, look, minPrice, maxPrice, sort, fabrics, colors, occasions, crafts, regions, minDiscount, page, "Collections", 12, false, true);

        [Route("product/Search")]
        [Route("product/Search/Index")]
        public async Task<IActionResult> Search(string? search, string? look, decimal? minPrice, decimal? maxPrice, string? sort, string[]? fabrics, string[]? colors, string[]? occasions, string[]? crafts, string[]? regions, int? minDiscount, int page = 1)
            => await GetStorefrontProducts(null, search, look, minPrice, maxPrice, sort, fabrics, colors, occasions, crafts, regions, minDiscount, page, "Search", 12);

        // GET: Get Search Suggestions (AJAX Real-time)
        [HttpGet, Route("product/GetSearchSuggestions")]
        [Route("product/GetSearchSuggestions/Index")]
        public async Task<IActionResult> GetSearchSuggestions(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return Json(new List<object>());

            var q = query.Trim().ToLower();
            
            // 1. Categories
            var categories = await _context.Categories
                .Where(c => c.Name.ToLower().Contains(q))
                .Select(c => new { 
                    type = "Category", 
                    name = c.Name, 
                    url = "/product/" + c.Name.Replace(" ", ""),
                    image = c.Products.SelectMany(p => p.Images).OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault() 
                            ?? "/images/SAPP01AB6314_11.jpg"
                })
                .Take(5)
                .ToListAsync();

            // 2. Fabrics
            var fabricsRaw = await _context.Products
                .Where(p => p.Fabric != null && p.Fabric.ToLower().Contains(q))
                .OrderBy(p => p.Id)
                .Select(p => new { p.Fabric, Image = p.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault() })
                .ToListAsync();

            var fabrics = fabricsRaw.GroupBy(p => p.Fabric)
                .Select(g => new { 
                    type = "Fabric", 
                    name = g.Key, 
                    url = "/product/Sarees?fabrics=" + Uri.EscapeDataString(g.Key!),
                    image = g.First().Image ?? "/images/SAPP01AB6314_11.jpg"
                })
                .Take(3)
                .ToList();

            // 3. Occasions
            var occasionsRaw = await _context.Products
                .Where(p => p.Occasion != null && p.Occasion.ToLower().Contains(q))
                .OrderBy(p => p.Id)
                .Select(p => new { p.Occasion, Image = p.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault() })
                .ToListAsync();

            var occasions = occasionsRaw.GroupBy(p => p.Occasion)
                .Select(g => new { 
                    type = "Occasion", 
                    name = g.Key, 
                    url = "/product/Sarees?occasions=" + Uri.EscapeDataString(g.Key!),
                    image = g.First().Image ?? "/images/SAPP01AB6314_11.jpg"
                })
                .Take(3)
                .ToList();

            // 4. Crafts
            var craftsRaw = await _context.Products
                .Where(p => p.Craft != null && p.Craft.ToLower().Contains(q))
                .OrderBy(p => p.Id)
                .Select(p => new { p.Craft, Image = p.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault() })
                .ToListAsync();

            var crafts = craftsRaw.GroupBy(p => p.Craft)
                .Select(g => new { 
                    type = "Craft", 
                    name = g.Key, 
                    url = "/product/Sarees?crafts=" + Uri.EscapeDataString(g.Key!),
                    image = g.First().Image ?? "/images/SAPP01AB6314_11.jpg"
                })
                .Take(3)
                .ToList();

            var results = categories.Cast<object>()
                .Concat(fabrics.Cast<object>())
                .Concat(occasions.Cast<object>())
                .Concat(crafts.Cast<object>())
                .ToList();

            return Json(results);
        }

        // GET: Get Live Product Results (AJAX Real-time)
        [HttpGet, Route("product/GetLiveSearchResults")]
        [Route("product/GetLiveSearchResults/Index")]
        public async Task<IActionResult> GetLiveSearchResults(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return Json(new List<object>());

            var q = query.Trim().ToLower();
            var products = await _context.Products
                .Include(p => p.Images)
                .Where(p => p.Name.ToLower().Contains(q) || (p.Description != null && p.Description.ToLower().Contains(q)) || (p.Category != null && p.Category.Name.ToLower().Contains(q)))
                .OrderByDescending(p => p.Id)
                .Take(12)
                .Select(p => new {
                    id = p.Id,
                    name = p.Name,
                    price = p.Price.ToString("N0"),
                    rating = p.Rating,
                    image = p.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault() ?? "/images/SAPP01AB6314_11.jpg"
                })
                .ToListAsync();

            return Json(products);
        }

        private async Task<IActionResult> GetStorefrontProducts(string? categoryName, string? search, string? look, decimal? minPrice, decimal? maxPrice, string? sort, string[]? fabrics, string[]? colors, string[]? occasions, string[]? crafts, string[]? regions, int? minDiscount, int page, string viewName, int pageSize = 12, bool isNewArrivals = false, bool isFeatured = false)
        {
            var baseQuery = _context.Products.Include(p => p.Images).Include(p => p.Category).AsQueryable();

            if (!string.IsNullOrEmpty(categoryName))
            {
                var normCat = categoryName.Trim().ToLower();
                baseQuery = baseQuery.Where(p => p.Category != null && (p.Category.Name.Trim().ToLower().Contains(normCat) || normCat.Contains(p.Category.Name.Trim().ToLower())));
            }
            if (isFeatured)
                baseQuery = baseQuery.Where(p => p.IsFeatured);
            if (!string.IsNullOrEmpty(search))
            {
                string searchLower = search.ToLower();
                baseQuery = baseQuery.Where(p => 
                    p.Name.ToLower().Contains(searchLower) || 
                    (p.Description != null && p.Description.ToLower().Contains(searchLower)) ||
                    (p.Occasion != null && p.Occasion.ToLower().Contains(searchLower)) ||
                    (p.Fabric != null && p.Fabric.ToLower().Contains(searchLower)) ||
                    (p.Color != null && p.Color.ToLower().Contains(searchLower)) ||
                    (p.Craft != null && p.Craft.ToLower().Contains(searchLower)) ||
                    (p.Region != null && p.Region.ToLower().Contains(searchLower)) ||
                    (p.Look != null && p.Look.ToLower().Contains(searchLower))
                );
            }

            // Look Collection Filter (Dedicated)
            if (!string.IsNullOrEmpty(look))
            {
                string lookLower = look.Trim().ToLower();
                baseQuery = baseQuery.Where(p => p.Look != null && p.Look.ToLower().Contains(lookLower));
            }

            // Storefront product counts (based on category/search only)
            ViewBag.FabricCounts = await baseQuery.Where(p => p.Fabric != null).GroupBy(p => p.Fabric!).Select(g => new { Key = g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count);
            ViewBag.ColorCounts = await baseQuery.Where(p => p.Color != null).GroupBy(p => p.Color!).Select(g => new { Key = g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count);
            ViewBag.OccasionCounts = await baseQuery.Where(p => p.Occasion != null).GroupBy(p => p.Occasion!).Select(g => new { Key = g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count);
            ViewBag.CraftCounts = await baseQuery.Where(p => p.Craft != null).GroupBy(p => p.Craft!).Select(g => new { Key = g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count);
            ViewBag.RegionCounts = await baseQuery.Where(p => p.Region != null).GroupBy(p => p.Region!).Select(g => new { Key = g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Key, x => x.Count);

            var query = baseQuery;
            
            // Price Filter
            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);
            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice.Value);

            // Attribute Filters (Multi-Select - Hardened for ampersands, spacing & case-insensitivity)
            if (fabrics != null && fabrics.Length > 0)
            {
                var normFabrics = fabrics.Select(f => f.Trim().ToLower()).ToList();
                query = query.Where(p => p.Fabric != null && normFabrics.Contains(p.Fabric.Trim().ToLower()));
            }
            if (colors != null && colors.Length > 0)
            {
                var normColors = colors.Select(c => c.Trim().ToLower()).ToList();
                query = query.Where(p => p.Color != null && normColors.Contains(p.Color.Trim().ToLower()));
            }
            if (occasions != null && occasions.Length > 0)
            {
                var normOccasions = occasions.Select(o => o.Trim().ToLower()).ToList();
                query = query.Where(p => p.Occasion != null && normOccasions.Contains(p.Occasion.Trim().ToLower()));
            }
            if (crafts != null && crafts.Length > 0)
            {
                var normCrafts = crafts.Select(c => c.Trim().ToLower()).ToList();
                query = query.Where(p => p.Craft != null && normCrafts.Contains(p.Craft.Trim().ToLower()));
            }
            if (regions != null && regions.Length > 0)
            {
                var normRegions = regions.Select(r => r.Trim().ToLower()).ToList();
                query = query.Where(p => p.Region != null && normRegions.Contains(p.Region.Trim().ToLower()));
            }

            // Discount Percentage Filter (Inclusive of manual field and calculated value)
            if (minDiscount.HasValue)
            {
                decimal threshold = 1 - (minDiscount.Value / 100m);
                query = query.Where(p => (p.DiscountPercentage >= minDiscount.Value) || 
                                        (p.OriginalPrice.HasValue && p.OriginalPrice > 0 && p.Price <= p.OriginalPrice.Value * threshold));
            }

            // Sorting
            query = sort switch
            {
                "price_low" => query.OrderBy(p => p.Price),
                "price_high" => query.OrderByDescending(p => p.Price),
                "discount_high" => query.OrderByDescending(p => p.OriginalPrice.HasValue ? (double)(p.OriginalPrice.Value - p.Price) / (double)p.OriginalPrice.Value : 0),
                "newest" => query.OrderByDescending(p => p.Id),
                _ => isNewArrivals ? query.OrderByDescending(p => p.Id) : query.OrderBy(p => Guid.NewGuid()) // Default
            };

            var total = await query.CountAsync();
            var products = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            ViewBag.Search = search;
            ViewBag.Look = look;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.Sort = sort;
            ViewBag.Fabrics = fabrics ?? Array.Empty<string>();
            ViewBag.Colors = colors ?? Array.Empty<string>();
            ViewBag.Occasions = occasions ?? Array.Empty<string>();
            ViewBag.Crafts = crafts ?? Array.Empty<string>();
            ViewBag.RegionsSelected = regions ?? Array.Empty<string>();
            ViewBag.MinDiscount = minDiscount;

            return View(viewName, MapToListViewModels(products));
        }

        // =============================================================
        // PRODUCT QUICK VIEW (AJAX)
        // =============================================================
        [HttpGet]
        [Route("product/GetQuickView/{id}")]
        [Route("product/GetQuickView/Index/{id}")]
        [Route("product/GetQuickView")]
        public async Task<IActionResult> GetQuickView(int id)
        {
            var p = await _context.Products
                .Include(p => p.Images)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (p == null) return Json(new { success = false, message = "Product not found" });

            return Json(new {
                success = true,
                id = p.Id,
                name = p.Name,
                price = p.Price,
                category = p.Category?.Name ?? "BOUTIQUE",
                description = p.Description,
                images = p.Images.Select(i => i.ImageUrl).ToList(),
                primaryImage = p.Images.FirstOrDefault(i => i.IsPrimary)?.ImageUrl 
                               ?? p.Images.FirstOrDefault()?.ImageUrl 
                               ?? "/images/SAPP01AB6314_11.jpg",
                rating = p.Rating,
                fabric = p.Fabric ?? "Premium",
                stock = p.Stock,
                isInWishlist = User.Identity?.IsAuthenticated == true && await _context.WishlistItems.AnyAsync(wi => wi.ProductId == id && wi.Wishlist!.UserId == _userManager.GetUserId(User))
            });
        }

        // =============================================================
        // PRODUCT DETAILS PAGE
        // =============================================================
        [Route("product/Details/{id}/{slug?}")]
        public async Task<IActionResult> Details(int id, string? slug)
        {
            var p = await _context.Products
                .Include(p => p.Images)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (p == null) return NotFound();

            var vm = new ProductDetailViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                CategoryName = p.Category?.Name,
                IsFeatured = p.IsFeatured,
                OriginalPrice = p.OriginalPrice,
                Fabric = p.Fabric,
                Color = p.Color,
                Rating = p.Rating,
                BaseModelCode = p.BaseModelCode,
                Images = p.Images.Select(i => i.ImageUrl).ToList(),
                IsInWishlist = User.Identity?.IsAuthenticated == true && await _context.WishlistItems.AnyAsync(i => i.ProductId == id && i.Wishlist!.UserId == _userManager.GetUserId(User))
            };

            // Enhanced Color Variant Discovery (Manual Grouping Priority)
            List<ColorVariantViewModel> foundVariants = new();

            if (!string.IsNullOrEmpty(p.BaseModelCode))
            {
                // 1. Manual Grouping (Set by Admin) - Guaranteed Accuracy
                var groupVariants = await _context.Products
                    .Include(v => v.Images)
                    .Where(v => v.BaseModelCode == p.BaseModelCode && v.Id != p.Id)
                    .Select(v => new ColorVariantViewModel {
                        Id = v.Id,
                        ColorName = v.Color ?? "Heritage",
                        PrimaryImage = v.Images.OrderByDescending(img => img.IsPrimary).Select(img => img.ImageUrl).FirstOrDefault() 
                                       ?? v.Images.Select(img => img.ImageUrl).FirstOrDefault() 
                                       ?? "/images/SAPP01AB6314_11.jpg",
                        IsCurrent = false
                    }).ToListAsync();
                foundVariants.AddRange(groupVariants);
            }
            else
            {
                // 2. Fallback: Smart Discovery (Lookup by Name/Terms)
                var mainTerms = p.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).ToList();
                var query = _context.Products.Include(v => v.Images).Where(v => v.CategoryId == p.CategoryId && v.Id != p.Id);
                if (mainTerms.Any()) {
                    string firstTerm = mainTerms[0];
                    query = query.Where(v => v.Name.Contains(firstTerm));
                }
                var smartVariants = await query.Take(6).Select(v => new ColorVariantViewModel {
                    Id = v.Id,
                    ColorName = v.Color ?? "Heritage",
                    PrimaryImage = v.Images.OrderByDescending(img => img.IsPrimary).Select(img => img.ImageUrl).FirstOrDefault() 
                                   ?? v.Images.Select(img => img.ImageUrl).FirstOrDefault() 
                                   ?? "/images/SAPP01AB6314_11.jpg",
                    IsCurrent = false
                }).ToListAsync();
                foundVariants.AddRange(smartVariants);
            }

            vm.ColorVariants = foundVariants;

            // Always add current product to variants list for highlighting
            vm.ColorVariants.Insert(0, new ColorVariantViewModel {
                Id = p.Id,
                ColorName = p.Color ?? "Current",
                PrimaryImage = p.Images.OrderByDescending(img => img.IsPrimary).Select(img => img.ImageUrl).FirstOrDefault()
                               ?? p.Images.FirstOrDefault()?.ImageUrl
                               ?? "/images/SAPP01AB6314_11.jpg",
                IsCurrent = true
            });

            // Fetch approved patron testimonials
            vm.Reviews = await _context.Reviews
                .Include(r => r.User)
                .Where(r => r.ProductId == id && r.IsApproved)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ReviewDisplayViewModel
                {
                    Id = r.Id,
                    UserName = r.User!.FullName,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt,
                    IsVerified = _context.OrderDetails.Any(od => od.Order!.UserId == r.UserId && od.ProductId == r.ProductId)
                })
                .ToListAsync();

            return View(vm);
        }

        // =============================================================
        // WISHLIST (DB-backed for logged-in users)
        // =============================================================
        [Authorize]
        [Route("product/Wishlist")]
        [Route("product/Wishlist/Index")]
        public async Task<IActionResult> Wishlist()
        {
            var userId = _userManager.GetUserId(User);
            var wishlist = await _context.Wishlists
                .Include(w => w.Items).ThenInclude(i => i.Product).ThenInclude(p => p!.Images)
                .FirstOrDefaultAsync(w => w.UserId == userId);

            var items = wishlist?.Items.Select(i => new ProductListViewModel
            {
                Id = i.Product!.Id,
                Name = i.Product.Name,
                Price = i.Product.Price,
                PrimaryImage = i.Product.Images.FirstOrDefault(img => img.IsPrimary)?.ImageUrl
                               ?? i.Product.Images.FirstOrDefault()?.ImageUrl
            }).ToList() ?? new List<ProductListViewModel>();

            return View(items);
        }

        // POST: Add product to DB Wishlist (AJAX Friendly)
        [HttpPost, Route("product/AddToWishlist")]
        [Route("product/AddToWishlist/Index")]
        public async Task<IActionResult> AddToWishlist(int productId)
        {
            if (!User.Identity?.IsAuthenticated ?? true)
                return Json(new { success = false, message = "Login Required", loginUrl = "/Account/Login" });

            var userId = _userManager.GetUserId(User)!;
            var wishlist = await _context.Wishlists
                .Include(w => w.Items)
                .FirstOrDefaultAsync(w => w.UserId == userId);

            if (wishlist == null)
            {
                wishlist = new Models.Wishlist { UserId = userId };
                _context.Wishlists.Add(wishlist);
            }

            if (!wishlist.Items.Any(i => i.ProductId == productId))
                wishlist.Items.Add(new WishlistItem { ProductId = productId });

            await _context.SaveChangesAsync();
            return Json(new { success = true, wishlistCount = wishlist.Items.Count });
        }

        // POST: Remove product from DB Wishlist
        // POST: Remove product from DB Wishlist
        [HttpPost, Authorize, Route("product/RemoveFromWishlist")]
        [Route("product/RemoveFromWishlist/Index")]
        public async Task<IActionResult> RemoveFromWishlist(int productId)
        {
            var userId = _userManager.GetUserId(User)!;
            var wishlist = await _context.Wishlists
                .Include(w => w.Items)
                .FirstOrDefaultAsync(w => w.UserId == userId);

            var item = wishlist?.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null) _context.WishlistItems.Remove(item);
            await _context.SaveChangesAsync();
            
            var newCount = wishlist?.Items.Count ?? 0;
            return Json(new { success = true, wishlistCount = newCount });
        }

        // GET: Get Navigation Counts (AJAX for Layout)
        [HttpGet, Route("product/GetNavCounts")]
        public async Task<IActionResult> GetNavCounts()
        {
            if (!User.Identity?.IsAuthenticated ?? true)
                return Json(new { cartCount = 0, wishlistCount = 0 });

            var userId = _userManager.GetUserId(User)!;
            
            var cartCount = await _context.CartItems
                .Where(i => i.Cart!.UserId == userId)
                .SumAsync(i => i.Quantity);
                
            var wishlistCount = await _context.WishlistItems
                .Where(i => i.Wishlist!.UserId == userId)
                .CountAsync();

            return Json(new { cartCount, wishlistCount });
        }

        // POST: Add product to DB Cart (AJAX Friendly)
        [HttpPost, Route("product/AddToCart")]
        [Route("product/AddToCart/Index")]
        public async Task<IActionResult> AddToCart(int productId, string? size, int quantity = 1)
        {
            if (!User.Identity?.IsAuthenticated ?? true)
                return Json(new { success = false, message = "Login Required", loginUrl = "/Account/Login" });

            var userId = _userManager.GetUserId(User)!;
            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                _context.Carts.Add(cart);
            }

            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId && i.Size == size);
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return Json(new { success = false, message = "Product not found" });

            int newQuantity = (existingItem?.Quantity ?? 0) + quantity;

            if (newQuantity > product.Stock)
            {
                return Json(new { success = false, message = $"Only {product.Stock} pieces available in boutique." });
            }

            if (existingItem != null)
            {
                existingItem.Quantity = newQuantity;
                if (existingItem.Quantity <= 0) _context.CartItems.Remove(existingItem);
            }
            else if (quantity > 0)
            {
                cart.Items.Add(new CartItem { ProductId = productId, Quantity = quantity, Size = size ?? "Free Size" });
            }

            await _context.SaveChangesAsync();
            var totalItems = cart.Items.Sum(i => i.Quantity);
            return Json(new { success = true, cartCount = totalItems });
        }

        // POST: Update Quantity (AJAX Friendly)
        [HttpPost, Authorize, Route("product/UpdateQuantity")]
        [Route("product/UpdateQuantity/Index")]
        public async Task<IActionResult> UpdateQuantity(int productId, string? size, int quantity)
        {
            var userId = _userManager.GetUserId(User)!;
            var cart = await _context.Carts.Include(c => c.Items).ThenInclude(i => i.Product).FirstOrDefaultAsync(c => c.UserId == userId);
            var item = cart?.Items.FirstOrDefault(i => i.ProductId == productId && i.Size == size);
            
            if (item != null)
            {
                // Stock Validation
                if (quantity > (item.Product?.Stock ?? 0))
                {
                    return Json(new { success = false, message = $"Only {item.Product?.Stock} pieces available in boutique." });
                }

                item.Quantity = quantity;
                if (item.Quantity <= 0) _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
                
                var total = cart!.Items.Sum(i => i.Quantity * (i.Product?.Price ?? 0));
                return Json(new { success = true, lineTotal = item.Quantity * (item.Product?.Price ?? 0), cartTotal = total, cartCount = cart.Items.Sum(q => q.Quantity) });
            }
            return Json(new { success = false });
        }

        // POST: Remove from Cart
        [HttpPost, Authorize, Route("product/RemoveFromCart")]
        [Route("product/RemoveFromCart/Index")]
        public async Task<IActionResult> RemoveFromCart(int productId, string? size)
        {
            var userId = _userManager.GetUserId(User)!;
            var cart = await _context.Carts.Include(c => c.Items).ThenInclude(i => i.Product).FirstOrDefaultAsync(c => c.UserId == userId);
            var item = cart?.Items.FirstOrDefault(i => i.ProductId == productId && i.Size == size);
            if (item != null) _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
            
            var newTotal = cart?.Items.Where(i => i.ProductId != productId).Sum(i => i.Quantity * (i.Product?.Price ?? 0)) ?? 0;
            var newCount = cart?.Items.Where(i => i.ProductId != productId).Sum(i => i.Quantity) ?? 0;

            return Json(new { success = true, cartTotal = newTotal, cartCount = newCount });
        }

        // GET: View Cart
        [Authorize]
        [Route("product/Cart")]
        [Route("product/Cart/Index")]
        public async Task<IActionResult> Cart()
        {
            var userId = _userManager.GetUserId(User)!;
            var cart = await _context.Carts
                .Include(c => c.Items).ThenInclude(i => i.Product).ThenInclude(p => p!.Images)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            var items = cart?.Items.Select(i => new CartItemDisplayViewModel
            {
                ProductId = i.Product!.Id,
                ProductName = i.Product.Name,
                Price = i.Product.Price,
                Quantity = i.Quantity,
                Stock = i.Product.Stock,
                Size = i.Size,
                ProductImage = i.Product.Images.FirstOrDefault(img => img.IsPrimary)?.ImageUrl
                                ?? i.Product.Images.FirstOrDefault()?.ImageUrl
            }).ToList() ?? new List<CartItemDisplayViewModel>();

            ViewBag.Total = items.Sum(i => i.LineTotal);
            return View(items);
        }

        // =============================================================
        // CHECKOUT
        // =============================================================
        [Authorize]
        [Route("product/Checkout")]
        [Route("product/Checkout/Index")]
        public async Task<IActionResult> Checkout()
        {
            var userId = _userManager.GetUserId(User)!;
            var cart = await _context.Carts
                .Include(c => c.Items).ThenInclude(i => i.Product).ThenInclude(p => p!.Images)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.Items.Any())
                return RedirectToAction("Cart");

            var user = await _userManager.GetUserAsync(User);
            var vm = new CheckoutViewModel
            {
                FullName = user?.FullName ?? "",
                Address = user?.Address ?? "",
                City = user?.City ?? "",
                ZipCode = user?.ZipCode ?? "",
                CartItems = cart.Items.Select(i => new CartItemDisplayViewModel
                {
                    ProductId = i.Product!.Id,
                    ProductName = i.Product.Name,
                    Price = i.Product.Price,
                    Quantity = i.Quantity,
                    Size = i.Size,
                    ProductImage = i.Product.Images.FirstOrDefault()?.ImageUrl
                }).ToList(),
                TotalAmount = cart.Items.Sum(i => i.Product!.Price * i.Quantity)
            };
            return View(vm);
        }

        [HttpPost, Authorize, ValidateAntiForgeryToken]
        [Route("product/Checkout")]
        [Route("product/Checkout/Index")]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Re-populate cart items to prevent NullRef in the view
                var userId_fail = _userManager.GetUserId(User)!;
                var cart_fail = await _context.Carts
                    .Include(c => c.Items).ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(c => c.UserId == userId_fail);
                
                model.CartItems = cart_fail?.Items.Select(i => new CartItemDisplayViewModel {
                    ProductId = i.Product!.Id, ProductName = i.Product.Name,
                    Price = i.Product.Price, Quantity = i.Quantity,
                    ProductImage = i.Product.Images.FirstOrDefault()?.ImageUrl
                }).ToList() ?? new List<CartItemDisplayViewModel>();
                model.TotalAmount = model.CartItems.Sum(i => i.Price * i.Quantity);
                return View(model);
            }

            var userId = _userManager.GetUserId(User)!;
            var cart = await _context.Carts
                .Include(c => c.Items).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.Items.Any())
                return RedirectToAction("Cart");

            var subtotal = cart.Items.Sum(i => i.Product!.Price * i.Quantity);
            var finalTotal = model.PaymentMethod == "Online" ? subtotal * 0.95m : subtotal;

            // Generate Daily Order Code using Indian Standard Time (IST)
            var istNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
            var today = istNow.Date;
            var todayCount = await _context.Orders.CountAsync(o => o.CreatedDate.Date == today) + 1;
            var orderCode = $"ORD-{today:yyMMdd}-{todayCount:D2}";

            var order = new Order
            {
                OrderCode = orderCode,
                UserId = userId,
                ShippingAddress = $"{model.FullName}, {model.Address}, {model.City} - {model.ZipCode}. Phone: {model.Phone}",
                TotalAmount = finalTotal,
                PaymentMethod = model.PaymentMethod,
                IsPaid = model.PaymentMethod == "Online", // Simulate online payment success
                Status = "Pending",
                CreatedDate = istNow,
                OrderDetails = cart.Items.Select(i => new OrderDetail
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Product!.Price,
                    Size = i.Size
                }).ToList()
            };

            _context.Orders.Add(order);
            
            // Persist user profile data for future use
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.FullName = model.FullName;
                user.Address = model.Address;
                user.City = model.City;
                user.ZipCode = model.ZipCode;
                // You could also update State if it was in the model, but it's not currently.
                await _userManager.UpdateAsync(user);
            }

            // Clear the cart & DECREMENT STOCK
            foreach (var item in cart.Items)
            {
                if (item.Product != null)
                {
                    item.Product.Stock -= item.Quantity;
                    if (item.Product.Stock < 0) item.Product.Stock = 0; // Guard against negative stock
                }
            }
            
            _context.CartItems.RemoveRange(cart.Items);
            await _context.SaveChangesAsync();

            // Fire-and-forget background task for the heritage boutique experience (Email + Auto-Complete)
            var createdOrderId = order.Id;
            var userEmail = user?.Email;
            var orderTotal = order.TotalAmount;
            var oCode = order.OrderCode;

            _ = Task.Run(async () => {
                try
                {
                    using (var scope = _serviceScopeFactory.CreateScope())
                    {
                        var scopedContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                        var emailService = scope.ServiceProvider.GetService(typeof(krishna_arts.Services.IEmailService)) as krishna_arts.Services.IEmailService;
                        
                        // 1. Send Email
                        if (emailService != null && !string.IsNullOrEmpty(userEmail))
                        {
                            await emailService.SendPaymentSuccessEmailAsync(userEmail, oCode, orderTotal, order.PaymentMethod);
                        }

                        // 2. Wait for 1 minute as requested for demonstration
                        await Task.Delay(TimeSpan.FromMinutes(1));

                        // 3. Mark as Confirmed (Initial verification phase)
                        var o = await scopedContext.Orders.FindAsync(createdOrderId);
                        if (o != null && o.Status == "Pending")
                        {
                            o.Status = "Confirmed";
                            await scopedContext.SaveChangesAsync();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Checkout] Background Fulfillment Error: {ex.Message}");
                }
            });

            return RedirectToAction("OrderConfirmed", new { id = order.Id });
        }

        // GET: Order Confirmed Page
        [Authorize]
        [Route("product/OrderConfirmed/{id}")]
        public async Task<IActionResult> OrderConfirmed(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails).ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
            return View(order);
        }

        // GET: Order History
        [Authorize]
        [Route("product/OrderHistory")]
        [Route("product/OrderHistory/Index")]
        public async Task<IActionResult> OrderHistory()
        {
            var userId = _userManager.GetUserId(User)!;
            var orders = await _context.Orders
                .Include(o => o.OrderDetails).ThenInclude(d => d.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();
            return View(orders);
        }

        // =============================================================
        // ORDER TRACKING
        // =============================================================
        
        // GET: Track Order Page
        [Route("product/TrackOrder")]
        [Route("product/TrackOrder/Index")]
        public IActionResult TrackOrder(int? orderId)
        {
            ViewBag.AutoTrackId = orderId;
            return View();
        }

        // POST: Get Order Status (AJAX)
        [HttpPost, Route("product/GetOrderStatus")]
        [Route("product/GetOrderStatus/Index")]
        public async Task<IActionResult> GetOrderStatus(int orderId, string? emailOrPhone)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails).ThenInclude(d => d.Product).ThenInclude(p => p!.Images)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
            {
                return Json(new { success = false, message = "Order not found. Please check Order ID." });
            }

            // --- SECURITY ENHANCEMENT ---
            // Only the order owner or an admin can track this order
            var currentUserId = _userManager.GetUserId(User);
            bool isAdmin = User.IsInRole("Admin");

            if (!isAdmin && order.UserId != currentUserId)
            {
                return Json(new { success = false, message = "Security Access Denied. You can only track your own orders from your dashboard." });
            }
            // --- END SECURITY ---

            // Simple mapping for demonstration of timeline steps
            var result = new
            {
                success = true,
                orderId = order.Id,
                customerName = order.User?.FullName ?? "Valued Customer",
                orderDate = order.CreatedDate.ToString("dd MMM yyyy"),
                status = order.Status,
                statusStep = GetStatusStep(order.Status),
                totalAmount = order.TotalAmount,
                trackingNumber = order.TrackingNumber,
                carrier = order.Carrier,
                shippedDate = order.ShippedDate?.ToString("dd MMM yyyy"),
                estimatedDeliveryDate = order.EstimatedDeliveryDate?.ToString("dd MMM yyyy"),
                items = order.OrderDetails.Select(d => new
                {
                    name = d.Product?.Name,
                    price = d.Price,
                    quantity = d.Quantity,
                    size = d.Size,
                    image = d.Product?.Images.FirstOrDefault()?.ImageUrl 
                            ?? d.Product?.Images.FirstOrDefault(i => i.IsPrimary)?.ImageUrl 
                            ?? "/images/SAPP01AB6314_11.jpg"
                })
            };

            return Json(result);
        }

        // =============================================================
        // ORDER ADDRESS AMENDMENT
        // =============================================================

        // GET: /product/AmendOrderAddress/{id}
        [Authorize]
        [Route("product/AmendOrderAddress/{id}")]
        public async Task<IActionResult> AmendOrderAddress(int id)
        {
            var userId = _userManager.GetUserId(User);
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

            if (order == null) return NotFound();
            if (order.Status != "Pending")
            {
                TempData["ErrorMessage"] = "This order has already been processed or shipped and cannot be amended.";
                return RedirectToAction("OrderHistory");
            }

            // Robust multi-format parsing for heritage address strings
            var vm = new AmendOrderAddressViewModel { OrderId = order.Id };
            
            try {
                string raw = order.ShippingAddress;

                // 1. Extract Phone (Delimiter: ". Phone: ")
                var phoneSplit = raw.Split(new[] { ". Phone: ", " Phone: " }, StringSplitOptions.None);
                if (phoneSplit.Length > 1) vm.Phone = phoneSplit[1].Trim();

                // 2. Extract PIN (Delimiter: " - ")
                var addressPart = phoneSplit[0];
                var zipSplit = addressPart.Split(new[] { " - ", " PIN: " }, StringSplitOptions.None);
                if (zipSplit.Length > 1) vm.ZipCode = zipSplit[1].Trim();

                // 3. Extract Name, Street, City, State (Delimiter: ", ")
                var mainParts = zipSplit[0].Split(new[] { ", " }, StringSplitOptions.None);
                if (mainParts.Length >= 1) vm.FullName = mainParts[0].Trim();
                if (mainParts.Length >= 2) vm.Address = mainParts[1].Trim();
                
                if (mainParts.Length >= 4) {
                    vm.City = mainParts[2].Trim();
                    vm.State = mainParts[3].Trim();
                } else if (mainParts.Length == 3) {
                    vm.City = mainParts[2].Trim();
                }
            } catch { /* Fail silently, user can fill manually */ }

            return View(vm);
        }

        [HttpPost, Authorize, ValidateAntiForgeryToken]
        [Route("product/AmendOrderAddress/{id?}")]
        public async Task<IActionResult> AmendOrderAddress(AmendOrderAddressViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var userId = _userManager.GetUserId(User);
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == model.OrderId && o.UserId == userId);

            if (order == null) return NotFound();
            if (order.Status != "Pending")
            {
                TempData["ErrorMessage"] = "Order logistics have progressed; address can no longer be amended.";
                return RedirectToAction("OrderHistory");
            }

            // Sync structured fields back to the heritage address string
            // Clean components to prevent doubling/redundancy
            string cleanName = model.FullName.Trim();
            string cleanAddr = model.Address.Trim();
            string cleanCity = model.City.Trim();
            string cleanState = string.IsNullOrWhiteSpace(model.State) ? "" : $", {model.State.Trim()}";
            string cleanZip = model.ZipCode.Trim();
            string cleanPhone = model.Phone.Trim();

            order.ShippingAddress = $"{cleanName}, {cleanAddr}, {cleanCity}{cleanState} - {cleanZip}. Phone: {cleanPhone}";
            
            // Sync with User Profile for consistency
            var user = await _userManager.FindByIdAsync(userId!);
            if (user != null)
            {
                user.FullName = cleanName;
                user.Address = cleanAddr;
                user.City = cleanCity;
                user.State = model.State?.Trim();
                user.ZipCode = cleanZip;
                await _userManager.UpdateAsync(user);
            }

            _context.Orders.Update(order); 
            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = "Your delivery coordinates have been successfully refined.";
            return RedirectToAction("OrderHistory");
        }

        private static int GetStatusStep(string status)
        {
            return status switch
            {
                "Pending" => 1,
                "Confirmed" => 2,
                "Shipped" => 3,
                "Out for Delivery" => 4,
                "Delivered" => 5,
                _ => 1
            };
        }


        // Gift Card & Other Static
        public IActionResult GiftCard() => View();

        // =============================================================
        // CUSTOMER STAR RATINGS (AJAX)
        // =============================================================
        [HttpPost, Route("product/SubmitRating")]
        [Route("product/SubmitRating/Index")]
        public async Task<IActionResult> SubmitRating(int productId, int rating)
        {
            if (rating < 1 || rating > 5) return Json(new { success = false, message = "Invalid rating scale." });

            var product = await _context.Products.FindAsync(productId);
            if (product == null) return Json(new { success = false, message = "Masterpiece not found." });

            // Calculate New Weighted Average
            // (Current Mean * Current Count + New Value) / (Current Count + 1)
            decimal oldTotalValue = product.Rating * (decimal)product.ReviewCount;
            product.ReviewCount += 1;
            product.Rating = (oldTotalValue + (decimal)rating) / (decimal)product.ReviewCount;

            await _context.SaveChangesAsync();

            return Json(new { 
                success = true, 
                message = "Thank you for your rating!", 
                newRating = product.Rating.ToString("F1"),
                newCount = product.ReviewCount
            });
        }

        // =============================================================
        // PRIVATE HELPERS
        // =============================================================
        private List<ProductListViewModel> MapToListViewModels(IEnumerable<Product> products)
        {
            var userId = _userManager.GetUserId(User);
            var wishlistIds = new HashSet<int>();
            
            if (!string.IsNullOrEmpty(userId))
            {
                wishlistIds = _context.WishlistItems
                    .Where(i => i.Wishlist!.UserId == userId)
                    .Select(i => i.ProductId)
                    .ToHashSet();
            }

            return products.Select(p => new ProductListViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                OriginalPrice = p.OriginalPrice,
                CategoryName = p.Category?.Name,
                PrimaryImage = p.Images.FirstOrDefault(i => i.IsPrimary)?.ImageUrl ?? p.Images.FirstOrDefault()?.ImageUrl,
                IsFeatured = p.IsFeatured,
                Rating = p.Rating,
                Stock = p.Stock,
                IsInWishlist = wishlistIds.Contains(p.Id)
            }).ToList();
        }

        // POST: Submit Product Review (AJAX Friendly)
        [HttpPost, Authorize, Route("product/SubmitReview")]
        public async Task<IActionResult> SubmitReview(int productId, int rating, string comment)
        {
            if (string.IsNullOrWhiteSpace(comment))
                return Json(new { success = false, message = "Patrons must provide thoughts to complete the testimonial." });

            if (rating < 1 || rating > 5)
                return Json(new { success = false, message = "Please select a star rating to honor this piece." });

            var userId = _userManager.GetUserId(User)!;
            var product = await _context.Products.Include(p => p.Reviews).FirstOrDefaultAsync(p => p.Id == productId);
            if (product == null) return Json(new { success = false, message = "Product record not found." });

            var review = new Review
            {
                ProductId = productId,
                UserId = userId,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.Now,
                IsApproved = true // Default to true for showcase, but can toggle in Admin
            };

            _context.Reviews.Add(review);
            
            // Recalculate Product Rating (Weighted Average)
            var currentTotalPoints = product.Rating * product.ReviewCount;
            product.ReviewCount++;
            product.Rating = (currentTotalPoints + rating) / product.ReviewCount;

            await _context.SaveChangesAsync();

            return Json(new { 
                success = true, 
                message = "The boutique thanks you for your exquisite testimonial.",
                newRating = product.Rating.ToString("F1"),
                userName = (await _userManager.FindByIdAsync(userId))?.FullName ?? "Patron",
                date = review.CreatedAt.ToString("dd MMM yyyy")
            });
        }
    }
}
