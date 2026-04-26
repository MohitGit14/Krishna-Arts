-- ============================================================
-- KRISHNA ARTS - EXPORTED DATABASE SCRIPT (BACKUP VERSION)
-- Generated on: 2026-04-07
-- Database Name: KrishnaArts_Backup
-- ============================================================

USE [master];
GO

-- Create database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'KrishnaArts_Backup')
BEGIN
    CREATE DATABASE [KrishnaArts_Backup];
    PRINT '✅ Database KrishnaArts_Backup created!';
END
ELSE
    PRINT '✅ Database KrishnaArts_Backup already exists.';
GO

USE [KrishnaArts_Backup];
GO

-- ============================================================
-- 1. AspNetRoles
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetRoles')
CREATE TABLE [dbo].[AspNetRoles] (
    [Id]               NVARCHAR(450) NOT NULL PRIMARY KEY,
    [Name]             NVARCHAR(256) NULL,
    [NormalizedName]   NVARCHAR(256) NULL,
    [ConcurrencyStamp] NVARCHAR(MAX) NULL
);
GO
CREATE UNIQUE INDEX [RoleNameIndex] ON [dbo].[AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
GO

-- ============================================================
-- 2. AspNetUsers
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUsers')
CREATE TABLE [dbo].[AspNetUsers] (
    [Id]                   NVARCHAR(450)      NOT NULL PRIMARY KEY,
    [FullName]             NVARCHAR(MAX)      NULL,
    [PlainPassword]        NVARCHAR(MAX)      NULL,
    [Address]              NVARCHAR(MAX)      NULL,
    [City]                 NVARCHAR(MAX)      NULL,
    [State]                NVARCHAR(MAX)      NULL,
    [ZipCode]              NVARCHAR(MAX)      NULL,
    [UserName]             NVARCHAR(256)      NULL,
    [NormalizedUserName]   NVARCHAR(256)      NULL,
    [Email]                NVARCHAR(256)      NULL,
    [NormalizedEmail]      NVARCHAR(256)      NULL,
    [EmailConfirmed]       BIT                NOT NULL DEFAULT 0,
    [PasswordHash]         NVARCHAR(MAX)      NULL,
    [SecurityStamp]        NVARCHAR(MAX)      NULL,
    [ConcurrencyStamp]     NVARCHAR(MAX)      NULL,
    [PhoneNumber]          NVARCHAR(MAX)      NULL,
    [PhoneNumberConfirmed] BIT                NOT NULL DEFAULT 0,
    [TwoFactorEnabled]     BIT                NOT NULL DEFAULT 0,
    [LockoutEnd]           DATETIMEOFFSET(7)  NULL,
    [LockoutEnabled]       BIT                NOT NULL DEFAULT 0,
    [AccessFailedCount]    INT                NOT NULL DEFAULT 0
);
GO
CREATE INDEX [EmailIndex] ON [dbo].[AspNetUsers] ([NormalizedEmail]);
CREATE UNIQUE INDEX [UserNameIndex] ON [dbo].[AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
GO

-- ============================================================
-- 3. AspNetRoleClaims
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetRoleClaims')
CREATE TABLE [dbo].[AspNetRoleClaims] (
    [Id]         INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [RoleId]     NVARCHAR(450) NOT NULL,
    [ClaimType]  NVARCHAR(MAX) NULL,
    [ClaimValue] NVARCHAR(MAX) NULL,
    FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles]([Id]) ON DELETE CASCADE
);
GO
CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [dbo].[AspNetRoleClaims] ([RoleId]);
GO

-- ============================================================
-- 4. AspNetUserClaims
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUserClaims')
CREATE TABLE [dbo].[AspNetUserClaims] (
    [Id]         INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [UserId]     NVARCHAR(450) NOT NULL,
    [ClaimType]  NVARCHAR(MAX) NULL,
    [ClaimValue] NVARCHAR(MAX) NULL,
    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
);
GO
CREATE INDEX [IX_AspNetUserClaims_UserId] ON [dbo].[AspNetUserClaims] ([UserId]);
GO

-- ============================================================
-- 5. AspNetUserLogins
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUserLogins')
CREATE TABLE [dbo].[AspNetUserLogins] (
    [LoginProvider]       NVARCHAR(450) NOT NULL,
    [ProviderKey]         NVARCHAR(450) NOT NULL,
    [ProviderDisplayName] NVARCHAR(MAX) NULL,
    [UserId]              NVARCHAR(450) NOT NULL,
    PRIMARY KEY ([LoginProvider], [ProviderKey]),
    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
);
GO
CREATE INDEX [IX_AspNetUserLogins_UserId] ON [dbo].[AspNetUserLogins] ([UserId]);
GO

-- ============================================================
-- 6. AspNetUserRoles
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUserRoles')
CREATE TABLE [dbo].[AspNetUserRoles] (
    [UserId] NVARCHAR(450) NOT NULL,
    [RoleId] NVARCHAR(450) NOT NULL,
    PRIMARY KEY ([UserId], [RoleId]),
    FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles]([Id]) ON DELETE CASCADE,
    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
);
GO
CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [dbo].[AspNetUserRoles] ([RoleId]);
GO

