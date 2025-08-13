-- Check if database exists, create if not
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'SalesManagement')
BEGIN
    CREATE DATABASE SalesManagement;
END
GO

USE SalesManagement;
GO

-- Remove tables in reverse dependency order
DROP TABLE IF EXISTS dbo.OrderLineItems;
DROP TABLE IF EXISTS dbo.SalesOrders;
DROP TABLE IF EXISTS dbo.Products;
DROP TABLE IF EXISTS dbo.PaymentOptions;
DROP TABLE IF EXISTS dbo.Vendors;
DROP TABLE IF EXISTS dbo.ProductCategories;
DROP TABLE IF EXISTS dbo.Clients;
DROP TABLE IF EXISTS dbo.Staff;

-- Create core tables with Unicode support and auto-incrementing keys
CREATE TABLE dbo.Staff (
    StaffID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    JobTitle NVARCHAR(50) NULL,
    AccessLevel TINYINT NOT NULL DEFAULT 1,
    LoginID NVARCHAR(50) NOT NULL UNIQUE,
    EncryptedPassword VARBINARY(128) NOT NULL,
    DateCreated DATETIME2 NOT NULL DEFAULT GETDATE(),
    LastModified DATETIME2 NULL
);

CREATE TABLE dbo.Clients (
    ClientID INT IDENTITY(1,1) PRIMARY KEY,
    ClientName NVARCHAR(100) NOT NULL,
    EmailAddress NVARCHAR(100) NULL,
    ContactNumber NVARCHAR(20) NULL,
    PhysicalAddress NVARCHAR(MAX) NULL,
    RegistrationDate DATETIME2 NOT NULL DEFAULT GETDATE()
);

CREATE TABLE dbo.ProductCategories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryLabel NVARCHAR(50) NOT NULL,
    CategoryDescription NVARCHAR(MAX) NULL
);

CREATE TABLE dbo.Vendors (
    VendorID INT IDENTITY(1,1) PRIMARY KEY,
    VendorName NVARCHAR(100) NOT NULL,
    VendorEmail NVARCHAR(100) NULL,
    VendorPhone NVARCHAR(20) NULL,
    VendorAddress NVARCHAR(MAX) NULL
);

CREATE TABLE dbo.PaymentOptions (
    PaymentOptionID INT IDENTITY(1,1) PRIMARY KEY,
    PaymentType NVARCHAR(50) NOT NULL,
    PaymentDetails NVARCHAR(MAX) NULL,
    IsAvailable BIT NOT NULL DEFAULT 1
);

CREATE TABLE dbo.Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    ItemName NVARCHAR(100) NOT NULL,
    RetailPrice DECIMAL(12,2) NOT NULL CHECK (RetailPrice > 0),
    CategoryID INT NOT NULL,
    VendorID INT NOT NULL,
    InventoryCount INT NOT NULL DEFAULT 0 CHECK (InventoryCount >= 0),
    ProductDetails NVARCHAR(MAX) NULL,
    FOREIGN KEY (CategoryID) REFERENCES dbo.ProductCategories(CategoryID),
    FOREIGN KEY (VendorID) REFERENCES dbo.Vendors(VendorID)
);

CREATE TABLE dbo.SalesOrders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    TransactionDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    ClientID INT NOT NULL,
    StaffID INT NULL,
    PaymentOptionID INT NOT NULL,
    OrderTotal DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (OrderTotal >= 0),
    CurrentStatus NVARCHAR(20) NOT NULL DEFAULT 'New',
    FOREIGN KEY (ClientID) REFERENCES dbo.Clients(ClientID) ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (StaffID) REFERENCES dbo.Staff(StaffID),
    FOREIGN KEY (PaymentOptionID) REFERENCES dbo.PaymentOptions(PaymentOptionID),
    CHECK (CurrentStatus IN ('New','Processed','Canceled','Dispatched'))
);

CREATE TABLE dbo.OrderLineItems (
    LineItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    ProductID INT NOT NULL,
    ItemQuantity INT NOT NULL CHECK (ItemQuantity > 0),
    UnitCost DECIMAL(12,2) NOT NULL CHECK (UnitCost > 0),
    PriceReduction DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (PriceReduction >= 0),
    LineTotal AS (ItemQuantity * UnitCost - PriceReduction) PERSISTED,
    FOREIGN KEY (OrderID) REFERENCES dbo.SalesOrders(OrderID),
    FOREIGN KEY (ProductID) REFERENCES dbo.Products(ProductID),
    CHECK (PriceReduction <= ItemQuantity * UnitCost)
);

-- Create performance indexes
CREATE INDEX IX_Products_Category ON dbo.Products(CategoryID);
CREATE INDEX IX_Products_Vendor ON dbo.Products(VendorID);
CREATE INDEX IX_SalesOrders_Client ON dbo.SalesOrders(ClientID);
CREATE INDEX IX_SalesOrders_Date ON dbo.SalesOrders(TransactionDate);
CREATE INDEX IX_OrderLineItems_Order ON dbo.OrderLineItems(OrderID);

