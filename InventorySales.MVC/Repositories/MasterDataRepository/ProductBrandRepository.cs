using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class ProductBrandRepository : BaseRepository<ProductBrand>, IProductBrandRepository
    {
        private readonly DatabaseContext _context;
        public ProductBrandRepository(DatabaseContext ctx, ILogger<ProductBrandRepository> logger)
            : base(ctx, logger) { _context = ctx; }

        public async Task<bool> ProductBrandExistsAsync(string productBrand)
        {
            return await _context.ProductBrands
                    .AnyAsync(uom => uom.BarandName == productBrand);
        }
    }
}
