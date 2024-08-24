using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface ISupplierRepository : IBaseRepository<Supplier>
    {
        Task<bool> SupplierMovileNoExistsAsync(string mobileNo);
        Task<bool> SupplierEmailExistsAsync(string email);
    }
}
