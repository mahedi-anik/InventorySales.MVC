using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;
using System.Data.Common;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface IPurchaseOrderRepository : IBaseRepository<PurchaseOrder>
    {
        Task<string> GetNextChallanNoAsync(DbTransaction transaction);
        Task<List<Product>> GetProductsAsync();
        Task<List<Supplier>> GetSuppliersAsync();
        Task<List<Warehouse>> GetWarehousesAsync();
        Task<List<PurchaseOrder>> GetAllWithRelatedDataAsync();
    }
}
