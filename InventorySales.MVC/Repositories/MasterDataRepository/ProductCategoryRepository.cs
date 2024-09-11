using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class ProductCategoryRepository : BaseRepository<ProductCategory>, IProductCategoryRepository
    {
        private readonly DatabaseContext _context;
        public ProductCategoryRepository(DatabaseContext ctx, ILogger<ProductCategoryRepository> logger)
            : base(ctx, logger) { _context = ctx; }

        public async Task<bool> ProductCategoryExistsAsync(string productCategory)
        {
            return await _context.ProductCategories
                    .AnyAsync(uom => uom.CategoryName == productCategory);
        }
    }
}
