-- ByteMarket Database Normalized Tables Script
-- Database: ByteMarket_db

-- 1. Main Authentication Table (Only Login & Credentials)
CREATE TABLE [dbo].[user_tbl] (
    [User_Id]   INT            IDENTITY (1, 1) NOT NULL,
    [Email]     NVARCHAR (150) NOT NULL,
    [Password]  NVARCHAR (100) NOT NULL,
    [Role]      NVARCHAR (50)  NOT NULL, -- 'Buyer', 'Seller', 'Admin'
    PRIMARY KEY CLUSTERED ([User_Id] ASC),
    CONSTRAINT [UQ_user_email] UNIQUE ([Email])
);

-- 2. Buyer Profile Table (Role-specific Details for Buyers)
CREATE TABLE [dbo].[buyer_tbl] (
    [Buyer_Id]  INT            IDENTITY (1, 1) NOT NULL,
    [User_Id]   INT            NOT NULL,
    [FullName]  NVARCHAR (100) NOT NULL,
    [Mobile]    NVARCHAR (20)  NOT NULL,
    [City]      NVARCHAR (100) NOT NULL,
    PRIMARY KEY CLUSTERED ([Buyer_Id] ASC),
    CONSTRAINT [FK_buyer_user] FOREIGN KEY ([User_Id]) REFERENCES [dbo].[user_tbl] ([User_Id]) ON DELETE CASCADE
);

-- 3. Seller Profile Table (Role-specific Details for Sellers)
CREATE TABLE [dbo].[seller_tbl] (
    [Seller_Id] INT            IDENTITY (1, 1) NOT NULL,
    [User_Id]   INT            NOT NULL,
    [FullName]  NVARCHAR (100) NOT NULL,
    [Mobile]    NVARCHAR (20)  NOT NULL,
    [City]      NVARCHAR (100) NOT NULL,
    PRIMARY KEY CLUSTERED ([Seller_Id] ASC),
    CONSTRAINT [FK_seller_user] FOREIGN KEY ([User_Id]) REFERENCES [dbo].[user_tbl] ([User_Id]) ON DELETE CASCADE
);
