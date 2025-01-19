using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class ReturnOrderDetailRepository : BaseRepository<ReturnOrderDetail>, IReturnOrderDetailRepository
    {
        private readonly DatabaseContext _context;
        public ReturnOrderDetailRepository(DatabaseContext ctx, ILogger<ReturnOrderDetailRepository> logger)
            : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<List<ReturnOrderDetail>> GetAllWithRelatedDataAsync()
        {
            return await _context.ReturnOrderDetails
               .Include(p => p.Product)
               .Include(p => p.ReturnProductQuality)
               .Where(p => p.IsActive)
               .OrderByDescending(p => p.CreatedDate)
               .ToListAsync();
        }
    }
}
