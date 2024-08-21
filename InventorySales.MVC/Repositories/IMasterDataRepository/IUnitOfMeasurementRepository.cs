using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.Abstract;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface IUnitOfMeasurementRepository : IBaseRepository<UnitOfMeasurement>
    {
        Task<bool> MeasurementNameExistsAsync(string measurementName);
    }
}
