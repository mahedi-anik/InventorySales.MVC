using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface IReturnOrderRepository : IBaseRepository<ReturnOrder>
    {
        Task<string> GetNextReturnNoAsync();
        Task<List<ReturnOrder>> GetAllWithRelatedDataAsync();
    }
}
