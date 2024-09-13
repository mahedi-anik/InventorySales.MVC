using InventorySales.MVC.Models.MasterData;

namespace InventorySales.MVC.Models.DTO
{
    public class SalesOrderViewModel
    {
        public SalesOrder SalesOrder { get; set; }
        public List<SalesOrderDetail> SalesOrderDetails { get; set; }
        public BillTransaction BillTransaction { get; set; }
        public List<Customer> Customers { get; set; } = new List<Customer>();
        public List<Salesman> Salesmen { get; set; } = new List<Salesman>();
        public List<PaymentType> PaymentTypes { get; set; } = new List<PaymentType>();
        public List<Product> Products { get; set; } = new List<Product>();
    }
}
