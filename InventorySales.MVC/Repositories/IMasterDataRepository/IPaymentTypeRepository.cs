using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface IPaymentTypeRepository : IBaseRepository<PaymentType>
    {
        Task<bool> PaymentTypeExistsAsync(string paymentType);
    }
}
