using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class BillTransactionController : Controller
    {
        #region Fields
        private readonly IBillTransactionRepository _billTransactionRepository;
        private readonly IDropdownRepository _dropdownRepository;
        private readonly DatabaseContext _context;
        private readonly ILogger<BillTransactionController> _logger;
        #endregion

        #region Ctor
        public BillTransactionController(
            IBillTransactionRepository billTransactionRepository,
            ILogger<BillTransactionController> logger,
            IDropdownRepository dropdownRepository,
            DatabaseContext context
        )
        {
            _billTransactionRepository = billTransactionRepository;
            _dropdownRepository = dropdownRepository;
            _logger = logger;
            _context = context;

        }

        #endregion

        #region Methods
        public async Task<IActionResult> Index()
        {
            var billTransaction = await _billTransactionRepository.GetAllWithRelatedDataAsync();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.BillTransactions.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.BillTransactions.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.BillTransactions.Edit");
            ViewBag.BillReceiveReportByBillNo = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.BillReceiveReportByBillNo");

            return View(billTransaction);
        }

        // GET: CreateOrUpdate
        public async Task<IActionResult> CreateOrUpdate(int? id)
        {
            var viewmodel = new BillTransactionViewModel
            {
                Customers = await _dropdownRepository.GetCustomersAsync(),
                PaymentTypes = await _dropdownRepository.GetPaymentTypesAsync(),
            };

            if (id.HasValue)
            {
                var billTransaction = await _billTransactionRepository.FindByIdAsync(id.Value);
                if (billTransaction == null)
                {
                    return NotFound();
                }

                viewmodel.BillTransaction = billTransaction;
            }
            else
            {
                viewmodel.BillTransaction = new BillTransaction();
            }

            return View(viewmodel);
        }

        // POST: /BillTransaction/CreateOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrUpdate(BillTransactionViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(viewModel);
                return View(viewModel);
            }

            var currentUserName = User.Identity.Name;

            // Check if Date has a value
            if (viewModel.BillTransaction.Date.HasValue)
            {
                string month = viewModel.BillTransaction.Date.Value.ToString("MMMM");
                string year = viewModel.BillTransaction.Date.Value.Year.ToString();

                try
                {
                    if (viewModel.BillTransaction.Id == 0)
                    {
                        viewModel.BillTransaction.BillNo = await _billTransactionRepository.GetNextBillNoAsync();
                        viewModel.BillTransaction.Month = month;
                        viewModel.BillTransaction.Year = year;
                        viewModel.BillTransaction.CreatedBy = currentUserName;
                        viewModel.BillTransaction.CreatedDate = DateTime.UtcNow;
                        _context.BillTransactions.Add(viewModel.BillTransaction);

                        await _context.SaveChangesAsync();
                        TempData["AlertMessage"] = "Bill Transaction created successfully";
                        _logger.LogInformation("Bill Transaction created successfully by {CreatedBy}", currentUserName);
                    }
                    else
                    {
                        viewModel.BillTransaction.Month = month;
                        viewModel.BillTransaction.Year = year;
                        viewModel.BillTransaction.ModifiedBy = currentUserName;
                        viewModel.BillTransaction.ModifiedDate = DateTime.UtcNow;
                        _billTransactionRepository.Update(viewModel.BillTransaction);
                        TempData["AlertMessage"] = "Bill Transaction updated successfully";
                        _logger.LogInformation("Bill Transaction {Name} updated successfully by {ModifiedBy}", viewModel.BillTransaction.BillNo, currentUserName);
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


        private async Task PopulateDropdowns(BillTransactionViewModel viewModel)
        {
            viewModel.Customers = await _dropdownRepository.GetCustomersAsync();
            viewModel.PaymentTypes = await _dropdownRepository.GetPaymentTypesAsync();
        }



        [HttpGet]
        public async Task<IActionResult> CustomerDue(int customerId)
        {
            try
            {
                var due = await _billTransactionRepository.CustomerDue(customerId);
                return Json(new { success = true, due });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching customer due.");
                return StatusCode(500, "Internal server error");
            }
        }









        #endregion




    }
}
