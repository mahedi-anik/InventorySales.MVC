CREATE OR ALTER PROCEDURE GetSalesOrderDetailsByInvoiceNo
    @InvoiceNo NVARCHAR(50)
AS
BEGIN
    SELECT 
        c.CustomerName,
        c.Mobile,
        c.Address AS CustomerAddress,
        s.SalesmanName,
        p.ProductName,
        sod.Quantity,
        sod.UnitPrice,
        sod.Discount,
        sod.TotalPrice,
        so.TotalDiscount,
        so.TotalAmount,
        so.CreatedBy,
        FORMAT(so.OrderDate, 'yyyy-MM-dd') AS OrderDate,
        FORMAT(so.CreatedDate AT TIME ZONE 'UTC' AT TIME ZONE 'Bangladesh Standard Time', 'yyyy-MM-dd hh:mm tt') AS CreatedDate, 
        bt.BillNo,
        bt.BillAmount,
        cd.DueAmount,
        com.CompanyName,
        com.MobileOne,
        com.MobileTwo,
        com.Email,
        com.Address
    FROM SalesOrders so
    LEFT JOIN SalesOrderDetails sod ON so.Id = sod.SalesOrderId
    LEFT JOIN Customers c ON so.CustomerId = c.Id
    LEFT JOIN Salesmen s ON so.SalesmanId = s.Id
    LEFT JOIN PaymentTypes pt ON so.PaymentTypeId = pt.Id
    LEFT JOIN Products p ON sod.ProductId = p.Id
    LEFT JOIN BillTransactions bt ON so.InvoiceNo = bt.InvoiceNo
    LEFT JOIN CustomersDue cd ON so.CustomerId = cd.Id,
    Companies com
    WHERE so.InvoiceNo = @InvoiceNo;
END
