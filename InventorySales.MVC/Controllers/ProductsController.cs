using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        #region Fields
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ProductsController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;
        #endregion

        #region Ctor

        public ProductsController(IProductRepository productRepository, ILogger<ProductsController> logger, IWebHostEnvironment webHostEnvironment)
        {
            _productRepository = productRepository;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
        }

        #endregion

        #region Methods
        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAllWithRelatedDataAsync();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Products.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Products.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Products.Edit");

            return View(products);
        }

        // GET: CreateOrUpdate
        public async Task<IActionResult> CreateOrUpdate(int? id)
        {
            var productViewModel = new ProductViewModel
            {
                Categories = await _productRepository.GetCategoriesAsync(),
                Brands = await _productRepository.GetBrandsAsync(),
                Units = await _productRepository.GetUnitsAsync(),
            };

            if (id.HasValue)
            {
                var product = _productRepository.FindById(id.Value);
                if (product == null)
                {
                    return NotFound();
                }
                productViewModel.Product = product;
            }
            else
            {
                productViewModel.Product = new Product();
            }

            return View(productViewModel);
        }

        // POST: CreateOrUpdate
        [HttpPost]
        public async Task<IActionResult> CreateOrUpdate(ProductViewModel model, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await _productRepository.GetCategoriesAsync();
                model.Brands = await _productRepository.GetBrandsAsync();
                model.Units = await _productRepository.GetUnitsAsync();
                return View(model);
            }

            // Validate file size (must be under 500KB)
            if (imageFile != null && imageFile.Length > 512000)
            {
                ModelState.AddModelError("ImageFile", "File size must be under 500KB.");
                return View(model);
            }

            // Check if an image already exists and needs to be deleted
            if (imageFile != null && imageFile.Length > 0)
            {
                if (!string.IsNullOrEmpty(model.Product.ImageURL))
                {
                    string oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, model.Product.ImageURL.TrimStart('/'));

                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                // Save the new image to the specific folder
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images/products");

                // Ensure the directory exists
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(imageFile.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(fileStream);
                }

                model.Product.ImageURL = "/images/products/" + uniqueFileName; // Save the relative path to the database
            }

            try
            {
                var createdBy = User.Identity.Name;
                var currentDateTime = DateTime.UtcNow;

                if (model.Product.Id == 0)
                {
                    model.Product.CreatedBy = createdBy;
                    model.Product.CreatedDate = currentDateTime;
                    _productRepository.Create(model.Product);
                    TempData["AlertMessage"] = "Product created successfully";
                    _logger.LogInformation("Productcreated successfully by {CreatedBy}", model.Product.ProductName, createdBy);

                }
                else
                {
                    model.Product.ModifiedBy = createdBy;
                    model.Product.ModifiedDate = currentDateTime;
                    _productRepository.Update(model.Product);
                    TempData["AlertMessage"] = "Product updated successfully";
                    _logger.LogInformation("Product {Name} updated successfully by {ModifiedBy}", model.Product.ProductName, createdBy);

                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while saving the product");
                ModelState.AddModelError("", "An error occurred while saving the product.");
                model.Categories = await _productRepository.GetCategoriesAsync();
                model.Brands = await _productRepository.GetBrandsAsync();
                model.Units = await _productRepository.GetUnitsAsync();
                return View(model);
            }
        }





        #endregion

    }

}
