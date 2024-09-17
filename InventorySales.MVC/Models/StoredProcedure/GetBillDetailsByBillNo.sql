CREATE PROCEDURE GetBillDetailsByBillNo
    @BillNo NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        b.BillNo,
        c.CustomerName,
        c.Mobile,
        c.Address AS CustomerAddress,
        CONVERT(VARCHAR(10), b.Date, 103) AS Date,  -- Format Date as dd-mm-yyyy
        b.BillAmount,
        dbo.InWords(b.BillAmount) AS InWords,
        b.Remarks,
        b.CreatedBy,
        b.CreatedDate,
        com.CompanyName,
        com.MobileOne,
        com.MobileTwo,
        com.Telephone,
        com.Address
    FROM BillTransactions b
    LEFT JOIN Customers c ON b.CustomerId = c.Id
    CROSS JOIN Companies com
    WHERE b.BillNo = @BillNo;
END
