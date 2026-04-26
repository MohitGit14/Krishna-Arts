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
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Admin/Products
        public async Task<IActionResult> Index(string? search, int page = 1)
        {
            int pageSize = 15;
            var query = _context.Products.Include(p => p.Category).Include(p => p.Images).AsQueryable();
            if (!string.IsNullOrEmpty(search))
                query = query.Where(p => p.Name.Contains(search));

            var total = await query.CountAsync();
            var products = await query.OrderByDescending(p => p.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            ViewBag.Search = search;
            return View(products);
        }

        // GET: Admin/Products/Create
        public async Task<IActionResult> Create()
        {
            await PopulateAdminLists();
            return View(new ProductManageViewModel());
        }

        // POST: Admin/Products/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductManageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateAdminLists();
                return View(model);
            }

            // [VALIDATION] Ensure Name is Unique
            if (await _context.Products.AnyAsync(p => p.Name.ToLower() == model.Name.ToLower()))
            {
                ModelState.AddModelError("Name", "A product with this name already exists in the boutique. Please choose a unique name.");
                await PopulateAdminLists();
                return View(model);
            }

            // Generate Daily Product Code: PRD-YYMMDD-XXXX
            var today = DateTime.Today;
            // Get all codes from today to find the next sequence number even if some were deleted
            var existingCodes = await _context.Products
                .Where(p => p.ProductCode != null && p.ProductCode.StartsWith($"PRD-{today:yyMMdd}-"))
                .Select(p => p.ProductCode!)
                .ToListAsync();

            int nextSeq = 1;
            if (existingCodes.Any())
            {
                var suffixes = existingCodes
                    .Select(c => c.Split('-').Last())
                    .Select(s => int.TryParse(s, out int n) ? n : 0);
                nextSeq = suffixes.Max() + 1;
            }
            
            var productCode = $"PRD-{today:yyMMdd}-{nextSeq:D3}";

            var product = new Product
            {
                ProductCode = productCode,
                CreatedDate = DateTime.Now,
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                OriginalPrice = model.OriginalPrice,
                Fabric = model.Fabric,
                Color = model.Color,
                Occasion = model.Occasion,
                Craft = model.Craft,
                Region = model.Region,
                Stock = model.Stock,
                IsFeatured = model.IsFeatured,
                CategoryId = model.CategoryId,
                BaseModelCode = model.BaseModelCode,
                Look = model.Look,
                Rating = model.Rating
            };

            if (model.ImageFiles != null && model.ImageFiles.Count > 0)
            {
                bool isFirst = true;
                foreach (var file in model.ImageFiles)
                {
                    if (file.Length > 0)
                    {
                        var imageUrl = await SaveImageAsync(file);
                        product.Images.Add(new ProductImage { ImageUrl = imageUrl, IsPrimary = isFirst });
                        isFirst = false;
                    }
                }
            }
            else
            {
                product.Images.Add(new ProductImage { ImageUrl = "/images/SAPP01AB6314_11.jpg", IsPrimary = true });
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Product '{product.Name}' created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Products/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();

            await PopulateAdminLists();
            
            // Enhanced Admin Variant discovery: Prioritize BaseModelCode
            List<Product> variants = new();
            if (!string.IsNullOrEmpty(product.BaseModelCode))
            {
                variants = await _context.Products.Include(v => v.Images)
                    .Where(v => v.BaseModelCode == product.BaseModelCode && v.Id != product.Id)
                    .Take(15).ToListAsync();
            }
            else
            {
                // Fallback smart discovery
                var mainTerms = product.Name?.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).ToList() ?? new List<string>();
                var variantQuery = _context.Products.Include(v => v.Images).Where(v => v.CategoryId == product.CategoryId && v.Id != product.Id);
                if (mainTerms.Any()) {
                    string firstTerm = mainTerms[0];
                    variantQuery = variantQuery.Where(v => v.Name.Contains(firstTerm));
                }
                variants = await variantQuery.Take(10).ToListAsync();
            }

            var vm = new ProductManageViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                OriginalPrice = product.OriginalPrice,
                Fabric = product.Fabric,
                Color = product.Color,
                Occasion = product.Occasion,
                Craft = product.Craft,
                Region = product.Region,
                Stock = product.Stock,
                IsFeatured = product.IsFeatured,
                CategoryId = product.CategoryId,
                BaseModelCode = product.BaseModelCode,
                Look = product.Look,
                Rating = product.Rating,
                ExistingImageUrl = product.Images.FirstOrDefault(i => i.IsPrimary)?.ImageUrl ?? product.Images.FirstOrDefault()?.ImageUrl,
                ExistingImages = product.Images.Select(i => new ProductImageViewModel {
                    Id = i.Id,
                    ImageUrl = i.ImageUrl,
                    IsPrimary = i.IsPrimary
                }).ToList(),
                PrimaryImageId = product.Images.FirstOrDefault(i => i.IsPrimary)?.Id,
                
                ColorVariants = variants.Select(v => new ColorVariantViewModel {
                    Id = v.Id,
                    ColorName = v.Color ?? "Unknown",
                    PrimaryImage = v.Images.OrderByDescending(img => img.IsPrimary).Select(img => img.ImageUrl).FirstOrDefault() 
                                   ?? "/images/SAPP01AB6314_11.jpg",
                    IsCurrent = false
                }).ToList()
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductManageViewModel model)
        {
            if (id != model.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                await PopulateAdminLists();
                return View(model);
            }

            var product = await _context.Products.Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();

            product.Name = model.Name;
            product.Description = model.Description;
            product.Price = model.Price;
            product.OriginalPrice = model.OriginalPrice;
            product.Fabric = model.Fabric;
            product.Color = model.Color;
            product.Occasion = model.Occasion;
            product.Craft = model.Craft;
            product.Region = model.Region;
            product.Stock = model.Stock;
            product.IsFeatured = model.IsFeatured;
            product.CategoryId = model.CategoryId;
            product.BaseModelCode = model.BaseModelCode;
            product.Look = model.Look;
            product.Rating = model.Rating;

            // Update DiscountPercentage in database
            if (model.OriginalPrice.HasValue && model.OriginalPrice.Value > 0)
            {
                decimal discount = ((model.OriginalPrice.Value - model.Price) / model.OriginalPrice.Value) * 100;
                product.DiscountPercentage = (int)Math.Max(0, Math.Round(discount));
            }
            else
            {
                product.DiscountPercentage = 0;
            }

            // Handle Photo Deletions from Gallery
            if (model.DeletedImageIds != null && model.DeletedImageIds.Count > 0)
            {
                var imagesToRemove = product.Images.Where(i => model.DeletedImageIds.Contains(i.Id)).ToList();
                foreach (var img in imagesToRemove)
                {
                    // Remove file from storage
                    var filePath = Path.Combine(_env.WebRootPath, img.ImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                    product.Images.Remove(img);
                }
            }

            if (model.ImageFiles != null && model.ImageFiles.Count > 0)
            {
                foreach (var file in model.ImageFiles)
                {
                    if (file.Length > 0)
                    {
                        var imageUrl = await SaveImageAsync(file);
                        bool isPrimary = !product.Images.Any();
                        product.Images.Add(new ProductImage { ImageUrl = imageUrl, IsPrimary = isPrimary });
                    }
                }
            }

            // Sync Primary Image Selection from the Gallery
            if (model.PrimaryImageId.HasValue)
            {
                foreach (var img in product.Images)
                {
                    img.IsPrimary = (img.Id == model.PrimaryImageId.Value);
                }
            }
            else if (!product.Images.Any(i => i.IsPrimary) && product.Images.Any())
            {
                // Fallback: first image as primary
                product.Images.First().IsPrimary = true;
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Product updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Products/Delete/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Product deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateAdminLists()
        {
            ViewBag.Categories = await _context.Categories.ToListAsync();
            
            ViewBag.Fabrics = new List<string> { 
                "Pure Cotton", "Pure Silk", "Kota Doria", "Khadi Silk", "Mulmul Cotton", 
                "Linen Heritage", "Crepe & Georgette", "Tissue Silk", "Chanderi Silk", "Banarasi Silk"
            };
            
            ViewBag.Colors = new List<string> { 
                "Ivory & White", "Soft Pastels", "Blush Pink", "Royal Red", "Gilded Gold", 
                "Emerald Green", "Midnight Black", "Multicolor Weaves", "Turmeric Orange", "Indigo Blue" 
            };
            
            ViewBag.Occasions = new List<string> { 
                "Summer Sarees", "Formal Sarees", "Casual Sarees", "Festive Sarees", "Bridal Sarees", 
                "Party Wear", "Haldi & Mehendi", "Engagement", "Graduation & Farewell" 
            };
            
            ViewBag.Crafts = new List<string> { 
                "AJRAKH", "BANDHANI", "CHANDERI", "IKAT", "KANJIVARAM", "BANARASI",
                "Handloom", "Chikankari", "Gotta Patti", "Kantha Stitch", "Zardozi", "Block Printed" 
            };

            ViewBag.Regions = new List<string> {
                "Chanderi, MP", "Kota, Rajasthan", "Shantiniketan, Bengal", "Kanchipuram, TN", 
                "Varanasi, UP", "Sambalpur, Odisha", "Jamnagar, Gujarat", "Heritage India"
            };

            ViewBag.Looks = new List<string> {
                "Floral Garden", "Minimalist Handloom", "Traditional Bandhani", 
                "Luxe Embroidery", "Modern Geometric", "Solid Elegance"
            };

            ViewBag.LookList = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(ViewBag.Looks);
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var uploadFolder = Path.Combine(_env.WebRootPath, "images", "products");
            Directory.CreateDirectory(uploadFolder);
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadFolder, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);
            return $"/images/products/{fileName}";
        }
    }
}
