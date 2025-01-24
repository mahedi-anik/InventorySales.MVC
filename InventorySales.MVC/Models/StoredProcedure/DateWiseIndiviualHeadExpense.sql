CREATE OR ALTER PROCEDURE DateWiseIndiviualHeadExpense 
	@ExpenseHead Int,
    @StartDate DATE,
    @EndDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        CONVERT(VARCHAR(10), expense.Date, 103) AS Date,
        expense_T.ExpenseTypeName,
        expense_H.ExpenseHeadName,
        expense.ExpenseAmount,
        payment.TypeName AS PaymentType,
        expense.Remarks,
        expense.CreatedBy,
        CONVERT(VARCHAR(10), expense.CreatedDate, 103) AS CreatedDate,
        expense.ModifiedBy,
        CONVERT(VARCHAR(10), expense.ModifiedDate,103) AS ModifiedDate,
        c.CompanyName,
        c.Address,
        c.Email,
        c.MobileOne,
        c.MobileTwo,
        c.Telephone
    FROM 
        Expenses expense
    LEFT JOIN 
        ExpenseTypes expense_T ON expense.ExpenseTypeId = expense_T.Id
    LEFT JOIN 
        ExpenseHeads expense_H ON expense.ExpenseHeadId = expense_H.Id
    LEFT JOIN 
        PaymentTypes payment ON expense.PaymentTypeId = payment.Id
    CROSS JOIN 
        Companies c
    WHERE 
		expense.ExpenseHeadId = @ExpenseHead
        AND expense.Date BETWEEN @StartDate AND @EndDate;
END;
