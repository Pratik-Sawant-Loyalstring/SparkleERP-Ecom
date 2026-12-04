-- New storefront tables only.
-- This script creates a table or index only when that object is missing.
-- It does not read or write rows in the existing ERP tables.

IF OBJECT_ID(N'dbo.tblEcomCart', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblEcomCart
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblEcomCart PRIMARY KEY,
        ClientCode NVARCHAR(100) NOT NULL,
        UserName NVARCHAR(256) NOT NULL,
        CustomerId INT NULL,
        Status NVARCHAR(30) NOT NULL,
        CreatedOn DATETIME2 NOT NULL,
        LastUpdated DATETIME2 NOT NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tblEcomCart_Client_User_Status' AND object_id = OBJECT_ID(N'dbo.tblEcomCart'))
BEGIN
    CREATE INDEX IX_tblEcomCart_Client_User_Status ON dbo.tblEcomCart (ClientCode, UserName, Status);
END;

IF OBJECT_ID(N'dbo.tblEcomCartItem', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblEcomCartItem
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblEcomCartItem PRIMARY KEY,
        CartId INT NOT NULL,
        ClientCode NVARCHAR(100) NOT NULL,
        LabelledStockId INT NULL,
        SkuId INT NULL,
        ItemCode NVARCHAR(100) NULL,
        ProductTitle NVARCHAR(300) NULL,
        Qty INT NOT NULL,
        UnitPrice DECIMAL(18,2) NOT NULL,
        CreatedOn DATETIME2 NOT NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tblEcomCartItem_CartId' AND object_id = OBJECT_ID(N'dbo.tblEcomCartItem'))
BEGIN
    CREATE INDEX IX_tblEcomCartItem_CartId ON dbo.tblEcomCartItem (CartId);
END;

IF OBJECT_ID(N'dbo.tblEcomWishlist', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblEcomWishlist
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblEcomWishlist PRIMARY KEY,
        ClientCode NVARCHAR(100) NOT NULL,
        UserName NVARCHAR(256) NOT NULL,
        CustomerId INT NULL,
        LabelledStockId INT NULL,
        SkuId INT NULL,
        ItemCode NVARCHAR(100) NULL,
        ProductTitle NVARCHAR(300) NULL,
        CreatedOn DATETIME2 NOT NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tblEcomWishlist_Client_User' AND object_id = OBJECT_ID(N'dbo.tblEcomWishlist'))
BEGIN
    CREATE INDEX IX_tblEcomWishlist_Client_User ON dbo.tblEcomWishlist (ClientCode, UserName);
END;

IF OBJECT_ID(N'dbo.tblEcomStoreOrder', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblEcomStoreOrder
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblEcomStoreOrder PRIMARY KEY,
        OrderNo NVARCHAR(40) NOT NULL,
        ClientCode NVARCHAR(100) NOT NULL,
        UserName NVARCHAR(256) NOT NULL,
        CustomerId INT NULL,
        Status NVARCHAR(30) NOT NULL,
        SubTotal DECIMAL(18,2) NOT NULL,
        Note NVARCHAR(500) NULL,
        CreatedOn DATETIME2 NOT NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tblEcomStoreOrder_Client_User' AND object_id = OBJECT_ID(N'dbo.tblEcomStoreOrder'))
BEGIN
    CREATE INDEX IX_tblEcomStoreOrder_Client_User ON dbo.tblEcomStoreOrder (ClientCode, UserName, CreatedOn);
END;

IF OBJECT_ID(N'dbo.tblEcomStoreOrderItem', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblEcomStoreOrderItem
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblEcomStoreOrderItem PRIMARY KEY,
        OrderId INT NOT NULL,
        ClientCode NVARCHAR(100) NOT NULL,
        LabelledStockId INT NULL,
        SkuId INT NULL,
        ItemCode NVARCHAR(100) NULL,
        ProductTitle NVARCHAR(300) NULL,
        Qty INT NOT NULL,
        UnitPrice DECIMAL(18,2) NOT NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tblEcomStoreOrderItem_OrderId' AND object_id = OBJECT_ID(N'dbo.tblEcomStoreOrderItem'))
BEGIN
    CREATE INDEX IX_tblEcomStoreOrderItem_OrderId ON dbo.tblEcomStoreOrderItem (OrderId);
END;

IF OBJECT_ID(N'dbo.tblEcomBanner', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblEcomBanner
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblEcomBanner PRIMARY KEY,
        ClientCode NVARCHAR(100) NOT NULL,
        Title NVARCHAR(200) NOT NULL,
        ImageUrl NVARCHAR(1000) NULL,
        LinkUrl NVARCHAR(1000) NULL,
        SortOrder INT NOT NULL,
        IsActive BIT NOT NULL,
        CreatedOn DATETIME2 NOT NULL,
        LastUpdated DATETIME2 NOT NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tblEcomBanner_Client' AND object_id = OBJECT_ID(N'dbo.tblEcomBanner'))
BEGIN
    CREATE INDEX IX_tblEcomBanner_Client ON dbo.tblEcomBanner (ClientCode, IsActive, SortOrder);
END;

IF OBJECT_ID(N'dbo.tblEcomProductPublish', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblEcomProductPublish
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblEcomProductPublish PRIMARY KEY,
        ClientCode NVARCHAR(100) NOT NULL,
        LabelledStockId INT NULL,
        SkuId INT NULL,
        ItemCode NVARCHAR(100) NULL,
        IsPublished BIT NOT NULL,
        WebsiteTitle NVARCHAR(300) NULL,
        WebsitePrice DECIMAL(18,2) NULL,
        SortOrder INT NOT NULL,
        CreatedOn DATETIME2 NOT NULL,
        LastUpdated DATETIME2 NOT NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tblEcomProductPublish_Client_Item' AND object_id = OBJECT_ID(N'dbo.tblEcomProductPublish'))
BEGIN
    CREATE INDEX IX_tblEcomProductPublish_Client_Item ON dbo.tblEcomProductPublish (ClientCode, ItemCode, IsPublished);
END;

IF OBJECT_ID(N'dbo.tblEcomWebhookSubscription', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblEcomWebhookSubscription
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblEcomWebhookSubscription PRIMARY KEY,
        ClientCode NVARCHAR(100) NOT NULL,
        EventName NVARCHAR(80) NOT NULL,
        TargetUrl NVARCHAR(1000) NOT NULL,
        Secret NVARCHAR(200) NOT NULL,
        IsActive BIT NOT NULL,
        CreatedOn DATETIME2 NOT NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tblEcomWebhookSubscription_Client_Event' AND object_id = OBJECT_ID(N'dbo.tblEcomWebhookSubscription'))
BEGIN
    CREATE INDEX IX_tblEcomWebhookSubscription_Client_Event ON dbo.tblEcomWebhookSubscription (ClientCode, EventName, IsActive);
END;

IF OBJECT_ID(N'dbo.tblEcomWebhookDelivery', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblEcomWebhookDelivery
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_tblEcomWebhookDelivery PRIMARY KEY,
        ClientCode NVARCHAR(100) NOT NULL,
        Direction NVARCHAR(10) NOT NULL,
        EventName NVARCHAR(80) NOT NULL,
        TargetUrl NVARCHAR(1000) NULL,
        Payload NVARCHAR(MAX) NULL,
        StatusCode INT NULL,
        Success BIT NOT NULL,
        CreatedOn DATETIME2 NOT NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_tblEcomWebhookDelivery_Client' AND object_id = OBJECT_ID(N'dbo.tblEcomWebhookDelivery'))
BEGIN
    CREATE INDEX IX_tblEcomWebhookDelivery_Client ON dbo.tblEcomWebhookDelivery (ClientCode, CreatedOn);
END;
