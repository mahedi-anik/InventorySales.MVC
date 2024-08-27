namespace InventorySales.MVC.Constants
{
    public static class Permissions
    {
        public static List<string> GeneratePermissionsForModule(string module)
        {
            return new List<string>()
            {
                $"Permissions.{module}.Create",
                $"Permissions.{module}.View",
                $"Permissions.{module}.Edit",
                $"Permissions.{module}.Delete",
            };
        }

        public static class CompanyInfo
        {
            public const string View = "Permissions.CompanyInfo.View";
            public const string Create = "Permissions.CompanyInfo.Create";
            public const string Edit = "Permissions.CompanyInfo.Edit";
            public const string Delete = "Permissions.Products.Delete";
        }
    }
}
