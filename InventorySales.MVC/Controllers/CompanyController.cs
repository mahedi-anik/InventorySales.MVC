using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class CompanyController : Controller
    {
        #region Fields
        private readonly ICompanyRepository _repository;
        private readonly ILogger<CompanyController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;
        #endregion

        #region Ctor
        public CompanyController(ICompanyRepository repository, ILogger<CompanyController> logger, IWebHostEnvironment webHostEnvironment)
        {
            _repository = repository;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
        }
        #endregion

        #region Methods

        // GET: Company
        public async Task<IActionResult> Index()
        {
            var company = (await _repository.GetAllAsync()).FirstOrDefault();

            if (company == null)
            {
                return RedirectToAction(nameof(CreateOrUpdate));
            }

            // Check if the current user has permission
            ViewBag.canView = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Companies.View");
            ViewBag.CanCreate = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Companies.Create");
            ViewBag.CanEdit = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Companies.Edit");

            return View(company);
        }

        // GET: CreateOrUpdate
        public async Task<IActionResult> CreateOrUpdate(int? id)
        {
            if (id == null)
            {
                // Return an initialized Company model
                return View(new Company());
            }

            var company = _repository.FindById(id.Value);
            if (company == null)
            {
                // Log the error and return a new Company model instead of null
                _logger.LogError("Company with ID {Id} not found", id);
                return View(new Company());
            }

            return View(company);
        }

        // POST: CreateOrUpdate
        [HttpPost]
        public async Task<IActionResult> CreateOrUpdate(Company model, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Retrieve the existing tracked entity (if updating)
            Company existingCompany = null;
            if (model.Id != 0)
            {
                existingCompany = _repository.FindById(model.Id); // Ensure this returns a tracked entity
            }

            // Handle image upload logic here
            if (imageFile != null && imageFile.Length > 0)
            {
                // Validate file size (must be under 500KB)
                if (imageFile.Length > 512000)
                {
                    ModelState.AddModelError("ImageFile", "File size must be under 500KB.");
                    return View(model);
                }

                // Check if an image already exists and needs to be deleted
                if (existingCompany != null && !string.IsNullOrEmpty(existingCompany.LogoURL))
                {
                    string oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, existingCompany.LogoURL.TrimStart('/'));

                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                // Save the new image to the specific folder
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images/company");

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

                model.LogoURL = "/images/company/" + uniqueFileName; // Save the relative path to the database
            }
            else if (existingCompany != null)
            {
                // Retain the existing logo URL if no new image is uploaded
                model.LogoURL = existingCompany.LogoURL;
            }

            try
            {
                if (existingCompany != null)
                {
                    // Update tracked entity properties
                    existingCompany.CompanyName = model.CompanyName;
                    existingCompany.MobileOne = model.MobileOne;
                    existingCompany.MobileTwo = model.MobileTwo;
                    existingCompany.Email = model.Email;
                    existingCompany.Address = model.Address;
                    existingCompany.LogoURL = model.LogoURL;
                    existingCompany.ModifiedBy = User.Identity.Name;
                    existingCompany.ModifiedDate = DateTime.UtcNow;

                    _repository.Update(existingCompany); // Update the tracked entity
                    TempData["AlertMessage"] = "Company updated successfully";
                    _logger.LogInformation("Company updated successfully by {ModifiedBy}", existingCompany.CompanyName, User.Identity.Name);
                }
                else
                {
                    // Create new company
                    model.CreatedBy = User.Identity.Name;
                    model.CreatedDate = DateTime.UtcNow;
                    _repository.Create(model);
                    TempData["AlertMessage"] = "Company created successfully";
                    _logger.LogInformation("Company successfully created by {CreatedBy}", model.CompanyName, User.Identity.Name);
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while saving the Company");
                ModelState.AddModelError("", "An error occurred while saving the Company.");
                return View(model);
            }
        }

        #endregion
    }
}