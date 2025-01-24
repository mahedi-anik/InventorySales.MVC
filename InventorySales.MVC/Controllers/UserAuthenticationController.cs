using InventorySales.MVC.Models.DTO;
using InventorySales.MVC.Repositories.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventorySales.MVC.Controllers
{
    public class UserAuthenticationController : Controller
    {
        private readonly IUserAuthenticationService _authService;
        public UserAuthenticationController(IUserAuthenticationService authService)
        {
            this._authService = authService;
        }

        
        public IActionResult Login()
        {
            return View();
        }

       
        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            var result = await _authService.LoginAsync(model);
            if(result.StatusCode==1)
            {
                return RedirectToAction("Display", "Dashboard");
            }
            else
            {
                TempData["msg"] = result.Message;
                return RedirectToAction(nameof(Login));
            }
        }
       
        public IActionResult Registration()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registration(RegistrationModel model)
        {
            if(!ModelState.IsValid) { return View(model); }
            model.Role = "user";
            var result = await this._authService.RegisterAsync(model);
            TempData["msg"] = result.Message;
            //return RedirectToAction(nameof(Registration));
            if (result.Message == "You have registered successfully") 
            {
                // Redirect to the Index action of the UserController
                return RedirectToAction("Index", "Users");
            }

            // If registration fails, return to the same Registration view
            return View(model);
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await this._authService.LogoutAsync();
            //return RedirectToAction(nameof(Login));
            var loginUrl = Url.Action("Login", "UserAuthentication");
            return Redirect(loginUrl);
        }

        [Authorize]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordModel());
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult>ChangePassword(ChangePasswordModel model)
        {
            if (!ModelState.IsValid)
              return View(model);
            var username = User.Identity?.Name;

            if (string.IsNullOrEmpty(username))
            {
                TempData["msg"] = "Unauthorized action";
                return RedirectToAction(nameof(ChangePassword));
            }
            // Call ChangePasswordAsync without passing username as it's already derived from User.Identity
            var result = await _authService.ChangePasswordAsync(model, username);
            TempData["msg"] = result.Message;
            if (result.StatusCode == 1)
            {
                return RedirectToAction("Login", "UserAuthentication"); 
            }

            return View(model);
        }

    }
}
