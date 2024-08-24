using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class SalesmanRepository : BaseRepository<Salesman>, ISalesmanRepository
    {
        private readonly DatabaseContext _context;
        public SalesmanRepository(DatabaseContext ctx, DatabaseContext context) : base(ctx)
        {
            _context = context;
        }

        public async Task<bool> SalesmanMobileNoExistsAsync(string mobileNo)
        {
            return await _context.Salesmen
                    .AnyAsync(s => s.Mobile == mobileNo);
        }
    }
}
