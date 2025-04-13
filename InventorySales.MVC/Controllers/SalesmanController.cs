using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class SalesmanController : Controller
    {
        #region Fields
        private readonly ISalesmanRepository _repository;
        private readonly ILogger<SalesmanController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;
        #endregion

        #region Ctor
        public SalesmanController(ISalesmanRepository repository, ILogger<SalesmanController> logger, IWebHostEnvironment webHostEnvironment)
        {
            _repository = repository;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
        }

        #endregion

        #region Methods

        // GET: Salesman
        public async Task<IActionResult> Index()
        {
            var products = await _repository.GetAllAsync();

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Salesmen.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Salesmen.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Salesmen.Edit");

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
        [HttpPost]
        public async Task<IActionResult> CreateOrUpdate(Salesman model, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Retrieve the existing tracked entity (if updating)
            Salesman existingSalesman = null;
            if (model.Id != 0)
            {
                existingSalesman = _repository.FindById(model.Id); // Ensure this returns a tracked entity
            }

            // Handle image upload logic
            if (imageFile != null && imageFile.Length > 0)
            {
                // Validate file size (must be under 500KB)
                if (imageFile.Length > 512000)
                {
                    ModelState.AddModelError("ImageFile", "File size must be under 500KB.");
                    return View(model);
                }

                // Delete old image if it exists
                if (existingSalesman != null && !string.IsNullOrEmpty(existingSalesman.ImageURL))
                {
                    string oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, existingSalesman.ImageURL.TrimStart('/'));
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                // Save new image
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images/salesman");
                Directory.CreateDirectory(uploadsFolder); // Ensure directory exists

                string uniqueFileName = $"{Guid.NewGuid()}_{imageFile.FileName}";
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(fileStream);
                }

                model.ImageURL = $"/images/salesman/{uniqueFileName}";
            }
            else if (existingSalesman != null)
            {
                // Retain existing image URL if no new image is uploaded
                model.ImageURL = existingSalesman.ImageURL;
            }

            try
            {
                var currentUser = User.Identity.Name;
                var currentTime = DateTime.UtcNow;

                if (existingSalesman != null)
                {
                    // Update tracked entity properties
                    existingSalesman.SalesmanName = model.SalesmanName;
                    existingSalesman.Mobile = model.Mobile;
                    existingSalesman.EmergencyContactPersonName = model.EmergencyContactPersonName;
                    existingSalesman.EmergencyContactPersonMobile = model.EmergencyContactPersonMobile;
                    existingSalesman.Address = model.Address;
                    existingSalesman.ImageURL = model.ImageURL;
                    existingSalesman.ModifiedBy = currentUser;
                    existingSalesman.ModifiedDate = currentTime;

                    _repository.Update(existingSalesman); // Update tracked entity
                    TempData["AlertMessage"] = "Salesman updated successfully";
                    _logger.LogInformation("Salesman {SalesmanName} updated by {User}", model.SalesmanName, currentUser);
                }
                else
                {
                    // Create new salesman
                    model.CreatedBy = currentUser;
                    model.CreatedDate = currentTime;
                    _repository.Create(model);
                    TempData["AlertMessage"] = "Salesman created successfully";
                    _logger.LogInformation("Salesman {SalesmanName} created by {User}", model.SalesmanName, currentUser);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving salesman");
                ModelState.AddModelError("", "An error occurred while saving.");
                return View(model);
            }
        }


        [HttpPost]
        public async Task<JsonResult> CheckSalesmanMobileNo(string mobileNo)
        {
            if (string.IsNullOrEmpty(mobileNo))
            {
                return Json(false);
            }

            var exists = await _repository.SalesmanMobileNoExistsAsync(mobileNo);
            return Json(!exists);
        }





        #endregion


    }
}
