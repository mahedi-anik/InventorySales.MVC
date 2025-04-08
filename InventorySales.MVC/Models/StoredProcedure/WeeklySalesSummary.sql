DECLARE @CurrentDate DATE = GETDATE();

-- Calculate current week (assuming week starts on Sunday)
DECLARE @CurrentWeekStart DATE = DATEADD(DAY, -(DATEPART(WEEKDAY, @CurrentDate) - 1), @CurrentDate);
DECLARE @CurrentWeekEnd DATE = DATEADD(DAY, 6, @CurrentWeekStart);

-- Calculate previous week
DECLARE @PreviousWeekStart DATE = DATEADD(DAY, -7, @CurrentWeekStart);
DECLARE @PreviousWeekEnd DATE = DATEADD(DAY, -1, @CurrentWeekStart);

-- Generate all dates for the previous week and current week
WITH PreviousWeekDates AS (
    SELECT DATEADD(DAY, n.n, @PreviousWeekStart) AS [Date]
    FROM (SELECT TOP (DATEDIFF(DAY, @PreviousWeekStart, @PreviousWeekEnd) + 1)
            ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) - 1 AS n
          FROM sys.objects) AS n
),
CurrentWeekDates AS (
    SELECT DATEADD(DAY, n.n, @CurrentWeekStart) AS [Date]
    FROM (SELECT TOP (DATEDIFF(DAY, @CurrentWeekStart, @CurrentWeekEnd) + 1)
            ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) - 1 AS n
          FROM sys.objects) AS n
),
AllDates AS (
    SELECT [Date] FROM PreviousWeekDates
    UNION
    SELECT [Date] FROM CurrentWeekDates
)
-- Sum sales for each date and categorize as "This Week" or "Last Week"
SELECT 
    AllDates.[Date],
    COALESCE(SUM(so.TotalAmount), 0) AS TotalSales,
    CASE 
        WHEN AllDates.[Date] >= @CurrentWeekStart AND AllDates.[Date] <= @CurrentWeekEnd THEN 'This Week'
        WHEN AllDates.[Date] >= @PreviousWeekStart AND AllDates.[Date] <= @PreviousWeekEnd THEN 'Last Week'
        ELSE NULL
    END AS WeekCategory
FROM AllDates
LEFT JOIN SalesOrders so ON CAST(so.OrderDate AS DATE) = AllDates.[Date]
GROUP BY AllDates.[Date]
ORDER BY AllDates.[Date];

