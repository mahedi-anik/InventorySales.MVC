using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class ExpenseHeadController : Controller
    {
        #region Fields
        private readonly IExpenseHeadRepository _repository;
        private readonly IDropdownRepository _dropdownRepository;
        private readonly ILogger<ExpenseHeadController> _logger;

        #endregion

        #region Ctor

        public ExpenseHeadController(IExpenseHeadRepository repository, ILogger<ExpenseHeadController> logger, IDropdownRepository dropdownRepository)
        {
            _repository = repository;
            _logger = logger;
            _dropdownRepository = dropdownRepository;
        }

        #endregion

        #region Methods
        public async Task<IActionResult> Index()
        {
            var expenseHeads = await _repository.GetAllWithRelatedDataAsync();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.ExpenseHeads.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.ExpenseHeads.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.ExpenseHeads.Edit");

            return View(expenseHeads);
        }

        // GET: CreateOrUpdate
        public async Task<IActionResult> CreateOrUpdate(int? id)
        {
            var expenseHeadViewModel = new ExpenseHeadViewModel
            {
                ExpenseTypes = await _dropdownRepository.GetExpenseTypesAsync(),
            };

            if (id.HasValue)
            {
                var expenseHead = _repository.FindById(id.Value);
                if (expenseHead == null)
                {
                    return NotFound();
                }
                expenseHeadViewModel.ExpenseHead = expenseHead;
            }
            else
            {
                expenseHeadViewModel.ExpenseHead = new ExpenseHead();
            }

            return View(expenseHeadViewModel);
        }

        // POST: CreateOrUpdate
        [HttpPost]
        public async Task<IActionResult> CreateOrUpdate(ExpenseHeadViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.ExpenseTypes = await _dropdownRepository.GetExpenseTypesAsync();
                return View(model);
            }

            try
            {
                var createdBy = User.Identity.Name;
                var currentDateTime = DateTime.UtcNow;

                if (model.ExpenseHead.Id == 0)
                {
                    model.ExpenseHead.CreatedBy = createdBy;
                    model.ExpenseHead.CreatedDate = currentDateTime;
                    _repository.Create(model.ExpenseHead);
                    TempData["AlertMessage"] = "ExpenseHead created successfully";
                    _logger.LogInformation("ExpenseHead created successfully by {CreatedBy}", model.ExpenseHead.ExpenseHeadName, createdBy);
                }
                else
                {
                    model.ExpenseHead.ModifiedBy = createdBy;
                    model.ExpenseHead.ModifiedDate = currentDateTime;
                    _repository.Update(model.ExpenseHead);
                    TempData["AlertMessage"] = "ExpenseHead Updated successfully";
                    _logger.LogInformation("ExpenseHead created successfully by {CreatedBy}", model.ExpenseHead.ExpenseHeadName, createdBy);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while saving the ExpenseHead");
                ModelState.AddModelError("", "An error occurred while saving the ExpenseHead.");
                model.ExpenseTypes = await _dropdownRepository.GetExpenseTypesAsync();
                return View(model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> CheckExpenseTypeExpenseHead(int expenseTypeId, string expenseHeadName)
        {
            if (string.IsNullOrEmpty(expenseHeadName))
            {
                return Json(false);
            }

            var exists = await _repository.ExpenseHeadExistsAsync(expenseTypeId,expenseHeadName);
            return Json(!exists);
        }





        #endregion
    }
}
