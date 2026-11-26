IF DB_ID(N'ordersdb') IS NULL
    CREATE DATABASE ordersdb;
GO

USE ordersdb;
GO

IF OBJECT_ID(N'dbo.orders', N'U') IS NOT NULL DROP TABLE dbo.orders;
IF OBJECT_ID(N'dbo.customers', N'U') IS NOT NULL DROP TABLE dbo.customers;
GO

CREATE TABLE dbo.customers (
    customer_id INT IDENTITY(1,1) NOT NULL,
    full_name NVARCHAR(200) NOT NULL,
    email NVARCHAR(320) NULL,
    is_active BIT NOT NULL CONSTRAINT DF_customers_is_active DEFAULT (1),
    created_at DATETIME NOT NULL CONSTRAINT DF_customers_created DEFAULT (GETDATE()),
    CONSTRAINT PK_customers PRIMARY KEY CLUSTERED (customer_id)
);
GO

CREATE TABLE dbo.orders (
    order_id INT IDENTITY(1,1) NOT NULL,
    customer_id INT NOT NULL,
    status NVARCHAR(32) NOT NULL,
    total_amount DECIMAL(12,2) NOT NULL,
    created_at DATETIME NOT NULL CONSTRAINT DF_orders_created DEFAULT (GETDATE()),
    CONSTRAINT PK_orders PRIMARY KEY CLUSTERED (order_id),
    CONSTRAINT FK_orders_customers FOREIGN KEY (customer_id) REFERENCES dbo.customers (customer_id)
);
GO

CREATE OR ALTER PROCEDURE dbo.usp_touch_order
    @order_id INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.orders
    SET created_at = GETDATE()
    WHERE order_id = @order_id;
END
GO

INSERT INTO dbo.customers (full_name, email) VALUES
    (N'Asha Raman', N'asha@example.com'),
    (N'Nikhil Rao', N'nikhil@example.com');
GO

INSERT INTO dbo.orders (customer_id, status, total_amount) VALUES
    (1, N'NEW', 1200.50),
    (1, N'SHIPPED', 89.00),
    (2, N'NEW', 450.25);
GO
