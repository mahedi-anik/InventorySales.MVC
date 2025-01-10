using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class ExpenseHeadRepository : BaseRepository<ExpenseHead>, IExpenseHeadRepository
    {
        private readonly DatabaseContext _context;

        public ExpenseHeadRepository(DatabaseContext ctx, ILogger<ExpenseHeadRepository> logger) : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<bool> ExpenseHeadExistsAsync(int expenseTypeId, string expenseHeadName)
        {
            return await _context.ExpenseHeads
                   .AnyAsync(cza => cza.ExpenseTypeId == expenseTypeId && cza.ExpenseHeadName == expenseHeadName);
        }

        public async Task<List<ExpenseHead>> GetAllWithRelatedDataAsync()
        {
            return await _context.ExpenseHeads
                .Include(p => p.ExpenseType)
                .Where(p => p.IsActive)
                .OrderBy(p => p.ExpenseHeadName)
                .ToListAsync();
        }
    }
}
