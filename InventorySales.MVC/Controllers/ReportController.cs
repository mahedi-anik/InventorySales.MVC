using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    public class ReportController : Controller
    {
        #region Fields
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<ReportController> _logger;

        #endregion

        #region Ctor
        public ReportController(IWebHostEnvironment webHostEnvironment, ILogger<ReportController> logger)
        {

            _webHostEnvironment = webHostEnvironment;
            _logger= logger;

        }

        #endregion
        public IActionResult PurchaseReportByChallanNo(string challanNo)
        {
            return View();
        }

        #region Methods


        #endregion




    }
}
