using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class ExpensetypeController : Controller
    {
        #region Fields
        private readonly IExpenseTypeRepository _repository;
        private readonly ILogger<ExpensetypeController> _logger;

        #endregion

        #region Ctor

        public ExpensetypeController(IExpenseTypeRepository repository, ILogger<ExpensetypeController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        #endregion

        #region Methods

        // GET: ExpenseType
        public IActionResult Index()
        {
            var expenseType = _repository.GetAll().ToList();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.ExpenseType.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.ExpenseType.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.ExpenseType.Edit");

            return View(expenseType);
        }

        // GET: ExpenseType/CreateOrUpdate/5
        public IActionResult CreateOrUpdate(int? id)
        {
            if (id == null)
            {
                return View(new ExpenseType());
            }

            var expenseType = _repository.FindById(id.Value);
            if (expenseType == null)
            {
                _logger.LogError("ExpenseType with ID not found", id);
                return NotFound();
            }
            return View(expenseType);
        }

        // POST: ExpenseType/CreateOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateOrUpdate(ExpenseType model)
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
                        TempData["AlertMessage"] = "ExpenseType created successfully";
                        _logger.LogInformation("ExpenseType successfully by {CreatedBy}", model.ExpenseTypeName, createdBy);
                    }
                    else
                    {
                        // Set ModifiedBy and ModifiedDate for existing entries
                        model.ModifiedBy = createdBy;
                        model.ModifiedDate = currentDateTime;

                        _repository.Update(model);
                        TempData["AlertMessage"] = "ExpenseType updated successfully";
                        _logger.LogInformation("ExpenseType {Name} updated successfully by {ModifiedBy}", model.ExpenseTypeName, createdBy);
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while saving the ExpenseType");
                }
            }

            return View(model);
        }

        // GET: ExpenseType/Delete/5
        public IActionResult Delete(int id)
        {
            var expenseType = _repository.FindById(id);
            if (expenseType == null)
            {
                _logger.LogError("ExpenseType with ID {Id} not found", id);
                return NotFound();
            }
            return View(expenseType);
        }

        // POST: ExpenseType/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var expenseType = _repository.FindById(id);
            if (expenseType != null)
            {
                try
                {
                    _repository.Delete(expenseType);
                    _logger.LogInformation("ExpenseType with ID {Id} deleted successfully", id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while deleting the ExpenseType with ID {Id}", id);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> GetExpenseTypes()
        {
            try
            {
                var expenseTypes = await _repository.GetAllAsync();
                return Json(new { data = expenseTypes });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching ExpenseTypes for DataTable.");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<JsonResult> CheckExpenseType(string expenseType)
        {
            if (string.IsNullOrEmpty(expenseType))
            {
                return Json(false);
            }

            var exists = await _repository.ExpenseTypeExistsAsync(expenseType);
            return Json(!exists);
        }





        #endregion
    }
}
