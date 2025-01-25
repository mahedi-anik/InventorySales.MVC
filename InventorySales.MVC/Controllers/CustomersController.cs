using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class CustomersController : Controller
    {
        #region Fields
        private readonly ICustomerRepository _repository;
        private readonly ILogger<CustomersController> _logger;

        #endregion

        #region Ctor

        public CustomersController(ICustomerRepository repository, ILogger<CustomersController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        #endregion

        #region Methods
        public async Task<IActionResult> Index()
        {
            var customers = await _repository.GetAllWithRelatedDataAsync();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Customers.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Customers.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Customers.Edit");

            return View(customers);
        }

        // GET: CreateOrUpdate
        public async Task<IActionResult> CreateOrUpdate(int? id)
        {
            var customerViewModel = new CustomerViewModel
            {
                Categories = await _repository.GetCustomerCategoriesAsync(),
                ZoneAreas = await _repository.GetZoneAreaAsync(),
            };

            if (id.HasValue)
            {
                var customer = _repository.FindById(id.Value);
                if (customer == null)
                {
                    return NotFound();
                }
                customerViewModel.customer = customer;
            }
            else
            {
                customerViewModel.customer = new Customer();
            }

            return View(customerViewModel);
        }

        // POST: CreateOrUpdate
        [HttpPost]
        public async Task<IActionResult> CreateOrUpdate(CustomerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await _repository.GetCustomerCategoriesAsync();
                model.ZoneAreas = await _repository.GetZoneAreaAsync();
                return View(model);
            }

            try
            {
                var createdBy = User.Identity.Name;
                var currentDateTime = DateTime.UtcNow;

                if (model.customer.Id == 0)
                {
                    model.customer.CreatedBy = createdBy;
                    model.customer.CreatedDate = currentDateTime;
                    _repository.Create(model.customer);
                    TempData["AlertMessage"] = "Customer created successfully";
                    _logger.LogInformation("Customer created successfully by {CreatedBy}", model.customer.CustomerName, createdBy);
                }
                else
                {
                    model.customer.ModifiedBy = createdBy;
                    model.customer.ModifiedDate = currentDateTime;
                    _repository.Update(model.customer);
                    TempData["AlertMessage"] = "Customer Updated successfully";
                    _logger.LogInformation("Customer updated successfully by {CreatedBy}", model.customer.CustomerName, createdBy);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while saving the customer");
                ModelState.AddModelError("", "An error occurred while saving the customer.");
                model.Categories = await _repository.GetCustomerCategoriesAsync();
                model.ZoneAreas = await _repository.GetZoneAreaAsync();
                return View(model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> CheckCustomerMobileNo(string mobileNo)
        {
            if (string.IsNullOrEmpty(mobileNo))
            {
                return Json(false);
            }

            var exists = await _repository.CustomerMobileNoExistsAsync(mobileNo);
            return Json(!exists);
        }





        #endregion

    }
}
