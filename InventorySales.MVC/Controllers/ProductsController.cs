using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(IProductRepository productRepository, ILogger<ProductsController> logger)
        {
            _productRepository = productRepository;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAllAsync();
            return View(products);
        }

        public async Task<IActionResult> CreateOrUpdate(int? id)
        {
            var productViewModel = new ProductViewModel
            {
                Categories = await _productRepository.GetCategoriesAsync(),
                Brands = await _productRepository.GetBrandsAsync(),
                Units = await _productRepository.GetUnitsAsync(),
            };

            if (id.HasValue)
            {
                var product = _productRepository.FindById(id.Value);
                if (product == null)
                {
                    return NotFound();
                }
                productViewModel.Product = product;
            }
            else
            {
                productViewModel.Product = new Product(); // Initialize Product if id is not provided
            }

            return View(productViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrUpdate(ProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await _productRepository.GetCategoriesAsync();
                model.Brands = await _productRepository.GetBrandsAsync();
                model.Units = await _productRepository.GetUnitsAsync();
                return View(model);
            }

            try
            {
                if (model.Product.Id == 0)
                {
                    _productRepository.Create(model.Product);
                }
                else
                {
                    _productRepository.Update(model.Product);
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while saving the product");
                ModelState.AddModelError("", "An error occurred while saving the product.");
                model.Categories = await _productRepository.GetCategoriesAsync();
                model.Brands = await _productRepository.GetBrandsAsync();
                model.Units = await _productRepository.GetUnitsAsync();
                return View(model);
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                var product = _productRepository.FindById(id);
                if (product == null)
                {
                    return NotFound();
                }

                _productRepository.Delete(product);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting the product");
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
