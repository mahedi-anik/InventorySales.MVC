namespace InventorySales.MVC.Models.DTO
{
    public class WeeklySalesComparison
    {
        public int DayOfWeek { get; set; }  // 0=Sunday, 1=Monday...6=Saturday
        public decimal CurrentWeekSales { get; set; }
        public decimal PreviousWeekSales { get; set; }
    }
}
