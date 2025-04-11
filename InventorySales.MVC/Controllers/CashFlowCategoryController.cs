using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static InventorySales.MVC.Models.Enums.Enums;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class CashFlowCategoryController : Controller
    {

        #region Fields
        private readonly ICashFlowCategoryRepository _repository;
        private readonly ILogger<ICashFlowCategoryRepository> _logger;

        #endregion

        #region Ctor

        public CashFlowCategoryController(ICashFlowCategoryRepository repository, ILogger<ICashFlowCategoryRepository> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        #endregion

        #region Methods

        // GET: CashFlowCategory
        public IActionResult Index()
        {
            var cashFlowCategory = _repository.GetAll().ToList();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.CashFlowCategories.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.CashFlowCategories.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.CashFlowCategories.Edit");

            return View(cashFlowCategory);
        }

        // GET: CashFlowCategory/CreateOrUpdate/5
        public IActionResult CreateOrUpdate(int? id)
        {
            if (id == null)
            {
                return View(new CashFlowCategory());
            }

            var cashFlowCategory = _repository.FindById(id.Value);
            if (cashFlowCategory == null)
            {
                _logger.LogError("CashFlowCategory with ID not found", id);
                return NotFound();
            }
            return View(cashFlowCategory);
        }

        // POST: CashFlowCategory/CreateOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateOrUpdate(CashFlowCategory model)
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
                        TempData["AlertMessage"] = "CashFlowCategory created successfully";
                        _logger.LogInformation("CashFlowCategory successfully by {CreatedBy}", model.CashFlowCategoryName, createdBy);
                    }
                    else
                    {
                        // Set ModifiedBy and ModifiedDate for existing entries
                        model.ModifiedBy = createdBy;
                        model.ModifiedDate = currentDateTime;

                        _repository.Update(model);
                        TempData["AlertMessage"] = "CashFlowCategory updated successfully";
                        _logger.LogInformation("CashFlowCategory {Name} updated successfully by {ModifiedBy}", model.CashFlowCategoryName, createdBy);
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while saving the CashFlowCategory");
                }
            }

            return View(model);
        }

        // GET: CashFlowCategory/Delete/5
        public IActionResult Delete(int id)
        {
            var cashFlowCategory = _repository.FindById(id);
            if (cashFlowCategory == null)
            {
                _logger.LogError("CashFlowCategory with ID {Id} not found", id);
                return NotFound();
            }
            return View(cashFlowCategory);
        }

        // POST: CashFlowCategory/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var cashFlowCategory = _repository.FindById(id);
            if (cashFlowCategory != null)
            {
                try
                {
                    _repository.Delete(cashFlowCategory);
                    _logger.LogInformation("CashFlowCategory with ID {Id} deleted successfully", id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while deleting the CashFlowCategory with ID {Id}", id);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> GetCashFlowCategories()
        {
            try
            {
                var cashFlowCategories = await _repository.GetAllAsync();
                return Json(new { data = cashFlowCategories });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching CashFlowCategories for DataTable.");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<JsonResult> CheckCashFlowCategory(string cashFlowCategoryName, CashFlowType type)
        {
            if (string.IsNullOrEmpty(cashFlowCategoryName))
            {
                return Json(false);
            }

            var exists = await _repository.CashFlowCategoryExistsAsync(cashFlowCategoryName,type);
            return Json(!exists);
        }





        #endregion
    }
}
