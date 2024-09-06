using AspNetCore.Reporting;
using InventorySales.MVC.Models.ReportServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Data;

namespace InventorySales.MVC.Controllers
{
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

        #endregion
    }
}
