using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    namespace InventorySales.MVC.Repositories.MasterDataRepository
    {
        public class UnitOfMeasurementRepository : BaseRepository<UnitOfMeasurement>, IUnitOfMeasurementRepository
        {
            private readonly DatabaseContext _context;
            public UnitOfMeasurementRepository(DatabaseContext ctx, DatabaseContext context) : base(ctx)
            {
                _context = context;
            }

            public async Task<bool> MeasurementNameExistsAsync(string measurementName)
            {
                return await _context.UnitOfMeasurements
                    .AnyAsync(uom => uom.MeasurementName == measurementName);
            }
        }
    }
}
