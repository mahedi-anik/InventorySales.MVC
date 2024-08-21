using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class ProductRepository:BaseRepository<Product>,IProductRepository
    {
        private readonly DatabaseContext _context;
        public ProductRepository(DatabaseContext ctx, DatabaseContext context) : base(ctx)
        {
            _context = context;
        }

        public async Task<bool> ProductExistsAsync(string productName)
        {
            return await _context.Products
                    .AnyAsync(p => p.ProductName == productName);
        }
    }
}
