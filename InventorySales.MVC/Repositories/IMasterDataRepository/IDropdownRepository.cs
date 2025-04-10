using InventorySales.MVC.Models.MasterData;
using static InventorySales.MVC.Models.Enums.Enums;

namespace InventorySales.MVC.Repositories.IMasterDataRepository
{
    public interface IDropdownRepository
    {
        Task<List<Customer>> GetCustomersAsync();
        Task<List<CustomerCategory>> GetCustomerCategoriesAsync();
        Task<List<CustomerZoneArea>> GetCustomerZoneAreasAsync();
        Task<List<Product>> GetProductsAsync();
        Task<List<ProductCategory>> GetCategoriesAsync();
        Task<List<ProductBrand>> GetBrandsAsync();
        Task<List<UnitOfMeasurement>> GetUnitsAsync();
        Task<List<Salesman>> GetSalesmenAsync();
        Task<List<Supplier>> GetSuppliersAsync();
        Task<List<Warehouse>> GetWarehousesAsync();
        Task<List<PaymentType>> GetPaymentTypesAsync();
        Task<List<ExpenseType>> GetExpenseTypesAsync();
        Task<List<ExpenseHead>> GetExpenseHeadsAsync();
        Task<List<ExpenseHead>> GetExpenseHeadsByExpenseTypeAsync(int expenseTypeId);
        Task<List<ReturnProductQuality>> GetReturnProductQualitiesAsync();
        Task<List<CashFlowCategory>> GetCashFlowCategoriesAsync();
        Task<List<CashFlowType>> GetCashFlowTypesAsync();
    }
}
