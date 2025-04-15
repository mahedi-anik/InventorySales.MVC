using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.EntityFrameworkCore;


namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class CashFlowRepository : BaseRepository<CashFlow> , ICashFlowRepository
    {
        private readonly DatabaseContext _context;
        public CashFlowRepository(DatabaseContext ctx, ILogger<CashFlowRepository> logger) : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<List<CashFlow>> GetAllWithRelatedDataAsync()
        {
            return await _context.CashFlows
                .Include(c => c.CashFlowCategory)
                .Include(c => c.PaymentType)
                .Include(c => c.SalesOrderDetails)
                .Include(c => c.PurchaseOrderDetails)
                .Include(c => c.ReturnOrderDetails)
                .OrderByDescending(c => c.TransactionDate)
                .ToListAsync();
        }
    }
    
}
