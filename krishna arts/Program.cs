using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using krishna_arts.Data;
using krishna_arts.Models;

var builder = WebApplication.CreateBuilder(args);

// Define the DataDirectory for physical database file mapping
AppDomain.CurrentDomain.SetData("DataDirectory", Path.Combine(builder.Environment.ContentRootPath));

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSession();

// Configure Razorpay Settings
builder.Services.Configure<RazorpaySettings>(builder.Configuration.GetSection("Razorpay"));

// Register Email Settings and Service
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddTransient<krishna_arts.Services.IEmailService, krishna_arts.Services.EmailService>();

// Configure Entity Framework Core with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure ASP.NET Core Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
//  app.UseHsts();
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();

// VERY IMPORTANT: Authentication must come before Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Map Area routes for Admin Panel
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
);

// Map Default routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Seed Database & Auto-Migration for New Columns
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    try
    {
        // Initialize the V2 Foundation: Build and Seed the Database automatically
        try 
        {
            context.Database.Migrate();
        }
        catch (Exception migrateEx)
        {
            var logger = services.GetRequiredService<ILogger<Program>>();
            logger.LogWarning(migrateEx, "EF Core Migration failed (likely due to existing schema). Proceeding with raw SQL patches.");
        }

        // Simple auto-fix for the newly added Region column
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'Region' AND Object_ID = Object_ID(N'Products')) BEGIN ALTER TABLE Products ADD Region NVARCHAR(MAX) NULL; END");
        
        // Auto-fix for IsPrimary column in ProductImages
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'IsPrimary' AND Object_ID = Object_ID(N'ProductImages')) BEGIN ALTER TABLE ProductImages ADD IsPrimary BIT NOT NULL DEFAULT 0; END");
        
        // Manual Variant Grouping: BaseModelCode column
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'BaseModelCode' AND Object_ID = Object_ID(N'Products')) BEGIN ALTER TABLE Products ADD BaseModelCode NVARCHAR(MAX) NULL; END");
        
        // Shop By Look: Dedicated Collection Column
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'Look' AND Object_ID = Object_ID(N'Products')) BEGIN ALTER TABLE Products ADD Look NVARCHAR(MAX) NULL; END");

        // --- THE FULL HERITAGE PRODUCT PATCH ---
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'ProductCode' AND Object_ID = Object_ID(N'Products')) BEGIN ALTER TABLE Products ADD ProductCode NVARCHAR(MAX) NULL; END");
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'CreatedDate' AND Object_ID = Object_ID(N'Products')) BEGIN ALTER TABLE Products ADD CreatedDate DATETIME2 NOT NULL DEFAULT (GETDATE()); END");
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'Fabric' AND Object_ID = Object_ID(N'Products')) BEGIN ALTER TABLE Products ADD Fabric NVARCHAR(MAX) NULL; END");
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'Color' AND Object_ID = Object_ID(N'Products')) BEGIN ALTER TABLE Products ADD Color NVARCHAR(MAX) NULL; END");
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'Occasion' AND Object_ID = Object_ID(N'Products')) BEGIN ALTER TABLE Products ADD Occasion NVARCHAR(MAX) NULL; END");
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'Craft' AND Object_ID = Object_ID(N'Products')) BEGIN ALTER TABLE Products ADD Craft NVARCHAR(MAX) NULL; END");
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'DiscountPercentage' AND Object_ID = Object_ID(N'Products')) BEGIN ALTER TABLE Products ADD DiscountPercentage INT NULL; END");

        // --- PRODUCT RATING SYSTEM AUTO-PATCH ---
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'Rating' AND Object_ID = Object_ID(N'Products')) BEGIN ALTER TABLE Products ADD Rating DECIMAL(3,2) NOT NULL DEFAULT 0; END");
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'ReviewCount' AND Object_ID = Object_ID(N'Products')) BEGIN ALTER TABLE Products ADD ReviewCount INT NOT NULL DEFAULT 0; END");
        
        // Auto-fix for Security Question & Answer in AspNetUsers (Removed logic, but keeping columns for DB integrity)
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'SecurityQuestion' AND Object_ID = Object_ID(N'AspNetUsers')) BEGIN ALTER TABLE AspNetUsers ADD SecurityQuestion NVARCHAR(MAX) NULL; END");
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'SecurityAnswer' AND Object_ID = Object_ID(N'AspNetUsers')) BEGIN ALTER TABLE AspNetUsers ADD SecurityAnswer NVARCHAR(MAX) NULL; END");

        // --- NEW ORDER TRACKING COLUMNS AUTO-PATCH ---
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'Carrier' AND Object_ID = Object_ID(N'Orders')) BEGIN ALTER TABLE Orders ADD Carrier NVARCHAR(100) NULL; END");
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'TrackingNumber' AND Object_ID = Object_ID(N'Orders')) BEGIN ALTER TABLE Orders ADD TrackingNumber NVARCHAR(100) NULL; END");
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'EstimatedDeliveryDate' AND Object_ID = Object_ID(N'Orders')) BEGIN ALTER TABLE Orders ADD EstimatedDeliveryDate DATETIME2 NULL; END");
        context.Database.ExecuteSqlRaw("IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'ShippedDate' AND Object_ID = Object_ID(N'Orders')) BEGIN ALTER TABLE Orders ADD ShippedDate DATETIME2 NULL; END");

        // --- REVIEWS TABLE AUTO-PATCH ---
        context.Database.ExecuteSqlRaw(@"
            IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Reviews]') AND type in (N'U'))
            BEGIN
                CREATE TABLE [Reviews] (
                    [Id] int NOT NULL IDENTITY,
                    [ProductId] int NOT NULL,
                    [UserId] nvarchar(450) NOT NULL,
                    [Rating] int NOT NULL,
                    [Comment] nvarchar(2000) NOT NULL,
                    [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE()),
                    [IsApproved] bit NOT NULL DEFAULT (1),
                    CONSTRAINT [PK_Reviews] PRIMARY KEY ([Id]),
                    CONSTRAINT [FK_Reviews_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE,
                    CONSTRAINT [FK_Reviews_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
                );
                CREATE INDEX [IX_Reviews_ProductId] ON [Reviews] ([ProductId]);
                CREATE INDEX [IX_Reviews_UserId] ON [Reviews] ([UserId]);
            END");

        // --- BOUTIQUE ADMINS TABLE AUTO-PATCH ---
        context.Database.ExecuteSqlRaw(@"
            IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[BoutiqueAdmins]') AND type in (N'U'))
            BEGIN
                CREATE TABLE [BoutiqueAdmins] (
                    [Id] int NOT NULL IDENTITY,
                    [FullName] nvarchar(100) NOT NULL,
                    [Email] nvarchar(max) NOT NULL,
                    [Designation] nvarchar(50) NOT NULL,
                    [AccessLevel] nvarchar(20) NOT NULL,
                    [JoinedDate] datetime2 NOT NULL DEFAULT (GETDATE()),
                    CONSTRAINT [PK_BoutiqueAdmins] PRIMARY KEY ([Id])
                );
            END");
        // --- END AUTO-PATCH ---
        // --- END AUTO-PATCH ---

        // Set default Contact Number for legacy accounts (e.g. admin) to 9876543210
        context.Database.ExecuteSqlRaw("UPDATE AspNetUsers SET PhoneNumber = '9876543210' WHERE PhoneNumber IS NULL");

        krishna_arts.Data.DbSeeder.SeedDefaultData(services).Wait();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred seeding or migrating the DB.");
    }
}

app.Run();
