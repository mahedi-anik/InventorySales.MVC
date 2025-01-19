using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface IRefundRepository : IBaseRepository<Refund>
    {
        Task<string> GetNextRefundNoAsync();
        Task<List<Refund>> GetAllWithRelatedDataAsync();
        Task<List<Refund>> FindByReturnNoAsync(string returnNo);
    }
}
