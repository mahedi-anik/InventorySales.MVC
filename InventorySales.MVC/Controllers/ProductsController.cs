using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;

namespace InventorySales.MVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductRepository _productRepo;
        private readonly IBaseRepository<ProductBrand> _brandRepo;
        private readonly IBaseRepository<ProductCategory> _categoryRepo;
        private readonly IBaseRepository<UnitOfMeasurement> _unitRepo;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(IProductRepository productRepo, IBaseRepository<ProductBrand> brandRepo,
                                IBaseRepository<ProductCategory> categoryRepo,
                                IBaseRepository<UnitOfMeasurement> unitRepo,
                                ILogger<ProductsController> logger)
        {
            _productRepo = productRepo;
            _brandRepo = brandRepo;
            _categoryRepo = categoryRepo;
            _unitRepo = unitRepo;
            _logger = logger;
        }

        // Index Action
        public async Task<IActionResult> Index()
        {
            try
            {
                var products = await _productRepo.GetAllAsync();
                return View(products);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching products: {ex.Message}");
                return RedirectToAction("Error", "Home");
            }
        }

        // Create or Update GET
        public async Task<IActionResult> CreateOrUpdate(int? id)
        {
            var model = new Product();
            if (id.HasValue && id.Value != 0)
            {
                model = _productRepo.FindById(id.Value);
                if (model == null) return NotFound();
            }

            ViewBag.BrandList = (await _brandRepo.GetAllAsync(x => x.IsActive))
                                .OrderBy(b => b.BarandName)
                                .Select(b => new SelectListItem { Text = b.BarandName, Value = b.Id.ToString() })
                                .ToList();

            ViewBag.CategoryList = (await _categoryRepo.GetAllAsync(x => x.IsActive))
                                .OrderBy(c => c.CategoryName)
                                .Select(c => new SelectListItem { Text = c.CategoryName, Value = c.Id.ToString() })
                                .ToList();

            ViewBag.UnitList = (await _unitRepo.GetAllAsync(x => x.IsActive))
                                .OrderBy(u => u.MeasurementName)
                                .Select(u => new SelectListItem { Text = u.MeasurementName, Value = u.Id.ToString() })
                                .ToList();

            return View(model);
        }

        // Create or Update POST
        [HttpPost]
        public async Task<IActionResult> CreateOrUpdate(Product model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                if (model.Id == 0)
                {
                    _productRepo.Create(model);
                    _logger.LogInformation("Product created successfully.");
                }
                else
                {
                    _productRepo.Update(model);
                    _logger.LogInformation("Product updated successfully.");
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in CreateOrUpdate: {ex.Message}");
                return View(model);
            }
        }

        // Delete Action
        public IActionResult Delete(int id)
        {
            try
            {
                var product = _productRepo.FindById(id);
                if (product == null)
                    return NotFound();

                _productRepo.Delete(product);
                _logger.LogInformation("Product deleted successfully.");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting product: {ex.Message}");
                return RedirectToAction("Error", "Home");
            }
        }
    }
}
