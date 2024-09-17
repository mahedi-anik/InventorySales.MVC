CREATE FUNCTION dbo.InWords (@Amount DECIMAL(18,2))
RETURNS NVARCHAR(MAX)
AS
BEGIN
    DECLARE @Words NVARCHAR(MAX);
    DECLARE @Units NVARCHAR(50);
    DECLARE @Taka NVARCHAR(50);
    DECLARE @Cents NVARCHAR(50);
    DECLARE @Number DECIMAL(18,2) = @Amount;

    SET @Units = CASE WHEN @Number = 0 THEN 'Zero' ELSE '' END;

    -- Handle the integer part of the number
    SET @Taka = CASE 
                    WHEN @Number >= 10000000 THEN 
                        CONVERT(NVARCHAR(50), FLOOR(@Number / 10000000)) + ' Crore ' 
                    ELSE ''
                END +
                CASE 
                    WHEN @Number >= 100000 THEN 
                        CONVERT(NVARCHAR(50), FLOOR(@Number / 100000)) + ' Lakh ' 
                    ELSE ''
                END +
                CASE 
                    WHEN @Number >= 1000 THEN 
                        CONVERT(NVARCHAR(50), FLOOR(@Number / 1000)) + ' Thousand ' 
                    ELSE ''
                END +
                CASE 
                    WHEN @Number >= 100 THEN 
                        CONVERT(NVARCHAR(50), FLOOR(@Number / 100)) + ' Hundred ' 
                    ELSE ''
                END;

    SET @Cents = CASE 
                    WHEN @Number % 100 > 0 THEN 
                        CONVERT(NVARCHAR(50), @Number % 100) + ' Only'
                    ELSE ''
                END;

    SET @Words = @Taka + @Cents + ' Taka';

    RETURN @Words;
END
