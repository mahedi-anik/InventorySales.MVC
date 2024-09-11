using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class PurchaseOrderRepository : BaseRepository<PurchaseOrder>, IPurchaseOrderRepository
    {
        private readonly DatabaseContext _context;
        public PurchaseOrderRepository(DatabaseContext ctx, ILogger<PurchaseOrderRepository> logger)
            : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<List<PurchaseOrder>> GetAllWithRelatedDataAsync()
        {
            return await _context.PurchaseOrders
                .Include(p => p.Supplier)
                .Include(p => p.Warehouse)
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.OrderDate)
                .ToListAsync();
        }

        public async Task<string> GetNextChallanNoAsync(DbTransaction transaction)
        {
            return await ExecuteScalarStoredProcedureAsync("GenerateChallanNo", transaction);
        }


        public async Task<List<Product>> GetProductsAsync()
        {
            return await _context.Set<Product>().Where(c => c.IsActive).OrderBy(c => c.ProductName).ToListAsync();
        }

        public async Task<List<Supplier>> GetSuppliersAsync()
        {
            return await _context.Set<Supplier>().Where(c => c.IsActive).OrderBy(c => c.SupplierName).ToListAsync();
        }

        public async Task<List<Warehouse>> GetWarehousesAsync()
        {
            return await _context.Set<Warehouse>().Where(c => c.IsActive).OrderBy(c => c.WarehouseName).ToListAsync();
        }
    }
}
