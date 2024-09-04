using Microsoft.AspNetCore.Mvc;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Models.DTO;

namespace InventorySales.MVC.Controllers
{
    public class PurchaseOrderController : Controller
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IPurchaseOrderDetailRepository _purchaseOrderDetailRepository;
        private readonly ILogger<PurchaseOrderController> _logger;
        private readonly IDropdownRepository _dropdownRepository;

        public PurchaseOrderController(
            IPurchaseOrderRepository purchaseOrderRepository,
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
                await SavePurchaseOrder(viewModel, currentUserName);
                await SavePurchaseOrderDetails(viewModel, currentUserName);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating or updating PurchaseOrder. PurchaseOrder ID: {Id}", viewModel.PurchaseOrder.Id);
                ModelState.AddModelError(string.Empty, "An error occurred while saving changes.");
            }

            await PopulateDropdowns(viewModel);
            return View(viewModel);
        }

        private async Task SavePurchaseOrder(PurchaseOrderViewModel viewModel, string currentUserName)
        {
            if (viewModel.PurchaseOrder.Id == 0)
            {
                viewModel.PurchaseOrder.ChallanNo = await _purchaseOrderRepository.GetNextChallanNoAsync();
                viewModel.PurchaseOrder.CreatedBy = currentUserName;
                viewModel.PurchaseOrder.CreatedDate = DateTime.UtcNow;
                _purchaseOrderRepository.Create(viewModel.PurchaseOrder);
            }
            else
            {
                var existingOrder = await _purchaseOrderRepository.FindByIdAsync(viewModel.PurchaseOrder.Id);
                if (existingOrder == null)
                {
                    throw new Exception("PurchaseOrder not found.");
                }
                viewModel.PurchaseOrder.ModifiedBy = currentUserName;
                viewModel.PurchaseOrder.ModifiedDate = DateTime.UtcNow;
                _purchaseOrderRepository.Update(viewModel.PurchaseOrder);
            }
        }

        private async Task SavePurchaseOrderDetails(PurchaseOrderViewModel viewModel, string currentUserName)
        {
            var existingDetails = await _purchaseOrderDetailRepository.GetAllAsync(p => p.PurchaseOrderId == viewModel.PurchaseOrder.Id);
            var existingDetailsMap = existingDetails.ToDictionary(d => d.Id);

            foreach (var detail in viewModel.PurchaseOrderDetails)
            {
                detail.PurchaseOrderId = viewModel.PurchaseOrder.Id;
                detail.CreatedBy = currentUserName;
                detail.CreatedDate = DateTime.UtcNow;

                if (detail.PurchaseOrderId == 0)
                {
                    _purchaseOrderDetailRepository.Create(detail);
                }
                else
                {
                    if (existingDetailsMap.TryGetValue(detail.Id, out var existingDetail))
                    {
                        UpdateExistingDetail(existingDetail, detail, currentUserName);
                        existingDetailsMap.Remove(detail.Id);
                    }
                    else
                    {
                        _purchaseOrderDetailRepository.Create(detail);
                    }
                }
            }

            await DeleteOldDetails(existingDetailsMap.Values);
        }

        private void UpdateExistingDetail(PurchaseOrderDetail existingDetail, PurchaseOrderDetail detail, string currentUserName)
        {
            existingDetail.Quantity = detail.Quantity;
            existingDetail.UnitPrice = detail.UnitPrice;
            existingDetail.TotalPrice = detail.TotalPrice;
            existingDetail.ModifiedBy = currentUserName;
            existingDetail.ModifiedDate = DateTime.UtcNow;
            _purchaseOrderDetailRepository.Update(existingDetail);
        }

        private async Task DeleteOldDetails(IEnumerable<PurchaseOrderDetail> detailsToRemove)
        {
            foreach (var detail in detailsToRemove)
            {
                _purchaseOrderDetailRepository.Delete(detail);
            }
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
            var purchaseOrder = await _purchaseOrderRepository.FindByIdAsync(id);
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
                _logger.LogError(ex, "Error occurred while deleting PurchaseOrder. PurchaseOrder ID: {Id}", id);
                ModelState.AddModelError(string.Empty, "An error occurred while deleting the record.");
                return View(nameof(Index));
            }
        }
    }
}