-- ============================================================
-- 7. AspNetUserTokens
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUserTokens')
CREATE TABLE [dbo].[AspNetUserTokens] (
    [UserId]        NVARCHAR(450) NOT NULL,
    [LoginProvider] NVARCHAR(450) NOT NULL,
    [Name]          NVARCHAR(450) NOT NULL,
    [Value]         NVARCHAR(MAX) NULL,
    PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
);
GO

-- ============================================================
-- 8. Categories
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Categories')
CREATE TABLE [dbo].[Categories] (
    [Id]          INT            NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [Name]        NVARCHAR(100)  NOT NULL,
    [Description] NVARCHAR(500)  NULL
);
GO

-- ============================================================
-- 9. Products
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Products')
CREATE TABLE [dbo].[Products] (
    [Id]                 INT             NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [ProductCode]        NVARCHAR(MAX)   NULL,
    [CreatedDate]        DATETIME2       NOT NULL DEFAULT GETDATE(),
    [Name]               NVARCHAR(200)   NOT NULL,
    [Description]        NVARCHAR(MAX)   NULL,
    [Price]              DECIMAL(18,2)   NOT NULL,
    [OriginalPrice]      DECIMAL(18,2)   NULL,
    [Stock]              INT             NOT NULL DEFAULT 0,
    [IsFeatured]         BIT             NOT NULL DEFAULT 0,
    [Fabric]             NVARCHAR(MAX)   NULL,
    [Color]              NVARCHAR(MAX)   NULL,
    [Occasion]           NVARCHAR(MAX)   NULL,
    [Craft]              NVARCHAR(MAX)   NULL,
    [DiscountPercentage] INT             NULL,
    [CategoryId]         INT             NOT NULL,
    FOREIGN KEY ([CategoryId]) REFERENCES [Categories]([Id]) ON DELETE NO ACTION
);
GO
CREATE INDEX [IX_Products_CategoryId] ON [dbo].[Products] ([CategoryId]);
GO

-- ============================================================
-- 10. ProductImages
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ProductImages')
CREATE TABLE [dbo].[ProductImages] (
    [Id]        INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [ImageUrl]  NVARCHAR(MAX) NOT NULL,
    [IsPrimary] BIT           NOT NULL DEFAULT 0,
    [ProductId] INT           NOT NULL,
    FOREIGN KEY ([ProductId]) REFERENCES [Products]([Id]) ON DELETE CASCADE
);
GO
CREATE INDEX [IX_ProductImages_ProductId] ON [dbo].[ProductImages] ([ProductId]);
GO

-- ============================================================
-- 11. Carts
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Carts')
CREATE TABLE [dbo].[Carts] (
    [Id]     INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [UserId] NVARCHAR(450) NOT NULL,
    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
);
GO
CREATE UNIQUE INDEX [IX_Carts_UserId] ON [dbo].[Carts] ([UserId]);
GO

