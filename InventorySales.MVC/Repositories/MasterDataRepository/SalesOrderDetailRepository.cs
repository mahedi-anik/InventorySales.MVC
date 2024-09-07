using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class SalesOrderDetailRepository : BaseRepository<SalesOrderDetail>, ISalesOrderDetailsRepository
    {
        private readonly DatabaseContext _context;
        public SalesOrderDetailRepository(DatabaseContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<SalesOrderDetail>> GetAllWithRelatedDataAsync()
        {
            return await _context.SalesOrderDetails
               .Include(p => p.Product)
               .Where(p => p.IsActive)
               .OrderByDescending(p => p.CreatedDate)
               .ToListAsync();
        }
    }
}
