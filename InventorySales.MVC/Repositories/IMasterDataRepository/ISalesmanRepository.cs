using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface ISalesmanRepository : IBaseRepository<Salesman>
    {
        Task<bool> SalesmanMobileNoExistsAsync(string mobileNo);
    }
}
