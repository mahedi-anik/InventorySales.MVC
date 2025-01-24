CREATE OR ALTER PROCEDURE GetPurchaseOrderDetailsByChallanNo
    @ChallanNo NVARCHAR(50)
AS
BEGIN
    SELECT po.ChallanNo,
           CONVERT(VARCHAR, po.OrderDate, 106) AS OrderDate,
           ISNULL(po.PurchaseType, '') AS PurchaseType,
           ISNULL(po.LCNo, '') AS LCNo,
           s.SupplierName,
           w.WarehouseName,
           p.ProductName,
           pod.Quantity,
           pod.UnitPrice,
           pod.TotalPrice,
           po.TotalAmount,
           po.CreatedBy,
           FORMAT(po.CreatedDate AT TIME ZONE 'UTC' AT TIME ZONE 'Bangladesh Standard Time', 'yyyy-MM-dd hh:mm tt') AS CreatedDate, 
           c.CompanyName,
           c.MobileOne,
           c.MobileTwo,
           c.Telephone,
           c.Address,
           c.Email,
           c.LogoURL
    FROM PurchaseOrders po
    LEFT JOIN PurchaseOrderDetails pod ON po.Id = pod.PurchaseOrderId
    LEFT JOIN Suppliers s ON s.Id = po.SupplierId
    LEFT JOIN Warehouses w ON w.Id = po.WarehouseId
    LEFT JOIN Products p ON pod.ProductId = p.Id,
         Companies c
    WHERE po.ChallanNo = @ChallanNo;
END;
