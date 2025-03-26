namespace InventorySales.MVC.Models.DTO
{
    public class StockInfo
    {
        public string AvailableStock { get; set; }
        public int SupplierId { get; set; }
		public string SupplierName { get; set; }
		public int WareHouseId { get; set; }
		public string WarehouseName { get; set; }
	}
}
