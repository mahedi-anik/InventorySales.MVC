using InventorySales.MVC.Models.MasterData;

namespace InventorySales.MVC.Models.DTO
{
    public class ExpenseHeadViewModel
    {
        public ExpenseHead ExpenseHead { get; set; }
        public List<ExpenseType> ExpenseTypes { get; set; } = new List<ExpenseType>();
    }
}
