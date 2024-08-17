using InventorySales.MVC.Models.Base;

namespace InventorySales.MVC.Models.MasterData
{
    public class ProductCategory : AuditTrailBase
    {
        public string? CategoryName { get; set; }
        public string? Description { get; set; }
    }
}
