using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class CustomerRepository : BaseRepository<Customer>, ICustomerRepository
    {
        private readonly DatabaseContext _context;
        public CustomerRepository(DatabaseContext ctx, ILogger<CustomerRepository> logger) : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<bool> CustomerMobileNoExistsAsync(string mobileNo)
        {
            return await _context.Customers
                    .AnyAsync(c => c.Mobile == mobileNo);
        }

        public async Task<List<CustomerCategory>> GetCustomerCategoriesAsync()
        {
            return await _context.Set<CustomerCategory>().Where(c => c.IsActive).OrderBy(c => c.CategoryName).ToListAsync();

        }

        public async Task<List<CustomerZoneArea>> GetZoneAreaAsync()
        {
            return await _context.Set<CustomerZoneArea>().Where(c => c.IsActive).OrderBy(c => c.AreaName).ToListAsync();

        }

        public async Task<List<Customer>> GetAllWithRelatedDataAsync()
        {
            return await _context.Customers
                .Include(c => c.CustomerCategory)
                .Include(c => c.CustomerZoneArea)
                .OrderBy(c => c.CustomerName)
                .ToListAsync();
        }
    }
}
