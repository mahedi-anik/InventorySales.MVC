CREATE VIEW CustomersDue AS
SELECT 
    c.Id,
    c.CustomerName,  
    ISNULL(SUM(so.TotalAmount), 0) - ISNULL(SUM(bt.BillAmount), 0) AS DueAmount
FROM 
    Customers c
LEFT JOIN 
    SalesOrders so ON c.Id = so.CustomerId
LEFT JOIN 
    BillTransactions bt ON c.Id = bt.CustomerId
GROUP BY 
    c.Id, c.CustomerName
