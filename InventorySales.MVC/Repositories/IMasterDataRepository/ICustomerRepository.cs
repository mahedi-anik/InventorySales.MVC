using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface ICustomerRepository : IBaseRepository<Customer>
    {
        Task<List<CustomerCategory>> GetCustomerCategoriesAsync();
        Task<List<CustomerZoneArea>> GetZoneAreaAsync();
        Task<List<Customer>> GetAllWithRelatedDataAsync();
        Task<bool> CustomerMobileNoExistsAsync(string mobileNo);
    }
}
