using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface ISalesOrderDetailsRepository : IBaseRepository<SalesOrderDetail>
    {
        Task<List<SalesOrderDetail>> GetAllWithRelatedDataAsync();
        Task<string> GetAvailableStockAsync(int productId);
        Task<List<StockInfo>> GetAvailableStocksAsync(int productId);
        Task<List<SalesOrderDetail>> FindByInvoiceNoAsync(string invoiceNo);
    }
}
