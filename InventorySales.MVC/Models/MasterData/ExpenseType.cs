using InventorySales.MVC.Models.Base;

namespace InventorySales.MVC.Models.MasterData
{
    public class ExpenseType : AuditTrailBase
    {
        public string? ExpenseTypeName { get; set; }
        public string? Remarks { get; set; }

    }
}
