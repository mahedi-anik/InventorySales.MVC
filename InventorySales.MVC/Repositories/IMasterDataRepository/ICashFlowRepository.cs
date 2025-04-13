using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface ICashFlowRepository : IBaseRepository<CashFlow>
    {
        Task<List<CashFlow>> GetAllWithRelatedDataAsync();
    }
}
