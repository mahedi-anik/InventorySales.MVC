using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface IReturnOrderDetailRepository : IBaseRepository<ReturnOrderDetail>
    {
        Task<List<ReturnOrderDetail>> GetAllWithRelatedDataAsync();
    }
}
