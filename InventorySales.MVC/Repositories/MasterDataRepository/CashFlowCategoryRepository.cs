using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.EntityFrameworkCore;
using static InventorySales.MVC.Models.Enums.Enums;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class CashFlowCategoryRepository : BaseRepository<CashFlowCategory>, ICashFlowCategoryRepository
    {
        private readonly DatabaseContext _context;

        public CashFlowCategoryRepository(DatabaseContext ctx, ILogger<CashFlowCategoryRepository> logger) : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<bool> CashFlowCategoryExistsAsync(string cashFlowCategoryName, CashFlowType type)
        {
            return await _context.CashFlowCategories
                   .AnyAsync(cza => cza.CashFlowCategoryName == cashFlowCategoryName && cza.Type == type);
        }


    }
    
}
