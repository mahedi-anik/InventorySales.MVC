using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class RefundRepository : BaseRepository<Refund>, IRefundRepository
    {
        private readonly DatabaseContext _context;
        public RefundRepository(DatabaseContext ctx, ILogger<RefundRepository> logger)
            : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<List<Refund>> FindByReturnNoAsync(string returndNo)
        {
            return await _context.Refunds
                         .Where(bt => bt.RefundNo == returndNo)
                         .ToListAsync();
        }

        public async Task<List<Refund>> GetAllWithRelatedDataAsync()
        {
            return await _context.Refunds
                .Include(p => p.Customer)
                .Include(p => p.PaymentType)
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.Id)
                .ToListAsync();
        }

        public async Task<string> GetNextRefundNoAsync()
        {
            return await ExecuteScalarStoredProcedureAsync("GenerateRefundNo");
        }
    }
}
