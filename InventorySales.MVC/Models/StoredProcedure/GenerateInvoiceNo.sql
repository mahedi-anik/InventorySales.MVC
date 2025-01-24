CREATE OR ALTER PROCEDURE GenerateInvoiceNo
AS
BEGIN
    DECLARE @prefix NVARCHAR(10) = 'IN-';
    DECLARE @datePart NVARCHAR(6) = FORMAT(GETDATE(), 'yyyyMM');
    DECLARE @nextNumber NVARCHAR(5);
    DECLARE @invoiceNo NVARCHAR(20);

    -- Ensure the number part is treated as a string to prevent overflow
    SELECT @nextNumber = RIGHT('00000' + CAST(ISNULL(MAX(CAST(SUBSTRING(InvoiceNo, LEN(@prefix) + LEN(@datePart) + 1, LEN(InvoiceNo)) AS BIGINT)), 0) + 1 AS NVARCHAR(5)), 5)
    FROM SalesOrders
    WHERE InvoiceNo LIKE @prefix + @datePart + '%';

    SET @invoiceNo = @prefix + @datePart + @nextNumber;

    SELECT @invoiceNo AS InvoiceNo;
END
