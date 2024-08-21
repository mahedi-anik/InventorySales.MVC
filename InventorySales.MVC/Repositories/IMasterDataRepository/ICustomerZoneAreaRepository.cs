using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface ICustomerZoneAreaRepository : IBaseRepository<CustomerZoneArea>
    {
        Task<bool> CustomerZoneAreaExistsAsync(string customerZoneArea);
    }
}
