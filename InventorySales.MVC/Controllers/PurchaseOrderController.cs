using Microsoft.AspNetCore.Mvc;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Models.DTO;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using InventorySales.MVC.Models.Domain;
using Microsoft.EntityFrameworkCore.Storage;

namespace InventorySales.MVC.Controllers
{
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
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    if (viewModel.PurchaseOrder.Id == 0)
                    {
                        // Create a new PurchaseOrder
                        viewModel.PurchaseOrder.ChallanNo = await _purchaseOrderRepository.GetNextChallanNoAsync(transaction.GetDbTransaction());
                        viewModel.PurchaseOrder.CreatedBy = currentUserName;
                        viewModel.PurchaseOrder.CreatedDate = DateTime.UtcNow;
                        _purchaseOrderRepository.Create(viewModel.PurchaseOrder);
                        await _context.SaveChangesAsync();  // Save PurchaseOrder to generate ID for new details
                    }
                    else
                    {
                        // Update existing PurchaseOrder
                        var existingOrder = await _purchaseOrderRepository.FindByIdAsync(viewModel.PurchaseOrder.Id);
                        if (existingOrder == null)
                        {
                            return NotFound();
                        }

                        viewModel.PurchaseOrder.ModifiedBy = currentUserName;
                        viewModel.PurchaseOrder.ModifiedDate = DateTime.UtcNow;
                        _purchaseOrderRepository.Update(viewModel.PurchaseOrder);

                        // Get existing details
                        var existingDetails = await _purchaseOrderDetailRepository.GetAllAsync(p => p.PurchaseOrderId == viewModel.PurchaseOrder.Id);

                        // Identify deleted details
                        var incomingDetailIds = viewModel.PurchaseOrderDetails.Select(d => d.Id).ToHashSet();
                        var detailsToDelete = existingDetails.Where(d => d.Id != 0 && !incomingDetailIds.Contains(d.Id)).ToList();

                        if (detailsToDelete.Any())
                        {
                            _purchaseOrderDetailRepository.DeleteRange(detailsToDelete);
                        }
                    }

                    // Add or update details
                    foreach (var detail in viewModel.PurchaseOrderDetails)
                    {
                        detail.PurchaseOrderId = viewModel.PurchaseOrder.Id;

                        if (detail.Id == 0)
                        {
                            // New detail
                            detail.CreatedBy = currentUserName;
                            detail.CreatedDate = DateTime.UtcNow;
                            _purchaseOrderDetailRepository.Create(detail);
                            _logger.LogInformation("Created new PurchaseOrderDetail with Id: {Id}", detail.Id);
                        }
                        else
                        {
                            // Existing detail
                            detail.ModifiedBy = currentUserName;
                            detail.ModifiedDate = DateTime.UtcNow;
                            _purchaseOrderDetailRepository.Update(detail);
                            _logger.LogInformation("Updated existing PurchaseOrderDetail with Id: {Id}", detail.Id);
                        }
                    }

                    // Ensure all changes are saved
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while creating or updating PurchaseOrder. PurchaseOrder ID: {Id}", viewModel.PurchaseOrder.Id);
                    await transaction.RollbackAsync();
                    ModelState.AddModelError(string.Empty, "An error occurred while saving changes.");
                }

                await PopulateDropdowns(viewModel);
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
            var product = _context.Products.FirstOrDefault(p => p.Id == productId);
            if (product != null)
            {
                return Json(new { buyingPrice = product.BuyingPrice });
            }

            return Json(new { buyingPrice = 0 }); 
        }








        #endregion

    }
}