-- Create trigger to maintain order totals
CREATE  OR ALTER TRIGGER dbo.UpdateOrderTotals
ON dbo.OrderLineItems
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @AffectedOrders TABLE (OrderNumber INT PRIMARY KEY);
    
    INSERT INTO @AffectedOrders(OrderNumber)
    SELECT DISTINCT OrderID FROM inserted
    UNION
    SELECT DISTINCT OrderID FROM deleted;
    
    UPDATE so
    SET OrderTotal = ISNULL(calc.TotalValue, 0)
    FROM dbo.SalesOrders so
    LEFT JOIN (
        SELECT oli.OrderID, SUM(oli.LineTotal) AS TotalValue
        FROM dbo.OrderLineItems oli
        WHERE oli.OrderID IN (SELECT OrderNumber FROM @AffectedOrders)
        GROUP BY oli.OrderID
    ) calc ON so.OrderID = calc.OrderID
    WHERE so.OrderID IN (SELECT OrderNumber FROM @AffectedOrders);
END;
GO

-- Sample data population
INSERT INTO dbo.Staff (FullName, JobTitle, AccessLevel, LoginID, EncryptedPassword)
VALUES
(N'Nguyen Bao Long', 'Supervisor', 5, 'nbl213', CONVERT(VARBINARY(128), HASHBYTES('SHA2_256', 'secure1'))),
(N'Nguyen Bao Duy', 'Sales Associate', 2, 'nbd0106', CONVERT(VARBINARY(128), HASHBYTES('SHA2_256', 'secure2')));

INSERT INTO dbo.Clients (ClientName, EmailAddress, ContactNumber, PhysicalAddress)
VALUES
(N'Tang The Manh', 'themanh@domain.com', '0378731872', N'231 Main Street'),
(N'Duong Ngoc Que Nuong', 'DNQNuong@domain.com', '0337324048', N'0209 Second Avenue');

INSERT INTO dbo.ProductCategories (CategoryLabel, CategoryDescription)
VALUES (N'Electronics', N'Electronic devices and components'), (N'Apparel', N'Clothing and accessories');

INSERT INTO dbo.Vendors (VendorName, VendorEmail, VendorPhone, VendorAddress)
VALUES (N'Global Supplies', 'contact@globalsupplies.com', '0112233445', N'789 Business Park'),
       (N'Quality Goods', 'sales@qualitygoods.com', '0556677889', N'321 Industrial Zone');

INSERT INTO dbo.PaymentOptions (PaymentType, PaymentDetails, IsAvailable)
VALUES (N'Credit Card', N'Visa/Mastercard payments', 1),
       (N'Bank Transfer', N'Direct bank transfers', 1);

INSERT INTO dbo.Products (ItemName, RetailPrice, CategoryID, VendorID, InventoryCount, ProductDetails)
VALUES
(N'Laptop', 1500.00, 1, 1, 25, N'High-end business laptop'),
(N'Jeans', 45.99, 2, 2, 100, N'Premium denim jeans');

INSERT INTO dbo.SalesOrders (TransactionDate, ClientID, StaffID, PaymentOptionID, CurrentStatus)
VALUES ('2025-07-15', 1, 2, 1, 'Processed'),
       ('2025-07-16', 2, 1, 2, 'New');

INSERT INTO dbo.OrderLineItems (OrderID, ProductID, ItemQuantity, UnitCost, PriceReduction)
VALUES
(1, 1, 1, 1500.00, 0.00),
(2, 2, 2, 45.99, 5.00);

-- Sample queries
SELECT o.OrderID, o.TransactionDate, o.OrderTotal, o.CurrentStatus,
       c.ClientName, s.FullName AS StaffName, p.PaymentType
FROM dbo.SalesOrders o
JOIN dbo.Clients c ON o.ClientID = c.ClientID
LEFT JOIN dbo.Staff s ON o.StaffID = s.StaffID
JOIN dbo.PaymentOptions p ON o.PaymentOptionID = p.PaymentOptionID;

SELECT li.LineItemID, li.OrderID, p.ItemName, li.ItemQuantity, li.UnitCost, li.PriceReduction, li.LineTotal
FROM dbo.OrderLineItems li
JOIN dbo.Products p ON li.ProductID = p.ProductID
ORDER BY li.OrderID, li.LineItemID;

SELECT c.ClientID, c.ClientName, SUM(o.OrderTotal) AS TotalPurchases
FROM dbo.SalesOrders o
JOIN dbo.Clients c ON o.ClientID = c.ClientID
GROUP BY c.ClientID, c.ClientName
ORDER BY TotalPurchases DESC;

-- Verification queries
SELECT * FROM dbo.Staff;
SELECT * FROM dbo.Clients;
SELECT * FROM dbo.ProductCategories;
SELECT * FROM dbo.Vendors;
SELECT * FROM dbo.PaymentOptions;
SELECT * FROM dbo.Products;
SELECT * FROM dbo.SalesOrders;
SELECT * FROM dbo.OrderLineItems;