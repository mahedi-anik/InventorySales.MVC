using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMaasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class CustomerZoneAreaRepository : BaseRepository<CustomerZoneArea>, ICustomerZoneAreaRepository
    {
        public CustomerZoneAreaRepository(DatabaseContext ctx) : base(ctx) { }
    }
}
