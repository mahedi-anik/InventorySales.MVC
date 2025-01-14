using InventorySales.MVC.Models.MasterData;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventorySales.MVC.Views.Report
{
    public class IndexModel : PageModel
    {
        public List<ExpenseType> ExpenseTypes { get; set; }
        public void OnGet()
        {
        }
    }
}
