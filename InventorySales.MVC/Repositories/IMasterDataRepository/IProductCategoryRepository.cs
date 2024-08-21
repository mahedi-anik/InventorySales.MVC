using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface IProductCategoryRepository : IBaseRepository<ProductCategory>
    {
        Task<bool> ProductCategoryExistsAsync(string productCategory);
    }
}
