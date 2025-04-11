using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;
using static InventorySales.MVC.Models.Enums.Enums;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface ICashFlowCategoryRepository : IBaseRepository<CashFlowCategory>
    {
        Task<bool> CashFlowCategoryExistsAsync(string CashFlowCategoryName, CashFlowType type);
    }
}
