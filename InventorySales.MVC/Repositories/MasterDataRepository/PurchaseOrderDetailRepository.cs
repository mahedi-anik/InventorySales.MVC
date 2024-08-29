using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class PurchaseOrderDetailRepository : BaseRepository<PurchaseOrderDetail>, IPurchaseOrderDetailRepository
    {
        public PurchaseOrderDetailRepository(DatabaseContext ctx) : base(ctx) { }

        // Implement any specific methods for PurchaseOrderDetail here if needed
    }
}
