using InventorySales.MVC.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventorySales.MVC.Models.MasterData
{
    public class Customer : AuditTrailBase
    {
        public int? CustomerCategoryId { get; set; }
        [ForeignKey(nameof(CustomerCategoryId))]
        public virtual CustomerCategory? CustomerCategory { get; set; }
        public string? CustomerName { get; set; }
        public int? CustomerZoneAreaId { get; set; }
        [ForeignKey(nameof(CustomerZoneAreaId))]
        public virtual CustomerZoneArea? CustomerZoneArea { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public virtual ICollection<SalesOrder>? SalesOrders { get; set; }
    }
}
