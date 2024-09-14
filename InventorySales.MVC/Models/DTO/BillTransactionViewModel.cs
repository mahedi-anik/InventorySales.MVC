using InventorySales.MVC.Models.MasterData;

namespace InventorySales.MVC.Models.DTO
{
    public class BillTransactionViewModel
    {
        public BillTransaction BillTransaction { get; set; }
        public List<Customer> Customers { get; set; } = new List<Customer>();
        public List<PaymentType> PaymentTypes { get; set; } = new List<PaymentType>();
    }
}
