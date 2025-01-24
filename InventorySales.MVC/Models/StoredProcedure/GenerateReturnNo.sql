CREATE OR ALTER PROCEDURE GenerateReturnNo
AS
BEGIN
    DECLARE @prefix NVARCHAR(10) = 'RN-';
    DECLARE @datePart NVARCHAR(6) = FORMAT(GETDATE(), 'yyyyMM');
    DECLARE @nextNumber NVARCHAR(5);
    DECLARE @returnNo NVARCHAR(20);

    -- Ensure the number part is treated as a string to prevent overflow
    SELECT @nextNumber = RIGHT('00000' + CAST(ISNULL(MAX(CAST(SUBSTRING(ReturnNo, LEN(@prefix) + LEN(@datePart) + 1, LEN(ReturnNo)) AS BIGINT)), 0) + 1 AS NVARCHAR(5)), 5)
    FROM ReturnOrders
    WHERE ReturnNo LIKE @prefix + @datePart + '%';

    SET @returnNo = @prefix + @datePart + @nextNumber;

    SELECT @returnNo AS ReturnNo;
END
