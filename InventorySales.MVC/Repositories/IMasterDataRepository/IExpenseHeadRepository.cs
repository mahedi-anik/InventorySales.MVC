using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface IExpenseHeadRepository : IBaseRepository<ExpenseHead>
    {
        Task<bool> ExpenseHeadExistsAsync(int expenseTypeId,string expenseHeadName);
    }
}
