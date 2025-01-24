CREATE OR ALTER PROCEDURE GenerateRefundNo
AS
BEGIN
    DECLARE @prefix NVARCHAR(10) = 'ReN-';
    DECLARE @datePart NVARCHAR(6) = FORMAT(GETDATE(), 'yyyyMM');
    DECLARE @nextNumber NVARCHAR(5);
    DECLARE @refundNo NVARCHAR(20);

    -- Ensure the number part is treated as a string to prevent overflow
    SELECT @nextNumber = RIGHT('00000' + CAST(ISNULL(MAX(CAST(SUBSTRING(RefundNo, LEN(@prefix) + LEN(@datePart) + 1, LEN(RefundNo)) AS BIGINT)), 0) + 1 AS NVARCHAR(5)), 5)
    FROM Refunds
    WHERE RefundNo LIKE @prefix + @datePart + '%';

    SET @refundNo = @prefix + @datePart + @nextNumber;

    SELECT @refundNo AS RefundNo;
END
