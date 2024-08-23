using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class CustomerZoneAreaRepository : BaseRepository<CustomerZoneArea>, ICustomerZoneAreaRepository
    {
        private readonly DatabaseContext _context;
        public CustomerZoneAreaRepository(DatabaseContext ctx, DatabaseContext context) : base(ctx)
        {
            _context = context;
        }

        public async Task<bool> CustomerZoneAreaExistsAsync(string customerZoneArea)
        {
            return await _context.CustomerZoneAreas
                    .AnyAsync(cza => cza.AreaName == customerZoneArea);
        }
    }
}
