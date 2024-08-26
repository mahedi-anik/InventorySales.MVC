using InventorySales.MVC.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventorySales.MVC.Models.MasterData
{
    public class SalesOrder : AuditTrailBase
    {
        public int CustomerId { get; set; }
        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; }
        public int SalesmanId { get; set; }
        [ForeignKey(nameof(SalesmanId))]
        public virtual Salesman Salesman { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public virtual ICollection<SalesOrderDetail>? SalesOrderDetails { get; set; }  
    }
}
