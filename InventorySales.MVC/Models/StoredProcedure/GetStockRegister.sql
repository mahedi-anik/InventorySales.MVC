CREATE OR ALTER PROCEDURE GetStockRegister
AS
BEGIN
    SELECT 
        sr.CategoryName,
        sr.ProductName,
        sr.SupplierName,
        sr.WarehouseName,
        sr.AvailableStock,
        sr.UnitPrice,
        sr.Amount,
        c.CompanyName,
        c.MobileOne,
        c.MobileTwo,
        c.Telephone,
        c.Email,
        c.Address
    FROM 
        stockregister sr, 
        Companies  c
    ORDER BY 
        sr.CategoryName, sr.ProductName; 
END
