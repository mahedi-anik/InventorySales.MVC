using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class ExpenseTypeRepository : BaseRepository<ExpenseType>, IExpenseTypeRepository
    {
        private readonly DatabaseContext _context;

        public ExpenseTypeRepository(DatabaseContext ctx, ILogger<ExpenseTypeRepository> logger) : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<bool> ExpenseTypeExistsAsync(string expenseTypeName)
        {
            return await _context.ExpenseTypes
                   .AnyAsync(cza => cza.ExpenseTypeName == expenseTypeName);
        }
    }
}
