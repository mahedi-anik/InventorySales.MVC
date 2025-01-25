using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class ExpenseController : Controller
    {
        #region Fields
        private readonly IExpenseRepository _repository;
        private readonly IDropdownRepository _dropdownRepository;
        private readonly ILogger<ExpenseController> _logger;

        #endregion

        #region Ctor

        public ExpenseController(IExpenseRepository repository, ILogger<ExpenseController> logger, IDropdownRepository dropdownRepository = null)
        {
            _repository = repository;
            _logger = logger;
            _dropdownRepository = dropdownRepository;
        }

        #endregion

        #region Methods
        public async Task<IActionResult> Index()
        {
            var expenses = await _repository.GetAllWithRelatedDataAsync();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Expenses.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Expenses.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Expenses.Edit");


            return View(expenses);
        }

        // GET: CreateOrUpdate
        public async Task<IActionResult> CreateOrUpdate(int? id)
        {
            var expenseViewModel = new ExpenseViewModel
            {
                PaymentTypes = await _dropdownRepository.GetPaymentTypesAsync(),
                ExpenseTypes = await _dropdownRepository.GetExpenseTypesAsync(),
                ExpenseHeads = await _dropdownRepository.GetExpenseHeadsAsync(),
            };

            if (id.HasValue)
            {
                var expense = _repository.FindById(id.Value);
                if (expense == null)
                {
                    return NotFound();
                }
                expenseViewModel.Expense = expense;
            }
            else
            {
                expenseViewModel.Expense = new Expense();
            }

            return View(expenseViewModel);
        }

        // POST: CreateOrUpdate
        [HttpPost]
        public async Task<IActionResult> CreateOrUpdate(ExpenseViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.PaymentTypes = await _dropdownRepository.GetPaymentTypesAsync();
                model.ExpenseTypes = await _dropdownRepository.GetExpenseTypesAsync();
                model.ExpenseHeads = await _dropdownRepository.GetExpenseHeadsAsync();
                return View(model);
            }

            try
            {
                var createdBy = User.Identity.Name;
                var currentDateTime = DateTime.UtcNow;

                if (model.Expense.Id == 0)
                {
                    model.Expense.CreatedBy = createdBy;
                    model.Expense.CreatedDate = currentDateTime;
                    _repository.Create(model.Expense);
                    TempData["AlertMessage"] = "Expense created successfully";
                    _logger.LogInformation("Expense created successfully by {CreatedBy}", model.Expense.ExpenseAmount, createdBy);
                }
                else
                {
                    model.Expense.ModifiedBy = createdBy;
                    model.Expense.ModifiedDate = currentDateTime;
                    _repository.Update(model.Expense);
                    TempData["AlertMessage"] = "Expense Updated successfully";
                    _logger.LogInformation("Expense updated successfully by {CreatedBy}", model.Expense.ExpenseAmount, createdBy);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while saving the Expense");
                ModelState.AddModelError("", "An error occurred while saving the Expense.");
                model.PaymentTypes = await _dropdownRepository.GetPaymentTypesAsync();
                model.ExpenseTypes = await _dropdownRepository.GetExpenseTypesAsync();
                model.ExpenseHeads = await _dropdownRepository.GetExpenseHeadsAsync();
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetExpenseHeadsByType(int expenseTypeId)
        {
            try
            {
                var expenseHeads = await _dropdownRepository.GetExpenseHeadsByExpenseTypeAsync(expenseTypeId);
                return Json(expenseHeads);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching expense heads");
                return StatusCode(500, "Internal server error");
            }
        }




        #endregion
    }
}
