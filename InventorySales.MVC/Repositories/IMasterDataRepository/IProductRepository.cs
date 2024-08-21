using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface IProductRepository : IBaseRepository<Product>
    {
        Task<bool> ProductExistsAsync(string productName);

    }
}
