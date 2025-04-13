using InventorySales.MVC.Models;


public static class Permissions
{
    public static List<string> GeneratePermissionsForModule(string module)
    {
        return new List<string>()
        {
            $"Permissions.{module}.Create",
            $"Permissions.{module}.View",
            $"Permissions.{module}.Edit",
            //$"Permissions.{module}.Delete",
        };
    }
    public static class Companies
    {
        public const string View = "Permissions.Companies.View";
        public const string Create = "Permissions.Companies.Create";
        public const string Edit = "Permissions.Companies.Edit";
    }
    public static class Customers
    {
        public const string View = "Permissions.Customers.View";
        public const string Create = "Permissions.Customers.Create";
        public const string Edit = "Permissions.Customers.Edit";
    }
    public static class CustomerCategories
    {
        public const string View = "Permissions.CustomerCategories.View";
        public const string Create = "Permissions.CustomerCategories.Create";
        public const string Edit = "Permissions.CustomerCategories.Edit";
    }
    public static class CustomerZoneAreas
    {
        public const string View = "Permissions.CustomerZoneAreas.View";
        public const string Create = "Permissions.CustomerZoneAreas.Create";
        public const string Edit = "Permissions.CustomerZoneAreas.Edit";
    }
    public static class Products
    {
        public const string View = "Permissions.Products.View";
        public const string Create = "Permissions.Products.Create";
        public const string Edit = "Permissions.Products.Edit";
    }
    public static class ProductBrands
    {
        public const string View = "Permissions.ProductBrands.View";
        public const string Create = "Permissions.ProductBrands.Create";
        public const string Edit = "Permissions.ProductBrands.Edit";
    }
    public static class ProductCategories
    {
        public const string View = "Permissions.ProductCategories.View";
        public const string Create = "Permissions.ProductCategories.Create";
        public const string Edit = "Permissions.ProductCategories.Edit";
    }
    public static class UnitOfMeasurements
    {
        public const string View = "Permissions.UnitOfMeasurements.View";
        public const string Create = "Permissions.UnitOfMeasurements.Create";
        public const string Edit = "Permissions.UnitOfMeasurements.Edit";
    }
    public static class Salesmen
    {
        public const string View = "Permissions.Salesmen.View";
        public const string Create = "Permissions.Salesmen.Create";
        public const string Edit = "Permissions.Salesmen.Edit";
    }
    public static class Suppliers
    {
        public const string View = "Permissions.Suppliers.View";
        public const string Create = "Permissions.Suppliers.Create";
        public const string Edit = "Permissions.Suppliers.Edit";
    }
    public static class Warehouses
    {
        public const string View = "Permissions.Warehouses.View";
        public const string Create = "Permissions.Warehouses.Create";
        public const string Edit = "Permissions.Warehouses.Edit";
    }
    public static class PaymentTypes
    {
        public const string View = "Permissions.PaymentTypes.View";
        public const string Create = "Permissions.PaymentTypes.Create";
        public const string Edit = "Permissions.PaymentTypes.Edit";
    }
    public static class PurchaseOrders
    {
        public const string View = "Permissions.PurchaseOrders.View";
        public const string Create = "Permissions.PurchaseOrders.Create";
        public const string Edit = "Permissions.PurchaseOrders.Edit";
    }
    public static class PurchaseOrderDetails
    {
        public const string View = "Permissions.PurchaseOrderDetails.View";
        public const string Create = "Permissions.PurchaseOrderDetails.Create";
        public const string Edit = "Permissions.PurchaseOrderDetails.Edit";
    }
    public static class SalesOrders
    {
        public const string View = "Permissions.SalesOrders.View";
        public const string Create = "Permissions.SalesOrders.Create";
        public const string Edit = "Permissions.SalesOrders.Edit";
    }
    public static class SalesOrderDetails
    {
        public const string View = "Permissions.SalesOrderDetails.View";
        public const string Create = "Permissions.SalesOrderDetails.Create";
        public const string Edit = "Permissions.SalesOrderDetails.Edit";
    }
    public static class ReturnOrders
    {
        public const string View = "Permissions.ReturnOrders.View";
        public const string Create = "Permissions.ReturnOrders.Create";
        public const string Edit = "Permissions.ReturnOrders.Edit";
    }
    public static class ReturnOrderDetails
    {
        public const string View = "Permissions.ReturnOrderDetails.View";
        public const string Create = "Permissions.ReturnOrderDetails.Create";
        public const string Edit = "Permissions.ReturnOrderDetails.Edit";
    }
    public static class ReturnProductQualities
    {
        public const string View = "Permissions.ReturnProductQualities.View";
        public const string Create = "Permissions.ReturnProductQualities.Create";
        public const string Edit = "Permissions.ReturnProductQualities.Edit";
    }
    public static class BillTransactions
    {
        public const string View = "Permissions.BillTransactions.View";
        public const string Create = "Permissions.BillTransactions.Create";
        public const string Edit = "Permissions.BillTransactions.Edit";
    }
    public static class ExpenseTypes
    {
        public const string View = "Permissions.ExpenseTypes.View";
        public const string Create = "Permissions.ExpenseTypes.Create";
        public const string Edit = "Permissions.ExpenseTypes.Edit";
    }
    public static class ExpenseHeads
    {
        public const string View = "Permissions.ExpenseHeads.View";
        public const string Create = "Permissions.ExpenseHeads.Create";
        public const string Edit = "Permissions.ExpenseHeads.Edit";
    }
    public static class Expenses
    {
        public const string View = "Permissions.Expenses.View";
        public const string Create = "Permissions.Expenses.Create";
        public const string Edit = "Permissions.Expenses.Edit";
    }
    public static class CashFlowCategories
    {
        public const string View = "Permissions.CashFlowCategories.View";
        public const string Create = "Permissions.CashFlowCategories.Create";
        public const string Edit = "Permissions.CashFlowCategories.Edit";
    }
    public static class SupplierPayments
    {
        public const string View = "Permissions.SupplierPayments.View";
        public const string Create = "Permissions.SupplierPayments.Create";
        public const string Edit = "Permissions.SupplierPayments.Edit";
    }
    public static class CashFlow
    {
        public const string View = "Permissions.CashFlow.View";
        public const string Create = "Permissions.CashFlow.Create";
        public const string Edit = "Permissions.CashFlow.Edit";
    }

