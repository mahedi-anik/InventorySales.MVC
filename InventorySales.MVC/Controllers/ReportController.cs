using AspNetCore.Reporting;
using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Models.ReportServices;
using InventorySales.MVC.Repositories.IMasterDataRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        #region Fields
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<ReportController> _logger;
        private readonly InventoryReportServices _inventoryReportServices;
        private readonly IDropdownRepository _dropdownRepository;
        private readonly ExpenseReportService _expenseReportService;
        private readonly CashFlowReportService _cashFlowReportService;

        #endregion

        #region Ctor
        public ReportController(IWebHostEnvironment webHostEnvironment, ILogger<ReportController> logger, IConfiguration configuration, IDropdownRepository dropdownRepository)
        {
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
            _inventoryReportServices = new InventoryReportServices(configuration);
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            _dropdownRepository = dropdownRepository;
            _expenseReportService = new ExpenseReportService(configuration);
            _cashFlowReportService = new CashFlowReportService(configuration);
        }
        #endregion

        #region Sales & Purchase Reports Methods

        public async Task<IActionResult> Index()
        {
            var viewModel = new ReportIndexViewModel
            {
                Products = await _dropdownRepository.GetProductsAsync(),
                Suppliers = await _dropdownRepository.GetSuppliersAsync(),
                Salesmen = await _dropdownRepository.GetSalesmenAsync(),
                Customers = await _dropdownRepository.GetCustomersAsync(),
                ExpenseTypes = await _dropdownRepository.GetExpenseTypesAsync(),
                ExpenseHeads = await _dropdownRepository.GetExpenseHeadsAsync()
            };

            // Check if the current user has permission
            ViewBag.PurchaseReportByChallanNo = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.PurchaseReportByChallanNo");
            ViewBag.SalesReportByInvoiceNo = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.SalesReportByInvoiceNo");
            ViewBag.StockRegisterReport = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.StockRegisterReport");
            ViewBag.BillReceiveReportByBillNo = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.BillReceiveReportByBillNo");
            ViewBag.DateWisePurchase = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.DateWisePurchase");
            ViewBag.DateWiseSales = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.DateWiseSales");
            ViewBag.DateWiseExpenses = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.DateWiseExpenses");
            ViewBag.DateWiseIndividualTypeExpenses = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.DateWiseIndividualTypeExpenses");
            ViewBag.DateWiseIndividualHeadExpenses = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.DateWiseIndividualHeadExpenses");
            ViewBag.DateWiseReturnProducts = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.DateWiseReturnProducts");
            ViewBag.DateQualityWiseReturnProducts = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.DateQualityWiseReturnProducts");
            ViewBag.ReturnReportByReturnNo = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.ReturnReportByReturnNo");
            ViewBag.ProductWiseStockHistory = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.ProductWiseStockHistory");
            ViewBag.SalesmanWiseSalesHistory = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.SalesmanWiseSalesHistory");
            ViewBag.ProfitLossSatement = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.ProfitLossSatement");
            ViewBag.CashFlowSatement = User.HasClaim(c => c.Type == "Permission" && c.Value == "Permissions.Reports.CashFlowSatement");

            return View(viewModel);
        }


        public IActionResult PurchaseReportByChallanNo(string challanNo)
        {
            var dt = new DataTable();
            dt = _inventoryReportServices.GetPurchaseOrderDetailsByChallanNo(challanNo);

            string mimeType = "application/pdf"; // Specify the MIME type for PDF
            int extension = 1; // File extension type for the report
            var path = $"{_webHostEnvironment.WebRootPath}\\Reports\\PurchaseOrderReport.rdlc";

            Dictionary<string, string> parameters = new Dictionary<string, string>
            {
                { "prm1", "Purchase Order Report" }
            };

            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("PurchaseOrderDataSet", dt);

            var res = localReport.Execute(RenderType.Pdf, extension, parameters, mimeType);

            string fileName = $"{challanNo}_PurchaseOrderReport.pdf";
            return File(res.MainStream, mimeType, fileName);
        }

        public IActionResult SalesReportByInvoiceNo(string invoiceNo)
        {
            var dt = new DataTable();
            dt = _inventoryReportServices.GetSalesOrderDetailsByInvoiceNo(invoiceNo);

            string mimeType = "application/pdf"; // Specify the MIME type for PDF
            int extension = 1; // File extension type for the report
            var path = $"{_webHostEnvironment.WebRootPath}\\Reports\\SalesOrderReport.rdlc";

            Dictionary<string, string> parameters = new Dictionary<string, string>
            {
                { "prmInv", "Invoice" }
            };

            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("PurchaseOrderDataSet", dt);

            var res = localReport.Execute(RenderType.Pdf, extension, parameters, mimeType);

            string fileName = $"{invoiceNo}_SalesReport.pdf";
            return File(res.MainStream, mimeType, fileName);


        }



        public IActionResult StockRegisterReport()
        {
            var dt = new DataTable();
            dt = _inventoryReportServices.GetStockRegister();

            string mimeType = "application/pdf"; // Specify the MIME type for PDF
            int extension = 1; // File extension type for the report
            var path = $"{_webHostEnvironment.WebRootPath}\\Reports\\StockRegisterReport.rdlc";

            Dictionary<string, string> parameters = new Dictionary<string, string>
            {
                { "prm1", "Stock Register Report" }
            };

            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("PurchaseOrderDataSet", dt);

            var res = localReport.Execute(RenderType.Pdf, extension, parameters, mimeType);

            // Get today's date in the format "yyyy-MM-dd"
            string todaysDate = DateTime.Now.ToString("yyyy-MM-dd");

            // Generate the file name with today's date
            string fileName = $"StockRegisterReport({todaysDate}).pdf";
            return File(res.MainStream, mimeType, fileName);
        }


        public IActionResult BillReceiveReportByBillNo(string billNo)
        {
            var dt = new DataTable();
            dt = _inventoryReportServices.GetBillDetailsByBillNo(billNo);

            string mimeType = "application/pdf"; // Specify the MIME type for PDF
            int extension = 1; // File extension type for the report
            var path = $"{_webHostEnvironment.WebRootPath}\\Reports\\BillReceiveReport.rdlc";

            Dictionary<string, string> parameters = new Dictionary<string, string>
            {
                { "prm1", "Money Receipt" }
            };

            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("PurchaseOrderDataSet", dt);

            var res = localReport.Execute(RenderType.Pdf, extension, parameters, mimeType);

            string fileName = $"{billNo}_BillReceiveReport.pdf";
            return File(res.MainStream, mimeType, fileName);
        }


        public IActionResult DateWisePurchase(string startDate, string endDate)
        {
            var dt = new DataTable();
            dt = _inventoryReportServices.GetDateWisePurchase(startDate, endDate);

            string mimeType = "application/pdf"; // Specify the MIME type for PDF
            int extension = 1; // File extension type for the report
            var path = $"{_webHostEnvironment.WebRootPath}\\Reports\\DateWisePurchaseReport.rdlc";

            // Format the startDate and endDate 
            DateTime start = DateTime.Parse(startDate);
            DateTime end = DateTime.Parse(endDate);
            string formattedStartDate = start.ToString("yyyy-MM-dd");
            string formattedEndDate = end.ToString("yyyy-MM-dd");

            Dictionary<string, string> parameters = new Dictionary<string, string>
            {
                { "purchaseParam", $"Purchase List from {formattedStartDate} to {formattedEndDate}" }
            };

            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("PurchaseOrderDataSet", dt);

            var res = localReport.Execute(RenderType.Pdf, extension, parameters, mimeType);

            // Create the filename with dates
            string fileName = $"PurchaseReport_{formattedStartDate} to {formattedEndDate}.pdf";

            return File(res.MainStream, mimeType, fileName);
        }



        public IActionResult DateWiseSales(string startDate, string endDate)
        {
            var dt = new DataTable();
            dt = _inventoryReportServices.GetDateWiseSales(startDate, endDate);

            string mimeType = "application/pdf"; // Specify the MIME type for PDF
            int extension = 1; // File extension type for the report
            var path = $"{_webHostEnvironment.WebRootPath}\\Reports\\DateWiseSalesReport.rdlc";

            // Format the startDate and endDate 
            DateTime start = DateTime.Parse(startDate);
            DateTime end = DateTime.Parse(endDate);
            string formattedStartDate = start.ToString("yyyy-MM-dd");
            string formattedEndDate = end.ToString("yyyy-MM-dd");

            Dictionary<string, string> parameters = new Dictionary<string, string>
            {
                { "prm1", $"Sales List from {formattedStartDate} to {formattedEndDate}" }
            };

            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("PurchaseOrderDataSet", dt);

            var res = localReport.Execute(RenderType.Pdf, extension, parameters, mimeType);

            // Create the filename with dates
            string fileName = $"SalesReport_{formattedStartDate} to {formattedEndDate}.pdf";

            return File(res.MainStream, mimeType, fileName);
        }

        public IActionResult ProductWisePurchase(string startDate, string endDate, int productId)
        {
            var dt = new DataTable();
            dt = _inventoryReportServices.GetProductWisePurchase(startDate, endDate, productId);

            string mimeType = "application/pdf"; // Specify the MIME type for PDF
            int extension = 1; // File extension type for the report
            var path = $"{_webHostEnvironment.WebRootPath}\\Reports\\ProductWisePurchaseReport.rdlc";

            // Format the startDate and endDate 
            DateTime start = DateTime.Parse(startDate);
            DateTime end = DateTime.Parse(endDate);
            string formattedStartDate = start.ToString("yyyy-MM-dd");
            string formattedEndDate = end.ToString("yyyy-MM-dd");

            Dictionary<string, string> parameters = new Dictionary<string, string>
            {
                { "purchaseParam", $"Purchase List from {formattedStartDate} to {formattedEndDate}" }
            };

            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("ProductPurchaseOrderDataSet", dt);

            var res = localReport.Execute(RenderType.Pdf, extension, parameters, mimeType);

            // Create the filename with dates
            string fileName = $"ProductPurchaseReport_{formattedStartDate} to {formattedEndDate}.pdf";

            return File(res.MainStream, mimeType, fileName);
        }

        public IActionResult ProductWiseSales(string startDate, string endDate, int productId)
        {
            var dt = new DataTable();
            dt = _inventoryReportServices.GetProductWiseSales(startDate, endDate, productId);

            string mimeType = "application/pdf"; // Specify the MIME type for PDF
            int extension = 1; // File extension type for the report
            var path = $"{_webHostEnvironment.WebRootPath}\\Reports\\ProductWiseSalesReport.rdlc";

            // Format the startDate and endDate 
            DateTime start = DateTime.Parse(startDate);
            DateTime end = DateTime.Parse(endDate);
            string formattedStartDate = start.ToString("yyyy-MM-dd");
            string formattedEndDate = end.ToString("yyyy-MM-dd");

            Dictionary<string, string> parameters = new Dictionary<string, string>
            {
                { "prm1", $"Sales List from {formattedStartDate} to {formattedEndDate}" }
            };

            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("SalesOrderDataSet", dt);

            var res = localReport.Execute(RenderType.Pdf, extension, parameters, mimeType);

            // Create the filename with dates
            string fileName = $"ProductSalesReport_{formattedStartDate} to {formattedEndDate}.pdf";

            return File(res.MainStream, mimeType, fileName);
        }

        public IActionResult SupplierWisePurchase(string startDate, string endDate, int supplierId)
        {
            var dt = new DataTable();
            dt = _inventoryReportServices.GetSupplierWisePurchase(startDate, endDate, supplierId);

            string mimeType = "application/pdf"; // Specify the MIME type for PDF
            int extension = 1; // File extension type for the report
            var path = $"{_webHostEnvironment.WebRootPath}\\Reports\\SupplierWisePurchaseReport.rdlc";

            // Format the startDate and endDate 
            DateTime start = DateTime.Parse(startDate);
            DateTime end = DateTime.Parse(endDate);
            string formattedStartDate = start.ToString("yyyy-MM-dd");
            string formattedEndDate = end.ToString("yyyy-MM-dd");

            Dictionary<string, string> parameters = new Dictionary<string, string>
            {
                { "purchaseParam", $"Purchase List from {formattedStartDate} to {formattedEndDate}" }
            };

            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("SupplierPurchaseOrderDataSet", dt);

            var res = localReport.Execute(RenderType.Pdf, extension, parameters, mimeType);

            // Create the filename with dates
            string fileName = $"SupplierPurchaseReport_{formattedStartDate} to {formattedEndDate}.pdf";

            return File(res.MainStream, mimeType, fileName);
        }

        public IActionResult SupplierWiseSales(string startDate, string endDate, int supplierId)
        {
            var dt = new DataTable();
            dt = _inventoryReportServices.GetSupplierWiseSales(startDate, endDate, supplierId);

            string mimeType = "application/pdf"; // Specify the MIME type for PDF
            int extension = 1; // File extension type for the report
            var path = $"{_webHostEnvironment.WebRootPath}\\Reports\\SupplierWiseSalesReport.rdlc";

            // Format the startDate and endDate 
            DateTime start = DateTime.Parse(startDate);
            DateTime end = DateTime.Parse(endDate);
            string formattedStartDate = start.ToString("yyyy-MM-dd");
            string formattedEndDate = end.ToString("yyyy-MM-dd");

            Dictionary<string, string> parameters = new Dictionary<string, string>
            {
                { "prm1", $"Sales List from {formattedStartDate} to {formattedEndDate}" }
            };

            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("SupplierSalesOrderDataSet", dt);

            var res = localReport.Execute(RenderType.Pdf, extension, parameters, mimeType);

            // Create the filename with dates
            string fileName = $"SupplierSalesReport_{formattedStartDate} to {formattedEndDate}.pdf";

            return File(res.MainStream, mimeType, fileName);
        }

        #endregion

        #region Expense Reports Methods
        public IActionResult DateWiseExpenses(string startDate, string endDate)
        {
            var dt = new DataTable();
            dt = _expenseReportService.GetDateWiseExpenses(startDate, endDate);

            string mimeType = "application/pdf"; // Specify the MIME type for PDF
            int extension = 1; // File extension type for the report
            var path = $"{_webHostEnvironment.WebRootPath}\\Reports\\DateWiseExpenseReport.rdlc";

            // Format the startDate and endDate 
            DateTime start = DateTime.Parse(startDate);
            DateTime end = DateTime.Parse(endDate);
            string formattedStartDate = start.ToString("yyyy-MM-dd");
            string formattedEndDate = end.ToString("yyyy-MM-dd");

            Dictionary<string, string> parameters = new Dictionary<string, string>
            {
                { "prm1", $"Expense History from {formattedStartDate} to {formattedEndDate}" }
            };

            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("ExpenseDataSet", dt);

            var res = localReport.Execute(RenderType.Pdf, extension, parameters, mimeType);

            // Create the filename with dates
            string fileName = $"ExpenseReport_{formattedStartDate} to {formattedEndDate}.pdf";

            return File(res.MainStream, mimeType, fileName);
        }

        public IActionResult DateWiseIndividualTypeExpenses(int expenseTypeId, string startDate, string endDate, string expenseTypeName)
        {
            var dt = new DataTable();
            dt = _expenseReportService.GetDateWiseIndividualExpenseTypeExpenses(expenseTypeId, startDate, endDate);

            string mimeType = "application/pdf"; // Specify the MIME type for PDF
            int extension = 1; // File extension type for the report
            var path = $"{_webHostEnvironment.WebRootPath}\\Reports\\DateWiseIndividualTypeExpenseReport.rdlc";

            // Format the startDate and endDate 
            DateTime start = DateTime.Parse(startDate);
            DateTime end = DateTime.Parse(endDate);
            string formattedStartDate = start.ToString("yyyy-MM-dd");
            string formattedEndDate = end.ToString("yyyy-MM-dd");

            Dictionary<string, string> parameters = new Dictionary<string, string>
            {
                { "prm1", $"Expense History for {expenseTypeName} from {formattedStartDate} to {formattedEndDate}" }
            };

            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("ExpenseDataSet", dt);

            var res = localReport.Execute(RenderType.Pdf, extension, parameters, mimeType);

            // Create the filename with dates
            string fileName = $"{expenseTypeName}_ExpenseReport_{formattedStartDate} to {formattedEndDate}.pdf";

            return File(res.MainStream, mimeType, fileName);
        }

        public IActionResult DateWiseIndividualHeadExpenses(int expenseHeadId, string startDate, string endDate, string expenseHeadName)
        {
            var dt = new DataTable();
            dt = _expenseReportService.GetDateWiseIndividualExpenseHeadExpenses(expenseHeadId, startDate, endDate);

            string mimeType = "application/pdf"; // Specify the MIME type for PDF
            int extension = 1; // File extension type for the report
            var path = $"{_webHostEnvironment.WebRootPath}\\Reports\\DateWiseIndividualHeadExpenseReport.rdlc";

            // Format the startDate and endDate 
            DateTime start = DateTime.Parse(startDate);
            DateTime end = DateTime.Parse(endDate);
            string formattedStartDate = start.ToString("yyyy-MM-dd");
            string formattedEndDate = end.ToString("yyyy-MM-dd");

            Dictionary<string, string> parameters = new Dictionary<string, string>
            {
                { "prm1", $"Expense History for {expenseHeadName} from {formattedStartDate} to {formattedEndDate}" }
            };

            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("ExpenseDataSet", dt);

            var res = localReport.Execute(RenderType.Pdf, extension, parameters, mimeType);

            // Create the filename with dates
            string fileName = $"{expenseHeadName}_ExpenseReport_{formattedStartDate} to {formattedEndDate}.pdf";

            return File(res.MainStream, mimeType, fileName);
        }











        #endregion

        #region CashFlow Report Methods

        public IActionResult SupplierWiseLedger(string startDate, string endDate, int supplierId)
        {
            var dt = new DataTable();
            dt = _cashFlowReportService.GetSupplierWiseLedger(startDate, endDate, supplierId);

            string mimeType = "application/pdf"; // Specify the MIME type for PDF
            int extension = 1; // File extension type for the report
            var path = $"{_webHostEnvironment.WebRootPath}\\Reports\\SupplierLedgerReport.rdlc";

            // Format the startDate and endDate 
            DateTime start = DateTime.Parse(startDate);
            DateTime end = DateTime.Parse(endDate);
            string formattedStartDate = start.ToString("yyyy-MM-dd");
            string formattedEndDate = end.ToString("yyyy-MM-dd");

            Dictionary<string, string> parameters = new Dictionary<string, string>
            {
                { "prm1", $"Ledger from {formattedStartDate} to {formattedEndDate}" }
            };

            LocalReport localReport = new LocalReport(path);
            localReport.AddDataSource("SupplierLedgerDataSet", dt);

            var res = localReport.Execute(RenderType.Pdf, extension, parameters, mimeType);

            // Create the filename with dates
            string fileName = $"SupplierLedgerReport_{formattedStartDate} to {formattedEndDate}.pdf";

            return File(res.MainStream, mimeType, fileName);
        }

        #endregion


    }
}
