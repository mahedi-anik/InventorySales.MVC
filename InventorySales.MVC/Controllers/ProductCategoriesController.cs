using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class ProductCategoriesController : Controller
    {
        #region Fields
        private readonly IProductCategoryRepository _repository;
        private readonly ILogger<ProductCategoriesController> _logger;

        #endregion

        #region Ctor

        public ProductCategoriesController(IProductCategoryRepository repository, ILogger<ProductCategoriesController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        #endregion

        #region Methods
        // GET: ProductCategories
        public IActionResult Index()
        {
            var categories = _repository.GetAll().ToList();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.ProductCategories.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.ProductCategories.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.ProductCategories.Edit");

            return View(categories);
        }

        // GET: ProductCategories/CreateOrUpdate/5
        public IActionResult CreateOrUpdate(int? id)
        {
            if (id == null)
            {
                return View(new ProductCategory());
            }

            var category = _repository.FindById(id.Value);
            if (category == null)
            {
                _logger.LogError("ProductCategory with ID not found", id);
                return NotFound();
            }
            return View(category);
        }

        // POST: ProductCategories/CreateOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateOrUpdate(ProductCategory model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var createdBy = User.Identity.Name;
                    var currentDateTime = DateTime.UtcNow;

                    if (model.Id == 0)
                    {
                        // Set CreatedBy and CreatedDate for new entries
                        model.CreatedBy = createdBy;
                        model.CreatedDate = currentDateTime;

                        _repository.Create(model);
                        TempData["AlertMessage"] = "Product Category created successfully";
                        _logger.LogInformation("ProductCategory created successfully by {CreatedBy}", model.CategoryName, createdBy);
                    }
                    else
                    {
                        // Set ModifiedBy and ModifiedDate for existing entries
                        model.ModifiedBy = createdBy;
                        model.ModifiedDate = currentDateTime;

                        _repository.Update(model);
                        TempData["AlertMessage"] = "Product Category updated successfully";
                        _logger.LogInformation("ProductCategory {Name} updated successfully by {ModifiedBy}", model.CategoryName, createdBy);
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while saving the ProductCategory");
                }
            }

            return View(model);
        }

        // GET: ProductCategories/Delete/5
        public IActionResult Delete(int id)
        {
            var category = _repository.FindById(id);
            if (category == null)
            {
                _logger.LogError("ProductCategory with ID {Id} not found", id);
                return NotFound();
            }
            return View(category);
        }

        // POST: ProductCategories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = _repository.FindById(id);
            if (category != null)
            {
                try
                {
                    _repository.Delete(category);
                    _logger.LogInformation("ProductCategory with ID {Id} deleted successfully", id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while deleting the ProductCategory with ID {Id}", id);
                }
            }

            return RedirectToAction(nameof(Index));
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

        [HttpPost]
        public async Task<JsonResult> CheckProductCategoryName(string categoryName)
        {
            if (string.IsNullOrEmpty(categoryName))
            {
                return Json(false);
            }

            var exists = await _repository.ProductCategoryExistsAsync(categoryName);
            return Json(!exists);
        }


        #endregion


    }
}
