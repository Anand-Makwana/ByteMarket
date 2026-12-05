using System.Data.SqlClient;

namespace ByteMarket
{
    public static class DatabaseSetup
    {
        public static void EnsureFeatureTables(SqlConnection con)
        {
            string sql = @"
IF OBJECT_ID('dbo.categories_tbl', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[categories_tbl] (
        [Category_Id]  INT            IDENTITY (1, 1) NOT NULL PRIMARY KEY,
        [CategoryName] NVARCHAR (100) NOT NULL UNIQUE
    );
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[categories_tbl])
BEGIN
    INSERT INTO [dbo].[categories_tbl] ([CategoryName])
    VALUES ('UI Kits'), ('Website Templates'), ('Icons'), ('3D Graphics'), ('CMS & Themes');
END

IF OBJECT_ID('dbo.coupons_tbl', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[coupons_tbl] (
        [Coupon_Id]       INT           IDENTITY (1, 1) NOT NULL PRIMARY KEY,
        [Code]            NVARCHAR (50) NOT NULL UNIQUE,
        [DiscountPercent] INT           NOT NULL,
        [IsActive]        BIT           NOT NULL DEFAULT (1),
        [ExpiryDate]      DATETIME      NULL
    );
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[coupons_tbl] WHERE [Code] = 'BYTE30')
BEGIN
    INSERT INTO [dbo].[coupons_tbl] ([Code], [DiscountPercent], [IsActive], [ExpiryDate])
    VALUES ('BYTE30', 30, 1, DATEADD(DAY, 90, GETDATE()));
END

IF OBJECT_ID('dbo.payouts_tbl', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[payouts_tbl] (
        [Payout_Id]   INT             IDENTITY (1, 1) NOT NULL PRIMARY KEY,
        [Seller_Id]   INT             NOT NULL FOREIGN KEY REFERENCES [dbo].[user_tbl]([User_Id]) ON DELETE CASCADE,
        [Amount]      DECIMAL (10, 2) NOT NULL,
        [Status]      NVARCHAR (50)   NOT NULL DEFAULT ('Pending'),
        [RequestedAt] DATETIME        NOT NULL DEFAULT (GETDATE()),
        [PaidAt]      DATETIME        NULL
    );
END";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
}
