-- =====================================================================
-- ByteMarket Complete Database Schema & Seed Script
-- Database: ByteMarket_db (App_Data\ByteMarket_db.mdf)
-- =====================================================================

-- 1. Main Authentication Table (Login Credentials & Role)
IF OBJECT_ID('dbo.user_tbl', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[user_tbl] (
        [User_Id]   INT            IDENTITY (1, 1) NOT NULL,
        [Email]     NVARCHAR (150) NOT NULL,
        [Password]  NVARCHAR (100) NOT NULL,
        [Role]      NVARCHAR (50)  NOT NULL, -- 'Buyer', 'Seller', 'Admin'
        PRIMARY KEY CLUSTERED ([User_Id] ASC),
        CONSTRAINT [UQ_user_email] UNIQUE ([Email])
    );
END
GO

-- 2. Buyer Profile Table
IF OBJECT_ID('dbo.buyer_tbl', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[buyer_tbl] (
        [Buyer_Id]  INT            IDENTITY (1, 1) NOT NULL,
        [User_Id]   INT            NOT NULL,
        [FullName]  NVARCHAR (100) NOT NULL,
        [Mobile]    NVARCHAR (20)  NOT NULL,
        [City]      NVARCHAR (100) NOT NULL,
        PRIMARY KEY CLUSTERED ([Buyer_Id] ASC),
        CONSTRAINT [FK_buyer_user] FOREIGN KEY ([User_Id]) REFERENCES [dbo].[user_tbl] ([User_Id]) ON DELETE CASCADE
    );
END
GO

-- 3. Seller Profile Table
IF OBJECT_ID('dbo.seller_tbl', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[seller_tbl] (
        [Seller_Id] INT            IDENTITY (1, 1) NOT NULL,
        [User_Id]   INT            NOT NULL,
        [FullName]  NVARCHAR (100) NOT NULL,
        [Mobile]    NVARCHAR (20)  NOT NULL,
        [City]      NVARCHAR (100) NOT NULL,
        PRIMARY KEY CLUSTERED ([Seller_Id] ASC),
        CONSTRAINT [FK_seller_user] FOREIGN KEY ([User_Id]) REFERENCES [dbo].[user_tbl] ([User_Id]) ON DELETE CASCADE
    );
END
GO

-- 4. Products Table (Published by Sellers & Moderated by Admin)
IF OBJECT_ID('dbo.products_tbl', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[products_tbl] (
        [Product_Id]  INT             IDENTITY (1, 1) NOT NULL,
        [Seller_Id]   INT             NOT NULL,
        [Title]       NVARCHAR (200)  NOT NULL,
        [Category]    NVARCHAR (100)  NOT NULL,
        [Price]       DECIMAL (10, 2) NOT NULL,
        [Status]      NVARCHAR (50)   NOT NULL CONSTRAINT [DF_products_status] DEFAULT ('Approved'), -- 'Approved', 'Pending', 'Rejected'
        [CreatedAt]   DATETIME        NOT NULL CONSTRAINT [DF_products_created] DEFAULT (GETDATE()),
        [Description] NVARCHAR (MAX)  NULL,
        PRIMARY KEY CLUSTERED ([Product_Id] ASC)
    );
END
GO

-- 5. Wishlist Table
IF OBJECT_ID('dbo.wishlist_tbl', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[wishlist_tbl] (
        [Wishlist_Id] INT             IDENTITY (1, 1) NOT NULL,
        [User_Id]     INT             NOT NULL,
        [Product_Id]  INT             NOT NULL,
        [Title]       NVARCHAR (200)  NOT NULL,
        [Category]    NVARCHAR (100)  NOT NULL,
        [Price]       DECIMAL (10, 2) NOT NULL,
        PRIMARY KEY CLUSTERED ([Wishlist_Id] ASC),
        CONSTRAINT [FK_wishlist_user] FOREIGN KEY ([User_Id]) REFERENCES [dbo].[user_tbl] ([User_Id]) ON DELETE CASCADE
    );
END
GO

-- 6. Shopping Cart Table
IF OBJECT_ID('dbo.cart_tbl', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[cart_tbl] (
        [Cart_Id]    INT             IDENTITY (1, 1) NOT NULL,
        [User_Id]    INT             NOT NULL,
        [Product_Id] INT             NOT NULL,
        [Title]      NVARCHAR (200)  NOT NULL,
        [Category]   NVARCHAR (100)  NOT NULL,
        [Price]      DECIMAL (10, 2) NOT NULL,
        [Quantity]   INT             NOT NULL CONSTRAINT [DF_cart_qty] DEFAULT (1),
        [License]    NVARCHAR (100)  NOT NULL CONSTRAINT [DF_cart_license] DEFAULT ('Standard License'),
        PRIMARY KEY CLUSTERED ([Cart_Id] ASC),
        CONSTRAINT [FK_cart_user] FOREIGN KEY ([User_Id]) REFERENCES [dbo].[user_tbl] ([User_Id]) ON DELETE CASCADE
    );
END
GO

-- 7. Orders Table
IF OBJECT_ID('dbo.orders_tbl', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[orders_tbl] (
        [Order_Id]   INT             IDENTITY (1, 1) NOT NULL,
        [User_Id]    INT             NOT NULL,
        [Product_Id] INT             NOT NULL,
        [Title]      NVARCHAR (200)  NOT NULL,
        [Category]   NVARCHAR (100)  NOT NULL,
        [Price]      DECIMAL (10, 2) NOT NULL,
        [Quantity]   INT             NOT NULL CONSTRAINT [DF_orders_qty] DEFAULT (1),
        [OrderDate]  DATETIME        NOT NULL CONSTRAINT [DF_orders_date] DEFAULT (GETDATE()),
        [Status]     NVARCHAR (50)   NOT NULL CONSTRAINT [DF_orders_status] DEFAULT ('Completed'),
        [License]    NVARCHAR (100)  NOT NULL CONSTRAINT [DF_orders_license] DEFAULT ('Standard License'),
        PRIMARY KEY CLUSTERED ([Order_Id] ASC),
        CONSTRAINT [FK_orders_user] FOREIGN KEY ([User_Id]) REFERENCES [dbo].[user_tbl] ([User_Id]) ON DELETE CASCADE
    );
END
GO

-- =====================================================================
-- Seed Demo Accounts (1 Seller, 1 Buyer, 1 Admin)
-- =====================================================================

-- Seller Account (User_Id = 1 when database is freshly created)
IF NOT EXISTS (SELECT 1 FROM [dbo].[user_tbl] WHERE [Email] = 'seller@bytemarket.io')
BEGIN
    INSERT INTO [dbo].[user_tbl] ([Email], [Password], [Role]) VALUES ('seller@bytemarket.io', '123456', 'Seller');
    DECLARE @SellerUid INT = SCOPE_IDENTITY();
    INSERT INTO [dbo].[seller_tbl] ([User_Id], [FullName], [Mobile], [City]) VALUES (@SellerUid, 'Apex Studio', '9876543210', 'Ahmedabad');
END
GO

-- Buyer Account
IF NOT EXISTS (SELECT 1 FROM [dbo].[user_tbl] WHERE [Email] = 'buyer@bytemarket.io')
BEGIN
    INSERT INTO [dbo].[user_tbl] ([Email], [Password], [Role]) VALUES ('buyer@bytemarket.io', '123456', 'Buyer');
    DECLARE @BuyerUid INT = SCOPE_IDENTITY();
    INSERT INTO [dbo].[buyer_tbl] ([User_Id], [FullName], [Mobile], [City]) VALUES (@BuyerUid, 'Alex Rivera', '9876501234', 'Rajkot');
END
GO

-- Admin Account
IF NOT EXISTS (SELECT 1 FROM [dbo].[user_tbl] WHERE [Email] = 'admin@bytemarket.io')
BEGIN
    INSERT INTO [dbo].[user_tbl] ([Email], [Password], [Role]) VALUES ('admin@bytemarket.io', 'admin123', 'Admin');
END
GO

-- =====================================================================
-- Seed Sample Products & Sample Order (if empty)
-- =====================================================================
IF NOT EXISTS (SELECT 1 FROM [dbo].[products_tbl])
BEGIN
    DECLARE @DefaultSellerId INT = (SELECT TOP 1 [User_Id] FROM [dbo].[user_tbl] WHERE [Role] = 'Seller' ORDER BY [User_Id]);
    IF @DefaultSellerId IS NULL SET @DefaultSellerId = 1;

    INSERT INTO [dbo].[products_tbl] ([Seller_Id], [Title], [Category], [Price], [Status], [Description])
    VALUES
    (@DefaultSellerId, 'Nova Admin - Modern SaaS Dashboard UI Kit', 'UI Kits', 29.00, 'Approved', '120+ Figma and HTML dashboard screens built with clean light tokens.'),
    (@DefaultSellerId, 'DevForge - Developer Portfolio Template', 'Website Templates', 19.00, 'Approved', 'Responsive portfolio and resume template for developers.'),
    (@DefaultSellerId, 'PixelGlyph - 1,500+ Vector Icons', 'Icons', 15.00, 'Approved', 'Scalable SVG and webfont icon library across 28 categories.'),
    (@DefaultSellerId, 'Aura 3D - Tech & Finance Illustrations', '3D Graphics', 34.00, 'Pending', '65 high-resolution 4K 3D renders with Blender source files.'),
    (@DefaultSellerId, 'ShopSphere - eCommerce Storefront Theme', 'CMS & Themes', 39.00, 'Pending', 'Complete modern eCommerce theme with cart and checkout UI.');
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[orders_tbl])
BEGIN
    DECLARE @DefaultBuyerId INT = (SELECT TOP 1 [User_Id] FROM [dbo].[user_tbl] WHERE [Role] = 'Buyer' ORDER BY [User_Id]);
    IF @DefaultBuyerId IS NOT NULL
    BEGIN
        INSERT INTO [dbo].[orders_tbl] ([User_Id], [Product_Id], [Title], [Category], [Price], [Quantity], [Status], [License])
        VALUES
        (@DefaultBuyerId, 1, 'Nova Admin - Modern SaaS Dashboard UI Kit', 'UI Kits', 29.00, 1, 'Completed', 'Standard License'),
        (@DefaultBuyerId, 3, 'PixelGlyph - 1,500+ Vector Icons', 'Icons', 15.00, 1, 'Completed', 'Standard License');
    END
END
GO

-- 8. Dynamic Categories Table
IF OBJECT_ID('dbo.categories_tbl', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[categories_tbl] (
        [Category_Id]  INT            IDENTITY (1, 1) NOT NULL,
        [CategoryName] NVARCHAR (100) NOT NULL,
        PRIMARY KEY CLUSTERED ([Category_Id] ASC),
        CONSTRAINT [UQ_category_name] UNIQUE ([CategoryName])
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[categories_tbl])
BEGIN
    INSERT INTO [dbo].[categories_tbl] ([CategoryName])
    VALUES ('UI Kits'), ('Website Templates'), ('Icons'), ('3D Graphics'), ('CMS & Themes');
END
GO

-- 9. Promo Codes / Coupons Table
IF OBJECT_ID('dbo.coupons_tbl', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[coupons_tbl] (
        [Coupon_Id]       INT           IDENTITY (1, 1) NOT NULL,
        [Code]            NVARCHAR (50) NOT NULL,
        [DiscountPercent] INT           NOT NULL,
        [IsActive]        BIT           NOT NULL CONSTRAINT [DF_coupons_active] DEFAULT (1),
        [ExpiryDate]      DATETIME      NULL,
        PRIMARY KEY CLUSTERED ([Coupon_Id] ASC),
        CONSTRAINT [UQ_coupon_code] UNIQUE ([Code])
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[coupons_tbl] WHERE [Code] = 'BYTE30')
BEGIN
    INSERT INTO [dbo].[coupons_tbl] ([Code], [DiscountPercent], [IsActive], [ExpiryDate])
    VALUES ('BYTE30', 30, 1, DATEADD(DAY, 90, GETDATE()));
END
GO

-- 10. Seller Payout Requests Table
IF OBJECT_ID('dbo.payouts_tbl', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[payouts_tbl] (
        [Payout_Id]   INT             IDENTITY (1, 1) NOT NULL,
        [Seller_Id]   INT             NOT NULL,
        [Amount]      DECIMAL (10, 2) NOT NULL,
        [Status]      NVARCHAR (50)   NOT NULL CONSTRAINT [DF_payouts_status] DEFAULT ('Pending'),
        [RequestedAt] DATETIME        NOT NULL CONSTRAINT [DF_payouts_date] DEFAULT (GETDATE()),
        [PaidAt]      DATETIME        NULL,
        PRIMARY KEY CLUSTERED ([Payout_Id] ASC),
        CONSTRAINT [FK_payouts_seller] FOREIGN KEY ([Seller_Id]) REFERENCES [dbo].[user_tbl] ([User_Id]) ON DELETE CASCADE
    );
END
GO
