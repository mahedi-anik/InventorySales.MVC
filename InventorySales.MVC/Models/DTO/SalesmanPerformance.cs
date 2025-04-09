namespace InventorySales.MVC.Models.DTO
{
    public class SalesmanPerformance
    {
        public int SalesmanId { get; set; }
        public string SalesmanName { get; set; }
        public decimal CurrentMonthSales { get; set; }
        public decimal PreviousMonthSales { get; set; }
    }
}
