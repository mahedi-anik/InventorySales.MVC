using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface IExpenseTypeRepository : IBaseRepository<ExpenseType>
    {
        Task<bool> ExpenseTypeExistsAsync(string expenseTypeName);
    }
}
