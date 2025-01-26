using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class PaymentTypeController : Controller
    {
        #region Fields
        private readonly IPaymentTypeRepository _repository;
        private readonly ILogger<PaymentTypeController> _logger;

        #endregion

        #region Ctor

        public PaymentTypeController(IPaymentTypeRepository repository, ILogger<PaymentTypeController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        #endregion

        #region Methods

        // GET: PaymentType
        public IActionResult Index()
        {
            var paymentTypes = _repository.GetAll().ToList();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.PaymentTypes.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.PaymentTypes.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.PaymentTypes.Edit");

            return View(paymentTypes);
        }

        // GET: PaymentType/CreateOrUpdate/5
        public IActionResult CreateOrUpdate(int? id)
        {
            if (id == null)
            {
                return View(new PaymentType());
            }

            var paymentType = _repository.FindById(id.Value);
            if (paymentType == null)
            {
                _logger.LogError("PaymentType with ID not found", id);
                return NotFound();
            }
            return View(paymentType);
        }

        // POST: PaymentType/CreateOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateOrUpdate(PaymentType model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var createdBy = User.Identity.Name;
                    var currentDateTime = DateTime.UtcNow;

                    if (model.Id == 0)
                    {
                        // Set CreatedBy and CreatedDate for new entries
                        model.CreatedBy = createdBy;
                        model.CreatedDate = currentDateTime;

                        _repository.Create(model);
                        TempData["AlertMessage"] = "PaymentType created successfully";
                        _logger.LogInformation("PaymentType successfully by {CreatedBy}", model.TypeName, createdBy);
                    }
                    else
                    {
                        // Set ModifiedBy and ModifiedDate for existing entries
                        model.ModifiedBy = createdBy;
                        model.ModifiedDate = currentDateTime;

                        _repository.Update(model);
                        TempData["AlertMessage"] = "PaymentTypea updated successfully";
                        _logger.LogInformation("PaymentType {Name} updated successfully by {ModifiedBy}", model.TypeName, createdBy);
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while saving the PaymentType");
                }
            }

            return View(model);
        }

        // GET: PaymentType/Delete/5
        public IActionResult Delete(int id)
        {
            var paymentType = _repository.FindById(id);
            if (paymentType == null)
            {
                _logger.LogError("PaymentType with ID {Id} not found", id);
                return NotFound();
            }
            return View(paymentType);
        }

        // POST: PaymentType/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var paymentType = _repository.FindById(id);
            if (paymentType != null)
            {
                try
                {
                    _repository.Delete(paymentType);
                    _logger.LogInformation("PaymentType with ID {Id} deleted successfully", id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while deleting the PaymentType with ID {Id}", id);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> GetPaymentTypes()
        {
            try
            {
                var paymentTypes = await _repository.GetAllAsync();
                return Json(new { data = paymentTypes });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching PaymentTypes for DataTable.");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<JsonResult> CheckPaymentType(string paymentType)
        {
            if (string.IsNullOrEmpty(paymentType))
            {
                return Json(false);
            }

            var exists = await _repository.PaymentTypeExistsAsync(paymentType);
            return Json(!exists);
        }





        #endregion
    }
}
