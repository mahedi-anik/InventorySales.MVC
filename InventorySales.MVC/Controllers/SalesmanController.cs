using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    public class SalesmanController : Controller
    {
        private readonly ISalesmanRepository _repository;
        private readonly ILogger<SalesmanController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;


        public SalesmanController(ISalesmanRepository repository, ILogger<SalesmanController> logger, IWebHostEnvironment webHostEnvironment)
        {
            _repository = repository;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: Salesman
        public async Task<IActionResult> Index()
        {
            var products = await _repository.GetAllAsync();
            return View(products);
        }

        // GET: CreateOrUpdate
        public async Task<IActionResult> CreateOrUpdate(int? id)
        {
            if (id == null)
            {
                return View(new Salesman());
            }

            var salesman = _repository.FindById(id.Value);
            if (salesman == null)
            {
                _logger.LogError("salesman with ID not found", id);
                return NotFound();
            }
            return View(salesman);
        }

        // POST: CreateOrUpdate
        [HttpPost]
        public async Task<IActionResult> CreateOrUpdate(Salesman model, IFormFile imageFile)
        {
            if (!ModelState.IsValid)
            {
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
                if (!string.IsNullOrEmpty(model.ImageURL))
                {
                    string oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, model.ImageURL.TrimStart('/'));

                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                // Save the new image to the specific folder
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images/salesman");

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

                model.ImageURL = "/images/salesman/" + uniqueFileName; // Save the relative path to the database
            }

            try
            {
                var createdBy = User.Identity.Name;
                var currentDateTime = DateTime.UtcNow;

                if (model.Id == 0)
                {
                    model.CreatedBy = createdBy;
                    model.CreatedDate = currentDateTime;
                    _repository.Create(model);
                    TempData["AlertMessage"] = "Salesman created successfully";
                    _logger.LogInformation("Salesman successfully by {CreatedBy}", model.SalesmanName, createdBy);
                }
                else
                {
                    model.ModifiedBy = createdBy;
                    model.ModifiedDate = currentDateTime;
                    _repository.Update(model);
                    TempData["AlertMessage"] = "Salesman updated successfully";
                    _logger.LogInformation("Salesman updated successfully by {ModifiedBy}", model.SalesmanName, createdBy);

                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while saving the product");
                ModelState.AddModelError("", "An error occurred while saving the product.");
                return View(model);
            }
        }
    }
}
