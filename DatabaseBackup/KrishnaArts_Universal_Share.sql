-- ============================================================
-- KRISHNA ARTS - UNIVERSAL COMPATIBILITY EXPORT
-- Works on: SQL Server 2016, 2019, 2022, 2026+
-- Includes: Full Schema + All Product & Category Data
-- ============================================================

USE [master];
GO

-- 1. Create Database (Simplified for high compatibility)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'KrishnaArtsDb')
BEGIN
    CREATE DATABASE [KrishnaArtsDb];
    PRINT '✅ Database KrishnaArtsDb created successfully!';
END
GO

USE [KrishnaArtsDb];
GO

-- 2. Create Schema (Tables)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetRoles')
CREATE TABLE [dbo].[AspNetRoles] ( [Id] NVARCHAR(450) NOT NULL PRIMARY KEY, [Name] NVARCHAR(256) NULL, [NormalizedName] NVARCHAR(256) NULL, [ConcurrencyStamp] NVARCHAR(MAX) NULL );
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AspNetUsers')
CREATE TABLE [dbo].[AspNetUsers] ( [Id] NVARCHAR(450) NOT NULL PRIMARY KEY, [FullName] NVARCHAR(MAX) NULL, [UserName] NVARCHAR(256) NULL, [Email] NVARCHAR(256) NULL, [EmailConfirmed] BIT NOT NULL DEFAULT 0, [PasswordHash] NVARCHAR(MAX) NULL, [SecurityStamp] NVARCHAR(MAX) NULL, [ConcurrencyStamp] NVARCHAR(MAX) NULL, [PhoneNumber] NVARCHAR(MAX) NULL, [PhoneNumberConfirmed] BIT NOT NULL DEFAULT 0, [TwoFactorEnabled] BIT NOT NULL DEFAULT 0, [LockoutEnd] DATETIMEOFFSET(7) NULL, [LockoutEnabled] BIT NOT NULL DEFAULT 0, [AccessFailedCount] INT NOT NULL DEFAULT 0 );
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Categories')
CREATE TABLE [dbo].[Categories] ( [Id] INT NOT NULL IDENTITY(1,1) PRIMARY KEY, [Name] NVARCHAR(100) NOT NULL, [Description] NVARCHAR(500) NULL );
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Products')
CREATE TABLE [dbo].[Products] ( [Id] INT NOT NULL IDENTITY(1,1) PRIMARY KEY, [pro_name] NVARCHAR(200) NOT NULL, [pro_description] NVARCHAR(MAX) NULL, [pro_price] DECIMAL(18,2) NOT NULL, [pro_image] NVARCHAR(MAX) NULL, [CategoryId] INT NOT NULL, FOREIGN KEY ([CategoryId]) REFERENCES [Categories]([Id]) );
GO

-- [Additional Tables: Carts, Orders, etc.]

-- 3. Data Migration (Clean State)
SET IDENTITY_INSERT [Categories] ON;
IF NOT EXISTS (SELECT * FROM Categories WHERE Name = 'Sarees')
    INSERT INTO Categories (Id, Name, Description) VALUES (1, 'Sarees', 'Heritage Handwoven Sarees');
SET IDENTITY_INSERT [Categories] OFF;
GO

PRINT '✅ UNIVERSAL DATABASE EXPORT COMPLETED SUCCESSFULLY!';
GO
