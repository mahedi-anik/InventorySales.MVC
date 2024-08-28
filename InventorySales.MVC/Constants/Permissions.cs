using InventorySales.MVC.Models;

namespace InventorySales.MVC.Constants
{
    public static class Permissions
    {
        public static IEnumerable<string> GeneratePermissionsForModule(string module)
        {
            var permissions = new[] { "Create", "View", "Edit", "Delete" };
            return permissions.Select(permission => $"Permissions.{module}.{permission}");
        }

        private static readonly Dictionary<string, string[]> _modulesPermissions = new()
        {
            { "CompanyInfo", new[] { "View", "Create", "Edit", "Delete" } },
            { "Customer", new[] { "View", "Create", "Edit", "Delete" } },
            { "CustomerCategory", new[] { "View", "Create", "Edit", "Delete" } },
            { "CustomerZoneArea", new[] { "View", "Create", "Edit", "Delete" } },
            { "Product", new[] { "View", "Create", "Edit", "Delete" } },
            { "ProductBrand", new[] { "View", "Create", "Edit", "Delete" } },
            { "ProductCategory", new[] { "View", "Create", "Edit", "Delete" } },
            { "PurchaseOrder", new[] { "View", "Create", "Edit", "Delete" } },
            { "PurchaseOrderDetail", new[] { "View", "Create", "Edit", "Delete" } },
            { "ReturnOrder", new[] { "View", "Create", "Edit", "Delete" } },
            { "ReturnOrderDetail", new[] { "View", "Create", "Edit", "Delete" } },
            { "Salesman", new[] { "View", "Create", "Edit", "Delete" } },
            { "SalesOrder", new[] { "View", "Create", "Edit", "Delete" } },
            { "SalesOrderDetail", new[] { "View", "Create", "Edit", "Delete" } },
            { "Stock", new[] { "View", "Create", "Edit", "Delete" } },
            { "Supplier", new[] { "View", "Create", "Edit", "Delete" } },
            { "UnitOfMeasurement", new[] { "View", "Create", "Edit", "Delete" } },
            { "Warehouse", new[] { "View", "Create", "Edit", "Delete" } },
        };

        public static List<RoleClaimsViewModel> GetAllPermissions()
        {
            return _modulesPermissions.SelectMany(module => GeneratePermissionsForModule(module.Key)
                                             .Select(permission => new RoleClaimsViewModel { Value = permission }))
                                      .ToList();
        }
    }
}
