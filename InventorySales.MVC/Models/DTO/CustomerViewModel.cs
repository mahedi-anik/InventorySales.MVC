using InventorySales.MVC.Models.MasterData;

namespace InventorySales.MVC.Models.DTO
{
    public class CustomerViewModel
    {
        public Customer customer { get; set; }
        public List<CustomerCategory> Categories { get; set; } = new List<CustomerCategory>();
        public List<CustomerZoneArea> ZoneAreas { get; set; } = new List<CustomerZoneArea>();
    }
}
