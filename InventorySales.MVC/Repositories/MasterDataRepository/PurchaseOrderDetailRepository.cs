using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class PurchaseOrderDetailRepository : BaseRepository<PurchaseOrderDetail>, IPurchaseOrderDetailRepository
    {
        private readonly DatabaseContext _context;
        public PurchaseOrderDetailRepository(DatabaseContext ctx, ILogger<PurchaseOrderDetailRepository> logger) : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<List<PurchaseOrderDetail>> GetAllWithRelatedDataAsync()
        {
            return await _context.PurchaseOrderDetails
                //.Include(p => p.PurchaseOrder)
                .Include(p => p.Product)
                .Where(p => p.IsActive)
                .OrderBy(p => p.Product)
                .ToListAsync();
        }
    }
}
