using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class CustomerCategoriesController : Controller
    {
        #region Fields
        private readonly ICustomerCategoryRepository _repository;
        private readonly ILogger<CustomerCategoriesController> _logger;

        #endregion

        #region Ctor

        public CustomerCategoriesController(ICustomerCategoryRepository repository, ILogger<CustomerCategoriesController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        #endregion

        #region Methods

        // GET: CustomerCategories
        public IActionResult Index()
        {
            var categories = _repository.GetAll().ToList();

            // Check if the current user has permission
            var canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.CustomerCategories.Create");
            ViewBag.canView = canView;
            var canCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.CustomerCategories.Create");
            ViewBag.CanCreate = canCreate;
            var canEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.CustomerCategories.Edit");
            ViewBag.CanEdit = canEdit;

            return View(categories);
        }

        // GET: CustomerCategories/CreateOrUpdate/5
        public IActionResult CreateOrUpdate(int? id)
        {
            if (id == null)
            {
                return View(new CustomerCategory());
            }

            var category = _repository.FindById(id.Value);
            if (category == null)
            {
                _logger.LogError("CustomerCategory with ID not found", id);
                return NotFound();
            }
            return View(category);
        }

        // POST: CustomerCategories/CreateOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateOrUpdate(CustomerCategory model)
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
                        TempData["AlertMessage"] = "Customer Category created successfully";
                        _logger.LogInformation("Cusomter category created successfully by {CreatedBy}", model.CategoryName, createdBy);
                    }
                    else
                    {
                        // Set ModifiedBy and ModifiedDate for existing entries
                        model.ModifiedBy = createdBy;
                        model.ModifiedDate = currentDateTime;

                        _repository.Update(model);
                        TempData["AlertMessage"] = "Customer Category updated successfully";
                        _logger.LogInformation("CustomerCategory {Name} updated successfully by {ModifiedBy}", model.CategoryName, createdBy);
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while saving the CustomerCategory");
                }
            }

            return View(model);
        }

        // GET: CustomerCategories/Delete/5
        public IActionResult Delete(int id)
        {
            var category = _repository.FindById(id);
            if (category == null)
            {
                _logger.LogError("CustomerCategory with ID {Id} not found", id);
                return NotFound();
            }
            return View(category);
        }

        // POST: CustomerCategories/Delete/5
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
                    _logger.LogInformation("CustomerCategory with ID {Id} deleted successfully", id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while deleting the CustomerCategory with ID {Id}", id);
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
                _logger.LogError(ex, "An error occurred while fetching customer categories for DataTable.");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<JsonResult> CheckCustomerCategoryName(string categoryName)
        {
            if (string.IsNullOrEmpty(categoryName))
            {
                return Json(false);
            }

            var exists = await _repository.CustomerCategoryExistsAsync(categoryName);
            return Json(!exists);
        }




        #endregion



    }
}
