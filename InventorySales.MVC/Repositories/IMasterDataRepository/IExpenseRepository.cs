using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface IExpenseRepository : IBaseRepository<Expense>
    {
        Task<List<Expense>> GetAllWithRelatedDataAsync();
    }
}
