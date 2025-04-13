using InventorySales.MVC.Models.MasterData;

namespace InventorySales.MVC.Models.DTO
{
    public class SupplierPaymentViewModel
    {
        public SupplierPayment SupplierPayment { get; set; }
        public List<Supplier> Suppliers { get; set; } = new List<Supplier>();
        public List<PaymentType> PaymentTypes { get; set; } = new List<PaymentType>();
        public List<PurchaseOrderDetail> PurchaseOrderDetails { get; set; }

    }
}
