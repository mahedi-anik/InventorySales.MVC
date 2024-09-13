using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface IBillTransactionRepository : IBaseRepository<BillTransaction>
    {
        Task<string> GetNextBillNoAsync();
        Task<List<BillTransaction>> GetAllWithRelatedDataAsync();
        Task<List<BillTransaction>> FindByInvoiceNoAsync(string invoiceNo);
        Task<string> CustomerDue(int customerId);
    }
}
