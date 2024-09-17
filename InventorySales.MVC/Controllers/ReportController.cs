using AspNetCore.Reporting;
using InventorySales.MVC.Models.ReportServices;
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

        #endregion

        #region Ctor
        public ReportController(IWebHostEnvironment webHostEnvironment, ILogger<ReportController> logger, IConfiguration configuration)
        {
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
            _inventoryReportServices = new InventoryReportServices(configuration);
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        }
        #endregion

        #region Methods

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
                { "prm1", "Invoice" }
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
            dt = _inventoryReportServices.GetBillReceiveByBillNo(billNo);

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

            string fileName = $"{challanNo}_PurchaseOrderReport.pdf";
            return File(res.MainStream, mimeType, fileName);
        }

















        #endregion


    }
}
