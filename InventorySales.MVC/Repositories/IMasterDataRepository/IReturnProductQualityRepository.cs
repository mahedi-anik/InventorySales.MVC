using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface IReturnProductQualityRepository : IBaseRepository<ReturnProductQuality>
    {
        Task<bool> ReturnProductQualityExistsAsync(string returnProductQuality);
    }
}
