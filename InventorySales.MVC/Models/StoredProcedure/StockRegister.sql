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
    SUM(Q.AvailableStock * Q.UnitPrice) AS Amount,
    -- Good Return Quantity
    ISNULL(SUM(Q.GoodReturn), 0) AS GoodReturn,
    -- Damaged Return Quantity
    ISNULL(SUM(Q.DamagedReturn), 0) AS DamagedReturn
FROM
    (
        SELECT
            P.SupplierName,
            P.SupplierId,
            P.WarehouseName,
            P.WareHouseId,
            P.ProductId,
            ISNULL(SUM(P.Quantity), 0) AS TotalPurchased,
            P.UnitPrice,
            ISNULL(SUM(S.Quantity), 0) AS TotalSold,
            (ISNULL(SUM(P.Quantity), 0) - ISNULL(SUM(S.Quantity), 0) + ISNULL(SUM(R.GoodReturn), 0)) AS AvailableStock,
            ISNULL(SUM(R.GoodReturn), 0) AS GoodReturn,
            ISNULL(SUM(R.DamagedReturn), 0) AS DamagedReturn
        FROM
            (
                SELECT
                    S.SupplierName,
                    S.Id AS SupplierId,
                    W.WarehouseName,
                    W.Id AS WareHouseId,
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
        LEFT JOIN
            (
                SELECT
                    ROD.ProductId,
                    SUM(CASE WHEN RPQ.ProductQuality = 'Good' THEN ROD.ReturnQuantity ELSE 0 END) AS GoodReturn,
                    SUM(CASE WHEN RPQ.ProductQuality = 'Damage' THEN ROD.ReturnQuantity ELSE 0 END) AS DamagedReturn,
                    MAX(SalesOrder.SupplierId) AS SupplierId,
                    MAX(SalesOrder.WarehouseId) AS WarehouseId
                FROM
                    ReturnOrderDetails ROD
                    INNER JOIN ReturnOrders RO ON ROD.ReturnOrderId = RO.Id
                    LEFT JOIN (
                        SELECT 
                            SOD.SupplierId, 
                            SOD.WarehouseId, 
                            SalesOrderId 
                        FROM 
                            SalesOrderDetails SOD 
                            LEFT JOIN SalesOrders SO ON SOD.SalesOrderId = SO.Id 
                    ) SalesOrder ON SalesOrder.SalesOrderId = RO.SalesOrderId
                    INNER JOIN ReturnProductQualities RPQ ON ROD.ProductQualityId = RPQ.Id
                GROUP BY
                    ROD.ProductId
            ) AS R
        ON
            P.ProductId = R.ProductId
            AND P.SupplierId = R.SupplierId
            AND P.WareHouseId = R.WarehouseId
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