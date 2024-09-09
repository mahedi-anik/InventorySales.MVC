namespace InventorySales.MVC.Models.DTO
{
    public class StockRegisterViewModel
    {
        public string CategoryName { get; set; }
        public string ProductName { get; set; }
        public int ProductId { get; set; }
        public string SupplierName { get; set; }
        public string WarehouseName { get; set; }
        public int TotalPurchased { get; set; }
        public int TotalSold { get; set; }
        public int AvailableStock { get; set; }
        public int UnitPrice { get; set; }
        public decimal Amount { get; set; }
    }
}
