using InventorySales.MVC.Models.Base;
using static InventorySales.MVC.Models.Enums.Enums;

namespace InventorySales.MVC.Models.MasterData
{
    public class CashFlowCategory  : AuditTrailBase
    {
        public string? CashFlowCategoryName { get; set; } // Sales Revenue, Supplier Payments, Returns, etc.
        public CashFlowType Type { get; set; } // Income or Expense
    }
}
