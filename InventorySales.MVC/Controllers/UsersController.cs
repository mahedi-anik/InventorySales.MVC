using InventorySales.MVC.Models.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventorySales.MVC.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        public UsersController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<IActionResult> Index()
        {
            //    var currentUser = await _userManager.GetUserAsync(HttpContext.User);
            //    var allUsersExceptCurrentUser = await _userManager.Users
            //.Where(a => !(a.FirstName == currentUser.FirstName && a.LastName == currentUser.LastName))
            //.ToListAsync();
            //    return View(allUsersExceptCurrentUser);
            var allUsers = await _userManager.Users.ToListAsync();
            return View(allUsers);
        }
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                TempData["msg"] = "User  deleted successfully.";
            }
            else
            {
                TempData["msg"] = "Error deleting user.";
            }

            return RedirectToAction("Index");
        }
    }
}