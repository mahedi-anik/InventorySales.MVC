using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class CustomerCategoryRepository : BaseRepository<CustomerCategory>, ICustomerCategoryRepository
    {
        private readonly DatabaseContext _context;
        public CustomerCategoryRepository(DatabaseContext ctx, ILogger<CustomerCategoryRepository> logger) : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<bool> CustomerCategoryExistsAsync(string customerCategory)
        {
            return await _context.CustomerCategories
                    .AnyAsync(cc => cc.CategoryName == customerCategory);
        }
    }
}
