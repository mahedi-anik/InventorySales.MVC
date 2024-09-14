using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.CodeAnalysis;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class BillTransactionRepository : BaseRepository<BillTransaction>, IBillTransactionRepository
    {
        private readonly DatabaseContext _context;
        public BillTransactionRepository(DatabaseContext ctx, ILogger<BillTransactionRepository> logger)
            : base(ctx, logger)
        {
            _context = ctx;
        }

        public async Task<string> CustomerDue(int customerId)
        {
            var connection = _context.Database.GetDbConnection();
            await using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT DueAmount FROM CustomersDue WHERE Id = @Id";
                command.Parameters.Add(new SqlParameter("@Id", customerId));
                command.CommandType = System.Data.CommandType.Text;

                if (connection.State != System.Data.ConnectionState.Open)
                {
                    await connection.OpenAsync();
                }

                var result = await command.ExecuteScalarAsync();
                return result != null ? $"{result}" : "0";
            }
        }

        public async Task<List<BillTransaction>> FindByInvoiceNoAsync(string invoiceNo)
        {
            return await _context.BillTransactions
                         .Where(bt => bt.InvoiceNo == invoiceNo)
                         .ToListAsync();
        }

        public async Task<List<BillTransaction>> GetAllWithRelatedDataAsync()
        {
            return await _context.BillTransactions
                .Include(p => p.Customer)
                .Include(p => p.PaymentType)
                .Where(p => p.IsActive && p.Remarks != "Cash Sales")
                .OrderByDescending(p => p.Id)
                .ToListAsync();
        }


        public async Task<string> GetNextBillNoAsync()
        {
            return await ExecuteScalarStoredProcedureAsync("GenerateBillNo");
        }
    }
}
