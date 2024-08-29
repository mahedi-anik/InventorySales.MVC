using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;


namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class PurchaseOrderRepository : BaseRepository<PurchaseOrder>, IPurchaseOrderRepository
    {
        private readonly DatabaseContext _context;
        public PurchaseOrderRepository(DatabaseContext ctx, DatabaseContext context) : base(ctx)
        {
            _context = context;
        }

        public async Task<string> GetNextChallanNoAsync()
        {
            return await ExecuteScalarStoredProcedureAsync("GenerateChallanNo");
        }
    }
}
