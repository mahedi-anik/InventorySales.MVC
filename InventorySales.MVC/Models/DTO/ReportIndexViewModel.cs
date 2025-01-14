using InventorySales.MVC.Models.MasterData;

namespace InventorySales.MVC.Models.DTO
{
    public class ReportIndexViewModel
    {
        public List<ExpenseType> ExpenseTypes { get; set; } = new List<ExpenseType>();
        public List<ExpenseHead> ExpenseHeads { get; set; } = new List<ExpenseHead>();
        public List<PaymentType> PaymentTypes { get; set; } = new List<PaymentType>();
    }
}
