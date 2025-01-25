using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class CustomerZoneAreaController : Controller
    {
        #region Fields
        private readonly ICustomerZoneAreaRepository _repository;
        private readonly ILogger<CustomerZoneAreaController> _logger;

        #endregion

        #region Ctor

        public CustomerZoneAreaController(ICustomerZoneAreaRepository repository, ILogger<CustomerZoneAreaController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        #endregion

        #region Methods

        // GET: CustomerZoneArea
        public IActionResult Index()
        {
            var customerZoneAreas = _repository.GetAll().ToList();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.CustomerZoneAreas.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.CustomerZoneAreas.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.CustomerZoneAreas.Edit");


            return View(customerZoneAreas);
        }

        // GET: CustomerZoneArea/CreateOrUpdate/5
        public IActionResult CreateOrUpdate(int? id)
        {
            if (id == null)
            {
                return View(new CustomerZoneArea());
            }

            var customerZoneArea = _repository.FindById(id.Value);
            if (customerZoneArea == null)
            {
                _logger.LogError("Customer Zone Area with ID not found", id);
                return NotFound();
            }
            return View(customerZoneArea);
        }

        // POST: CustomerZoneArea/CreateOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateOrUpdate(CustomerZoneArea model)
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
                        TempData["AlertMessage"] = "Customer zone area created successfully";
                        _logger.LogInformation("Cusomter zone area successfully by {CreatedBy}", model.AreaName, createdBy);
                    }
                    else
                    {
                        // Set ModifiedBy and ModifiedDate for existing entries
                        model.ModifiedBy = createdBy;
                        model.ModifiedDate = currentDateTime;

                        _repository.Update(model);
                        TempData["AlertMessage"] = "Customer zone area updated successfully";
                        _logger.LogInformation("Customer Zone Area {Name} updated successfully by {ModifiedBy}", model.AreaName, createdBy);
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while saving the CustomerZoneArea");
                }
            }

            return View(model);
        }

        // GET: CustomerZoneArea/Delete/5
        public IActionResult Delete(int id)
        {
            var customerZoneArea = _repository.FindById(id);
            if (customerZoneArea == null)
            {
                _logger.LogError("CustomerZoneArea with ID {Id} not found", id);
                return NotFound();
            }
            return View(customerZoneArea);
        }

        // POST: CustomerZoneArea/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var customerZoneArea = _repository.FindById(id);
            if (customerZoneArea != null)
            {
                try
                {
                    _repository.Delete(customerZoneArea);
                    _logger.LogInformation("CustomerZoneArea with ID {Id} deleted successfully", id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while deleting the CustomerZoneArea with ID {Id}", id);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> GetCustomerZoneAreas()
        {
            try
            {
                var customerZoneAreas = await _repository.GetAllAsync();
                return Json(new { data = customerZoneAreas });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching customer zone area for DataTable.");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<JsonResult> CheckCustomerZoneArea(string areaName)
        {
            if (string.IsNullOrEmpty(areaName))
            {
                return Json(false);
            }

            var exists = await _repository.CustomerZoneAreaExistsAsync(areaName);
            return Json(!exists);
        }





        #endregion
    }
}
