using Microsoft.AspNetCore.Mvc;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Models.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class PurchaseOrderController : Controller
    {
        #region Fields
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IPurchaseOrderDetailRepository _purchaseOrderDetailRepository;
        private readonly ILogger<PurchaseOrderController> _logger;
        private readonly IDropdownRepository _dropdownRepository;
        private readonly DatabaseContext _context;

        #endregion

        #region Ctor

        public PurchaseOrderController(
            IPurchaseOrderRepository purchaseOrderRepository,
            IPurchaseOrderDetailRepository purchaseOrderDetailRepository,
            ILogger<PurchaseOrderController> logger,
            IDropdownRepository dropdownRepository,
            DatabaseContext context)
        {
            _purchaseOrderRepository = purchaseOrderRepository;
            _purchaseOrderDetailRepository = purchaseOrderDetailRepository;
            _logger = logger;
            _dropdownRepository = dropdownRepository;
            _context = context;
        }

        #endregion

        #region Methods

        // GET: /PurchaseOrder/
        public async Task<IActionResult> Index()
        {
            var purchaseOrders = await _purchaseOrderRepository.GetAllWithRelatedDataAsync();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.PurchaseOrders.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.PurchaseOrders.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.PurchaseOrders.Edit");
            ViewBag.PurchaseReportByChallanNo = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.PurchaseReportByChallanNo");

            return View(purchaseOrders);
        }

        // GET: PurchaseOrder/CreateOrUpdate/{id?}
        public async Task<IActionResult> CreateOrUpdate(int? id)
        {
            var viewmodel = new PurchaseOrderViewModel
            {
                Suppliers = await _dropdownRepository.GetSuppliersAsync(),
                Warehouses = await _dropdownRepository.GetWarehousesAsync(),
                Products = await _dropdownRepository.GetProductsAsync()
            };

            if (id.HasValue)
            {
                var purchaseOrder = await _purchaseOrderRepository.FindByIdAsync(id.Value);
                if (purchaseOrder == null)
                {
                    return NotFound();
                }

                viewmodel.PurchaseOrder = purchaseOrder;
                viewmodel.PurchaseOrderDetails = await _purchaseOrderDetailRepository.GetAllAsync(p => p.PurchaseOrderId == id.Value);
            }
            else
            {
                viewmodel.PurchaseOrder = new PurchaseOrder();
                viewmodel.PurchaseOrderDetails = new List<PurchaseOrderDetail>();
            }

            return View(viewmodel);
        }

        // POST: /PurchaseOrder/CreateOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrUpdate(PurchaseOrderViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(viewModel);
                return View(viewModel);
            }
            var currentUserName = User.Identity.Name;
            try
            {
                if (viewModel.PurchaseOrder.Id == 0)
                {
                    // Creating a new Purchase Order
                    viewModel.PurchaseOrder.ChallanNo = await _purchaseOrderRepository.GetNextChallanNoAsync();
                    viewModel.PurchaseOrder.CreatedBy = currentUserName;
                    viewModel.PurchaseOrder.CreatedDate = DateTime.UtcNow;
                    _context.PurchaseOrders.Add(viewModel.PurchaseOrder);

                    // Save changes to get the newly generated Id
                    await _context.SaveChangesAsync();

                    // Set the PurchaseOrderDetails PurchaseOrderId to the newly created PurchaseOrder Id
                    foreach (var detail in viewModel.PurchaseOrderDetails)
                    {
                        detail.PurchaseOrderId = viewModel.PurchaseOrder.Id;
                        detail.CreatedBy = currentUserName;
                        detail.CreatedDate = DateTime.UtcNow;
                        _context.PurchaseOrderDetails.Add(detail);
                    }
                }
                else
                {
                    // Updating an existing Purchase Order
                    var existingOrder = await _context.PurchaseOrders.Include(p => p.PurchaseOrderDetails)
                        .FirstOrDefaultAsync(p => p.Id == viewModel.PurchaseOrder.Id);

                    if (existingOrder == null)
                    {
                        return NotFound();
                    }

                    // Preserve CreatedBy and CreatedDate
                    viewModel.PurchaseOrder.CreatedBy = existingOrder.CreatedBy;
                    viewModel.PurchaseOrder.CreatedDate = existingOrder.CreatedDate;

                    // Update the ModifiedBy and ModifiedDate fields
                    viewModel.PurchaseOrder.ModifiedBy = currentUserName;
                    viewModel.PurchaseOrder.ModifiedDate = DateTime.UtcNow;
                    _context.Entry(existingOrder).CurrentValues.SetValues(viewModel.PurchaseOrder);

                    // Remove existing details that are not in the updated list
                    var existingDetailsIds = existingOrder.PurchaseOrderDetails.Select(d => d.Id).ToHashSet();
                    var updatedDetailsIds = viewModel.PurchaseOrderDetails.Select(d => d.Id).ToHashSet();

                    // Remove details that are no longer in the updated list
                    foreach (var detail in existingOrder.PurchaseOrderDetails.Where(d => !updatedDetailsIds.Contains(d.Id)).ToList())
                    {
                        _context.PurchaseOrderDetails.Remove(detail);
                    }

                    // Update existing details and add new ones
                    foreach (var detail in viewModel.PurchaseOrderDetails)
                    {
                        if (detail.Id == 0)
                        {
                            // New detail
                            detail.PurchaseOrderId = existingOrder.Id;
                            detail.ModifiedBy = currentUserName;
                            detail.ModifiedDate = DateTime.UtcNow;
                            _context.PurchaseOrderDetails.Add(detail);
                        }
                        else
                        {
                            // Update existing detail
                            var existingDetail = existingOrder.PurchaseOrderDetails.FirstOrDefault(d => d.Id == detail.Id);
                            if (existingDetail != null)
                            {
                                _context.Entry(existingDetail).CurrentValues.SetValues(detail);
                            }
                        }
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
                _logger.LogError(ex, "An error occurred while creating or updating the purchase order.");
                // Return view with error
                await PopulateDropdowns(viewModel);
                ModelState.AddModelError("", "An error occurred while processing your request.");
                return View(viewModel);
            }
        }


        private async Task PopulateDropdowns(PurchaseOrderViewModel viewModel)
        {
            viewModel.Suppliers = await _dropdownRepository.GetSuppliersAsync();
            viewModel.Warehouses = await _dropdownRepository.GetWarehousesAsync();
            viewModel.Products = await _dropdownRepository.GetProductsAsync();
        }

        [HttpGet]
        public IActionResult GetBuyingPrice(int productId)
        {
            var product = _context.Products.AsNoTracking().FirstOrDefault(p => p.Id == productId);
            if (product != null)
            {
                return Json(new { buyingPrice = product.BuyingPrice });
            }

            return Json(new { buyingPrice = 0 });
        }









        #endregion

    }
}

