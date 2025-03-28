CREATE OR ALTER VIEW UnitBuyingPrice AS
SELECT  
    pod.ProductId,
    p.ProductName, 
    FORMAT(AVG(pod.UnitPrice), 'N2') AS BuyingUnitPrice 
FROM 
    PurchaseOrderDetails pod
LEFT JOIN 
    Products p ON p.Id = pod.ProductId
GROUP BY 
    pod.ProductId, p.ProductName;