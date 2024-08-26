using InventorySales.MVC.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventorySales.MVC.Models.MasterData
{
    public class ReturnOrder : AuditTrailBase
    {
        public int SalesOrderId { get; set; }
        [ForeignKey(nameof(SalesOrderId))]
        public virtual SalesOrder SalesOrder { get; set; }
        public DateTime ReturnDate { get; set; }
        public decimal TotalAmount { get; set; }
        public virtual ICollection<ReturnOrderDetail>? ReturnOrderDetails { get; set; }
    }
}
