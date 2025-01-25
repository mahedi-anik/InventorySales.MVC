using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class WarehouseController : Controller
    {
        #region Fields
        private readonly IWarehouseRepository _repository;
        private readonly ILogger<WarehouseController> _logger;

        #endregion

        #region Ctor
        public WarehouseController(IWarehouseRepository repository, ILogger<WarehouseController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        #endregion

        #region Methods

        // GET: Warehouses
        public IActionResult Index()
        {
            var warehouses = _repository.GetAll().ToList();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Warehouses.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Warehouses.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Warehouses.Edit");

            return View(warehouses);
        }

        // GET: Warehouses/CreateOrUpdate/5
        public IActionResult CreateOrUpdate(int? id)
        {
            if (id == null)
            {
                return View(new Warehouse());
            }

            var warehouse = _repository.FindById(id.Value);
            if (warehouse == null)
            {
                _logger.LogError("Warehouses with ID {Id} not found", id);
                return NotFound();
            }
            return View(warehouse);
        }

        // POST: Warehouses/CreateOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateOrUpdate(Warehouse model)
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
                        TempData["AlertMessage"] = "Warehouse created successfully";
                        _logger.LogInformation("Warehouse {Name} created successfully by {CreatedBy}", model.Id, createdBy);
                    }
                    else
                    {
                        // Set ModifiedBy and ModifiedDate for existing entries
                        model.ModifiedBy = createdBy;
                        model.ModifiedDate = currentDateTime;

                        _repository.Update(model);
                        TempData["AlertMessage"] = "Warehouse created successfully";
                        _logger.LogInformation("Warehouse {Name} updated successfully by {ModifiedBy}", model.Id, createdBy);
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while saving the Warehouse");
                }
            }

            return View(model);
        }

        // GET: Warehouses/Delete/5
        public IActionResult Delete(int id)
        {
            var warehouse = _repository.FindById(id);
            if (warehouse == null)
            {
                _logger.LogError("Warehouse with ID {Id} not found", id);
                return NotFound();
            }
            return View(warehouse);
        }

        // POST: Warehouses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var warehouse = _repository.FindById(id);
            if (warehouse != null)
            {
                try
                {
                    _repository.Delete(warehouse);
                    _logger.LogInformation("Warehouse with ID {Id} deleted successfully", id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while deleting the Warehouse with ID {Id}", id);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> GetWarehouses()
        {
            try
            {
                var warehouses = await _repository.GetAllAsync();
                return Json(new { data = warehouses });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching Warehouses for DataTable.");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<JsonResult> CheckWarehouseName(string warehouseName)
        {
            if (string.IsNullOrEmpty(warehouseName))
            {
                return Json(false);
            }

            var exists = await _repository.WarehouseNameExistsAsync(warehouseName);
            return Json(!exists);
        }


        #endregion
    }
}
