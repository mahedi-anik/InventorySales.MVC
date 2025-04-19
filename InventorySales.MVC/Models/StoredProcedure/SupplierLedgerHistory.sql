CREATE PROCEDURE SupplierLedgerHistory
    @StartDate DATE,
    @EndDate DATE,
    @SupplierId VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        *,
        CONVERT(VARCHAR(10), TransactionDate, 103) AS FormattedTransactionDate
    FROM (
        -- Purchase Transactions
        SELECT 
            'Purchase' AS TransactionType,
            po.OrderDate AS TransactionDate,
            po.ChallanNo,
            NULL AS PaymentDescription,
            s.SupplierName,
            s.Id AS SupplierId,
            w.WarehouseName,
            p.ProductName,
            CONCAT(pod.Quantity, uom.MeasurementName) AS Quantity,
            pod.UnitPrice,
            pod.TotalPrice,
            p.SellingPrice,
            FORMAT((pod.UnitPrice * p.SellingPrice), 'N2') AS Total,
            NULL AS PaymentAmount,
            c.CompanyName,
            c.MobileOne,
            c.MobileTwo,
            c.Telephone,
            c.Address,
            c.Email,
            c.LogoURL
        FROM PurchaseOrders po
        INNER JOIN PurchaseOrderDetails pod ON po.Id = pod.PurchaseOrderId
        INNER JOIN Products p ON p.Id = pod.ProductId
        LEFT JOIN UnitOfMeasurements uom ON uom.Id = p.UnitMeasurementId
        INNER JOIN Suppliers s ON s.Id = po.SupplierId
        LEFT JOIN Warehouses w ON w.Id = po.WarehouseId
        CROSS JOIN Companies c
        WHERE po.OrderDate BETWEEN @StartDate AND @EndDate
          AND po.SupplierId = @SupplierId

        UNION ALL

        -- Payment Transactions
        SELECT 
            'Payment' AS TransactionType,
            sp.PaymentDate AS TransactionDate,
            NULL AS ChallanNo,
            sp.Description AS PaymentDescription,
            s.SupplierName,
            s.Id AS SupplierId,
            NULL AS WarehouseName,
            NULL AS ProductName,
            NULL AS Quantity,
            NULL AS UnitPrice,
            NULL AS TotalPrice,
            NULL AS SellingPrice,
            NULL AS Total,
            sp.Amount AS PaymentAmount,
            c.CompanyName,
            c.MobileOne,
            c.MobileTwo,
            c.Telephone,
            c.Address,
            c.Email,
            c.LogoURL
        FROM SupplierPayments sp
        INNER JOIN Suppliers s ON s.Id = sp.SupplierId
        CROSS JOIN Companies c
        WHERE sp.PaymentDate BETWEEN @StartDate AND @EndDate
          AND sp.SupplierId = @SupplierId
    ) AS LedgerData
    ORDER BY LedgerData.TransactionDate, LedgerData.TransactionType;
END
