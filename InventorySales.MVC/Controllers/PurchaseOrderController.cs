using Microsoft.AspNetCore.Mvc;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Controllers
{
    public class PurchaseOrderController : Controller
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        //private readonly IBaseRepository<PurchaseOrderDetail> _purchaseOrderDetailRepository;
        private readonly IPurchaseOrderDetailRepository _purchaseOrderDetailRepository;
        private readonly ILogger<PurchaseOrderController> _logger;
        private readonly IDropdownRepository _dropdownRepository;

        public PurchaseOrderController(
            IPurchaseOrderRepository purchaseOrderRepository,
            //IBaseRepository<PurchaseOrderDetail> purchaseOrderDetailRepository,
            IPurchaseOrderDetailRepository purchaseOrderDetailRepository,
            ILogger<PurchaseOrderController> logger,
            IDropdownRepository dropdownRepository)
        {
            _purchaseOrderRepository = purchaseOrderRepository;
            _purchaseOrderDetailRepository = purchaseOrderDetailRepository;
            _logger = logger;
            _dropdownRepository = dropdownRepository;
        }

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
                viewmodel.PurchaseOrder = _purchaseOrderRepository.FindById(id.Value);
                if (viewmodel.PurchaseOrder == null)
                {
                    return NotFound();
                }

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

            try
            {
                // Set audit properties
                var currentUserName = User.Identity.Name;
                viewModel.PurchaseOrder.CreatedBy = viewModel.PurchaseOrder.CreatedBy = currentUserName;
                viewModel.PurchaseOrder.CreatedDate = viewModel.PurchaseOrder.CreatedDate = DateTime.UtcNow;

                if (viewModel.PurchaseOrder.Id == 0)
                {
                    // New PurchaseOrder
                    viewModel.PurchaseOrder.ChallanNo = await _purchaseOrderRepository.GetNextChallanNoAsync();
                    _purchaseOrderRepository.Create(viewModel.PurchaseOrder);
                }
                else
                {
                    // Existing PurchaseOrder
                    var existingOrder = _purchaseOrderRepository.FindById(viewModel.PurchaseOrder.Id);
                    if (existingOrder == null)
                    {
                        return NotFound();
                    }
                    viewModel.PurchaseOrder.ModifiedBy = currentUserName;
                    viewModel.PurchaseOrder.ModifiedDate = DateTime.Now;
                    _purchaseOrderRepository.Update(viewModel.PurchaseOrder);
                }

                // Handle PurchaseOrderDetails
                foreach (var detail in viewModel.PurchaseOrderDetails)
                {
                    detail.PurchaseOrderId = viewModel.PurchaseOrder.Id;

                    if (detail.Id == 0)
                    {
                        _purchaseOrderDetailRepository.Create(detail);
                    }
                    else
                    {
                        _purchaseOrderDetailRepository.Update(detail);
                    }
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating or updating PurchaseOrder.");
                ModelState.AddModelError(string.Empty, "An error occurred while saving changes.");
            }

            await PopulateDropdowns(viewModel);
            return View(viewModel);
        }

        private async Task PopulateDropdowns(PurchaseOrderViewModel viewModel)
        {
            viewModel.Suppliers = await _dropdownRepository.GetSuppliersAsync();
            viewModel.Warehouses = await _dropdownRepository.GetWarehousesAsync();
            viewModel.Products = await _dropdownRepository.GetProductsAsync();
        }



        // POST: /PurchaseOrder/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var purchaseOrder = _purchaseOrderRepository.FindById(id);
            if (purchaseOrder == null)
            {
                return NotFound();
            }

            try
            {
                // Mark as inactive instead of delete
                purchaseOrder.IsActive = false;
                purchaseOrder.ModifiedBy = User.Identity.Name;
                purchaseOrder.ModifiedDate = DateTime.UtcNow;
                _purchaseOrderRepository.Update(purchaseOrder);

                // Optionally delete related PurchaseOrderDetails
                var details = await _purchaseOrderDetailRepository.GetAllAsync(p => p.PurchaseOrderId == id);
                foreach (var detail in details)
                {
                    detail.IsActive = false;
                    detail.ModifiedBy = User.Identity.Name;
                    detail.ModifiedDate = DateTime.UtcNow;
                    _purchaseOrderDetailRepository.Update(detail);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting PurchaseOrder.");
                ModelState.AddModelError(string.Empty, "An error occurred while deleting the record.");
                return View(nameof(Index));
            }
        }
    }
}
