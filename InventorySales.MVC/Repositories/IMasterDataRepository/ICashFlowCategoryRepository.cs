using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface ICashFlowCategoryRepository : IBaseRepository<CashFlowCategory>
    {
        Task<bool> CashFlowCategoryExistsAsync(string CashFlowCategoryName);
    }
}
