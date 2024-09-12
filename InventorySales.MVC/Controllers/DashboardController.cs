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

            return View();
        }
    }
}
