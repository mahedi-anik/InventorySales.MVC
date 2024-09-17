using System.Data;
using System.Data.SqlClient;

namespace InventorySales.MVC.Models.ReportServices
{
    public class InventoryReportServices
    {
        #region Fields
        private readonly string _connectionString;

        #endregion

        #region Ctor

        public InventoryReportServices(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("conn");
        }

        #endregion

        #region Methods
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

        public DataTable GetSalesOrderDetailsByInvoiceNo(string invoiceNo)
        {
            var dt = new DataTable();

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("GetSalesOrderDetailsByInvoiceNo", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@InvoiceNo", invoiceNo);

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public DataTable GetStockRegister()
        {
            var dt = new DataTable();

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("GetStockRegister", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public DataTable GetBillReceiveByBillNo(string billNo)
        {
            var dt = new DataTable();

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("GetBillReceiveByBillNo", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@BillNo", billNo);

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