    public static class Reports
    {
        public const string PurchaseReportByChallanNo = "Permissions.Reports.PurchaseReportByChallanNo";
        public const string SalesReportByInvoiceNo = "Permissions.Reports.SalesReportByInvoiceNo";
        public const string StockRegisterReport = "Permissions.Reports.StockRegisterReport";
        public const string BillReceiveReportByBillNo = "Permissions.Reports.BillReceiveReportByBillNo";
        public const string DateWisePurchase = "Permissions.Reports.DateWisePurchase";
        public const string DateWiseSales = "Permissions.Reports.DateWiseSales";
        public const string DateWiseExpenses = "Permissions.Reports.DateWiseExpenses";
        public const string DateWiseIndividualTypeExpenses = "Permissions.Reports.DateWiseIndividualTypeExpenses";
        public const string DateWiseIndividualHeadExpenses = "Permissions.Reports.DateWiseIndividualHeadExpenses";
        public const string DateWiseReturnProducts = "Permissions.Reports.DateWiseReturnProducts";
        public const string DateQualityWiseReturnProducts = "Permissions.Reports.DateQualityWiseReturnProducts";
        public const string ReturnReportByReturnNo = "Permissions.Reports.ReturnReportByReturnNo";
        public const string ProductWiseStockHistory = "Permissions.Reports.ProductWiseStockHistory";
        public const string SalesmanWiseSalesHistory = "Permissions.Reports.SalesmanWiseSalesHistory";
        public const string ProfitLossSatement = "Permissions.Reports.ProfitLossSatement";
        public const string CashFlowSatement = "Permissions.Reports.CashFlowSatement";


    }
}
