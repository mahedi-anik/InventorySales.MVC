CREATE OR ALTER PROCEDURE SupplierWiseSales
    @StartDate DATE,
    @EndDate DATE,
    @SupplierId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        CONVERT(VARCHAR(10), so.OrderDate, 103) AS OrderDate,
        so.InvoiceNo,
        cc.CategoryName,
        c.CustomerName,
        c.Mobile,
        c.Email,
        c.Address,
        s.SalesmanName,
        sup.SupplierName,
        wh.WarehouseName,
        pc.CategoryName,
        pb.BarandName,
        p.ProductName,
        uom.MeasurementName,
        sod.Quantity,
        sod.UnitPrice,
        ubp.BuyingUnitPrice,
        sod.Discount,
        sod.UnitPrice,
        sod.TotalPrice,
        so.TotalAmount,
        so.TotalDiscount,
        com.CompanyName,
        com.MobileOne,
        com.MobileTwo,
        com.Telephone,
        com.Address,
        com.Email,
        com.LogoURL
    FROM SalesOrders so
    LEFT JOIN SalesOrderDetails sod ON so.Id = sod.SalesOrderId
    LEFT JOIN Customers c ON c.Id = so.CustomerId
    LEFT JOIN Salesmen s ON s.Id = so.SalesmanId
    LEFT JOIN PaymentTypes pt ON pt.Id = so.PaymentTypeId
    LEFT JOIN Products p ON p.Id = sod.ProductId
    LEFT JOIN ProductBrands pb ON pb.Id = p.ProductBrandId
    LEFT JOIN ProductCategories pc ON pc.Id = p.ProductCategoryId
    LEFT JOIN UnitOfMeasurements uom ON uom.Id = p.UnitMeasurementId
    LEFT JOIN Suppliers sup ON sup.Id = sod.SupplierId
    LEFT JOIN Warehouses wh ON wh.Id = sod.WareHouseId
    LEFT JOIN CustomerCategories cc ON cc.Id = c.CustomerCategoryId
    LEFT JOIN UnitBuyingPrice ubp ON ubp.ProductId = sod.ProductId
    CROSS JOIN Companies com
    WHERE 
        so.OrderDate BETWEEN @StartDate AND @EndDate
        AND sod.SupplierId = @SupplierId;
END;