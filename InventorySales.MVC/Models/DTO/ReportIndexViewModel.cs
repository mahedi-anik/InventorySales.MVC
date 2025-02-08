using InventorySales.MVC.Models.MasterData;

namespace InventorySales.MVC.Models.DTO
{
    public class ReportIndexViewModel
    {
        public List<Product> Products { get; set; } = new List<Product>();
        public List<Supplier> Suppliers { get; set; } = new List<Supplier>();
        public List<Salesman> Salesmen { get; set; } = new List<Salesman>();
        public List<Customer> Customers { get; set; } = new List<Customer>();
        public List<ExpenseType> ExpenseTypes { get; set; } = new List<ExpenseType>();
        public List<ExpenseHead> ExpenseHeads { get; set; } = new List<ExpenseHead>();
        public List<PaymentType> PaymentTypes { get; set; } = new List<PaymentType>();
    }
}
