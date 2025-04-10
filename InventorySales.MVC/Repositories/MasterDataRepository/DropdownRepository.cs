using InventorySales.MVC.Models.Domain;
using InventorySales.MVC.Models.Enums;
using InventorySales.MVC.Models.MasterData;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Repositories.MasterDataRepository
{
    public class DropdownRepository : IDropdownRepository
    {
        private readonly DatabaseContext _context;
        public DropdownRepository(DatabaseContext context)
        {
            _context = context;
        }
        public async Task<List<ProductBrand>> GetBrandsAsync()
        {
            return await _context.Set<ProductBrand>().
                Where(c => c.IsActive).OrderBy(c => c.BarandName).ToListAsync();
        }

        public async Task<List<CashFlowCategory>> GetCashFlowCategoriesAsync()
        {
            return await _context.Set<CashFlowCategory>().
                Where(c => c.IsActive).OrderBy(c => c.CashFlowCategoryName).ToListAsync();
        }

        public async Task<List<Enums.CashFlowType>> GetCashFlowTypesAsync()
        {
            return Enum.GetValues(typeof(Enums.CashFlowType))
               .Cast<Enums.CashFlowType>()
               .ToList();
        }

        public async Task<List<ProductCategory>> GetCategoriesAsync()
        {
            return await _context.Set<ProductCategory>().
                Where(c => c.IsActive).OrderBy(c => c.CategoryName).ToListAsync();
        }

        public async Task<List<CustomerCategory>> GetCustomerCategoriesAsync()
        {
            return await _context.Set<CustomerCategory>().
               Where(c => c.IsActive).OrderBy(c => c.CategoryName).ToListAsync();
        }

        public async Task<List<Customer>> GetCustomersAsync()
        {
            return await _context.Set<Customer>().
               Where(c => c.IsActive).OrderBy(c => c.CustomerName).ToListAsync();
        }

        public async Task<List<CustomerZoneArea>> GetCustomerZoneAreasAsync()
        {
            return await _context.Set<CustomerZoneArea>().
               Where(c => c.IsActive).OrderBy(c => c.AreaName).ToListAsync();
        }

        public async Task<List<ExpenseHead>> GetExpenseHeadsAsync()
        {
            return await _context.Set<ExpenseHead>().
               Where(c => c.IsActive).OrderBy(c => c.ExpenseHeadName).ToListAsync();
        }

        public async Task<List<ExpenseHead>> GetExpenseHeadsByExpenseTypeAsync(int expenseTypeId)
        {
            return await _context.Set<ExpenseHead>().
              Where(c => c.ExpenseTypeId == expenseTypeId && c.IsActive).OrderBy(c => c.ExpenseHeadName).ToListAsync();
        }

        public async Task<List<ExpenseType>> GetExpenseTypesAsync()
        {
            return await _context.Set<ExpenseType>().
               Where(c => c.IsActive).OrderBy(c => c.ExpenseTypeName).ToListAsync();
        }

        public async Task<List<PaymentType>> GetPaymentTypesAsync()
        {
            return await _context.Set<PaymentType>().
               Where(c => c.IsActive).OrderBy(c => c.TypeName).ToListAsync();
        }

        public async Task<List<Product>> GetProductsAsync()
        {
            return await _context.Set<Product>().
               Where(c => c.IsActive).OrderBy(c => c.ProductName).ToListAsync();
        }

        public async Task<List<ReturnProductQuality>> GetReturnProductQualitiesAsync()
        {
            return await _context.Set<ReturnProductQuality>().
               Where(c => c.IsActive).OrderBy(c => c.ProductQuality).ToListAsync();
        }

        public async Task<List<Salesman>> GetSalesmenAsync()
        {
            return await _context.Set<Salesman>().
               Where(c => c.IsActive).OrderBy(c => c.SalesmanName).ToListAsync();
        }

        public async Task<List<Supplier>> GetSuppliersAsync()
        {
            return await _context.Set<Supplier>().
               Where(c => c.IsActive).OrderBy(c => c.SupplierName).ToListAsync();
        }

        public async Task<List<UnitOfMeasurement>> GetUnitsAsync()
        {
            return await _context.Set<UnitOfMeasurement>().
               Where(c => c.IsActive).OrderBy(c => c.MeasurementName).ToListAsync();
        }

        public async Task<List<Warehouse>> GetWarehousesAsync()
        {
            return await _context.Set<Warehouse>().
               Where(c => c.IsActive).OrderBy(c => c.WarehouseName).ToListAsync();
        }
    }
}
