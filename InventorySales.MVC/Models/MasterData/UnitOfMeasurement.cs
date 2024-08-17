using InventorySales.MVC.Models.Base;

namespace InventorySales.MVC.Models.MasterData
{
    public class UnitOfMeasurement : AuditTrailBase
    {
        public string? MeasurementName { get; set; }
        public string? Description { get; set; }
    }
}
