using InventorySales.MVC.Models.Base;

namespace InventorySales.MVC.Models.MasterData
{
    public class PaymentType : AuditTrailBase
    {
        public string? TypeName { get; set; }
        public string? Remarks { get; set; }
    }
}
