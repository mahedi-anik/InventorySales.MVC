using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Repositories.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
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

            if (result == null || !result.Any())
            {
                return View(new List<StockRegisterViewModel>()); 
            }

            // Map the result to a list of StockRegisterViewModel
            var viewModelList = result.Select(row => new StockRegisterViewModel
            {
                WarehouseName = row["WarehouseName"]?.ToString(),
                ProductName = row["ProductName"]?.ToString(),
                SupplierName = row["SupplierName"]?.ToString(),
                // Add other properties as needed
            }).ToList();

            return View(viewModelList);
        }
    }
}
