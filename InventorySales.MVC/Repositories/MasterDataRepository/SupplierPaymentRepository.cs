using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class SupplierPaymentRepository : BaseRepository<SupplierPayment>,ISupplierPaymentRepository
    {
        private readonly DatabaseContext _context;
        public SupplierPaymentRepository(DatabaseContext ctx, ILogger<SupplierPaymentRepository> logger) : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<List<SupplierPayment>> GetAllWithRelatedDataAsync()
        {
            return await _context.SupplierPayments
                .Include(sp => sp.Supplier)
                .Include(sp => sp.PaymentType)
                .ToListAsync();
        }
    }
}
