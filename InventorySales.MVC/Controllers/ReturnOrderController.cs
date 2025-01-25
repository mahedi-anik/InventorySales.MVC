using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Permissions;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class ReturnOrderController : Controller
    {
        #region Fields
        private readonly IReturnOrderRepository _returnOrderRepository;
        private readonly IReturnOrderDetailRepository _returnOrderDetailsRepository;
        private readonly IRefundRepository _refundRepository;
        private readonly IDropdownRepository _dropdownRepository;
        private readonly ILogger<ReturnOrderController> _logger;
        private readonly DatabaseContext _context;
        private readonly ICustomerRepository _customerRepository;

        #endregion

        #region Ctor
        public ReturnOrderController(
            IReturnOrderRepository returnOrderRepository,
            IReturnOrderDetailRepository returnOrderDetailsRepository,
            IRefundRepository refundRepository,
            IBillTransactionRepository billTransactionRepository,
            IDropdownRepository dropdownRepository,
            ILogger<ReturnOrderController> logger,
            DatabaseContext context,
            ICustomerRepository customerRepository
            )
        {
            _returnOrderRepository = returnOrderRepository;
            _returnOrderDetailsRepository = returnOrderDetailsRepository;
            _refundRepository = refundRepository;
            _dropdownRepository = dropdownRepository;
            _logger = logger;
            _context = context;
            _customerRepository = customerRepository;
        }

        #endregion

        #region Methods

        // GET: /ReturnOrder/
        public async Task<IActionResult> Index()
        {
            var returnOrders = await _returnOrderRepository.GetAllWithRelatedDataAsync();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.ReturnOrders.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.ReturnOrders.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.ReturnOrders.Edit");

            return View(returnOrders);
        }

        // GET: ReturnOrder/CreateOrUpdate/{id?}
        public async Task<IActionResult> CreateOrUpdate(int? id)
        {
            var viewmodel = new ReturnOrderViewModel
            {
                Customers = await _dropdownRepository.GetCustomersAsync(),
                PaymentTypes = await _dropdownRepository.GetPaymentTypesAsync(),
                Products = await _dropdownRepository.GetProductsAsync(),
                ReturnProductQualities = await _dropdownRepository.GetReturnProductQualitiesAsync(),
            };

            if (id.HasValue)
            {
                var returnOrder = await _returnOrderRepository.FindByIdAsync(id.Value);
                if (returnOrder == null)
                {
                    return NotFound();
                }

                viewmodel.ReturnOrder = returnOrder;
                viewmodel.ReturnOrderDetails = await _returnOrderDetailsRepository.GetAllAsync(p => p.ReturnOrderId == id.Value);
                viewmodel.Refund = (await _refundRepository.GetAllAsync(bt => bt.ReturnNo == returnOrder.ReturnNo)).FirstOrDefault();
            }
            else
            {
                viewmodel.ReturnOrder = new ReturnOrder();
                viewmodel.ReturnOrderDetails = new List<ReturnOrderDetail>();
            }

            return View(viewmodel);
        }

        // POST: /ReturnOrder/CreateOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrUpdate(ReturnOrderViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(viewModel);
                return View(viewModel);
            }
            var currentUserName = User.Identity.Name;
            try
            {
                
                if (viewModel.ReturnOrder.Id == 0)
                {
                    // Creating a new Return Order
                    viewModel.ReturnOrder.ReturnNo = await _returnOrderRepository.GetNextReturnNoAsync();
                    viewModel.ReturnOrder.CreatedBy = currentUserName;
                    viewModel.ReturnOrder.CreatedDate = DateTime.UtcNow;
                    _context.ReturnOrders.Add(viewModel.ReturnOrder);

                    // Save changes to get the newly generated Id
                    await _context.SaveChangesAsync();

                    // Set the ReturnOrderDetails ReturnOrderId to the newly created ReturnOrder Id
                    foreach (var detail in viewModel.ReturnOrderDetails)
                    {
                        detail.ReturnOrderId = viewModel.ReturnOrder.Id;
                        detail.CreatedBy = currentUserName;
                        detail.CreatedDate = DateTime.UtcNow;
                        _context.ReturnOrderDetails.Add(detail);
                    }
                    // Handle Refund creation
                    await CreateOrUpdateRefund(viewModel.Refund, viewModel.ReturnOrder, currentUserName);

                }
                else
                {
                    // Updating an existing Return Order
                    var existingOrder = await _context.ReturnOrders.Include(p => p.ReturnOrderDetails)
                        .FirstOrDefaultAsync(p => p.Id == viewModel.ReturnOrder.Id);

                    if (existingOrder == null)
                    {
                        return NotFound();
                    }

                    // Preserve CreatedBy and CreatedDate
                    viewModel.ReturnOrder.CreatedBy = existingOrder.CreatedBy;
                    viewModel.ReturnOrder.CreatedDate = existingOrder.CreatedDate;

                    // Update the ModifiedBy and ModifiedDate fields
                    viewModel.ReturnOrder.ModifiedBy = currentUserName;
                    viewModel.ReturnOrder.ModifiedDate = DateTime.UtcNow;
                    _context.Entry(existingOrder).CurrentValues.SetValues(viewModel.ReturnOrder);

                    // Remove existing details that are not in the updated list
                    var existingDetailsIds = existingOrder.ReturnOrderDetails.Select(d => d.Id).ToHashSet();
                    var updatedDetailsIds = viewModel.ReturnOrderDetails.Select(d => d.Id).ToHashSet();

                    // Remove details that are no longer in the updated list
                    foreach (var detail in existingOrder.ReturnOrderDetails.Where(d => !updatedDetailsIds.Contains(d.Id)).ToList())
                    {
                        _context.ReturnOrderDetails.Remove(detail);
                    }

                    // Update existing details and add new ones
                    foreach (var detail in viewModel.ReturnOrderDetails)
                    {
                        if (detail.Id == 0)
                        {
                            // New detail
                            detail.ReturnOrderId = existingOrder.Id;
                            detail.ModifiedBy = currentUserName;
                            detail.ModifiedDate = DateTime.UtcNow;
                            _context.ReturnOrderDetails.Add(detail);
                        }
                        else
                        {
                            // Update existing detail
                            var existingDetail = existingOrder.ReturnOrderDetails.FirstOrDefault(d => d.Id == detail.Id);
                            if (existingDetail != null)
                            {
                                _context.Entry(existingDetail).CurrentValues.SetValues(detail);
                            }
                        }
                    }
                    // Handle BillTransaction update
                    await CreateOrUpdateRefund(viewModel.Refund, viewModel.ReturnOrder, currentUserName);

                }

                // Save changes to the database
                await _context.SaveChangesAsync();

                // Redirect to the index page or other appropriate page
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Log the error
                _logger.LogError(ex, "An error occurred while creating or updating the Return order.");
                // Return view with error
                await PopulateDropdowns(viewModel);
                ModelState.AddModelError("", "An error occurred while processing your request.");
                return View(viewModel);
            }
        }

        // Method to Create or Update Refund
        private async Task CreateOrUpdateRefund(Refund refund, ReturnOrder returnOrder, string currentUserName)
        {
            if (refund == null) return;

            // Fetch existing Refunds based on RefundNo
            var existingRefunds = await _refundRepository.FindByReturnNoAsync(returnOrder.ReturnNo);

            if (existingRefunds.Count == 0)
            {
                // Create a new BillTransaction
                refund.RefundNo = await _refundRepository.GetNextRefundNoAsync();
                refund.ReturnNo = returnOrder.ReturnNo;
                refund.CustomerId = returnOrder.CustomerId;
                refund.PaymentTypeId = returnOrder.PaymentTypeId;
                refund.RefundAmount = returnOrder.TotalRefundAmount;
                refund.RefundDate = returnOrder.ReturnDate;
                refund.Remarks = returnOrder.Remarks;
                refund.CreatedBy = currentUserName;
                refund.CreatedDate = DateTime.UtcNow;
                _context.Refunds.Add(refund);
            }
            else
            {
                // Update existing BillTransaction
                var existingRefund = existingRefunds.First(); // Assuming you want to update the first match
                existingRefund.CustomerId = returnOrder.CustomerId;
                existingRefund.RefundDate = returnOrder.ReturnDate;
                existingRefund.PaymentTypeId = returnOrder.PaymentTypeId;
                existingRefund.Remarks = returnOrder.Remarks;
                existingRefund.RefundAmount = returnOrder.TotalRefundAmount;
                existingRefund.ModifiedBy = currentUserName;
                existingRefund.ModifiedDate = DateTime.UtcNow;

                _context.Entry(existingRefund).CurrentValues.SetValues(existingRefund);
            }

            // Save changes to the database
            await _context.SaveChangesAsync();
        }

        private async Task PopulateDropdowns(ReturnOrderViewModel viewModel)
        {
            viewModel.Customers = await _dropdownRepository.GetCustomersAsync();
            viewModel.PaymentTypes = await _dropdownRepository.GetPaymentTypesAsync();
            viewModel.Products = await _dropdownRepository.GetProductsAsync();
            viewModel.ReturnProductQualities = await _dropdownRepository.GetReturnProductQualitiesAsync();
        }




        #endregion



    }
}
