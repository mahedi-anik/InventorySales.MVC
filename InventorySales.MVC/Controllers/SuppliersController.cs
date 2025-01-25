using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class SuppliersController : Controller
    {
        #region Fields
        private readonly ISupplierRepository _repository;
        private readonly ILogger<SuppliersController> _logger;

        #endregion

        #region Ctor

        public SuppliersController(ISupplierRepository repository, ILogger<SuppliersController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        #endregion

        #region Methods
        // GET: Suppliers
        public IActionResult Index()
        {
            var suppliers = _repository.GetAll().ToList();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Suppliers.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Suppliers.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Suppliers.Edit");

            return View(suppliers);
        }

        // GET: Suppliers/CreateOrUpdate/5
        public IActionResult CreateOrUpdate(int? id)
        {
            if (id == null)
            {
                return View(new Supplier());
            }

            var supplier = _repository.FindById(id.Value);
            if (supplier == null)
            {
                _logger.LogError("Supplier with ID not found", id);
                return NotFound();
            }
            return View(supplier);
        }

        // POST: Suppliers/CreateOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateOrUpdate(Supplier model)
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
                        TempData["AlertMessage"] = "Supplier created successfully";
                        _logger.LogInformation("Supplier created successfully by {CreatedBy}", model.SupplierName, createdBy);
                    }
                    else
                    {
                        // Set ModifiedBy and ModifiedDate for existing entries
                        model.ModifiedBy = createdBy;
                        model.ModifiedDate = currentDateTime;

                        _repository.Update(model);
                        TempData["AlertMessage"] = "Supplier updated successfully";
                        _logger.LogInformation("Supplier {Name} updated successfully by {ModifiedBy}", model.SupplierName, createdBy);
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

        // GET: Suppliers/Delete/5
        public IActionResult Delete(int id)
        {
            var category = _repository.FindById(id);
            if (category == null)
            {
                _logger.LogError("Suppliers with ID {Id} not found", id);
                return NotFound();
            }
            return View(category);
        }

        // POST: Suppliers/Delete/5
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
                    _logger.LogInformation("Supplier with ID {Id} deleted successfully", id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while deleting the Supplier with ID {Id}", id);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> GetSuppliers()
        {
            try
            {
                var categories = await _repository.GetAllAsync();
                return Json(new { data = categories });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching Suppliers for DataTable.");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<JsonResult> CheckSupplierEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return Json(false);
            }

            var exists = await _repository.SupplierEmailExistsAsync(email);
            return Json(!exists);
        }
        [HttpPost]
        public async Task<JsonResult> CheckSupplierMobileNo(string mobileNo)
        {
            if (string.IsNullOrEmpty(mobileNo))
            {
                return Json(false);
            }

            var exists = await _repository.SupplierMovileNoExistsAsync(mobileNo);
            return Json(!exists);
        }


        #endregion
    }
}
