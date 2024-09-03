using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface IPurchaseOrderDetailRepository : IBaseRepository<PurchaseOrderDetail>
    {
        Task<List<PurchaseOrderDetail>> GetAllWithRelatedDataAsync();
    }
}
