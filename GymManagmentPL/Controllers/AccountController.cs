using GymManagmentBLL.Services.Interfaces;
using GymManagmentBLL.ViewModels.AccountViewModels;
using GymManagmentDAL.Entites;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentPL.Controllers
{
    public class AccountController(IAccountService accountService, SignInManager<ApplicationUser> signInManager) : Controller
    {
        private readonly IAccountService _accountService = accountService;
        private readonly SignInManager<ApplicationUser> _signInManager = signInManager;

        #region Login

        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(LoginViewModel loginView)
        {
            if (!ModelState.IsValid) return View(loginView);
            var User = _accountService.ValidateUser(loginView);
            if (User == null)
            {
                ModelState.AddModelError("InvaildLogin", "Wrong Email or Password");
                return View(loginView);
            }
            var Result = _signInManager.PasswordSignInAsync(User, loginView.Password, loginView.RememberMe, false).Result;

            if(Result.IsNotAllowed)
                ModelState.AddModelError("InvaildLogin", "Your Account is Not Allowed");
            if(Result.IsLockedOut)
                ModelState.AddModelError("InvaildLogin", "Your Account is Locked Out");
            if (Result.Succeeded)
                return RedirectToAction("Index", "Home");
            return View(loginView);


        }


        #endregion

        #region Logout
        [HttpPost]
        public ActionResult Logout()
        {
            _signInManager.SignOutAsync().GetAwaiter().GetResult();
            return RedirectToAction(nameof(Login));
        }
        #endregion

        #region AccessDenied

        public ActionResult AccessDenied()
        {
            return View();
        } 
        #endregion
    }
}
