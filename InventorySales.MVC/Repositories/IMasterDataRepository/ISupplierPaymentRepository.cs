using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface ISupplierPaymentRepository : IBaseRepository<SupplierPayment>
    {
        Task<List<SupplierPayment>> GetAllWithRelatedDataAsync();
    }
}
