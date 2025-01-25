using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class ReturnProductQualityController : Controller
    {
        #region Fields
        private readonly IReturnProductQualityRepository _repository;
        private readonly ILogger<ReturnProductQualityController> _logger;

        #endregion

        #region Ctor

        public ReturnProductQualityController(IReturnProductQualityRepository repository, ILogger<ReturnProductQualityController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        #endregion

        #region Methods

        // GET: ReturnProductQualityController
        public IActionResult Index()
        {
            var returnProductQualities = _repository.GetAll().ToList();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.ReturnProductQualities.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.ReturnProductQualities.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.ReturnProductQualities.Edit");

            return View(returnProductQualities);
        }

        // GET: ReturnProductQuality/CreateOrUpdate/5
        public IActionResult CreateOrUpdate(int? id)
        {
            if (id == null)
            {
                return View(new ReturnProductQuality());
            }

            var returnProductQuality = _repository.FindById(id.Value);
            if (returnProductQuality == null)
            {
                _logger.LogError("Return Product Quality with ID not found", id);
                return NotFound();
            }
            return View(returnProductQuality);
        }

        // POST: ReturnProductQuality/CreateOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateOrUpdate(ReturnProductQuality model)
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
                        TempData["AlertMessage"] = "Return Product Quality created successfully";
                        _logger.LogInformation("Return Product Quality successfully by {CreatedBy}", model.ProductQuality, createdBy);
                    }
                    else
                    {
                        // Set ModifiedBy and ModifiedDate for existing entries
                        model.ModifiedBy = createdBy;
                        model.ModifiedDate = currentDateTime;

                        _repository.Update(model);
                        TempData["AlertMessage"] = "Return Product Quality updated successfully";
                        _logger.LogInformation("Return Product Quality {Name} updated successfully by {ModifiedBy}", model.ProductQuality, createdBy);
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while saving the Return Product Quality");
                }
            }

            return View(model);
        }

        // GET: ReturnProductQuality/Delete/5
        public IActionResult Delete(int id)
        {
            var returnProductQuality = _repository.FindById(id);
            if (returnProductQuality == null)
            {
                _logger.LogError("Return Product Quality with ID {Id} not found", id);
                return NotFound();
            }
            return View(returnProductQuality);
        }

        // POST: ReturnProductQuality/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var returnProductQuality = _repository.FindById(id);
            if (returnProductQuality != null)
            {
                try
                {
                    _repository.Delete(returnProductQuality);
                    _logger.LogInformation("ReturnProductQuality with ID {Id} deleted successfully", id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while deleting the ReturnProductQuality with ID {Id}", id);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> GetReturnProductQualities()
        {
            try
            {
                var returnProductQuality = await _repository.GetAllAsync();
                return Json(new { data = returnProductQuality });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching ReturnProductQuality for DataTable.");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<JsonResult> CheckReturnProductQuality(string returnProductQuality)
        {
            if (string.IsNullOrEmpty(returnProductQuality))
            {
                return Json(false);
            }

            var exists = await _repository.ReturnProductQualityExistsAsync(returnProductQuality);
            return Json(!exists);
        }





        #endregion
    }
}
