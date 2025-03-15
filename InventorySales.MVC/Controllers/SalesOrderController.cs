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
    public class SalesOrderController : Controller
    {
        #region Fields
        private readonly ISalesOrderRepository _salesOrderRepository;
        private readonly ISalesOrderDetailsRepository _salesOrderDetailsRepository;
        private readonly IBillTransactionRepository _billTransactionRepository;
        private readonly IDropdownRepository _dropdownRepository;
        private readonly ILogger<SalesOrderController> _logger;
        private readonly DatabaseContext _context;

        #endregion

        #region Ctor
        public SalesOrderController(
            ISalesOrderRepository salesOrderRepository,
            ISalesOrderDetailsRepository salesOrderDetailsRepository,
            IBillTransactionRepository billTransactionRepository,
        IDropdownRepository dropdownRepository,
            ILogger<SalesOrderController> logger,
            DatabaseContext context
            )
        {
            _salesOrderRepository = salesOrderRepository;
            _salesOrderDetailsRepository = salesOrderDetailsRepository;
            _billTransactionRepository = billTransactionRepository;
            _dropdownRepository = dropdownRepository;
            _logger = logger;
            _context = context;
        }

        #endregion

        #region Methods

        // GET: /SalesOrder/
        public async Task<IActionResult> Index()
        {
            var salesOrders = await _salesOrderRepository.GetAllWithRelatedDataAsync();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.SalesOrders.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.SalesOrders.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.SalesOrders.Edit");

            return View(salesOrders);
        }

        // GET: SalesOrder/CreateOrUpdate/{id?}
        public async Task<IActionResult> CreateOrUpdate(int? id)
        {
            var viewmodel = new SalesOrderViewModel
            {
                Customers = await _dropdownRepository.GetCustomersAsync(),
                Salesmen = await _dropdownRepository.GetSalesmenAsync(),
                PaymentTypes = await _dropdownRepository.GetPaymentTypesAsync(),
                Products = await _dropdownRepository.GetProductsAsync()
            };

            if (id.HasValue)
            {
                var salesOrder = await _salesOrderRepository.FindByIdAsync(id.Value);
                if (salesOrder == null)
                {
                    return NotFound();
                }

                viewmodel.SalesOrder = salesOrder;
                viewmodel.SalesOrderDetails = await _salesOrderDetailsRepository.GetAllAsync(p => p.SalesOrderId == id.Value);
                viewmodel.BillTransaction = (await _billTransactionRepository.GetAllAsync(bt => bt.InvoiceNo == salesOrder.InvoiceNo)).FirstOrDefault();
            }
            else
            {
                viewmodel.SalesOrder = new SalesOrder();
                viewmodel.SalesOrderDetails = new List<SalesOrderDetail>();
            }

            return View(viewmodel);
        }

        // POST: /SalesOrder/CreateOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrUpdate(SalesOrderViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(viewModel);
                return View(viewModel);
            }
            var currentUserName = User.Identity.Name;
            try
            {
                if (viewModel.SalesOrder.Id == 0)
                {
                    // Creating a new Sales Order
                    viewModel.SalesOrder.InvoiceNo = await _salesOrderRepository.GetNextInvoiceNoAsync();
                    viewModel.SalesOrder.CreatedBy = currentUserName;
                    viewModel.SalesOrder.CreatedDate = DateTime.UtcNow;
                    _context.SalesOrders.Add(viewModel.SalesOrder);

                    // Save changes to get the newly generated Id
                    await _context.SaveChangesAsync();

                    // Set the SalesOrderDetails SalesOrderId to the newly created SalesOrder Id
                    foreach (var detail in viewModel.SalesOrderDetails)
                    {
                        detail.SalesOrderId = viewModel.SalesOrder.Id;
                        detail.CreatedBy = currentUserName;
                        detail.CreatedDate = DateTime.UtcNow;
                        _context.SalesOrderDetails.Add(detail);
                    }
                    // Handle BillTransaction creation
                    await CreateOrUpdateBillTransaction(viewModel.BillTransaction, viewModel.SalesOrder, currentUserName);

                }
                else
                {
                    // Updating an existing Sales Order
                    var existingOrder = await _context.SalesOrders.Include(p => p.SalesOrderDetails)
                        .FirstOrDefaultAsync(p => p.Id == viewModel.SalesOrder.Id);

                    if (existingOrder == null)
                    {
                        return NotFound();
                    }

                    // Preserve CreatedBy and CreatedDate
                    viewModel.SalesOrder.CreatedBy = existingOrder.CreatedBy;
                    viewModel.SalesOrder.CreatedDate = existingOrder.CreatedDate;

                    // Update the ModifiedBy and ModifiedDate fields
                    viewModel.SalesOrder.ModifiedBy = currentUserName;
                    viewModel.SalesOrder.ModifiedDate = DateTime.UtcNow;
                    _context.Entry(existingOrder).CurrentValues.SetValues(viewModel.SalesOrder);

                    // Remove existing details that are not in the updated list
                    var existingDetailsIds = existingOrder.SalesOrderDetails.Select(d => d.Id).ToHashSet();
                    var updatedDetailsIds = viewModel.SalesOrderDetails.Select(d => d.Id).ToHashSet();

                    // Remove details that are no longer in the updated list
                    foreach (var detail in existingOrder.SalesOrderDetails.Where(d => !updatedDetailsIds.Contains(d.Id)).ToList())
                    {
                        _context.SalesOrderDetails.Remove(detail);
                    }

                    // Update existing details and add new ones
                    foreach (var detail in viewModel.SalesOrderDetails)
                    {
                        if (detail.Id == 0)
                        {
                            // New detail
                            detail.SalesOrderId = existingOrder.Id;
                            detail.ModifiedBy = currentUserName;
                            detail.ModifiedDate = DateTime.UtcNow;
                            _context.SalesOrderDetails.Add(detail);
                        }
                        else
                        {
                            // Update existing detail
                            var existingDetail = existingOrder.SalesOrderDetails.FirstOrDefault(d => d.Id == detail.Id);
                            if (existingDetail != null)
                            {
                                _context.Entry(existingDetail).CurrentValues.SetValues(detail);
                            }
                        }
                    }
                    // Handle BillTransaction update
                    await CreateOrUpdateBillTransaction(viewModel.BillTransaction, viewModel.SalesOrder, currentUserName);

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

        // Method to Create or Update BillTransaction
        private async Task CreateOrUpdateBillTransaction(BillTransaction billTransaction, SalesOrder salesOrder, string currentUserName)
        {
            if (billTransaction == null) return;

            // Extract month and year from the salesOrder.OrderDate
            string month = salesOrder.OrderDate.ToString("MMMM");
            string year = salesOrder.OrderDate.Year.ToString();

            // Fetch existing BillTransactions based on InvoiceNo
            var existingBillTransactions = await _billTransactionRepository.FindByInvoiceNoAsync(salesOrder.InvoiceNo);

            if (existingBillTransactions.Count == 0)
            {
                // Create a new BillTransaction
                billTransaction.BillNo = await _billTransactionRepository.GetNextBillNoAsync();
                billTransaction.InvoiceNo = salesOrder.InvoiceNo;
                billTransaction.CustomerId = salesOrder.CustomerId;
                billTransaction.Date = salesOrder.OrderDate;
                billTransaction.PaymentTypeId = salesOrder.PaymentTypeId;
                billTransaction.Month = month;
                billTransaction.Year = year;
                billTransaction.BillAmount = billTransaction.BillAmount;
                billTransaction.Remarks = "Cash Sales";
                billTransaction.CreatedBy = currentUserName;
                billTransaction.CreatedDate = DateTime.UtcNow;
                _context.BillTransactions.Add(billTransaction);
            }
            else
            {
                // Update existing BillTransaction
                var existingBillTransaction = existingBillTransactions.First(); // Assuming you want to update the first match
                existingBillTransaction.CustomerId = salesOrder.CustomerId;
                existingBillTransaction.Date = salesOrder.OrderDate;
                existingBillTransaction.PaymentTypeId = salesOrder.PaymentTypeId;
                existingBillTransaction.Month = month;
                existingBillTransaction.Year = year;
                existingBillTransaction.BillAmount = billTransaction.BillAmount;
                existingBillTransaction.ModifiedBy = currentUserName;
                existingBillTransaction.ModifiedDate = DateTime.UtcNow;

                _context.Entry(existingBillTransaction).CurrentValues.SetValues(existingBillTransaction);
            }

            // Save changes to the database
            await _context.SaveChangesAsync();
        }

        private async Task PopulateDropdowns(SalesOrderViewModel viewModel)
        {
            viewModel.Customers = await _dropdownRepository.GetCustomersAsync();
            viewModel.Salesmen = await _dropdownRepository.GetSalesmenAsync();
            viewModel.PaymentTypes = await _dropdownRepository.GetPaymentTypesAsync();
            viewModel.Products = await _dropdownRepository.GetProductsAsync();
        }


        [HttpGet]
        public async Task<IActionResult> GetAvailableStock(int productId)
        {
            try
            {
                var stock = await _salesOrderDetailsRepository.GetAvailableStocksAsync(productId);
                return Json(new { success = true, stock });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching available stock.");
                return StatusCode(500, "Internal server error");
            }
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

        [HttpGet]
        public IActionResult GetSellingPrice(int productId)
        {
            var product = _context.Products.AsNoTracking().FirstOrDefault(p => p.Id == productId);
            if (product != null)
            {
                return Json(new { sellingPrice = product.SellingPrice });
            }

            return Json(new { sellingPrice = 0 });
        }

        [HttpGet]
        public async Task<IActionResult> SearchByInvoiceNo(string invoiceNo)
        {
            if (string.IsNullOrWhiteSpace(invoiceNo))
            {
                return Json(new { success = false, message = "Invoice number cannot be empty." });
            }

            try
            {
                // Find the Sales Order by InvoiceNo
                var salesOrder = await _salesOrderRepository.FindByInvoiceNoAsync(invoiceNo);
                if (salesOrder == null)
                {
                    return Json(new { success = false, message = "Sales order not found for the provided invoice number." });
                }

                // Get related data
                var salesOrderDetails = await _salesOrderDetailsRepository.FindByInvoiceNoAsync(invoiceNo);
                var billTransaction = (await _billTransactionRepository.GetAllAsync(bt => bt.InvoiceNo == invoiceNo)).FirstOrDefault();

                // Return data to the front-end
                return Json(new
                {
                    success = true,
                    salesOrder,
                    salesOrderDetails,
                    billTransaction
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while searching for a sales order by InvoiceNo.");
                return Json(new { success = false, message = "An error occurred while processing your request." });
            }
        }





        #endregion



    }
}
