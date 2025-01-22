using InventorySales.MVC.Models.MasterData;

namespace InventorySales.MVC.Models.DTO
{
    public class ReturnOrderViewModel
    {
        public ReturnOrder ReturnOrder { get; set; }
        public List<ReturnOrderDetail> ReturnOrderDetails { get; set; }
        public Refund? Refund { get; set; }
        public List<Customer> Customers { get; set; } = new List<Customer>();
        public List<PaymentType> PaymentTypes { get; set; } = new List<PaymentType>();
        public List<Product> Products { get; set; } = new List<Product>();
        public List<ReturnProductQuality> ReturnProductQualities { get; set; } = new List<ReturnProductQuality>();
    }
}
