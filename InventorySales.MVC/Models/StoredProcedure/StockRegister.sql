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
                    Quantity,
					SupplierId,
					WarehouseId
                FROM
                    SalesOrderDetails
                WHERE
                    IsActive = 1
            ) AS S
        ON
            P.ProductId = S.ProductId
			AND p.SupplierId = s.SupplierId
			AND p.WareHouseId = s.WarehouseId
        GROUP BY
            P.ProductId,
            P.SupplierName,
			P.SupplierId,
            P.WarehouseName,
			P.WareHouseId,
            P.UnitPrice) AS Q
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






--    CREATE OR ALTER VIEW StockRegister AS
--SELECT 
--    PR.CategoryName,
--    PR.ProductName,
--    Q.ProductId,
--    Q.SupplierName,
--    Q.SupplierId,
--    Q.WarehouseName,
--    Q.WareHouseId,
--    CONCAT(SUM(Q.TotalPurchased), ' ', PR.MeasurementName) AS TotalPurchased,
--    CONCAT(SUM(Q.TotalSold), ' ', PR.MeasurementName) AS TotalSold,
--    CONCAT(SUM(Q.AvailableStock), ' ', PR.MeasurementName) AS AvailableStock,
--    ROUND(CAST(AVG(Q.UnitPrice) AS DECIMAL(18, 2)), 2) AS UnitPrice,
--    SUM(Q.AvailableStock * Q.UnitPrice) AS Amount,
--    -- Good Return Quantity
--    ISNULL(SUM(R.GoodReturnQuantity), 0) AS GoodReturnQuantity,
--    -- Damaged Return Quantity
--    ISNULL(SUM(R.DamagedReturnQuantity), 0) AS DamagedReturnQuantity
--FROM
--    (
--        SELECT
--            P.SupplierName,
--            P.SupplierId,
--            P.WarehouseName,
--            P.WareHouseId,
--            P.ProductId,
--            ISNULL(SUM(P.Quantity), 0) AS TotalPurchased,
--            P.UnitPrice,
--            ISNULL(SUM(S.Quantity), 0) AS TotalSold,
--            (ISNULL(SUM(P.Quantity), 0) - ISNULL(SUM(S.Quantity), 0)) AS AvailableStock
--        FROM
--            (
--                SELECT
--                    S.SupplierName,
--                    S.Id AS SupplierId,
--                    W.WarehouseName,
--                    W.Id AS WareHouseId,
--                    PO.ProductId,
--                    PO.Quantity,
--                    PO.UnitPrice
--                FROM
--                    PurchaseOrders P
--                    FULL JOIN PurchaseOrderDetails PO ON P.Id = PO.PurchaseOrderId
--                    LEFT JOIN Suppliers S ON P.SupplierId = S.Id
--                    LEFT JOIN Warehouses W ON P.WarehouseId = W.Id
--                WHERE
--                    P.IsActive = 1
--            ) AS P
--        LEFT JOIN
--            (
--                SELECT
--                    ProductId,
--                    Quantity,
--                    SupplierId,
--                    WarehouseId
--                FROM
--                    SalesOrderDetails
--                WHERE
--                    IsActive = 1
--            ) AS S
--        ON
--            P.ProductId = S.ProductId
--            AND p.SupplierId = s.SupplierId
--            AND p.WareHouseId = s.WarehouseId
--        GROUP BY
--            P.ProductId,
--            P.SupplierName,
--            P.SupplierId,
--            P.WarehouseName,
--            P.WareHouseId,
--            P.UnitPrice
--    ) AS Q
--LEFT JOIN
--    (
--        SELECT
--            P.Id AS ProductId,
--            P.ProductName,
--            PC.CategoryName,
--            UM.MeasurementName
--        FROM
--            Products P
--            LEFT JOIN ProductCategories PC ON P.ProductCategoryId = PC.Id
--            LEFT JOIN UnitOfMeasurements UM ON P.UnitMeasurementId = UM.Id
--    ) AS PR
--ON
--    PR.ProductId = Q.ProductId
--LEFT JOIN
--    (
--        SELECT
--            ROD.ProductId,
--            ROD.ReturnQuantity AS GoodReturnQuantity,
--            NULL AS DamagedReturnQuantity,
--            SO.SupplierId,
--            SO.WarehouseId
--        FROM
--            ReturnOrderDetails ROD
--            INNER JOIN ReturnOrders RO ON ROD.ReturnOrderId = RO.Id
--            INNER JOIN SalesOrderDetails SO ON RO.SalesOrderId = SO.Id
--            INNER JOIN ReturnProductQualities RPQ ON ROD.ProductQualityId = RPQ.Id
--        WHERE
--            RPQ.ProductQuality = 'Good' -- Only good returns should be added to stock
--        UNION ALL
--        SELECT
--            ROD.ProductId,
--            NULL AS GoodReturnQuantity,
--            ROD.ReturnQuantity AS DamagedReturnQuantity,
--            SO.SupplierId,
--            SO.WarehouseId
--        FROM
--            ReturnOrderDetails ROD
--            INNER JOIN ReturnOrders RO ON ROD.ReturnOrderId = RO.Id
--            INNER JOIN SalesOrderDetails SO ON RO.SalesOrderId = SO.Id
--            INNER JOIN ReturnProductQualities RPQ ON ROD.ProductQualityId = RPQ.Id
--        WHERE
--            RPQ.ProductQuality = 'Damaged' -- Damaged returns should not be added to stock
--    ) AS R
--ON
--    Q.ProductId = R.ProductId
--    AND Q.SupplierId = R.SupplierId
--    AND Q.WareHouseId = R.WarehouseId
--GROUP BY
--    PR.CategoryName,
--    PR.ProductName,
--    Q.ProductId,
--    Q.SupplierName,
--    Q.SupplierId,
--    Q.WarehouseName,
--    Q.WareHouseId,
--    PR.MeasurementName;

--SELECT
--    ROD.ProductId,
--    SUM(CASE WHEN RPQ.ProductQuality = 'Good' THEN ROD.ReturnQuantity ELSE 0 END) AS GoodReturnQuantity,
--    SUM(CASE WHEN RPQ.ProductQuality = 'Damaged' THEN ROD.ReturnQuantity ELSE 0 END) AS DamagedReturnQuantity,
--    MAX(SalesOrder.SupplierId) AS SupplierId,
--    MAX(SalesOrder.WarehouseId) AS WarehouseId
--FROM
--    ReturnOrderDetails ROD
--    INNER JOIN ReturnOrders RO ON ROD.ReturnOrderId = RO.Id
--    LEFT JOIN (
--        SELECT 
--            SOD.SupplierId, 
--            SOD.WarehouseId, 
--            SalesOrderId 
--        FROM 
--            SalesOrderDetails SOD 
--        LEFT JOIN SalesOrders SO ON SOD.SalesOrderId = SO.Id 
--    ) SalesOrder ON SalesOrder.SalesOrderId = RO.SalesOrderId
--    INNER JOIN ReturnProductQualities RPQ ON ROD.ProductQualityId = RPQ.Id
--GROUP BY
--    ROD.ProductId