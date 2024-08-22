using InventorySales.MVC.Models.MasterData;

namespace InventorySales.MVC.Models.DTO
{
    public class ProductViewModel
    {
        public Product Product { get; set; }
        public List<ProductCategory> Categories { get; set; } = new List<ProductCategory>();
        public List<ProductBrand> Brands { get; set; } = new List<ProductBrand>();
        public List<UnitOfMeasurement> Units { get; set; } = new List<UnitOfMeasurement>();
    }
}
