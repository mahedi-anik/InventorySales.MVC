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




    }
}
