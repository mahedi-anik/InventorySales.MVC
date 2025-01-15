using System.Data;
using System.Data.SqlClient;

namespace InventorySales.MVC.Models.ReportServices
{
    public class ExpenseReportService
    {
        #region Fields
        private readonly string _connectionString;

        #endregion

        #region Ctor

        public ExpenseReportService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("conn");
        }

        #endregion

        #region Methods
        public DataTable GetDateWiseExpenses(string startDate, string endDate)
        {
            var dt = new DataTable();

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("DateWiseExpense", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public DataTable GetDateWiseIndividualExpenseTypeExpenses(int expenseTypeId,string startDate, string endDate)
        {
            var dt = new DataTable();

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("DateWiseIndiviualTypeExpense", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ExpenseType", expenseTypeId);
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public DataTable GetDateWiseIndividualExpenseHeadExpenses(int expenseHeadId, string startDate, string endDate)
        {
            var dt = new DataTable();

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand("DateWiseIndiviualHeadExpense", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ExpenseHead", expenseHeadId);
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);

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
