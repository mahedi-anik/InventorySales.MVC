using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class CashFlowController : Controller
    {
        #region Fields
        private readonly ICashFlowRepository _cashFlowRepository;
        private readonly IDropdownRepository _dropdownRepository;
        private readonly DatabaseContext _context;
        private readonly ILogger<CashFlowController> _logger;
        #endregion

        #region Ctor
        public CashFlowController(
            ICashFlowRepository cashFlowRepository,
            ILogger<CashFlowController> logger,
            IDropdownRepository dropdownRepository,
            DatabaseContext context
        )
        {
            _cashFlowRepository = cashFlowRepository;
            _dropdownRepository = dropdownRepository;
            _logger = logger;
            _context = context;

        }

        #endregion

        #region Methods
        public async Task<IActionResult> Index()
        {
            // Get all cash flows with related data
            var cashFlows = await _cashFlowRepository.GetAllWithRelatedDataAsync();

            // Get the CashFlowCategoryId for "Supplier Payments"
            var supplierPaymentsCategoryId = (await _context.CashFlowCategories
                .FirstOrDefaultAsync(c => c.CashFlowCategoryName == "Supplier Payments"))?.Id;

            // Filter out cash flows that belong to "Supplier Payments"
            var filteredCashFlows = cashFlows
                .Where(cf => cf.CashFlowCategoryId != supplierPaymentsCategoryId)
                .ToList();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.CashFlow.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.CashFlow.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.CashFlow.Edit");

            return View(filteredCashFlows);
        }

        // GET: CreateOrUpdate
        public async Task<IActionResult> CreateOrUpdate(int? id)
        {
            var viewmodel = new CashFlowViewModel
            {
                CashFlowCategories = await _dropdownRepository.GetCashFlowCategoriesAsync(),
                PaymentTypes = await _dropdownRepository.GetPaymentTypesAsync(),
            };

            if (id.HasValue)
            {
                var cashFlow = await _cashFlowRepository.FindByIdAsync(id.Value);
                if (cashFlow == null)
                {
                    return NotFound();
                }

                viewmodel.CashFlow = cashFlow;
            }
            else
            {
                viewmodel.CashFlow = new CashFlow();
            }

            return View(viewmodel);
        }

        // POST: /CashFlow/CreateOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrUpdate(CashFlowViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(viewModel);
                return View(viewModel);
            }

            var currentUserName = User.Identity.Name;

            // Check if Date has a value
            if (viewModel.CashFlow.TransactionDate.HasValue )
            {
                try
                {
                    if (viewModel.CashFlow.Id == 0)
                    {
                        viewModel.CashFlow.CreatedBy = currentUserName;
                        viewModel.CashFlow.CreatedDate = DateTime.UtcNow;
                        _context.CashFlows.Add(viewModel.CashFlow);

                        await _context.SaveChangesAsync();
                        TempData["AlertMessage"] = "Transaction created successfully";
                        _logger.LogInformation("Transaction created successfully by {CreatedBy}", currentUserName);
                    }
                    else
                    {
                        viewModel.CashFlow.ModifiedBy = currentUserName;
                        viewModel.CashFlow.ModifiedDate = DateTime.UtcNow;
                        _cashFlowRepository.Update(viewModel.CashFlow);
                        TempData["AlertMessage"] = "Transaction updated successfully";
                        _logger.LogInformation("Transaction {Name} updated successfully by {ModifiedBy}", viewModel.CashFlow.Amount, currentUserName);
                    }
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while creating or updating the bill transaction.");
                    await PopulateDropdowns(viewModel);
                    ModelState.AddModelError("", "An error occurred while processing your request.");
                    return View(viewModel);
                }
            }
            else
            {
                await PopulateDropdowns(viewModel);
                return View(viewModel);
            }
        }


        private async Task PopulateDropdowns(CashFlowViewModel viewModel)
        {
            viewModel.CashFlowCategories = await _dropdownRepository.GetCashFlowCategoriesAsync();
            viewModel.PaymentTypes = await _dropdownRepository.GetPaymentTypesAsync();

        }


        #endregion
    }
}
