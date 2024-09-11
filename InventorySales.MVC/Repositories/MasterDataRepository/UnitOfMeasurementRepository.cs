using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using InventorySales.MVC.Repositories.Implementation;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{

    public class UnitOfMeasurementRepository : BaseRepository<UnitOfMeasurement>, IUnitOfMeasurementRepository
    {
        private readonly DatabaseContext _context;
        public UnitOfMeasurementRepository(DatabaseContext ctx, ILogger<UnitOfMeasurementRepository> logger)
            : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<bool> MeasurementNameExistsAsync(string measurementName)
        {
            return await _context.UnitOfMeasurements
                .AnyAsync(uom => uom.MeasurementName == measurementName);
        }
    }

}
