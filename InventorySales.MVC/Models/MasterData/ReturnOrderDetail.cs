using InventorySales.MVC.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventorySales.MVC.Models.MasterData
{
    public class ReturnOrderDetail : AuditTrailBase
    {
        public int ReturnOrderId { get; set; }
        [ForeignKey(nameof(ReturnOrderId))]
        public virtual ReturnOrder? ReturnOrder { get; set; }
        public int? SalesOrderDetailId { get; set; }
        [ForeignKey(nameof(SalesOrderDetailId))]
        public virtual SalesOrderDetail? SalesOrderDetail { get; set; }
        public int ProductId { get; set; }
        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }
        public int ProductQualityId { get; set; }
        [ForeignKey(nameof(ProductQualityId))]
        public virtual ReturnProductQuality? ReturnProductQuality { get; set; }
        public int ReturnQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal RefundAmount { get; set; }
    }
}
