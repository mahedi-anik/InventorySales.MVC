using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        private readonly DatabaseContext _context;
        public ProductRepository(DatabaseContext ctx, ILogger<ProductRepository> logger)
        : base(ctx, logger)
        {
            _context = ctx;
        }
        public async Task<List<ProductCategory>> GetCategoriesAsync()
        {
            return await _context.Set<ProductCategory>().Where(c => c.IsActive).OrderBy(c => c.CategoryName).ToListAsync();
        }

        public async Task<List<ProductBrand>> GetBrandsAsync()
        {
            return await _context.Set<ProductBrand>().Where(b => b.IsActive).OrderBy(b => b.BarandName).ToListAsync();
        }

        public async Task<List<UnitOfMeasurement>> GetUnitsAsync()
        {
            return await _context.Set<UnitOfMeasurement>().Where(u => u.IsActive).OrderBy(u => u.MeasurementName).ToListAsync();
        }
        public async Task<List<Product>> GetAllWithRelatedDataAsync()
        {
            return await _context.Products
                .Include(p => p.ProductCategory)
                .Include(p => p.ProductBrand)
                .Include(p => p.UnitOfMeasurement)
                .Where(p => p.IsActive)
                .OrderBy(p => p.ProductName)
                .ToListAsync();
        }
        public async Task<bool> ProductExistsAsync(string productName)
        {
            return await _context.Products
                    .AnyAsync(p => p.ProductName == productName);
        }
    }
}
