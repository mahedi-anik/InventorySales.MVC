using Microsoft.AspNetCore.Identity;
using InventorySales.MVC.Constants;
using System.Security.Claims;
using InventorySales.MVC.Models.Domain;

namespace InventorySales.MVC.Seeds
{
    public static class DefaultUsers
    {
        public static async Task SeedBasicUserAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            var defaultUser = new ApplicationUser
            {
                FirstName = "Basic",
                LastName = "User",
                UserName = "User",
                Email = "basicuser@gmail.com",
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
            };

            if (userManager.Users.All(u => u.Email != defaultUser.Email))
            {
                var user = await userManager.FindByEmailAsync(defaultUser.Email);
                if (user == null)
                {
                    await userManager.CreateAsync(defaultUser, "Basicuser@123");
                    await userManager.AddToRoleAsync(defaultUser, Roles.Basic.ToString());
                }
            }
        }

        public static async Task SeedSuperAdminAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            var defaultUser = new ApplicationUser
            {
                FirstName = "Mahedi",
                LastName = "Anik",
                UserName = "Anik",
                Email = "superadmin@gmail.com",
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
            };

            if (userManager.Users.All(u => u.Email != defaultUser.Email))
            {
                var user = await userManager.FindByEmailAsync(defaultUser.Email);
                if (user == null)
                {
                    await userManager.CreateAsync(defaultUser, "Admin@123");
                    await userManager.AddToRoleAsync(defaultUser, Roles.Basic.ToString());
                    await userManager.AddToRoleAsync(defaultUser, Roles.Admin.ToString());
                    await userManager.AddToRoleAsync(defaultUser, Roles.SuperAdmin.ToString());
                    await roleManager.SeedClaimsForSuperAdmin();
                }
            }
        }

        private static async Task SeedClaimsForSuperAdmin(this RoleManager<IdentityRole> roleManager)
        {
            var superAdminRole = await roleManager.FindByNameAsync(Roles.SuperAdmin.ToString());
            if (superAdminRole != null)
            {
                // Manually add each module constant
                var modules = new[]
                {
            Permissions.Modules.Companies,
            Permissions.Modules.Customers,
            Permissions.Modules.CustomerCategories,
            Permissions.Modules.CustomerZoneArea,
            Permissions.Modules.Products,
            Permissions.Modules.ProductBrands,
            Permissions.Modules.ProductCategories,
            Permissions.Modules.UnitOfMeasurements,
            Permissions.Modules.Salesmen,
            Permissions.Modules.Suppliers,
            Permissions.Modules.Warehouses,
            Permissions.Modules.PaymentTypes,
            Permissions.Modules.PurchaseOrders,
            Permissions.Modules.PurchaseOrderDetails,
            Permissions.Modules.SalesOrders,
            Permissions.Modules.SalesOrderDetails,
            Permissions.Modules.ReturnOrders,
            Permissions.Modules.ReturnOrderDetails,
            Permissions.Modules.ReturnProductQualities,
            Permissions.Modules.BillTransactions
        };

                foreach (var module in modules)
                {
                    await roleManager.AddPermissionClaim(superAdminRole, module);
                }
            }
        }


        private static async Task AddPermissionClaim(this RoleManager<IdentityRole> roleManager, IdentityRole role, string module)
        {
            var allClaims = await roleManager.GetClaimsAsync(role);
            var allPermissions = Permissions.GeneratePermissionsForModule(module);
            foreach (var permission in allPermissions)
            {
                if (!allClaims.Any(a => a.Type == "Permission" && a.Value == permission))
                {
                    await roleManager.AddClaimAsync(role, new Claim("Permission", permission));
                }
            }
        }
    }
}


