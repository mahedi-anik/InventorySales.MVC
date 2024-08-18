using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    public class ProductCategoryController : Controller
    {
        #region Fields
        private readonly IProductCategoryRepository _repository;
        private readonly ILogger<ProductCategoryController> _logger;
        #endregion

        #region Ctor
        public ProductCategoryController(IProductCategoryRepository repository, ILogger<ProductCategoryController> logger)
        {
            _repository = repository;
            _logger = logger;
        }
        #endregion

        #region Methods

        public async Task<IActionResult> Index()
        {
            var categories = await _repository.GetAllAsync();
            return View(categories);
        }

        public async Task<IActionResult> Details(string id)
        {
            var category = await _repository.GetByIdAsync(id);
            if (category == null)
            {
                _logger.LogWarning($"ProductCategory with ID {id} not found.");
                return NotFound();
            }
            return View(category);
        }

        public async Task<IActionResult> CreateOrEdit(string id = null)
        {
            ProductCategory category = id != null ? await _repository.GetByIdAsync(id) : new ProductCategory();
            if (category == null && id != null)
            {
                _logger.LogWarning($"ProductCategory with ID {id} not found.");
                return NotFound();
            }
            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrEdit(string id, ProductCategory category)
        {
            if (id != category.Id && !string.IsNullOrEmpty(id))
            {
                _logger.LogError("ID mismatch.");
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (string.IsNullOrEmpty(id))
                    {
                        await _repository.AddAsync(category);
                    }
                    else
                    {
                        await _repository.UpdateAsync(category);
                    }
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while saving ProductCategory.");
                    ModelState.AddModelError("", "An error occurred while saving the ProductCategory.");
                }
            }
            return View(category);
        }

        public async Task<IActionResult> Delete(string id)
        {
            var category = await _repository.GetByIdAsync(id);
            if (category == null)
            {
                _logger.LogError($"ProductCategory with ID {id} not found.");
                return NotFound();
            }
            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                await _repository.DeleteAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting ProductCategory.");
                ModelState.AddModelError("", "An error occurred while deleting the ProductCategory.");
            }
            return RedirectToAction(nameof(Delete), new { id });
        }

        [HttpPost]
        public async Task<IActionResult> GetCategories()
        {
            try
            {
                var categories = await _repository.GetAllAsync();
                return Json(new { data = categories });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching product categories for DataTable.");
                return StatusCode(500, "Internal server error");
            }
        }

        #endregion
    }
}
