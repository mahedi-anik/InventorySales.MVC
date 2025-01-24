CREATE OR ALTER PROCEDURE GenerateBillNo
AS
BEGIN
    DECLARE @prefix NVARCHAR(10) = 'BN-';
    DECLARE @datePart NVARCHAR(6) = FORMAT(GETDATE(), 'yyyyMM');
    DECLARE @nextNumber NVARCHAR(5);
    DECLARE @billNo NVARCHAR(20);

    -- Ensure the number part is treated as a string to prevent overflow
    SELECT @nextNumber = RIGHT('00000' + CAST(ISNULL(MAX(CAST(SUBSTRING(BillNo, LEN(@prefix) + LEN(@datePart) + 1, LEN(BillNo)) AS BIGINT)), 0) + 1 AS NVARCHAR(5)), 5)
    FROM BillTransactions
    WHERE BillNo LIKE @prefix + @datePart + '%';

    SET @billNo = @prefix + @datePart + @nextNumber;

    SELECT @billNo AS ChallanNo;
END

