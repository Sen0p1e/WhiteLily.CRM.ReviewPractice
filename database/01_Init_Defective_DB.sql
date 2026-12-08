-- =====================================================================
-- Учебная БД с намеренными дефектами проектирования (ПМ.02 / УП.02.01)
-- Содержит таблицы и все 15 дефектных хранимых процедур для ПЗ №5
-- =====================================================================
IF DB_ID(N'WhiteLily_CRM_Defective') IS NULL
BEGIN
    CREATE DATABASE WhiteLily_CRM_Defective;
END
GO

USE WhiteLily_CRM_Defective;
GO

IF OBJECT_ID('dbo.Polzovateli', 'U') IS NULL
CREATE TABLE Polzovateli (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Login VARCHAR(50) NOT NULL,
    Password VARCHAR(50) NOT NULL,
    FIO VARCHAR(100) NOT NULL
);

IF OBJECT_ID('dbo.FlowerOrders', 'U') IS NULL
CREATE TABLE FlowerOrders (
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    ClientPhone VARCHAR(15) NULL,
    TotalAmount FLOAT NOT NULL,
    OrderDate DATETIME NOT NULL,
    Status VARCHAR(20),
    CancelReason VARCHAR(100) NULL,
    PaymentMethod VARCHAR(30) DEFAULT 'Card',
    District VARCHAR(50) DEFAULT 'Центральный',
    DeliveryWindow VARCHAR(30) DEFAULT '12:00-15:00'
);

IF OBJECT_ID('dbo.AuditLog', 'U') IS NULL
CREATE TABLE AuditLog (
    LogId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    Severity VARCHAR(20) DEFAULT 'Info',
    ActionDescription VARCHAR(255) NOT NULL,
    LogDate DATETIME DEFAULT GETDATE()
);

IF OBJECT_ID('dbo.Products', 'U') IS NULL
CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    Sku VARCHAR(30) NOT NULL,
    Name VARCHAR(100) NOT NULL,
    CategoryId INT NOT NULL,
    StockQty INT NOT NULL,
    Price FLOAT NOT NULL
);

IF OBJECT_ID('dbo.PriceHistory', 'U') IS NULL
CREATE TABLE PriceHistory (
    HistoryId INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT NOT NULL,
    OldPrice FLOAT NOT NULL,
    NewPrice FLOAT NOT NULL,
    ChangedAt DATETIME DEFAULT GETDATE()
);

IF OBJECT_ID('dbo.Clients', 'U') IS NULL
CREATE TABLE Clients (
    ClientId INT IDENTITY(1,1) PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Phone VARCHAR(20) NOT NULL,
    Email VARCHAR(100) NULL,
    BonusPoints INT DEFAULT 0
);

IF OBJECT_ID('dbo.Accounts', 'U') IS NULL
CREATE TABLE Accounts (
    AccountId INT IDENTITY(1,1) PRIMARY KEY,
    OwnerName VARCHAR(100) NOT NULL,
    Balance FLOAT NOT NULL
);

IF OBJECT_ID('dbo.Transactions', 'U') IS NULL
CREATE TABLE Transactions (
    TxId INT IDENTITY(1,1) PRIMARY KEY,
    AccountId INT NOT NULL,
    Amount FLOAT NOT NULL,
    TxDate DATETIME DEFAULT GETDATE()
);

IF OBJECT_ID('dbo.Supplies', 'U') IS NULL
CREATE TABLE Supplies (
    SupplyId INT IDENTITY(1,1) PRIMARY KEY,
    SupplierName VARCHAR(100) NOT NULL,
    Status VARCHAR(30) NOT NULL,
    SupplyDate DATETIME DEFAULT GETDATE()
);

IF OBJECT_ID('dbo.WarehouseSlots', 'U') IS NULL
CREATE TABLE WarehouseSlots (
    SlotId INT IDENTITY(1,1) PRIMARY KEY,
    ZoneCode VARCHAR(20) NOT NULL,
    IsOccupied BIT DEFAULT 0
);
GO

INSERT INTO Polzovateli (Login, Password, FIO) VALUES ('admin', 'admin123', 'Иванов И.И.'), ('cashier1', 'qwerty', 'Смирнова А.В.');
INSERT INTO FlowerOrders (UserId, ClientPhone, TotalAmount, OrderDate, Status) VALUES (1, '89991234567', 1500.50, GETDATE(), 'New'), (2, '89997654321', 3450.00, GETDATE(), 'Completed');
INSERT INTO Products (Sku, Name, CategoryId, StockQty, Price) VALUES ('FL-001', 'Роза красная', 1, 120, 250.0), ('FL-002', 'Букет Белая лилия', 2, 15, 3450.0);
INSERT INTO Clients (FullName, Phone, Email, BonusPoints) VALUES ('Петрова Е.А.', '89991234567', 'petrova@mail.ru', 450);
INSERT INTO Accounts (OwnerName, Balance) VALUES ('Касса №1', 50000.0), ('Расчётный счёт', 250000.0);
INSERT INTO WarehouseSlots (ZoneCode, IsOccupied) VALUES ('A1', 0), ('A2', 1), ('B1', 0);
GO

-- Представление с антипаттерном SELECT *
CREATE OR ALTER VIEW v_AllOrders AS
SELECT * FROM FlowerOrders;
GO

