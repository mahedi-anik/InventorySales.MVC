using InventorySales.MVC.Models.MasterData;

namespace InventorySales.MVC.Models.DTO
{
    public class PurchaseOrderViewModel
    {
        public PurchaseOrder PurchaseOrder { get; set; }
        public List<PurchaseOrderDetail> PurchaseOrderDetails { get; set; }
        public List<Supplier> Suppliers { get; set; } = new List<Supplier>();
        public List<Warehouse> Warehouses { get; set; } = new List<Warehouse>();
        public List<Product> Products { get; set; } = new List<Product>();
    }
}
