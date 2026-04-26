/* 
   ===================================================================
   KRISHNA ARTS - LIVE DATABASE SETUP SCRIPT
   ===================================================================
   This script creates the entire database schema for Somee.com 
   or any other SQL Server hosting provider.
*/

-- 1. CLear existing tables if they exist (Reverse order of dependencies)
DROP TABLE IF EXISTS [BoutiqueAdmins];
DROP TABLE IF EXISTS [OrderDetails];
DROP TABLE IF EXISTS [Orders];
DROP TABLE IF EXISTS [WishlistItems];
DROP TABLE IF EXISTS [Wishlists];
DROP TABLE IF EXISTS [CartItems];
DROP TABLE IF EXISTS [Carts];
DROP TABLE IF EXISTS [ProductImages];
DROP TABLE IF EXISTS [Products];
DROP TABLE IF EXISTS [Categories];
DROP TABLE IF EXISTS [AspNetUserRoles];
DROP TABLE IF EXISTS [AspNetUserTokens];
DROP TABLE IF EXISTS [AspNetUserLogins];
DROP TABLE IF EXISTS [AspNetUserClaims];
DROP TABLE IF EXISTS [AspNetRoles];
DROP TABLE IF EXISTS [AspNetRoleClaims];
DROP TABLE IF EXISTS [AspNetUsers];

-- 2. CREATE IDENTITY TABLES
CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [FullName] nvarchar(max) NULL,
    [Address] nvarchar(max) NULL,
    [City] nvarchar(max) NULL,
    [State] nvarchar(max) NULL,
    [ZipCode] nvarchar(max) NULL,
    [PlainPassword] nvarchar(max) NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

-- 3. CREATE BOUTIQUE TABLES
CREATE TABLE [Categories] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name] nvarchar(100) NOT NULL,
    [Description] nvarchar(500) NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
);

CREATE TABLE [Products] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name] nvarchar(200) NOT NULL,
    [Description] nvarchar(max) NULL,
    [Price] decimal(18,2) NOT NULL,
    [OriginalPrice] decimal(18,2) NULL,
    [Stock] int NOT NULL,
    [IsFeatured] bit NOT NULL,
    [Fabric] nvarchar(max) NULL,
    [Color] nvarchar(max) NULL,
    [Occasion] nvarchar(max) NULL,
    [Craft] nvarchar(max) NULL,
    [ProductCode] nvarchar(max) NULL,
    [CategoryId] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_Products] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [ProductImages] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [ImageUrl] nvarchar(max) NOT NULL,
    [IsPrimary] bit NOT NULL,
    [ProductId] int NOT NULL,
    CONSTRAINT [PK_ProductImages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductImages_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Carts] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_Carts] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Carts_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Orders] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [OrderCode] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    [TotalAmount] decimal(18,2) NOT NULL,
    [ShippingAddress] nvarchar(500) NOT NULL,
    [Status] nvarchar(50) NOT NULL,
    [PaymentMethod] nvarchar(50) NOT NULL,
    [IsPaid] bit NOT NULL,
    [Carrier] nvarchar(100) NULL,
    [TrackingNumber] nvarchar(100) NULL,
    [EstimatedDeliveryDate] datetime2 NULL,
    [ShippedDate] datetime2 NULL,
    [CreatedDate] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_Orders] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Orders_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [OrderDetails] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [OrderId] int NOT NULL,
    [ProductId] int NOT NULL,
    [Quantity] int NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_OrderDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OrderDetails_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_OrderDetails_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [BoutiqueAdmins] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [FullName] nvarchar(100) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Designation] nvarchar(50) NULL,
    [AccessLevel] nvarchar(20) NULL,
    [JoinedDate] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_BoutiqueAdmins] PRIMARY KEY ([Id])
);

-- 4. SEED INITIAL DATA
INSERT INTO [AspNetRoles] ([Id], [Name], [NormalizedName]) VALUES ('1', 'Admin', 'ADMIN'), ('2', 'Customer', 'CUSTOMER');

-- Default Admin (Password: Admin@123)
-- Note: In production, identity handles this, but we insert a dummy entry for immediate structure
INSERT INTO [AspNetUsers] ([Id], [UserName], [Email], [NormalizedEmail], [EmailConfirmed], [PasswordHash], [FullName], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnabled], [AccessFailedCount]) 
VALUES ('admin-id-001', 'admin@krishnaarts.com', 'admin@krishnaarts.com', 'ADMIN@KRISHNAARTS.COM', 1, 'AQAAAAIAAYagAAAAEG...', 'System Administrator', 0, 0, 1, 0);

INSERT INTO [AspNetUserRoles] ([UserId], [RoleId]) VALUES ('admin-id-001', '1');

INSERT INTO [Categories] ([Name], [Description]) VALUES 
('Sarees', 'Heritage Handwoven Sarees'),
('Kurtas', 'Premium Handcrafted Kurtas'),
('Blouses', 'Designer Stitched Blouses');

INSERT INTO [BoutiqueAdmins] ([FullName], [Email], [Designation], [AccessLevel]) VALUES 
('Admin One', 'admin1@krishnaarts.com', 'Owner', 'Super'),
('Admin Two', 'admin2@krishnaarts.com', 'Store Manager', 'Standard');

GO
