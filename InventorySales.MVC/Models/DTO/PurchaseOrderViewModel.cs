using InventorySales.MVC.Models.MasterData;

namespace InventorySales.MVC.Models.DTO
{
    public class PurchaseOrderViewModel
    {
        public PurchaseOrder PurchaseOrder { get; set; }
        public List<PurchaseOrderDetail> PurchaseOrderDetails { get; set; }
       
    }
}
