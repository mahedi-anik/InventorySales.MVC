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
            try
            {
                if (viewModel.BillTransaction.Id == 0)
                {
                    // Creating a new Sales Order
                    viewModel.BillTransaction.BillNo = await _billTransactionRepository.GetNextBillNoAsync();
                    viewModel.BillTransaction.CreatedBy = currentUserName;
                    viewModel.BillTransaction.CreatedDate = DateTime.UtcNow;
                    _context.BillTransactions.Add(viewModel.BillTransaction);

                    // Save changes to get the newly generated Id
                    await _context.SaveChangesAsync();
                    TempData["AlertMessage"] = "Bill Transaction created successfully";
                    _logger.LogInformation("Bill Transaction successfully by {CreatedBy}", viewModel.BillTransaction.BillNo, currentUserName);

                }
                else
                {
                    viewModel.BillTransaction.ModifiedBy = currentUserName;
                    viewModel.BillTransaction.ModifiedDate = DateTime.UtcNow;
                    _billTransactionRepository.Update(viewModel.BillTransaction);
                    TempData["AlertMessage"] = "Bill Transaction updated successfully";
                    _logger.LogInformation("Bill Transaction {Name} updated successfully by {ModifiedBy}", viewModel.BillTransaction.BillNo, currentUserName);


                }
                // Save changes to the database
                await _context.SaveChangesAsync();

                // Redirect to the index page or other appropriate page
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Log the error
                _logger.LogError(ex, "An error occurred while creating or updating the sales order.");
                // Return view with error
                await PopulateDropdowns(viewModel);
                ModelState.AddModelError("", "An error occurred while processing your request.");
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
