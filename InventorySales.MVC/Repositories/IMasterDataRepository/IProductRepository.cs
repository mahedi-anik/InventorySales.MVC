using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface IProductRepository : IBaseRepository<Product>
    {
        Task<List<ProductCategory>> GetCategoriesAsync();
        Task<List<ProductBrand>> GetBrandsAsync();
        Task<List<UnitOfMeasurement>> GetUnitsAsync();
        Task<List<Product>> GetAllWithRelatedDataAsync();
        Task<bool> ProductExistsAsync(string productName);


    }
}
