using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class BillTransactionRepository : BaseRepository<BillTransaction>, IBillTransactionRepository
    {
        private readonly DatabaseContext _context;
        public BillTransactionRepository(DatabaseContext ctx, ILogger<BillTransactionRepository> logger)
            : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<List<BillTransaction>> FindByInvoiceNoAsync(string invoiceNo)
        {
            return await _context.BillTransactions
                         .Where(bt => bt.InvoiceNo == invoiceNo)
                         .ToListAsync();
        }

        public async Task<List<BillTransaction>> GetAllWithRelatedDataAsync()
        {
            return await _context.BillTransactions
                .Include(p => p.Customer)
                .Include(p => p.PaymentType)
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.Id)
                .ToListAsync();
        }

        public async Task<string> GetNextBillNoAsync()
        {
            return await ExecuteScalarStoredProcedureAsync("GenerateBillNo");
        }
    }
}
