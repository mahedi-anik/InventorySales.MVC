using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Repositories.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class StockRegisterController : Controller
    {
        private readonly IBaseRepository<StockRegisterViewModel> _stockRepository;

        public StockRegisterController(IBaseRepository<StockRegisterViewModel> stockRepository)
        {
            _stockRepository = stockRepository;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _stockRepository.ExecuteQueryViewAsync("StockRegister");

            // Check if the current user has permission
            ViewBag.StockRegisterReport = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.StockRegisterReport");

            if (result == null || !result.Any())
            {
                return View(new List<StockRegisterViewModel>());
            }

            // Map the result to a list of StockRegisterViewModel
            var viewModelList = result.Select(row => new StockRegisterViewModel
            {
                CategoryName = row["CategoryName"]?.ToString(),
                ProductName = row["ProductName"]?.ToString(),
                SupplierName = row["SupplierName"]?.ToString(),
                WarehouseName = row["WarehouseName"]?.ToString(),
                AvailableStock = row["AvailableStock"]?.ToString(),
                UnitPrice = row["UnitPrice"]?.ToString(),
                Amount = row["Amount"]?.ToString()

            }).ToList();

            return View(viewModelList);
        }
    }
}
