using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using InventorySales.MVC.Models;
using InventorySales.MVC.Constants;
using System.Security.Claims;
using InventorySales.MVC.Helpers;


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
            //var model = new PermissionViewModel();
            var model = new PermissionViewModel
            {
                RoleId = roleId,
                RoleClaims = new List<RoleClaimsViewModel>()
            };
            var allPermissions = new List<RoleClaimsViewModel>();
            allPermissions.GetPermissions(typeof(Permissions.Companies), roleId);
            allPermissions.GetPermissions(typeof(Permissions.UnitOfMeasurements), roleId);
            allPermissions.GetPermissions(typeof(Permissions.ProductCategories), roleId);
            allPermissions.GetPermissions(typeof(Permissions.ProductBrands), roleId);
            allPermissions.GetPermissions(typeof(Permissions.Products), roleId);
            allPermissions.GetPermissions(typeof(Permissions.CustomerCategories), roleId);
            allPermissions.GetPermissions(typeof(Permissions.CustomerZoneAreas), roleId);
            allPermissions.GetPermissions(typeof(Permissions.Customers), roleId);
            allPermissions.GetPermissions(typeof(Permissions.Warehouses), roleId);
            allPermissions.GetPermissions(typeof(Permissions.Suppliers), roleId);
            allPermissions.GetPermissions(typeof(Permissions.PurchaseOrders), roleId);
            allPermissions.GetPermissions(typeof(Permissions.PurchaseOrderDetails), roleId);
            allPermissions.GetPermissions(typeof(Permissions.Salesmen), roleId);
            allPermissions.GetPermissions(typeof(Permissions.PaymentTypes), roleId);
            allPermissions.GetPermissions(typeof(Permissions.SalesOrders), roleId);
            allPermissions.GetPermissions(typeof(Permissions.SalesOrderDetails), roleId);
            allPermissions.GetPermissions(typeof(Permissions.BillTransactions), roleId);
            allPermissions.GetPermissions(typeof(Permissions.ReturnProductQualities), roleId);
            allPermissions.GetPermissions(typeof(Permissions.ReturnOrders), roleId);
            allPermissions.GetPermissions(typeof(Permissions.ReturnOrderDetails), roleId);
            allPermissions.GetPermissions(typeof(Permissions.ExpenseTypes), roleId);
            allPermissions.GetPermissions(typeof(Permissions.ExpenseHeads), roleId);
            allPermissions.GetPermissions(typeof(Permissions.Expenses), roleId);
            allPermissions.GetPermissions(typeof(Permissions.CashFlowCategories), roleId);
            allPermissions.GetPermissions(typeof(Permissions.CashFlow), roleId);
            allPermissions.GetPermissions(typeof(Permissions.SupplierPayments), roleId);
            allPermissions.GetPermissions(typeof(Permissions.Reports), roleId);
            model.RoleClaims = allPermissions.OrderBy(p => p.Module).ToList();
            var role = await _roleManager.FindByIdAsync(roleId);
            //model.RoleId = roleId;
            var claims = await _roleManager.GetClaimsAsync(role);
            var allClaimValues = allPermissions.Select(a => a.Value).ToList();
            var roleClaimValues = claims.Select(a => a.Value).ToList();
            var authorizedClaims = allClaimValues.Intersect(roleClaimValues).ToList();
            foreach (var permission in allPermissions)
            {
                if (authorizedClaims.Any(a => a == permission.Value))
                {
                    permission.Selected = true;
                }
            }
            //model.RoleClaims = allPermissions;
            return View(model);
        }

        public async Task<IActionResult> Update(PermissionViewModel model)
        {
            var role = await _roleManager.FindByIdAsync(model.RoleId);
            var claims = await _roleManager.GetClaimsAsync(role);
            foreach (var claim in claims)
            {
                await _roleManager.RemoveClaimAsync(role, claim);
            }
            var selectedClaims = model.RoleClaims.Where(a => a.Selected).ToList();
            foreach (var claim in selectedClaims)
            {
                await _roleManager.AddPermissionClaim(role, claim.Value);
            }
            //return RedirectToAction("Index", new { roleId = model.RoleId });
            return RedirectToAction("Index", "Roles");
        }
    }
}

