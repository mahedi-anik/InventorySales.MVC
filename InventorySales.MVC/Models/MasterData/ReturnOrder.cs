using InventorySales.MVC.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventorySales.MVC.Models.MasterData
{
    public class ReturnOrder : AuditTrailBase
    {
        public string? ReturnNo { get; set; }
        public int? SalesOrderId { get; set; }
        //[ForeignKey(nameof(SalesOrderId))]
        //public virtual SalesOrder? SalesOrder { get; set; }
        public int CustomerId { get; set; }
        [ForeignKey(nameof(CustomerId))]
        public virtual Customer? Customer { get; set; }
        public DateTime ReturnDate { get; set; }
        public decimal TotalRefundAmount { get; set; }
        public int PaymentTypeId { get; set; }
        [ForeignKey(nameof(PaymentTypeId))]
        public virtual PaymentType? PaymentType { get; set; }
        public string? Remarks { get; set; }
        public virtual ICollection<ReturnOrderDetail>? ReturnOrderDetails { get; set; }
    }
}