-- ============================================================
-- 12. CartItems
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CartItems')
CREATE TABLE [dbo].[CartItems] (
    [Id]        INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [Quantity]  INT NOT NULL DEFAULT 1,
    [CartId]    INT NOT NULL,
    [ProductId] INT NOT NULL,
    FOREIGN KEY ([CartId])    REFERENCES [Carts]([Id])    ON DELETE CASCADE,
    FOREIGN KEY ([ProductId]) REFERENCES [Products]([Id]) ON DELETE CASCADE
);
GO
CREATE INDEX [IX_CartItems_CartId]    ON [dbo].[CartItems] ([CartId]);
CREATE INDEX [IX_CartItems_ProductId] ON [dbo].[CartItems] ([ProductId]);
GO

-- ============================================================
-- 13. Wishlists
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Wishlists')
CREATE TABLE [dbo].[Wishlists] (
    [Id]     INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [UserId] NVARCHAR(450) NOT NULL,
    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
);
GO
CREATE UNIQUE INDEX [IX_Wishlists_UserId] ON [dbo].[Wishlists] ([UserId]);
GO

-- ============================================================
-- 14. WishlistItems
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'WishlistItems')
CREATE TABLE [dbo].[WishlistItems] (
    [Id]         INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [WishlistId] INT NOT NULL,
    [ProductId]  INT NOT NULL,
    FOREIGN KEY ([WishlistId]) REFERENCES [Wishlists]([Id]) ON DELETE CASCADE,
    FOREIGN KEY ([ProductId])  REFERENCES [Products]([Id])  ON DELETE CASCADE
);
GO
CREATE INDEX [IX_WishlistItems_WishlistId] ON [dbo].[WishlistItems] ([WishlistId]);
CREATE INDEX [IX_WishlistItems_ProductId]  ON [dbo].[WishlistItems] ([ProductId]);
GO

-- ============================================================
-- 15. Orders
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Orders')
CREATE TABLE [dbo].[Orders] (
    [Id]              INT            NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [OrderCode]       NVARCHAR(MAX)  NULL,
    [UserId]          NVARCHAR(450)  NOT NULL,
    [TotalAmount]     DECIMAL(18,2)  NOT NULL,
    [Status]          NVARCHAR(50)   NOT NULL DEFAULT 'Pending',
    [CreatedDate]     DATETIME2      NOT NULL DEFAULT GETDATE(),
    [PaymentMethod]   NVARCHAR(50)   NOT NULL DEFAULT 'COD',
    [IsPaid]          BIT            NOT NULL DEFAULT 0,
    [ShippingAddress] NVARCHAR(500)  NOT NULL DEFAULT '',
    FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE
);
GO
CREATE INDEX [IX_Orders_UserId] ON [dbo].[Orders] ([UserId]);
GO

-- ============================================================
-- 16. OrderDetails
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'OrderDetails')
CREATE TABLE [dbo].[OrderDetails] (
    [Id]        INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
    [OrderId]   INT           NOT NULL,
    [ProductId] INT           NOT NULL,
    [Quantity]  INT           NOT NULL,
    [Price]     DECIMAL(18,2) NOT NULL,
    FOREIGN KEY ([OrderId])   REFERENCES [Orders]([Id])   ON DELETE CASCADE,
    FOREIGN KEY ([ProductId]) REFERENCES [Products]([Id]) ON DELETE CASCADE
);
GO
CREATE INDEX [IX_OrderDetails_OrderId]   ON [dbo].[OrderDetails] ([OrderId]);
CREATE INDEX [IX_OrderDetails_ProductId] ON [dbo].[OrderDetails] ([ProductId]);
GO

-- ============================================================
-- 17. EF Migrations History Table
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = '__EFMigrationsHistory')
CREATE TABLE [dbo].[__EFMigrationsHistory] (
    [MigrationId]    NVARCHAR(150) NOT NULL PRIMARY KEY,
    [ProductVersion] NVARCHAR(32)  NOT NULL
);
GO

PRINT '✅ ALL 16 TABLES CREATED SUCCESSFULLY IN KrishnaArts_Backup!';
GO
