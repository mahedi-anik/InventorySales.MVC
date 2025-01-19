using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class ReturnProductQualityRepository : BaseRepository<ReturnProductQuality>, IReturnProductQualityRepository
    {
        private readonly DatabaseContext _context;
        public ReturnProductQualityRepository(DatabaseContext ctx, ILogger<ReturnProductQualityRepository> logger) : base(ctx, logger)
        {
            _context = ctx;

        }

        public async Task<bool> ReturnProductQualityExistsAsync(string returnProductQuality)
        {
            return await _context.ReturnProductQualities
                   .AnyAsync(cza => cza.ProductQuality == returnProductQuality);
        }
    }
}
