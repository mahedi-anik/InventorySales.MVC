CREATE PROCEDURE GenerateChallanNo
AS
BEGIN
    DECLARE @prefix NVARCHAR(10) = 'CN-';
    DECLARE @datePart NVARCHAR(8) = FORMAT(GETDATE(), 'yyyyMMdd');
    DECLARE @nextNumber NVARCHAR(5);
    DECLARE @challanNo NVARCHAR(20);

    SELECT @nextNumber = RIGHT('00000' + CAST(ISNULL(MAX(CAST(SUBSTRING(ChallanNo, LEN(@prefix) + 1, LEN(ChallanNo)) AS INT)), 0) + 1 AS NVARCHAR(5)), 5)
    FROM PurchaseOrders
    WHERE ChallanNo LIKE @prefix + @datePart + '%';

    SET @challanNo = @prefix + @datePart + @nextNumber;

    SELECT @challanNo AS ChallanNo;
END


