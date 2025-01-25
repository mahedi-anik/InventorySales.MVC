using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class UnitOfMeasurementsController : Controller
    {
        #region Fields
        private readonly IUnitOfMeasurementRepository _repository;
        private readonly ILogger<UnitOfMeasurementsController> _logger;

        #endregion

        #region Ctor
        public UnitOfMeasurementsController(IUnitOfMeasurementRepository repository, ILogger<UnitOfMeasurementsController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        #endregion

        #region Methods

        // GET: UnitOfMeasurements
        public IActionResult Index()
        {
            var unitOfMeasurements = _repository.GetAll().ToList();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.UnitOfMeasurements.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.UnitOfMeasurements.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.UnitOfMeasurements.Edit");

            return View(unitOfMeasurements);
        }

        // GET: UnitOfMeasurements/CreateOrUpdate/5
        public IActionResult CreateOrUpdate(int? id)
        {
            if (id == null)
            {
                return View(new UnitOfMeasurement());
            }

            var unitOfMeasurements = _repository.FindById(id.Value);
            if (unitOfMeasurements == null)
            {
                _logger.LogError("UnitOfMeasurements with ID {Id} not found", id);
                return NotFound();
            }
            return View(unitOfMeasurements);
        }

        // POST: UnitOfMeasurements/CreateOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateOrUpdate(UnitOfMeasurement model)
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
                        TempData["AlertMessage"] = "UnitOfMeasurement created successfully";
                        _logger.LogInformation("UnitOfMeasurement created successfully by {CreatedBy}", model.Id, createdBy);
                    }
                    else
                    {
                        // Set ModifiedBy and ModifiedDate for existing entries
                        model.ModifiedBy = createdBy;
                        model.ModifiedDate = currentDateTime;

                        _repository.Update(model);
                        TempData["AlertMessage"] = "UnitOfMeasurement updated successfully";
                        _logger.LogInformation("UnitOfMeasurement updated successfully by {ModifiedBy}", model.Id, createdBy);
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while saving the UnitOfMeasurement");
                }
            }

            return View(model);
        }

        // GET: UnitOfMeasurements/Delete/5
        public IActionResult Delete(int id)
        {
            var unitOfMeasurements = _repository.FindById(id);
            if (unitOfMeasurements == null)
            {
                _logger.LogError("UnitOfMeasurements with ID not found", id);
                return NotFound();
            }
            return View(unitOfMeasurements);
        }

        // POST: UnitOfMeasurements/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var unitOfMeasurements = _repository.FindById(id);
            if (unitOfMeasurements != null)
            {
                try
                {
                    _repository.Delete(unitOfMeasurements);
                    TempData["AlertMessage"] = "UnitOfMeasurement deleted successfully";
                    _logger.LogInformation("UnitOfMeasurements with ID deleted successfully", id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while deleting the UnitOfMeasurements with ID {Id}", id);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> GetUnitOfMeasurements()
        {
            try
            {
                var unitOfMeasurements = await _repository.GetAllAsync();
                return Json(new { data = unitOfMeasurements });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching UnitOfMeasurements for DataTable.");
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpPost]
        public async Task<JsonResult> CheckMeasurementName(string measurementName)
        {
            if (string.IsNullOrEmpty(measurementName))
            {
                return Json(false);
            }

            var exists = await _repository.MeasurementNameExistsAsync(measurementName);
            return Json(!exists);
        }

        #endregion


    }
}
