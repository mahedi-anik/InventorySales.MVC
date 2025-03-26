using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class SalesOrderDetailRepository : BaseRepository<SalesOrderDetail>, ISalesOrderDetailsRepository
    {
        private readonly DatabaseContext _context;
        public SalesOrderDetailRepository(DatabaseContext ctx, ILogger<SalesOrderDetailRepository> logger)
            : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<List<SalesOrderDetail>> FindByInvoiceNoAsync(string invoiceNo)
        {
            return await _context.SalesOrderDetails
                .Include(p => p.Product)
                .Where(bt => bt.SalesOrder.InvoiceNo == invoiceNo)
                .ToListAsync();
        }

        public async Task<List<SalesOrderDetail>> GetAllWithRelatedDataAsync()
        {
            return await _context.SalesOrderDetails
               .Include(p => p.Supplier)
               .Include(p => p.Warehouse)
               .Include(p => p.Product)
               .Where(p => p.IsActive)
               .OrderByDescending(p => p.CreatedDate)
               .ToListAsync();
        }

        public async Task<string> GetAvailableStockAsync(int productId)
        {
            var connection = _context.Database.GetDbConnection();
            await using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT AvailableStock FROM StockRegister WHERE ProductId = @ProductId";
                command.Parameters.Add(new SqlParameter("@ProductId", productId));
                command.CommandType = System.Data.CommandType.Text;

                if (connection.State != System.Data.ConnectionState.Open)
                {
                    await connection.OpenAsync();
                }

                var result = await command.ExecuteScalarAsync();
                return result != null ? $"{result}" : "0";
            }
        }
        public async Task<List<StockInfo>> GetAvailableStocksAsync(int productId)
        {
            var connection = _context.Database.GetDbConnection();
            var availableStocks = new List<StockInfo>();

            await using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT AvailableStock,SupplierId,SupplierName,WareHouseId,WarehouseName FROM StockRegister WHERE ProductId = @ProductId";
                command.Parameters.Add(new SqlParameter("@ProductId", productId));
                command.CommandType = System.Data.CommandType.Text;

                if (connection.State != System.Data.ConnectionState.Open)
                {
                    await connection.OpenAsync();
                }

                await using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        availableStocks.Add(new StockInfo
                        {
                            AvailableStock = reader.GetString(0),
                            SupplierId = reader.GetInt32(1),
							SupplierName= reader.GetString(2),
							WareHouseId = reader.GetInt32(3),
							WarehouseName = reader.GetString(4),
						});
                    }
                }
            }

            return availableStocks.Count > 0 ? availableStocks : new List<StockInfo> { new StockInfo { AvailableStock = "0", SupplierId = 0, WareHouseId = 0 } };
        }

    }
}
