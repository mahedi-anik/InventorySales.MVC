using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class ExpenseRepository : BaseRepository<Expense>, IExpenseRepository
    {
        private readonly DatabaseContext _context;

        public ExpenseRepository(DatabaseContext ctx, ILogger<ExpenseRepository> logger) : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<List<Expense>> GetAllWithRelatedDataAsync()
        {
            return await _context.Expenses
                .Include(p => p.ExpenseType)
                .Include(p => p.ExpenseHead)
                .Include(p => p.PaymentType)
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.Date)
                .ToListAsync();
        }
    }
}
