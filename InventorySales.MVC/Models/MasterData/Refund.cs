using InventorySales.MVC.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventorySales.MVC.Models.MasterData
{
    public class Refund : AuditTrailBase
    {
        public string? RefundNo { get; set; }
        public string? ReturnNo { get; set; }
        public int? ReturnOrderId { get; set; }
        [ForeignKey(nameof(ReturnOrderId))]
        public virtual ReturnOrder? ReturnOrder { get; set; }
        public int CustomerId { get; set; }
        [ForeignKey(nameof(CustomerId))]
        public virtual Customer? Customer { get; set; }
        public decimal RefundAmount { get; set; }
        public int PaymentTypeId { get; set; }
        [ForeignKey(nameof(PaymentTypeId))]
        public virtual PaymentType? PaymentType { get; set; }
        public DateTime RefundDate { get; set; }
        public string? Remarks { get; set; }
    }
}
