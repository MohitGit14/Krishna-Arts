using krishna_arts.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace krishna_arts.Data
{
    public static class DbSeeder
    {
        public static async Task SeedDefaultData(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // 1. Seed Roles
            if (!await roleManager.RoleExistsAsync("Admin")) await roleManager.CreateAsync(new IdentityRole("Admin"));
            if (!await roleManager.RoleExistsAsync("Customer")) await roleManager.CreateAsync(new IdentityRole("Customer"));

            // 2. Seed Default Admin User
            var adminEmail = "admin@krishnaarts.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Boutique Administrator",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(adminUser, "Admin@123");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // 3. Simple Category Seed (Only if empty)
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { Name = "Sarees", Description = "Heritage Handwoven Sarees" },
                    new Category { Name = "Kurtas", Description = "Premium Handcrafted Kurtas" },
                    new Category { Name = "Blouses", Description = "Designer Stitched Blouses" }
                );
                await context.SaveChangesAsync();
            }
            // 4. Seed Boutique Admin Table
            if (!context.BoutiqueAdmins.Any())
            {
                context.BoutiqueAdmins.AddRange(
                    new BoutiqueAdmin { FullName = "Admin One", Email = "admin1@krishnaarts.com", Designation = "Owner", AccessLevel = "Super" },
                    new BoutiqueAdmin { FullName = "Admin Two", Email = "admin2@krishnaarts.com", Designation = "Store Manager", AccessLevel = "Standard" }
                );
                await context.SaveChangesAsync();
            }

            // 5. Seed Specific Boutique Collections (Modern Geometric & Solid Elegance)
            await SeedBoutiqueCollections(context);
        }

        private static async Task SeedBoutiqueCollections(ApplicationDbContext context)
        {
            var sareesCategory = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Sarees");
            if (sareesCategory == null) return;

            // 1. Floral Garden Look
            if (!context.Products.Any(p => p.Look == "Floral Garden"))
            {
                context.Products.Add(new Product 
                { 
                    Name = "Blossom Garden Floral Chiffon Saree", 
                    Description = "A vibrant Floral Garden masterpiece. Soft chiffon adorned with intricate hand-painted blossoms for a fresh summer look.",
                    Price = 4500, Stock = 15, CategoryId = sareesCategory.Id,
                    Fabric = "Chiffon", Color = "Multicolor", Occasion = "Summer Sarees", Craft = "Floral Print",
                    Look = "Floral Garden",
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/0bdf63bc-75b5-4e58-87c9-a98e21fd9677.webp", IsPrimary = true } }
                });
            }

            // 2. Minimalist Handloom Look
            if (!context.Products.Any(p => p.Look == "Minimalist Handloom"))
            {
                context.Products.Add(new Product 
                { 
                    Name = "Tussar Heritage Handloom Saree", 
                    Description = "Pure Minimalist Handloom luxury. Tussar silk woven by expert craftsmen using traditional wooden looms.",
                    Price = 15500, Stock = 5, CategoryId = sareesCategory.Id,
                    Fabric = "Tussar Silk", Color = "Natural Ivory", Occasion = "Formal Sarees", Craft = "Handloom",
                    Look = "Minimalist Handloom",
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/136ee6c7-6aea-4bba-a6a0-4b340ad9c816.avif", IsPrimary = true } }
                });
            }

            // 3. Traditional Bandhani Look
            if (!context.Products.Any(p => p.Look == "Traditional Bandhani"))
            {
                context.Products.Add(new Product 
                { 
                    Name = "Jaipur Red Traditional Bandhani Saree", 
                    Description = "A Traditional Bandhani classic. Tie-dye patterns from the heart of Rajasthan on fine georgette fabric.",
                    Price = 6200, OriginalPrice = 7500, Stock = 8, CategoryId = sareesCategory.Id,
                    Fabric = "Georgette", Color = "Royal Red", Occasion = "Festive Sarees", Craft = "Bandhani",
                    Look = "Traditional Bandhani",
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/2ab2d025-7eb1-4d8d-8859-8bace5b6faaf.jpg", IsPrimary = true } }
                });
            }

            // 4. Luxe Embroidery Look
            if (!context.Products.Any(p => p.Look == "Luxe Embroidery"))
            {
                context.Products.Add(new Product 
                { 
                    Name = "Midnight Zardosi Luxe Embroidery Saree", 
                    Description = "Luxe Embroidery at its finest. Intricate gold thread zardosi work on a midnight black silk base.",
                    Price = 22000, Stock = 3, CategoryId = sareesCategory.Id,
                    Fabric = "Pure Silk", Color = "Midnight Black", Occasion = "Bridal Sarees", Craft = "Embroidery",
                    Look = "Luxe Embroidery",
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/3fb91f4e-7c52-4656-bae0-06e43b7d5d02.webp", IsPrimary = true } }
                });
            }

            // 5. Modern Geometric & Solid Elegance
            if (!context.Products.Any(p => p.Look == "Modern Geometric"))
            {
                context.Products.Add(new Product 
                { 
                    Name = "Modern Geometric Charcoal Saree", 
                    Description = "A masterclass in Modern Geometric pattern. Charcoal silk featuring bold silver geometric hand-weaving.",
                    Price = 12500, Stock = 5, CategoryId = sareesCategory.Id,
                    Fabric = "Pure Silk", Color = "Charcoal & Silver", Occasion = "Formal Sarees", Craft = "Geometric Weave",
                    Look = "Modern Geometric",
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/553a1d27-fcb1-4a8e-9a8b-7050f44fe859.webp", IsPrimary = true } }
                });
            }

            if (!context.Products.Any(p => p.Look == "Solid Elegance"))
            {
                context.Products.Add(new Product 
                { 
                    Name = "Maroon Solid Elegance Silk Saree", 
                    Description = "Sophisticated Solid Elegance. A deep maroon unadorned silk saree that speaks volumes through minimalist texture.",
                    Price = 10999, Stock = 10, CategoryId = sareesCategory.Id,
                    Fabric = "Pure Silk", Color = "Royal Maroon", Occasion = "Festive Sarees", Craft = "Plain Weave",
                    Look = "Solid Elegance",
                    Images = new List<ProductImage> { new ProductImage { ImageUrl = "/images/products/1a87511d-1298-4e57-b956-56b15508ff3b.jpg", IsPrimary = true } }
                });
            }

            await context.SaveChangesAsync();
        }
    }
}
