CREATE OR ALTER PROCEDURE SupplierWisePurchase
    @StartDate DATE,
    @EndDate DATE,
    @SupplierId INT 
AS
BEGIN
    SET NOCOUNT ON;
    
 SELECT 
        CONVERT(VARCHAR(10), po.OrderDate, 103) AS OrderDate,
        po.ChallanNo,
        s.SupplierName,
        w.WarehouseName,
        p.ProductName,
        CONCAT(pod.Quantity,
        uom.MeasurementName) as Quantity,
        pod.UnitPrice,
        pod.TotalPrice,
        p.SellingPrice,
        FORMAT((pod.UnitPrice * p.SellingPrice), 'N2') AS Total,
        c.CompanyName,
        c.MobileOne,
        c.MobileTwo,
        c.Telephone,
        c.Address,
        c.Email,
        c.LogoURL
    FROM 
        PurchaseOrders po 
    LEFT JOIN 
        PurchaseOrderDetails pod ON po.Id = pod.PurchaseOrderId
    LEFT JOIN 
        Products p ON p.Id = pod.ProductId
    LEFT JOIN 
        UnitOfMeasurements uom ON uom.Id = p.UnitMeasurementId
    LEFT JOIN 
        StockRegister sr ON sr.ProductId = pod.ProductId
    LEFT JOIN 
        Suppliers s ON s.Id = po.SupplierId
    LEFT JOIN 
        Warehouses w ON w.Id = po.WarehouseId
    CROSS JOIN 
        Companies c
    WHERE 
        po.OrderDate BETWEEN @StartDate AND @EndDate
        AND po.SupplierId = @SupplierId
END;