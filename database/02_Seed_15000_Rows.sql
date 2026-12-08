-- =====================================================================
-- Генератор 15 000 записей для профилирования планов выполнения (ПЗ №5)
-- =====================================================================
USE WhiteLily_CRM_Defective;
GO
SET NOCOUNT ON;

;WITH Numbers AS (
    SELECT TOP (15000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM sys.all_objects a CROSS JOIN sys.all_objects b
)
INSERT INTO FlowerOrders (UserId, ClientPhone, TotalAmount, OrderDate, Status, CancelReason, PaymentMethod, District, DeliveryWindow)
SELECT
    (n % 2) + 1,
    '8999' + RIGHT('0000000' + CAST(n AS VARCHAR(7)), 7),
    CAST(500 + (n % 9500) AS FLOAT),
    DATEADD(MINUTE, -n * 15, GETDATE()),
    CASE n % 4 WHEN 0 THEN 'New' WHEN 1 THEN 'Processing' WHEN 2 THEN 'Completed' ELSE 'Cancelled' END,
    CASE n % 4 WHEN 3 THEN 'Передумал клиент' ELSE NULL END,
    CASE n % 3 WHEN 0 THEN 'Card' WHEN 1 THEN 'Cash' ELSE 'SBP' END,
    CASE n % 3 WHEN 0 THEN 'Центральный' WHEN 1 THEN 'Коминтерновский' ELSE 'Левобережный' END,
    CASE n % 2 WHEN 0 THEN '10:00-13:00' ELSE '14:00-18:00' END
FROM Numbers;

;WITH Numbers AS (
    SELECT TOP (15000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM sys.all_objects a CROSS JOIN sys.all_objects b
)
INSERT INTO AuditLog (OrderId, Severity, ActionDescription, LogDate)
SELECT (n % 15000) + 1,
       CASE n % 3 WHEN 0 THEN 'Info' WHEN 1 THEN 'Warning' ELSE 'Critical' END,
       'Событие системы #' + CAST(n AS VARCHAR(10)),
       DATEADD(MINUTE, -n * 5, GETDATE())
FROM Numbers;

;WITH Numbers AS (
    SELECT TOP (15000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM sys.all_objects a CROSS JOIN sys.all_objects b
)
INSERT INTO Clients (FullName, Phone, Email, BonusPoints)
SELECT 'Клиент_' + CAST(n AS VARCHAR(10)),
       '8999' + RIGHT('0000000' + CAST(n AS VARCHAR(7)), 7),
       'client' + CAST(n AS VARCHAR(10)) + '@mail.ru',
       (n * 17) % 5000
FROM Numbers;

;WITH Numbers AS (
    SELECT TOP (15000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM sys.all_objects a CROSS JOIN sys.all_objects b
)
INSERT INTO Products (Sku, Name, CategoryId, StockQty, Price)
SELECT 'SKU-' + RIGHT('00000' + CAST(n AS VARCHAR(5)), 5),
       'Товар #' + CAST(n AS VARCHAR(10)),
       (n % 10) + 1,
       n % 200,
       CAST(100 + (n % 4000) AS FLOAT)
FROM Numbers;

PRINT 'Успешно сгенерировано по 15 000 записей для профилирования.';
GO
