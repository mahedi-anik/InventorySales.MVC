using InventorySales.MVC.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventorySales.MVC.Models.MasterData
{
    public class Expense : AuditTrailBase
    {
        public int? ExpenseTypeId { get; set; }
        [ForeignKey(nameof(ExpenseTypeId))]
        public virtual ExpenseType? ExpenseType { get; set; }
        public int? ExpenseHeadId { get; set; }
        [ForeignKey(nameof(ExpenseHeadId))]
        public virtual ExpenseHead? ExpenseHead { get; set; }
        public DateTime Date { get; set; }
        public decimal? ExpenseAmount { get; set; }
        public int? PaymentTypeId { get; set; }
        [ForeignKey(nameof(PaymentTypeId))]
        public virtual PaymentType? PaymentType { get; set; }
        public string? Remarks { get; set; }
    }
}
