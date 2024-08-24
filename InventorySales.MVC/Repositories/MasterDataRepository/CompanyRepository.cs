using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class CompanyRepository : BaseRepository<Company>, ICompanyRepository
    {
        private readonly DatabaseContext _context;
        public CompanyRepository(DatabaseContext ctx, DatabaseContext context) : base(ctx)
        {
            _context = context;
        }
    }
}
