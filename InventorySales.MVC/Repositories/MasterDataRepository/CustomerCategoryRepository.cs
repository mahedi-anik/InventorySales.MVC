using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMaasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class CustomerCategoryRepository : BaseRepository<CustomerCategory>, ICustomerCategoryRepository
    {
        public CustomerCategoryRepository(DatabaseContext ctx) : base(ctx) { }
    }
}
