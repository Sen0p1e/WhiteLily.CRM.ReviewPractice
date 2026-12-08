-- =====================================================================
-- 15 тяжёлых запросов для ПЗ №5 (включите Ctrl+M и SET STATISTICS IO, TIME ON)
-- =====================================================================
USE WhiteLily_CRM_Defective;
GO
SET STATISTICS IO, TIME ON;
GO

-- Вариант 1: Поиск заказов по дате и сумме
SELECT OrderId, ClientPhone, TotalAmount, OrderDate FROM FlowerOrders WHERE OrderDate >= DATEADD(DAY, -30, GETDATE()) AND TotalAmount > 7000;

-- Вариант 2: Поиск клиентов по номеру телефона
SELECT ClientId, FullName, Email FROM Clients WHERE Phone = '89990007500';

-- Вариант 3: Фильтрация товаров по категории и остатку
SELECT ProductId, Name, Price FROM Products WHERE CategoryId = 3 AND StockQty < 20;

-- Вариант 4: Агрегация транзакций за год
SELECT AccountId, SUM(Amount) AS TotalSum FROM Transactions WHERE TxDate >= DATEADD(YEAR, -1, GETDATE()) GROUP BY AccountId;

-- Вариант 5: Поиск системных логов по уровню критичности и дате
SELECT LogId, OrderId, ActionDescription FROM AuditLog WHERE Severity = 'Critical' AND LogDate >= DATEADD(DAY, -7, GETDATE());

-- Вариант 6: Выборка активных заказов менеджера за месяц
SELECT OrderId, TotalAmount, OrderDate FROM FlowerOrders WHERE UserId = 1 AND Status = 'New' AND OrderDate >= DATEADD(DAY, -30, GETDATE());

-- Вариант 7: Поиск отменённых заказов по статусу и причине
SELECT OrderId, ClientPhone, CancelReason FROM FlowerOrders WHERE Status = 'Cancelled' AND CancelReason = 'Передумал клиент';

-- Вариант 8: Подсчёт суммы оплат по способу оплаты за период
SELECT PaymentMethod, SUM(TotalAmount) AS SumPay FROM FlowerOrders WHERE OrderDate >= DATEADD(DAY, -60, GETDATE()) GROUP BY PaymentMethod;

-- Вариант 9: Поиск доставок по району и временному окну
SELECT OrderId, ClientPhone FROM FlowerOrders WHERE District = 'Коминтерновский' AND DeliveryWindow = '14:00-18:00';

-- Вариант 10: История изменения цен товара за квартал
SELECT HistoryId, OldPrice, NewPrice, ChangedAt FROM PriceHistory WHERE ProductId = 1 AND ChangedAt >= DATEADD(DAY, -90, GETDATE());

-- Вариант 11: Поиск поставок по поставщику и статусу
SELECT SupplyId, SupplyDate FROM Supplies WHERE SupplierName = 'ФлораОпт' AND Status = 'Pending';

-- Вариант 12: Сводный отчёт по кассовым чекам за смену
SELECT UserId, COUNT(*) AS Cnt, SUM(TotalAmount) AS Rev FROM FlowerOrders WHERE Status = 'Completed' AND OrderDate >= DATEADD(DAY, -1, GETDATE()) GROUP BY UserId;

-- Вариант 13: Поиск дубликатов клиентов по email и фамилии
SELECT Email, FullName, COUNT(*) AS Cnt FROM Clients GROUP BY Email, FullName HAVING COUNT(*) > 1;

-- Вариант 14: Поиск свободных ячеек склада по зоне хранения
SELECT SlotId, ZoneCode FROM WarehouseSlots WHERE ZoneCode = 'A1' AND IsOccupied = 0;

-- Вариант 15: Выборка клиентов с бонусным балансом выше порога
SELECT ClientId, FullName, BonusPoints FROM Clients WHERE BonusPoints > 4500 ORDER BY BonusPoints DESC;
GO
