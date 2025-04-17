using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static InventorySales.MVC.Models.Enums.Enums;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class SupplierPaymentController : Controller
    {
        #region Fields
        private readonly ISupplierPaymentRepository _supplierPaymentRepository;
        private readonly IDropdownRepository _dropdownRepository;
        private readonly ILogger<SupplierPaymentController> _logger;
        private readonly DatabaseContext _context;
        private readonly ISupplierRepository _supplierRepository;
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;

        #endregion

        #region Ctor
        public SupplierPaymentController(
            ISupplierPaymentRepository supplierPaymentRepository,
            IDropdownRepository dropdownRepository,
            ILogger<SupplierPaymentController> logger,
            DatabaseContext context,
            ISupplierRepository supplierRepository,
           IPurchaseOrderRepository purchaseOrderRepository
            )
        {
            _supplierPaymentRepository = supplierPaymentRepository;
            _dropdownRepository = dropdownRepository;
            _logger = logger;
            _context = context;
            _supplierRepository = supplierRepository;
            _purchaseOrderRepository = purchaseOrderRepository;
        }

        #endregion

        #region Methods

        // GET: /SupplierPayment/
        public async Task<IActionResult> Index()
        {
            var supplierPayments = await _supplierPaymentRepository.GetAllWithRelatedDataAsync();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.SupplierPayments.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.SupplierPayments.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.SupplierPayments.Edit");

            return View(supplierPayments);
        }

        // GET: SupplierPayment/CreateOrUpdate/{id?}
        public async Task<IActionResult> CreateOrUpdate(int? id)
        {
            var viewmodel = new SupplierPaymentViewModel
            {
                Suppliers = await _supplierRepository.GetAllAsync(),
                PaymentTypes = await _dropdownRepository.GetPaymentTypesAsync(),
            };


            if (id.HasValue)
            {
                var supplerPayment = await _supplierPaymentRepository.FindByIdAsync(id.Value);
                if (supplerPayment == null)
                {
                    return NotFound();
                }

                viewmodel.SupplierPayment = supplerPayment;             
            }
            else
            {
                viewmodel.SupplierPayment = new SupplierPayment();
            }

            return View(viewmodel);
        }

        // POST: /SupplierPayment/CreateOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrUpdate(SupplierPaymentViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(viewModel);
                return View(viewModel);
            }

            var currentUserName = User.Identity.Name;
            try
            {
                // Check for existing CashFlowCategory
                var cashFlowCategoryName = "Supplier Payments";
                var cashFlowCategory = await _context.CashFlowCategories
                    .FirstOrDefaultAsync(c => c.CashFlowCategoryName == cashFlowCategoryName);

                // If it doesn't exist, create a new CashFlowCategory
                if (cashFlowCategory == null)
                {
                    cashFlowCategory = new CashFlowCategory
                    {
                        CashFlowCategoryName = cashFlowCategoryName,
                        Type = CashFlowType.Expense 
                    };
                    _context.CashFlowCategories.Add(cashFlowCategory);
                    await _context.SaveChangesAsync(); 
                }

                // Create a new SupplierPayment
                if (viewModel.SupplierPayment.Id == 0)
                {
                    viewModel.SupplierPayment.CreatedBy = currentUserName;
                    viewModel.SupplierPayment.CreatedDate = DateTime.UtcNow;
                    _context.SupplierPayments.Add(viewModel.SupplierPayment);

                    // Create a new CashFlow entry
                    var cashFlow = new CashFlow
                    {
                        TransactionDate = viewModel.SupplierPayment.PaymentDate,
                        Amount = viewModel.SupplierPayment.Amount,
                        Description = viewModel.SupplierPayment.Description,
                        PaymentTypeId = viewModel.SupplierPayment.PaymentTypeId,
                        SupplierId = viewModel.SupplierPayment.SupplierId,
                        CashFlowCategoryId = cashFlowCategory.Id, 
                        CreatedBy = currentUserName,
                        CreatedDate = DateTime.UtcNow
                    };
                    _context.CashFlows.Add(cashFlow);
                    await _context.SaveChangesAsync(); 

                    // Assign the CashFlowId to the SupplierPayment
                    viewModel.SupplierPayment.CashFlowId = cashFlow.Id; 
                }
                else
                {
                    // Updating an existing SupplierPayment
                    var existingPayment = await _context.SupplierPayments.FirstOrDefaultAsync(p => p.Id == viewModel.SupplierPayment.Id);
                    if (existingPayment == null)
                    {
                        return NotFound();
                    }

                    // Preserve CreatedBy, CreatedDate and CashFlowId
                    viewModel.SupplierPayment.CreatedBy = existingPayment.CreatedBy;
                    viewModel.SupplierPayment.CreatedDate = existingPayment.CreatedDate;
                    viewModel.SupplierPayment.CashFlowId = existingPayment.CashFlowId;

                    // Update the ModifiedBy and ModifiedDate fields
                    viewModel.SupplierPayment.ModifiedBy = currentUserName;
                    viewModel.SupplierPayment.ModifiedDate = DateTime.UtcNow;
                    viewModel.SupplierPayment.CashFlowId = existingPayment.CashFlowId;
                    _context.Entry(existingPayment).CurrentValues.SetValues(viewModel.SupplierPayment);

                    // Update the corresponding CashFlow entry
                    var cashFlow = await _context.CashFlows.FirstOrDefaultAsync(cf => cf.Id == existingPayment.CashFlowId &&
                                                                                    cf.SupplierId == viewModel.SupplierPayment.SupplierId &&
                                                                                    cf.Description == viewModel.SupplierPayment.Description);
                    if (cashFlow != null)
                    {
                        cashFlow.TransactionDate = viewModel.SupplierPayment.PaymentDate;
                        cashFlow.Amount = viewModel.SupplierPayment.Amount;
                        cashFlow.PaymentTypeId = viewModel.SupplierPayment.PaymentTypeId;
                        cashFlow.SupplierId = viewModel.SupplierPayment.SupplierId;
                        cashFlow.Description = viewModel.SupplierPayment.Description;
                        cashFlow.ModifiedBy = currentUserName;
                        cashFlow.ModifiedDate = DateTime.UtcNow;
                        cashFlow.CashFlowCategoryId = cashFlowCategory.Id; 

                    }
                }

                // Save changes to the database
                await _context.SaveChangesAsync();

                // Redirect to the index page or other appropriate page
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Log the error
                _logger.LogError(ex, "An error occurred while creating or updating the Supplier Payment.");
                // Return view with error
                await PopulateDropdowns(viewModel);
                ModelState.AddModelError("", "An error occurred while processing your request.");
                return View(viewModel);
            }
        }

        private async Task PopulateDropdowns(SupplierPaymentViewModel viewModel)
        {
            viewModel.Suppliers = await _dropdownRepository.GetSuppliersAsync();
            viewModel.PaymentTypes = await _dropdownRepository.GetPaymentTypesAsync();
        }

        // GET: SupplierPayment/GetPurchaseOrders
        [HttpGet]
        public async Task<IActionResult> GetPurchaseOrders(int supplierId)
        {
            var purchaseOrders = await _purchaseOrderRepository.GetAllAsync(s => s.SupplierId == supplierId) ?? new List<PurchaseOrder>();
            var totalPurchaseOrderAmount = purchaseOrders.Sum(order => order.TotalAmount);

            var supplierPayments = await _supplierPaymentRepository.GetAllAsync(sp => sp.SupplierId == supplierId) ?? new List<SupplierPayment>();
            var totalSupplierPaymentAmount = supplierPayments.Sum(sp => sp.Amount);

            var result = new
            {
                PurchaseOrders = purchaseOrders.Select(order => new
                {
                    challanNo = order.ChallanNo,
                    orderDate = order.OrderDate.ToShortDateString(),
                    totalAmount = order.TotalAmount
                }).ToList(),
                TotalPurchaseOrderAmount = totalPurchaseOrderAmount,
                TotalSupplierPaymentAmount = totalSupplierPaymentAmount,
                AmountDifference = totalPurchaseOrderAmount - totalSupplierPaymentAmount
            };

            return Json(result);
        }


        #endregion
    }
}
