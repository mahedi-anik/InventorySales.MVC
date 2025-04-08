using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Repositories.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly DatabaseContext _context;
        private readonly IBaseRepository<StockRegisterViewModel> _stockRepository;

        public DashboardController(DatabaseContext context, IBaseRepository<StockRegisterViewModel> stockRepository)
        {
            _context = context;
            _stockRepository = stockRepository;
        }

        public async Task<IActionResult> Display()
        {
            var activeProductCount = await _context.Products.CountAsync(p => p.IsActive);
            var activeCustomerCount = await _context.Customers.CountAsync(p => p.IsActive);
            var activeSalesmanCount = await _context.Salesmen.CountAsync(p => p.IsActive);

            // Fetch stock data
            var stockData = await _stockRepository.ExecuteQueryViewAsync("StockRegister");

            var stockViewModelList = stockData?.Select(row => new StockRegisterViewModel
            {
                ProductName = row["ProductName"]?.ToString(),
                SupplierName = row["SupplierName"]?.ToString(),
                WarehouseName = row["WarehouseName"]?.ToString(),
                AvailableStock = row["AvailableStock"]?.ToString(),
                UnitPrice = row["UnitPrice"]?.ToString(),
                Amount = row["Amount"]?.ToString()
            }).ToList() ?? new List<StockRegisterViewModel>();

            // Pass data to the view
            ViewBag.ActiveProductCount = activeProductCount;
            ViewBag.ActiveCustomerCount = activeCustomerCount;
            ViewBag.ActiveSalesmanCount = activeSalesmanCount;
            ViewBag.StockViewModelList = stockViewModelList;

            // Weekly Sales Summary
            var weeklysalessummary = await GetWeeklySalesData();
            ViewBag.weeklysalessummary = weeklysalessummary;

            // Add Monthly Sales Data
            var monthlySalesData = await GetMonthlySalesData();
            ViewBag.MonthlySalesData = monthlySalesData;

            return View();
        }

        private async Task<List<WeeklySalesComparison>> GetWeeklySalesData()
        {
            var salesData = new List<WeeklySalesComparison>();

            using (var command = _context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = @"
        DECLARE @CurrentDate DATE = GETDATE();
        DECLARE @CurrentWeekStart DATE = DATEADD(DAY, 1 - DATEPART(WEEKDAY, @CurrentDate), @CurrentDate);
        DECLARE @CurrentWeekEnd DATE = DATEADD(DAY, 6, @CurrentWeekStart);
        DECLARE @PreviousWeekStart DATE = DATEADD(WEEK, -1, @CurrentWeekStart);
        DECLARE @PreviousWeekEnd DATE = DATEADD(WEEK, -1, @CurrentWeekEnd);

        WITH AllDays AS (
            SELECT 0 AS DayOffset UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 
            UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6
        )
        SELECT 
            DayOffset,
            COALESCE(SUM(CASE WHEN so.OrderDate BETWEEN @CurrentWeekStart AND @CurrentWeekEnd 
                         THEN so.TotalAmount END), 0) AS CurrentWeekSales,
            COALESCE(SUM(CASE WHEN so.OrderDate BETWEEN @PreviousWeekStart AND @PreviousWeekEnd 
                         THEN so.TotalAmount END), 0) AS PreviousWeekSales
        FROM AllDays
        LEFT JOIN SalesOrders so ON DATEPART(WEEKDAY, so.OrderDate) = DayOffset + 1
            AND (so.OrderDate BETWEEN @PreviousWeekStart AND @CurrentWeekEnd)
        GROUP BY DayOffset
        ORDER BY DayOffset;";

                await _context.Database.OpenConnectionAsync();
                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    salesData.Add(new WeeklySalesComparison
                    {
                        DayOfWeek = reader.GetInt32(0),
                        CurrentWeekSales = reader.GetDecimal(1),
                        PreviousWeekSales = reader.GetDecimal(2)
                    });
                }
            }
            return salesData;
        }

        private async Task<List<MonthlySalesData>> GetMonthlySalesData()
        {
            var monthlySales = new List<MonthlySalesData>();

            using (var command = _context.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = @"
                WITH Months AS (
                SELECT 1 AS MonthNumber, 'January' AS MonthName UNION ALL
                SELECT 2, 'February' UNION ALL
                SELECT 3, 'March' UNION ALL
                SELECT 4, 'April' UNION ALL
                SELECT 5, 'May' UNION ALL
                SELECT 6, 'June' UNION ALL
                SELECT 7, 'July' UNION ALL
                SELECT 8, 'August' UNION ALL
                SELECT 9, 'September' UNION ALL
                SELECT 10, 'October' UNION ALL
                SELECT 11, 'November' UNION ALL
                SELECT 12, 'December'
                )

                SELECT 
                m.MonthNumber,
                m.MonthName,
                COALESCE(SUM(CASE WHEN YEAR(so.OrderDate) = YEAR(GETDATE()) THEN so.TotalAmount ELSE 0 END), 0) AS CurrentYearTotal,
                COALESCE(SUM(CASE WHEN YEAR(so.OrderDate) = YEAR(GETDATE()) - 1 THEN so.TotalAmount ELSE 0 END), 0) AS PreviousYearTotal
                FROM Months m
                LEFT JOIN SalesOrders so ON m.MonthNumber = MONTH(so.OrderDate) AND so.IsActive = 1
                WHERE YEAR(so.OrderDate) IN (YEAR(GETDATE()), YEAR(GETDATE()) - 1) OR so.OrderDate IS NULL
                GROUP BY m.MonthNumber, m.MonthName
                ORDER BY m.MonthNumber;
                    
                ";

                await _context.Database.OpenConnectionAsync();
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    monthlySales.Add(new MonthlySalesData
                    {
                        MonthNumber = reader.GetInt32(0),
                        MonthName = reader.GetString(1),
                        CurrentYearTotal = reader.GetDecimal(2),
                        PreviousYearTotal = reader.GetDecimal(3)
                    });
                }
            }
            return monthlySales;
        }


    }
}
