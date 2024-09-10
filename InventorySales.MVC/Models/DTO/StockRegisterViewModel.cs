namespace InventorySales.MVC.Models.DTO
{
    public class StockRegisterViewModel
    {
        public string CategoryName { get; set; }
        public string ProductName { get; set; }
        public string ProductId { get; set; }
        public string SupplierName { get; set; }
        public string WarehouseName { get; set; }
        public string TotalPurchased { get; set; }
        public string TotalSold { get; set; }
        public string AvailableStock { get; set; }
        public string UnitPrice { get; set; }
        public string Amount { get; set; }
    }
}
