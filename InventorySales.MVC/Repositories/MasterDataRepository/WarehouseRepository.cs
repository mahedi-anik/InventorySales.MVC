using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class WarehouseRepository : BaseRepository<Warehouse>, IWarehouseRepository
    {
        private readonly DatabaseContext _context;
        public WarehouseRepository(DatabaseContext ctx, ILogger<WarehouseRepository> logger)
            : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<bool> WarehouseNameExistsAsync(string warehouseName)
        {
            return await _context.Warehouses
                    .AnyAsync(c => c.WarehouseName == warehouseName);
        }
    }
}
