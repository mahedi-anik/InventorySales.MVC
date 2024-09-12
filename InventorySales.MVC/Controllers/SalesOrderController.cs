using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class SalesOrderController : Controller
    {
        #region Fields
        private readonly ISalesOrderRepository _salesOrderRepository;
        private readonly ISalesOrderDetailsRepository _salesOrderDetailsRepository;
        private readonly IDropdownRepository _dropdownRepository;
        private readonly ILogger<SalesOrderController> _logger;

        #endregion

        #region Ctor
        public SalesOrderController(
            ISalesOrderRepository salesOrderRepository,
            ISalesOrderDetailsRepository salesOrderDetailsRepository,
            IDropdownRepository dropdownRepository,
            ILogger<SalesOrderController> logger
            )
        {
            _salesOrderRepository = salesOrderRepository;
            _salesOrderDetailsRepository = salesOrderDetailsRepository;
            _dropdownRepository = dropdownRepository;
            _logger = logger;
        }

        #endregion

        #region Methods

        // GET: /SalesOrder/
        public async Task<IActionResult> Index()
        {
            var salesOrders = await _salesOrderRepository.GetAllWithRelatedDataAsync();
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
        //public async Task<IActionResult> CreateOrUpdate(SalesOrderViewModel viewModel)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        await PopulateDropdowns(viewModel);
        //        return View(viewModel);
        //    }

        //    var currentUserName = User.Identity.Name;
        //    try
        //    {
        //        if (viewModel.SalesOrder.Id == 0)
        //        {
        //            // Creating a new SalesOrder
        //            viewModel.SalesOrder.InvoiceNo = await _salesOrderRepository.GetNextInvoiceNoAsync(transaction.GetDbTransaction());
        //            viewModel.SalesOrder.CreatedBy = currentUserName;
        //            viewModel.SalesOrder.CreatedDate = DateTime.UtcNow;
        //            _salesOrderRepository.Create(viewModel.SalesOrder);
        //        }
        //        else
        //        {
        //            // Updating an existing SalesOrder
        //            var existingOrder = await _salesOrderRepository.FindByIdAsync(viewModel.SalesOrder.Id);
        //            if (existingOrder == null)
        //            {
        //                return NotFound();
        //            }

        //            viewModel.SalesOrder.ModifiedBy = currentUserName;
        //            viewModel.SalesOrder.ModifiedDate = DateTime.UtcNow;
        //            _salesOrderRepository.Update(viewModel.SalesOrder);

        //            // Delete existing SalesOrderDetails
        //            await DeleteExistingSalesOrderDetails(viewModel.SalesOrder.Id);
        //        }

        //        // Save new SalesOrderDetails
        //        foreach (var detail in viewModel.SalesOrderDetails)
        //        {
        //            detail.SalesOrderId = viewModel.SalesOrder.Id;
        //            detail.CreatedBy = currentUserName;
        //            detail.CreatedDate = DateTime.UtcNow;
        //            _salesOrderDetailsRepository.Create(detail);
        //        }

        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error occurred while creating or updating SalesOrder. SalesOrder ID: {Id}", viewModel.SalesOrder.Id);
        //        ModelState.AddModelError(string.Empty, "An error occurred while saving changes.");
        //    }

        //    await PopulateDropdowns(viewModel);
        //    return View(viewModel);
        //}

        private async Task DeleteExistingSalesOrderDetails(int salesOrderId)
        {
            var existingDetails = await _salesOrderDetailsRepository.GetAllAsync(p => p.SalesOrderId == salesOrderId);
            if (existingDetails.Any())
            {
                try
                {
                    _salesOrderDetailsRepository.DeleteRange(existingDetails);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while deleting SalesOrderDetails. SalesOrderId ID: {Id}", salesOrderId);
                    throw; // Optionally rethrow or handle as needed
                }
            }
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
                var stock = await _salesOrderDetailsRepository.GetAvailableStockAsync(productId);
                return Json(new { success = true, stock });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching available stock.");
                return StatusCode(500, "Internal server error");
            }
        }




        #endregion



    }
}
