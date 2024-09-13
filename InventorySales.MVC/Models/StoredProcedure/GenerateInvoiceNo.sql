CREATE PROCEDURE [dbo].[GenerateInvoiceNo]
AS
BEGIN
    DECLARE @prefix NVARCHAR(10) = 'IN-';
    DECLARE @datePart NVARCHAR(8) = FORMAT(GETDATE(), 'yyyyMMdd');
    DECLARE @nextNumber NVARCHAR(5);
    DECLARE @invoiceNo NVARCHAR(20);

    -- Use TRY_CAST to safely convert and handle cases where conversion fails
    SELECT @nextNumber = RIGHT('00000' + CAST(ISNULL(MAX(TRY_CAST(SUBSTRING(InvoiceNo, LEN(@prefix) + 1, LEN(InvoiceNo)) AS INT)), 0) + 1 AS NVARCHAR(5)), 5)
    FROM SalesOrders
    WHERE InvoiceNo LIKE @prefix + @datePart + '%';

    SET @invoiceNo = @prefix + @datePart + @nextNumber;

    SELECT @invoiceNo AS InvoiceNo;
END
