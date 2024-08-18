using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.Implementation
{
    public class ProductCategoryRepository : IProductCategoryRepository
    {
        #region Fields
        private readonly DatabaseContext _context;
        #endregion

        #region Ctor
        public ProductCategoryRepository(DatabaseContext context)
        {
            _context = context;
        }
        #endregion

        #region Methods
        public async Task<IEnumerable<ProductCategory>> GetAllAsync()
        {
            return await _context.Set<ProductCategory>().ToListAsync();
        }

        public async Task<ProductCategory?> GetByIdAsync(string id)
        {
            return await _context.Set<ProductCategory>().FindAsync(id);
        }

        public async Task<bool> ExistsAsync(string categoryName)
        {
            return await _context.Set<ProductCategory>().AnyAsync(pc => pc.CategoryName == categoryName);
        }

        public async Task AddAsync(ProductCategory productCategory)
        {
            _context.Set<ProductCategory>().Add(productCategory);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ProductCategory productCategory)
        {
            _context.Set<ProductCategory>().Update(productCategory);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id)
        {
            var productCategory = await GetByIdAsync(id);
            if (productCategory != null)
            {
                _context.Set<ProductCategory>().Remove(productCategory);
                await _context.SaveChangesAsync();
            }
        }

        #endregion
    }

}
