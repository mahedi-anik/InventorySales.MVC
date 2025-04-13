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
                FirstName = "Software",
                LastName = "Developer",
                UserName = "Developer",
                Email = "mahedianik7@gmail.com",
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
            };

            if (userManager.Users.All(u => u.Email != defaultUser.Email))
            {
                var user = await userManager.FindByEmailAsync(defaultUser.Email);
                if (user == null)
                {
                    await userManager.CreateAsync(defaultUser, "Admin@121996");
                    await userManager.AddToRoleAsync(defaultUser, Roles.Basic.ToString());
                    await userManager.AddToRoleAsync(defaultUser, Roles.Admin.ToString());
                    await userManager.AddToRoleAsync(defaultUser, Roles.SuperAdmin.ToString());
                    await roleManager.SeedClaimsForSuperAdmin();
                }
            }
        }

        private async static Task SeedClaimsForSuperAdmin(this RoleManager<IdentityRole> roleManager)
        {
            var adminRole = await roleManager.FindByNameAsync("SuperAdmin");

            // Add permissions for various modules
            await roleManager.AddPermissionClaim(adminRole, "Companies");
            await roleManager.AddPermissionClaim(adminRole, "Customers");
            await roleManager.AddPermissionClaim(adminRole, "CustomerCategories");
            await roleManager.AddPermissionClaim(adminRole, "CustomerZoneAreas");
            await roleManager.AddPermissionClaim(adminRole, "Products");
            await roleManager.AddPermissionClaim(adminRole, "ProductBrands");
            await roleManager.AddPermissionClaim(adminRole, "ProductCategories");
            await roleManager.AddPermissionClaim(adminRole, "UnitOfMeasurements");
            await roleManager.AddPermissionClaim(adminRole, "Salesmen");
            await roleManager.AddPermissionClaim(adminRole, "Suppliers");
            await roleManager.AddPermissionClaim(adminRole, "Warehouses");
            await roleManager.AddPermissionClaim(adminRole, "PaymentTypes");
            await roleManager.AddPermissionClaim(adminRole, "PurchaseOrders");
            await roleManager.AddPermissionClaim(adminRole, "PurchaseOrderDetails");
            await roleManager.AddPermissionClaim(adminRole, "SalesOrders");
            await roleManager.AddPermissionClaim(adminRole, "SalesOrderDetails");
            await roleManager.AddPermissionClaim(adminRole, "ReturnOrders");
            await roleManager.AddPermissionClaim(adminRole, "ReturnOrderDetails");
            await roleManager.AddPermissionClaim(adminRole, "ReturnProductQualities");
            await roleManager.AddPermissionClaim(adminRole, "BillTransactions");
            await roleManager.AddPermissionClaim(adminRole, "ExpenseTypes");
            await roleManager.AddPermissionClaim(adminRole, "ExpenseHeads");
            await roleManager.AddPermissionClaim(adminRole, "Expenses");
            await roleManager.AddPermissionClaim(adminRole, "CashFlowCategories");
            await roleManager.AddPermissionClaim(adminRole, "SupplierPayments");
            await roleManager.AddPermissionClaim(adminRole, "CashFlow");

            // Add report permissions directly without generating them
            var reports = new List<string>
            {
                Permissions.Reports.PurchaseReportByChallanNo,
                Permissions.Reports.SalesReportByInvoiceNo,
                Permissions.Reports.StockRegisterReport,
                Permissions.Reports.BillReceiveReportByBillNo,
                Permissions.Reports.DateWisePurchase,
                Permissions.Reports.DateWiseSales,
                Permissions.Reports.DateWiseExpenses,
                Permissions.Reports.DateWiseIndividualTypeExpenses,
                Permissions.Reports.DateWiseReturnProducts,
                Permissions.Reports.DateQualityWiseReturnProducts,
                Permissions.Reports.ReturnReportByReturnNo,
                Permissions.Reports.ProductWiseStockHistory,
                Permissions.Reports.SalesmanWiseSalesHistory,
                Permissions.Reports.ProfitLossSatement,
                Permissions.Reports.CashFlowSatement,
            };

            foreach (var report in reports)
            {
                await roleManager.AddClaimAsync(adminRole, new Claim("Permission", report));
            }
        }

        public static async Task AddPermissionClaim(this RoleManager<IdentityRole> roleManager, IdentityRole role, string module)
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


