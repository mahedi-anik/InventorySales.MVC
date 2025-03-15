CREATE OR ALTER VIEW StockRegister AS
SELECT 
    PR.CategoryName,
    PR.ProductName,
    Q.ProductId,
    Q.SupplierName,
	Q.SupplierId,
    Q.WarehouseName,
	Q.WareHouseId,
    CONCAT(SUM(Q.TotalPurchased), ' ', PR.MeasurementName) AS TotalPurchased,
    CONCAT(SUM(Q.TotalSold), ' ', PR.MeasurementName) AS TotalSold,
    CONCAT(SUM(Q.AvailableStock), ' ', PR.MeasurementName) AS AvailableStock,
    ROUND(CAST(AVG(Q.UnitPrice) AS DECIMAL(18, 2)), 2) AS UnitPrice,
    SUM(Q.AvailableStock * Q.UnitPrice) AS Amount 
FROM
    (
        SELECT
            P.SupplierName,
			P.SupplierId,
            P.WarehouseName,
			P.WarehouseId,
            P.ProductId,
            ISNULL(SUM(P.Quantity), 0) AS TotalPurchased,
            P.UnitPrice,
            ISNULL(SUM(S.Quantity), 0) AS TotalSold,
            (ISNULL(SUM(P.Quantity), 0) - ISNULL(SUM(S.Quantity), 0)) AS AvailableStock
        FROM
            (
                SELECT
                    S.SupplierName,
					S.Id as SupplierId,
                    W.WarehouseName,
					W.Id as WareHouseId,
                    PO.ProductId,
                    PO.Quantity,
                    PO.UnitPrice
                FROM
                    PurchaseOrders P
                    FULL JOIN PurchaseOrderDetails PO ON P.Id = PO.PurchaseOrderId
                    LEFT JOIN Suppliers S ON P.SupplierId = S.Id
                    LEFT JOIN Warehouses W ON P.WarehouseId = W.Id
                WHERE
                    P.IsActive = 1
            ) AS P
        LEFT JOIN
            (
                SELECT
                    ProductId,
                    Quantity
                FROM
                    SalesOrderDetails
                WHERE
                    IsActive = 1
            ) AS S
        ON
            P.ProductId = S.ProductId
        GROUP BY
            P.ProductId,
            P.SupplierName,
			P.SupplierId,
            P.WarehouseName,
			P.WareHouseId,
            P.UnitPrice
    ) AS Q
LEFT JOIN
    (
        SELECT
            P.Id AS ProductId,
            P.ProductName,
            PC.CategoryName,
            UM.MeasurementName
        FROM
            Products P
            LEFT JOIN ProductCategories PC ON P.ProductCategoryId = PC.Id
            LEFT JOIN UnitOfMeasurements UM ON P.UnitMeasurementId = UM.Id
    ) AS PR
ON
    PR.ProductId = Q.ProductId
GROUP BY
    PR.CategoryName,
    PR.ProductName,
    Q.ProductId,
    Q.SupplierName,
	Q.SupplierId,
    Q.WarehouseName,
	Q.WareHouseId,
    PR.MeasurementName;

