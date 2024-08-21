using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface ICustomerCategoryRepository : IBaseRepository<CustomerCategory>
    {
        Task<bool> CustomerCategoryExistsAsync(string customerCategory);
    }
}
