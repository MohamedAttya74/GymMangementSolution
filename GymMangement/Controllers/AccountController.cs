using GymMangement.BLL.ViewModels.AccountViewModels;
using GymMangement.Controllers;
using GymMangement.DAL.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymMangement.PL.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }
        // GET Login -> Show Form 
        [HttpGet]
        public IActionResult Login() => View();


        // POST Login -> Submit Form 
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("InvalidLogin", "Invalid Email Or Password ");
                return View(model);
            }
            var Result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, false);
            if (Result.Succeeded)
            {
                _logger.LogInformation($"User {user.UserName} Is Signed In ");
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }else if (Result.IsLockedOut)
            {

                _logger.LogWarning($"User {user.UserName} Is IsLocked Out ");
                ModelState.AddModelError("InvalidLogin", "This Account Is Locked , Try gain Later ");
                return View(model);
            }
            else 
            {
                ModelState.AddModelError("InvalidLogin", "Invalid Email Or Password ");
                return View(model);
            }
        }

        // POST ->  Logout 
        [HttpPost]
        [Authorize]
        public IActionResult Logout()
        {
            _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login)); 
        }
        //GET AccessDenied  
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View(); 
        }
    }
}
