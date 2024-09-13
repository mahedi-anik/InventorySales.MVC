using InventorySales.MVC.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventorySales.MVC.Models.MasterData
{
    public class BillTransaction : AuditTrailBase
    {
        public string? BillNo { get; set; }
        public int CustomerId { get; set; }
        [ForeignKey(nameof(CustomerId))]
        public virtual Customer? Customer { get; set; }
        public string? InvoiceNo { get; set; }
        public decimal BillAmount { get; set; }
        public string? Remarks { get; set; }
        public string? Month { get; set; }
        public string? Year { get; set; }
        public DateTime? Date { get; set; }
        public int PaymentTypeId { get; set; }
        [ForeignKey(nameof(PaymentTypeId))]
        public virtual PaymentType? PaymentType { get; set; }
    }
}
