CREATE OR ALTER  FUNCTION dbo.InWords (@Amount DECIMAL(18,2))
RETURNS NVARCHAR(MAX)
AS
BEGIN
    DECLARE @Words NVARCHAR(MAX) = '';
    DECLARE @TakaPart INT = FLOOR(@Amount); -- Integer part of the amount
    DECLARE @PaisaPart INT = CONVERT(INT, (@Amount - @TakaPart) * 100); -- Decimal part as paisa
    
    -- Declare variables for different parts of the number
    DECLARE @Crore INT = FLOOR(@TakaPart / 10000000);
    DECLARE @Lakh INT = FLOOR((@TakaPart % 10000000) / 100000);
    DECLARE @Thousand INT = FLOOR((@TakaPart % 100000) / 1000);
    DECLARE @Hundred INT = FLOOR((@TakaPart % 1000) / 100);
    DECLARE @Tens INT = FLOOR((@TakaPart % 100) / 10);
    DECLARE @Ones INT = @TakaPart % 10;
    
    -- Function to convert single digit numbers to words
    DECLARE @SingleDigits TABLE(Number INT, Word NVARCHAR(50));
    INSERT INTO @SingleDigits VALUES
        (1, 'One'), (2, 'Two'), (3, 'Three'), (4, 'Four'), (5, 'Five'),
        (6, 'Six'), (7, 'Seven'), (8, 'Eight'), (9, 'Nine'), (10, 'Ten'),
        (11, 'Eleven'), (12, 'Twelve'), (13, 'Thirteen'), (14, 'Fourteen'),
        (15, 'Fifteen'), (16, 'Sixteen'), (17, 'Seventeen'), (18, 'Eighteen'), (19, 'Nineteen');
        
    -- Tens words
    DECLARE @TensWords TABLE(Number INT, Word NVARCHAR(50));
    INSERT INTO @TensWords VALUES
        (2, 'Twenty'), (3, 'Thirty'), (4, 'Forty'), (5, 'Fifty'),
        (6, 'Sixty'), (7, 'Seventy'), (8, 'Eighty'), (9, 'Ninety');
    
    -- Build the Taka part
    IF @Crore > 0
        SET @Words = @Words + (SELECT Word FROM @SingleDigits WHERE Number = @Crore) + ' Crore ';
        
    IF @Lakh > 0
        SET @Words = @Words + (SELECT Word FROM @SingleDigits WHERE Number = @Lakh) + ' Lakh ';
        
    IF @Thousand > 0
        SET @Words = @Words + (SELECT Word FROM @SingleDigits WHERE Number = @Thousand) + ' Thousand ';
        
    IF @Hundred > 0
        SET @Words = @Words + (SELECT Word FROM @SingleDigits WHERE Number = @Hundred) + ' Hundred ';
    
    -- Tens and ones
    IF @Tens >= 2
        SET @Words = @Words + (SELECT Word FROM @TensWords WHERE Number = @Tens) + ' ';
    
    IF @Tens = 1 -- Handle numbers between 10 and 19
        SET @Words = @Words + (SELECT Word FROM @SingleDigits WHERE Number = @TakaPart % 100) + ' ';
    ELSE IF @Ones > 0
        SET @Words = @Words + (SELECT Word FROM @SingleDigits WHERE Number = @Ones) + ' ';
    
    -- Add the Taka suffix
    SET @Words = @Words + 'Taka ';
    
    -- Handle the paisa part (cents)
    IF @PaisaPart > 0
        SET @Words = @Words + 'and ' + (SELECT Word FROM @SingleDigits WHERE Number = @PaisaPart / 10) + ' ' +
                     (CASE WHEN @PaisaPart % 10 > 0 THEN (SELECT Word FROM @SingleDigits WHERE Number = @PaisaPart % 10) ELSE '' END) + 
                     ' Paisa Only';
    ELSE
        SET @Words = @Words + 'Only';
    
    RETURN @Words;
END
