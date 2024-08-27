using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using InventorySales.MVC.Constants;
using InventorySales.MVC.Models;

namespace InventorySales.MVC.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class PermissionController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public PermissionController(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task<ActionResult> Index(string roleId)
        {
            var model = new PermissionViewModel();

            // Generate permissions for different modules
            var allPermissions = new List<RoleClaimsViewModel>();

            // Add permissions for the "CompanyInfo" module
            allPermissions.AddRange(Permissions.GeneratePermissionsForModule("CompanyInfo")
                                                .Select(p => new RoleClaimsViewModel { Value = p }));

            // Add permissions for the "Products" module
            allPermissions.AddRange(Permissions.GeneratePermissionsForModule("Product")
                                                .Select(p => new RoleClaimsViewModel { Value = p }));
           

            // Add permissions for the "Supplier" module
            allPermissions.AddRange(Permissions.GeneratePermissionsForModule("Supplier")
                                                .Select(p => new RoleClaimsViewModel { Value = p }));

            var role = await _roleManager.FindByIdAsync(roleId);
            if (role == null)
            {
                return NotFound();
            }

            model.RoleId = roleId;
            var claims = await _roleManager.GetClaimsAsync(role);
            var allClaimValues = allPermissions.Select(a => a.Value).ToList();
            var roleClaimValues = claims.Select(a => a.Value).ToList();
            var authorizedClaims = allClaimValues.Intersect(roleClaimValues).ToList();
            foreach (var permission in allPermissions)
            {
                permission.Selected = authorizedClaims.Contains(permission.Value);
            }
            model.RoleClaims = allPermissions;
            return View(model);
        }


        [HttpPost]
        public async Task<IActionResult> Update(PermissionViewModel model)
        {
            var role = await _roleManager.FindByIdAsync(model.RoleId);
            if (role == null)
            {
                return NotFound();
            }

            var claims = await _roleManager.GetClaimsAsync(role);
            foreach (var claim in claims)
            {
                await _roleManager.RemoveClaimAsync(role, claim);
            }

            var selectedClaims = model.RoleClaims.Where(a => a.Selected).Select(a => new System.Security.Claims.Claim("permission", a.Value)).ToList();
            foreach (var claim in selectedClaims)
            {
                await _roleManager.AddClaimAsync(role, claim);
            }
            return RedirectToAction("Index", new { roleId = model.RoleId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteRole(string roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role != null && role.Name != "SuperAdmin")
            {
                await _roleManager.DeleteAsync(role);
            }
            return RedirectToAction("Index");
        }
    }
}
