namespace InventorySales.MVC.Models.DTO
{
    public class MonthlySalesData
    {
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }
        public decimal CurrentYearTotal { get; set; }
        public decimal PreviousYearTotal { get; set; }
    }
}
