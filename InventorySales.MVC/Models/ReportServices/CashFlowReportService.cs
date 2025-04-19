using System.Data;
using System.Data.SqlClient;

namespace InventorySales.MVC.Models.ReportServices
{
    public class CashFlowReportService
    {
        #region Fields
        private readonly string _connectionString;

        #endregion

        #region Ctor

        public CashFlowReportService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("conn");
        }

        #endregion

        #region Methods
       
        public DataTable GetSupplierWiseLedger(string startDate, string endDate, int supplierId)
        {
            var dt = new DataTable();

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("SupplierLedgerHistory", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                    cmd.Parameters.AddWithValue("@SupplierId", supplierId);

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }













        #endregion
    }
}
