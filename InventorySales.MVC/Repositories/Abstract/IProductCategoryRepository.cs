using InventorySales.MVC.Models.MasterData;

namespace InventorySales.MVC.Repositories.Abstract
{
    public interface IProductCategoryRepository
    {
        Task<IEnumerable<ProductCategory>> GetAllAsync();
        Task<ProductCategory?> GetByIdAsync(string id);
        Task<bool> ExistsAsync(string categoryName);
        Task AddAsync(ProductCategory productCategory);
        Task UpdateAsync(ProductCategory productCategory);
        Task DeleteAsync(string id);
    }
}
