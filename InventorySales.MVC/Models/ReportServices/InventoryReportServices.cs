using System.Data;
using System.Data.SqlClient;

namespace InventorySales.MVC.Models.ReportServices
{
    public class InventoryReportServices
    {
        private readonly string _connectionString;

        public InventoryReportServices(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("conn");
        }
        public DataTable GetPurchaseOrderDetailsByChallanNo(string challanNo)
        {
            var dt = new DataTable();

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("GetPurchaseOrderDetailsByChallanNo", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ChallanNo", challanNo);

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }
    }
}
