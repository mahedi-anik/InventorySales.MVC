using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.MasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

                if (viewModel.SupplierPayment.Id == 0)
                {
                    // Creating a new SupplierPayment 
                    viewModel.SupplierPayment.CreatedBy = currentUserName;
                    viewModel.SupplierPayment.CreatedDate = DateTime.UtcNow;
                    _context.SupplierPayments.Add(viewModel.SupplierPayment);

                    // Save changes to get the newly generated Id
                    await _context.SaveChangesAsync();
                   
                }
                else
                {
                    // Updating an existing Return Order
                    var existingPayment = await _context.SupplierPayments.FirstOrDefaultAsync(p => p.Id == viewModel.SupplierPayment.Id);

                    if (existingPayment == null)
                    {
                        return NotFound();
                    }

                    // Preserve CreatedBy and CreatedDate
                    viewModel.SupplierPayment.CreatedBy = existingPayment.CreatedBy;
                    viewModel.SupplierPayment.CreatedDate = existingPayment.CreatedDate;

                    // Update the ModifiedBy and ModifiedDate fields
                    viewModel.SupplierPayment.ModifiedBy = currentUserName;
                    viewModel.SupplierPayment.ModifiedDate = DateTime.UtcNow;
                    _context.Entry(existingPayment).CurrentValues.SetValues(viewModel.SupplierPayment);

                    
                   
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
