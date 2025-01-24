CREATE OR ALTER PROCEDURE GenerateChallanNo
AS
BEGIN
    DECLARE @prefix NVARCHAR(10) = 'CN-';
    DECLARE @datePart NVARCHAR(6) = FORMAT(GETDATE(), 'yyyyMM');
    DECLARE @nextNumber NVARCHAR(5);
    DECLARE @challanNo NVARCHAR(20);

    -- Ensure the number part is treated as a string to prevent overflow
    SELECT @nextNumber = RIGHT('00000' + CAST(ISNULL(MAX(CAST(SUBSTRING(ChallanNo, LEN(@prefix) + LEN(@datePart) + 1, LEN(ChallanNo)) AS BIGINT)), 0) + 1 AS NVARCHAR(5)), 5)
    FROM PurchaseOrders
    WHERE ChallanNo LIKE @prefix + @datePart + '%';

    SET @challanNo = @prefix + @datePart + @nextNumber;

    SELECT @challanNo AS ChallanNo;
END
