using InventorySales.MVC.Models.MasterData;

namespace InventorySales.MVC.Models.DTO
{
    public class CashFlowViewModel
    {
        public CashFlow? CashFlow { get; set; }
        public List<PaymentType>? PaymentTypes { get; set; } = new List<PaymentType>();
        public List<CashFlowCategory> CashFlowCategories { get; set; } = new List<CashFlowCategory>();
        public List<SalesOrderDetail>? SalesOrderDetails { get; set; }
        public List<PurchaseOrderDetail>? PurchaseOrderDetails { get; set; }
        public List<ReturnOrderDetail>? ReturnOrderDetails { get; set; }
    }
}
