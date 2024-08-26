using InventorySales.MVC.Models.Base;

namespace InventorySales.MVC.Models.MasterData
{
    public class CustomerCategory : AuditTrailBase
    {
        public string CategoryName { get; set; }
        public string? Description { get; set; }
        public virtual ICollection<Customer>? Customers { get; set; }
    }
}
