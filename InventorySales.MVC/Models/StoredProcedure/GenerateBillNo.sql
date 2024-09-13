CREATE PROCEDURE GenerateBillNo
AS
BEGIN
    DECLARE @prefix NVARCHAR(10) = 'BN-';
    DECLARE @datePart NVARCHAR(8) = FORMAT(GETDATE(), 'yyyyMMdd');
    DECLARE @nextNumber NVARCHAR(5);
    DECLARE @billNo NVARCHAR(20);

    SELECT @nextNumber = RIGHT('00000' + CAST(ISNULL(MAX(CAST(SUBSTRING(BillNo, LEN(@prefix) + 1, LEN(BillNo)) AS INT)), 0) + 1 AS NVARCHAR(5)), 5)
    FROM BillTransactions
    WHERE BillNo LIKE @prefix + @datePart + '%';

    SET @billNo = @prefix + @datePart + @nextNumber;

    SELECT @billNo AS BillNo;
END
