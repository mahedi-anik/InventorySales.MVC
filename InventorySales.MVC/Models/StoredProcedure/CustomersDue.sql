CREATE OR ALTER VIEW CustomersDue AS
SELECT 
    c.Id,
    c.CustomerName,  
    ISNULL(totalSales.TotalAmount, 0) - ISNULL(totalBills.BillAmount, 0) AS DueAmount
FROM 
    Customers c
LEFT JOIN 
    (SELECT CustomerId, 
            SUM(TotalAmount) - SUM(TotalDiscount) AS TotalAmount
     FROM SalesOrders
     GROUP BY CustomerId) AS totalSales
    ON c.Id = totalSales.CustomerId
LEFT JOIN 
    (SELECT CustomerId, SUM(BillAmount) AS BillAmount
     FROM BillTransactions
     GROUP BY CustomerId) AS totalBills
    ON c.Id = totalBills.CustomerId;


