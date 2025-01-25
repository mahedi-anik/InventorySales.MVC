using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class ProductBrandsController : Controller
    {
        #region Fields
        private readonly IProductBrandRepository _repository;
        private readonly ILogger<IProductBrandRepository> _logger;

        #endregion

        #region Ctor
        public ProductBrandsController(IProductBrandRepository repository, ILogger<IProductBrandRepository> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        #endregion

        #region Methods

        // GET: ProductBrands
        public IActionResult Index()
        {
            var productBrands = _repository.GetAll().ToList();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.ProductBrands.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.ProductBrands.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.ProductBrands.Edit");


            return View(productBrands);
        }

        // GET: ProductBrands/CreateOrUpdate/5
        public IActionResult CreateOrUpdate(int? id)
        {
            if (id == null)
            {
                return View(new ProductBrand());
            }

            var productBrands = _repository.FindById(id.Value);
            if (productBrands == null)
            {
                _logger.LogError("ProductBrands with ID {Id} not found", id);
                return NotFound();
            }
            return View(productBrands);
        }

        // POST: ProductBrands/CreateOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateOrUpdate(ProductBrand model)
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
                        TempData["AlertMessage"] = "ProductBrands created successfully";
                        _logger.LogInformation("ProductBrands {Name} created successfully by {CreatedBy}", model.Id, createdBy);
                    }
                    else
                    {
                        // Set ModifiedBy and ModifiedDate for existing entries
                        model.ModifiedBy = createdBy;
                        model.ModifiedDate = currentDateTime;

                        _repository.Update(model);
                        TempData["AlertMessage"] = "ProductBrands created successfully";
                        _logger.LogInformation("ProductBrands {Name} updated successfully by {ModifiedBy}", model.Id, createdBy);
                    }

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while saving the ProductBrands");
                }
            }

            return View(model);
        }

        // GET: ProductBrands/Delete/5
        public IActionResult Delete(int id)
        {
            var productBrands = _repository.FindById(id);
            if (productBrands == null)
            {
                _logger.LogError("ProductBrands with ID {Id} not found", id);
                return NotFound();
            }
            return View(productBrands);
        }

        // POST: ProductBrands/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var productBrands = _repository.FindById(id);
            if (productBrands != null)
            {
                try
                {
                    _repository.Delete(productBrands);
                    _logger.LogInformation("ProductBrands with ID {Id} deleted successfully", id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while deleting the ProductBrands with ID {Id}", id);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> GetProductBrands()
        {
            try
            {
                var productBrands = await _repository.GetAllAsync();
                return Json(new { data = productBrands });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching ProductBrands for DataTable.");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<JsonResult> CheckProductBtandName(string brandName)
        {
            if (string.IsNullOrEmpty(brandName))
            {
                return Json(false);
            }

            var exists = await _repository.ProductBrandExistsAsync(brandName);
            return Json(!exists);
        }


        #endregion


    }
}