-- 15 дефектных хранимых процедур (ПЗ №5, варианты 1–15: без SET NOCOUNT ON, BEGIN TRAN, TRY/CATCH)
CREATE OR ALTER PROCEDURE sp_UpdateOrderStatus @oId INT, @newStatus VARCHAR(20) AS
BEGIN
    UPDATE FlowerOrders SET Status = @newStatus WHERE OrderId = @oId;
    INSERT INTO AuditLog (OrderId, ActionDescription) VALUES (@oId, 'Статус изменён на ' + @newStatus);
END;
GO

CREATE OR ALTER PROCEDURE sp_AddNewClient @name VARCHAR(100), @phone VARCHAR(20), @email VARCHAR(100) AS
BEGIN
    INSERT INTO Clients (FullName, Phone, Email) VALUES (@name, @phone, @email);
END;
GO

CREATE OR ALTER PROCEDURE sp_DeleteInventoryItem @productId INT AS
BEGIN
    DELETE FROM Products WHERE ProductId = @productId;
    INSERT INTO AuditLog (OrderId, ActionDescription) VALUES (@productId, 'Удалён товар');
END;
GO

CREATE OR ALTER PROCEDURE sp_TransferFunds @fromId INT, @toId INT, @amount FLOAT AS
BEGIN
    UPDATE Accounts SET Balance = Balance - @amount WHERE AccountId = @fromId;
    UPDATE Accounts SET Balance = Balance + @amount WHERE AccountId = @toId;
    INSERT INTO Transactions (AccountId, Amount) VALUES (@fromId, -@amount), (@toId, @amount);
END;
GO

CREATE OR ALTER PROCEDURE sp_ArchiveOldRecords @beforeDate DATETIME AS
BEGIN
    DELETE FROM AuditLog WHERE LogDate < @beforeDate;
END;
GO

CREATE OR ALTER PROCEDURE sp_ApplyBulkDiscount @userId INT, @percent FLOAT AS
BEGIN
    UPDATE FlowerOrders SET TotalAmount = TotalAmount * (1 - @percent / 100.0) WHERE UserId = @userId AND Status = 'New';
END;
GO

CREATE OR ALTER PROCEDURE sp_CancelOrder @oId INT, @reason VARCHAR(100) AS
BEGIN
    UPDATE FlowerOrders SET Status = 'Cancelled', CancelReason = @reason WHERE OrderId = @oId;
    INSERT INTO AuditLog (OrderId, Severity, ActionDescription) VALUES (@oId, 'Warning', 'Отмена: ' + @reason);
END;
GO

CREATE OR ALTER PROCEDURE sp_RegisterPayment @oId INT, @method VARCHAR(30) AS
BEGIN
    UPDATE FlowerOrders SET PaymentMethod = @method, Status = 'Completed' WHERE OrderId = @oId;
    INSERT INTO AuditLog (OrderId, ActionDescription) VALUES (@oId, 'Оплата: ' + @method);
END;
GO

CREATE OR ALTER PROCEDURE sp_AssignCourier @oId INT, @district VARCHAR(50), @window VARCHAR(30) AS
BEGIN
    UPDATE FlowerOrders SET District = @district, DeliveryWindow = @window, Status = 'Processing' WHERE OrderId = @oId;
END;
GO

CREATE OR ALTER PROCEDURE sp_UpdateProductPrice @productId INT, @newPrice FLOAT AS
BEGIN
    DECLARE @old FLOAT;
    SELECT @old = Price FROM Products WHERE ProductId = @productId;
    UPDATE Products SET Price = @newPrice WHERE ProductId = @productId;
    INSERT INTO PriceHistory (ProductId, OldPrice, NewPrice) VALUES (@productId, @old, @newPrice);
END;
GO

CREATE OR ALTER PROCEDURE sp_CreateSupplyOrder @supplier VARCHAR(100) AS
BEGIN
    INSERT INTO Supplies (SupplierName, Status) VALUES (@supplier, 'Pending');
END;
GO

CREATE OR ALTER PROCEDURE sp_CloseDailyShift @userId INT AS
BEGIN
    UPDATE FlowerOrders SET Status = 'Closed' WHERE UserId = @userId AND Status = 'Completed';
    INSERT INTO AuditLog (OrderId, ActionDescription) VALUES (0, 'Закрыта смена сотрудника ' + CAST(@userId AS VARCHAR(10)));
END;
GO

CREATE OR ALTER PROCEDURE sp_MergeDuplicateClients @keepId INT, @removeId INT AS
BEGIN
    DELETE FROM Clients WHERE ClientId = @removeId;
    INSERT INTO AuditLog (OrderId, ActionDescription) VALUES (@keepId, 'Объединение дубликатов клиентов');
END;
GO

CREATE OR ALTER PROCEDURE sp_ReserveWarehouseSlot @slotId INT AS
BEGIN
    UPDATE WarehouseSlots SET IsOccupied = 1 WHERE SlotId = @slotId;
END;
GO

CREATE OR ALTER PROCEDURE sp_RecalcLoyaltyPoints @clientId INT, @delta INT AS
BEGIN
    UPDATE Clients SET BonusPoints = BonusPoints + @delta WHERE ClientId = @clientId;
END;
GO
