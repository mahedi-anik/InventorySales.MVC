using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;
using System.Data.Common;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface ISalesOrderRepository : IBaseRepository<SalesOrder>
    {
        Task<string> GetNextInvoiceNoAsync();
        Task<List<SalesOrder>> GetAllWithRelatedDataAsync();
        Task<SalesOrder> FindByInvoiceNoAsync(string invoiceNo);
    }
}
