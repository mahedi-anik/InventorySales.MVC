using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class BillTransactionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
