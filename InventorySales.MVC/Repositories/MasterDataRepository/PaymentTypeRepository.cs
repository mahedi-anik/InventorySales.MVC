using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class PaymentTypeRepository : BaseRepository<PaymentType>, IPaymentTypeRepository
    {
        private readonly DatabaseContext _context;
        public PaymentTypeRepository(DatabaseContext ctx, ILogger<PaymentTypeRepository> logger) : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<bool> PaymentTypeExistsAsync(string paymentType)
        {
            return await _context.PaymentTypes
                   .AnyAsync(cza => cza.TypeName == paymentType);
        }
    }
}
