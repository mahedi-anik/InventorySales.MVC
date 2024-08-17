using InventorySales.MVC.Models.Base;

namespace InventorySales.MVC.Models.MasterData
{
    public class CustomerZoneArea : AuditTrailBase
    {
        public string? AreaName { get; set; }
        public string? Description { get; set; }
    }
}
