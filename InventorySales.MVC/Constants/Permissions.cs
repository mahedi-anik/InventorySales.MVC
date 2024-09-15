using InventorySales.MVC.Models;

public static class Permissions
{
    public static List<string> GeneratePermissionsForModule(string module)
    {
        return new List<string>
        {
            $"Permissions.{module}.Create",
            $"Permissions.{module}.View",
            $"Permissions.{module}.Edit",
            $"Permissions.{module}.Delete"
        };
    }

    public static class Modules
    {
        public const string Companies = "Permissions.Companies";
        public const string Customers = "Permissions.Customers";
        public const string CustomerCategories = "Permissions.CustomerCategories";
        public const string CustomerZoneArea = "Permissions.CustomerZoneArea";
        public const string Products = "Permissions.Products";
        public const string ProductBrands = "Permissions.ProductBrands";
        public const string ProductCategories = "Permissions.ProductCategories";
        public const string UnitOfMeasurements = "Permissions.UnitOfMeasurements";
        public const string Salesmen = "Permissions.Salesmen";
        public const string Suppliers = "Permissions.Suppliers";
        public const string Warehouses = "Permissions.Warehouses";
        public const string PaymentTypes = "Permissions.PaymentTypes";
        public const string PurchaseOrders = "Permissions.PurchaseOrders";
        public const string PurchaseOrderDetails = "Permissions.PurchaseOrderDetails";
        public const string SalesOrders = "Permissions.SalesOrders";
        public const string SalesOrderDetails = "Permissions.SalesOrderDetails";
        public const string ReturnOrders = "Permissions.ReturnOrders";
        public const string ReturnOrderDetails = "Permissions.ReturnOrderDetails";
        public const string ReturnProductQualities = "Permissions.ReturnProductQualities";
        public const string BillTransactions = "Permissions.BillTransactions";
    }

    public static List<RoleClaimsViewModel> GetAllPermissions()
    {
        var modules = new[]
        {
            Modules.Companies,
            Modules.Customers,
            Modules.CustomerCategories,
            Modules.CustomerZoneArea,
            Modules.Products,
            Modules.ProductBrands,
            Modules.ProductCategories,
            Modules.UnitOfMeasurements,
            Modules.Salesmen,
            Modules.Suppliers,
            Modules.Warehouses,
            Modules.PaymentTypes,
            Modules.PurchaseOrders,
            Modules.PurchaseOrderDetails,
            Modules.SalesOrders,
            Modules.SalesOrderDetails,
            Modules.ReturnOrders,
            Modules.ReturnOrderDetails,
            Modules.ReturnProductQualities,
            Modules.BillTransactions
        };

        var permissions = new List<RoleClaimsViewModel>();

        foreach (var module in modules)
        {
            var modulePermissions = GeneratePermissionsForModule(module);
            foreach (var permission in modulePermissions)
            {
                permissions.Add(new RoleClaimsViewModel
                {
                    Type = module,
                    Value = permission,
                    Selected = false 
                });
            }
        }

        return permissions;
    }
}
