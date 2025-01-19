using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class ReturnOrderRepository : BaseRepository<ReturnOrder>, IReturnOrderRepository
    {
        private readonly DatabaseContext _context;
        public ReturnOrderRepository(DatabaseContext ctx, ILogger<ReturnOrderRepository> logger)
            : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<List<ReturnOrder>> GetAllWithRelatedDataAsync()
        {
            return await _context.ReturnOrders
              .Include(p => p.SalesOrder)
              .Include(p => p.Customer)
              .Where(p => p.IsActive)
              .OrderByDescending(p => p.ReturnDate)
              .ToListAsync();
        }

        public async Task<string> GetNextReturnNoAsync()
        {
            return await ExecuteScalarStoredProcedureAsync("GenerateReturnNo");
        }
    }
}
