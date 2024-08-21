using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface IProductBrandRepository : IBaseRepository<ProductBrand>
    {
        Task<bool> ProductBrandExistsAsync(string productBrand);
    }
}
