using InventorySales.MVC.Models.Base;
using static InventorySales.MVC.Models.Enums.Enums;

namespace InventorySales.MVC.Models.MasterData
{
    public class CashFlow : AuditTrailBase
    {
        public DateTime? TransactionDate { get; set; }
        public int CashFlowCategoryId { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }

        // Link to related entities (optional)
        public int? SupplierId { get; set; }
        public int? SalesOrderId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? ReturnOrderId { get; set; }
        public int? PaymentTypeId { get; set; }

        // Navigation properties
        public virtual Supplier? Supplier { get; set; }
        public virtual PaymentType? PaymentType { get; set; }
        public virtual CashFlowCategory? CashFlowCategory { get; set; }
        public virtual ICollection<SalesOrderDetail>? SalesOrderDetails { get; set; }
        public virtual ICollection<PurchaseOrder>? PurchaseOrders { get; set; }
        public virtual ICollection<ReturnOrderDetail>? ReturnOrderDetails { get; set; }
    }
}
