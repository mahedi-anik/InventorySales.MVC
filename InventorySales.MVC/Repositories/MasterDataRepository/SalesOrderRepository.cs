using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class SalesOrderRepository : BaseRepository<SalesOrder>, ISalesOrderRepository
    {
        private readonly DatabaseContext _context;
        public SalesOrderRepository(DatabaseContext ctx, ILogger<SalesOrderRepository> logger)
            : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<SalesOrder> FindByInvoiceNoAsync(string invoiceNo)
        {
            return await _context.SalesOrders
                 .Include(p => p.Customer)
                 .Include(p => p.Salesman)
                 .Include(p => p.PaymentType)
                 .FirstOrDefaultAsync(p => p.InvoiceNo==invoiceNo);
        }

        public async Task<List<SalesOrder>> GetAllWithRelatedDataAsync()
        {
            return await _context.SalesOrders
                 .Include(p => p.Customer)
                 .Include(p => p.Salesman)
                 .Include(p => p.PaymentType)
                 .Where(p => p.IsActive)
                 .OrderByDescending(p => p.OrderDate)
                 .ToListAsync();
        }

        public async Task<string> GetNextInvoiceNoAsync()
        {
            return await ExecuteScalarStoredProcedureAsync("GenerateInvoiceNo");
        }


    }
}