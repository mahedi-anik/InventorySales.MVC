using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMaasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class ProductBrandRepository : BaseRepository<ProductBrand>, IProductBrandRepository
    {
        public ProductBrandRepository(DatabaseContext ctx) : base(ctx) { }
    }
}
