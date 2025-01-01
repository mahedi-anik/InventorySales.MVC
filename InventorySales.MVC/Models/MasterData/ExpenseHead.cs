using InventorySales.MVC.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventorySales.MVC.Models.MasterData
{
    public class ExpenseHead : AuditTrailBase
    {
        public int? ExpenseTypeId { get; set; }
        [ForeignKey(nameof(ExpenseTypeId))]
        public virtual ExpenseType? ExpenseType { get; set; }
        public string? ExpenseHeadName { get; set; }
        public string? Remarks { get; set; }
    }
}
