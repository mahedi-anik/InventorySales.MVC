CREATE PROCEDURE GenerateInvoiceNo
AS
BEGIN
    DECLARE @prefix NVARCHAR(10) = 'IN-';
    DECLARE @datePart NVARCHAR(8) = FORMAT(GETDATE(), 'yyyyMMdd');
    DECLARE @nextNumber NVARCHAR(5);
    DECLARE @invoiceNo NVARCHAR(20);

    SELECT @nextNumber = RIGHT('00000' + CAST(ISNULL(MAX(CAST(SUBSTRING(InvoiceNo, LEN(@prefix) + 1, LEN(InvoiceNo)) AS INT)), 0) + 1 AS NVARCHAR(5)), 5)
    FROM PurchaseOrders
    WHERE InvoiceNo LIKE @prefix + @datePart + '%';

    SET @invoiceNo = @prefix + @datePart + @nextNumber;

    SELECT @invoiceNo AS InvoiceNo;
END
