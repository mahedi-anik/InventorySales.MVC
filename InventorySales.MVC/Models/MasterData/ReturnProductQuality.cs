using InventorySales.MVC.Models.Base;

namespace InventorySales.MVC.Models.MasterData
{
    public class ReturnProductQuality : AuditTrailBase
    {
        public string? ProductQuality { get; set; }
        public string? Remarks { get; set; }
    }
}
