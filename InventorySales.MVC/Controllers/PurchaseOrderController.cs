using Microsoft.AspNetCore.Mvc;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Models.DTO;
using Microsoft.AspNetCore.Mvc.Rendering;
using InventorySales.MVC.Repositories.Abstract;
using InventorySales.MVC.Repositories.MasterDataRepository;

namespace InventorySales.MVC.Controllers
{
    public class PurchaseOrderController : Controller
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IBaseRepository<PurchaseOrderDetail> _purchaseOrderDetailRepository;
        private readonly ILogger<PurchaseOrderController> _logger;
        private readonly IDropdownRepository _dropdownRepository;

        public PurchaseOrderController(
            IPurchaseOrderRepository purchaseOrderRepository,
            IBaseRepository<PurchaseOrderDetail> purchaseOrderDetailRepository,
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
                Products = await _dropdownRepository.GetProductsAsync(),
                PurchaseOrder = id.HasValue ? _purchaseOrderRepository.FindById(id.Value) : new PurchaseOrder(),
                PurchaseOrderDetails = id.HasValue ? await _purchaseOrderDetailRepository.GetAllAsync(p => p.PurchaseOrderId == id.Value) : new List<PurchaseOrderDetail>()
                
            };

            if (viewmodel.PurchaseOrder == null)
            {
                return NotFound();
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
                viewModel.Suppliers=await _dropdownRepository.GetSuppliersAsync();
                viewModel.Warehouses = await _dropdownRepository.GetWarehousesAsync();
                viewModel.Products = await _dropdownRepository.GetProductsAsync();
                return View(viewModel);
            }

            try
            {
                // Set audit properties
                viewModel.PurchaseOrder.CreatedBy = User.Identity.Name;
                viewModel.PurchaseOrder.CreatedDate = DateTime.Now;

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
                    viewModel.PurchaseOrder.ModifiedBy = User.Identity.Name;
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

            // Re-populate select lists if ModelState is invalid
            viewModel.Suppliers = await _dropdownRepository.GetSuppliersAsync();
            viewModel.Warehouses = await _dropdownRepository.GetWarehousesAsync();
            viewModel.Products = await _dropdownRepository.GetProductsAsync();
            return View(viewModel);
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
                _purchaseOrderRepository.Update(purchaseOrder);

                // Optionally delete related PurchaseOrderDetails
                var details = await _purchaseOrderDetailRepository.GetAllAsync(p => p.PurchaseOrderId == id);
                foreach (var detail in details)
                {
                    detail.IsActive = false;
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
