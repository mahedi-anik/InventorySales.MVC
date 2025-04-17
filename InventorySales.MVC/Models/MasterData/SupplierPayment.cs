using InventorySales.MVC.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventorySales.MVC.Models.MasterData
{
    public class SupplierPayment : AuditTrailBase
    {
        public int SupplierId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public int PaymentTypeId { get; set; }
        public string? Description { get; set; }

        // Link to related entities (optional)
        public int? PurchaseOrderId { get; set; }
        public int? CashFlowId { get; set; }

        // Navigation properties
        public virtual Supplier? Supplier { get; set; }
        public virtual PaymentType? PaymentType { get; set; }
        public virtual ICollection<PurchaseOrder>? PurchaseOrder { get; set; }
    }

}
