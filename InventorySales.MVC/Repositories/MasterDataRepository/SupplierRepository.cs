using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class SupplierRepository : BaseRepository<Supplier>, ISupplierRepository
    {
        private readonly DatabaseContext _context;
        public SupplierRepository(DatabaseContext ctx, ILogger<SupplierRepository> logger)
            : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<bool> SupplierEmailExistsAsync(string email)
        {
            return await _context.Suppliers
                    .AnyAsync(s => s.Email == email);
        }

        public async Task<bool> SupplierMovileNoExistsAsync(string mobileNo)
        {
            return await _context.Suppliers
                    .AnyAsync(s => s.Mobile == mobileNo);
        }
    }
}
