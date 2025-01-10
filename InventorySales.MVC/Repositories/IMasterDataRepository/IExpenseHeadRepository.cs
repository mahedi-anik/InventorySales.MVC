using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface IExpenseHeadRepository : IBaseRepository<ExpenseHead>
    {
        Task<List<ExpenseHead>> GetAllWithRelatedDataAsync();
        Task<bool> ExpenseHeadExistsAsync(int expenseTypeId,string expenseHeadName);
    }
}
