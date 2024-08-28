using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using InventorySales.MVC.Models;
using InventorySales.MVC.Constants;
using System.Security.Claims;


namespace InventorySales.MVC.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class PermissionController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<PermissionController> _logger;

        public PermissionController(RoleManager<IdentityRole> roleManager, ILogger<PermissionController> logger)
        {
            _roleManager = roleManager;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string roleId)
        {
            if (string.IsNullOrEmpty(roleId))
            {
                _logger.LogWarning("RoleId is null or empty.");
                return BadRequest("Invalid role ID.");
            }

            var role = await _roleManager.FindByIdAsync(roleId);
            if (role == null)
            {
                _logger.LogWarning($"Role with ID {roleId} not found.");
                return NotFound();
            }

            var claims = await _roleManager.GetClaimsAsync(role);
            var roleClaimValues = claims.Select(a => a.Value).ToHashSet();
            var allPermissions = Permissions.GetAllPermissions();

            foreach (var permission in allPermissions)
            {
                permission.Selected = roleClaimValues.Contains(permission.Value);
            }

            var model = new PermissionViewModel
            {
                RoleId = roleId,
                RoleClaims = allPermissions
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Update(PermissionViewModel model)
        {
            if (string.IsNullOrEmpty(model.RoleId))
            {
                _logger.LogWarning("RoleId is null or empty.");
                return BadRequest("Invalid role ID.");
            }

            var role = await _roleManager.FindByIdAsync(model.RoleId);
            if (role == null)
            {
                _logger.LogWarning($"Role with ID {model.RoleId} not found.");
                return NotFound();
            }

            var currentClaims = await _roleManager.GetClaimsAsync(role);
            var claimsToRemove = currentClaims.ToList();
            var selectedClaims = model.RoleClaims
                .Where(a => a.Selected)
                .Select(a => new Claim("permission", a.Value))
                .ToList();

            foreach (var claim in claimsToRemove)
            {
                await _roleManager.RemoveClaimAsync(role, claim);
            }

            foreach (var claim in selectedClaims)
            {
                await _roleManager.AddClaimAsync(role, claim);
            }

            _logger.LogInformation($"Permissions updated for role ID {model.RoleId}.");

            // Redirect to Roles/Index page after saving changes
            return RedirectToAction("Index", "Roles");
        }


        [HttpPost]
        public async Task<IActionResult> DeleteRole(string roleId)
        {
            if (string.IsNullOrEmpty(roleId))
            {
                _logger.LogWarning("RoleId is null or empty.");
                return BadRequest("Invalid role ID.");
            }

            var role = await _roleManager.FindByIdAsync(roleId);
            if (role != null && role.Name != "SuperAdmin")
            {
                await _roleManager.DeleteAsync(role);
                _logger.LogInformation($"Role with ID {roleId} deleted.");
            }
            else
            {
                _logger.LogWarning($"Role with ID {roleId} not found or is a SuperAdmin role.");
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
