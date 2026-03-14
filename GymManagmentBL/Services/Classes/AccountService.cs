using GymManagmentBLL.Services.Interfaces;
using GymManagmentBLL.ViewModels.AccountViewModels;
using GymManagmentDAL.Entites;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.Services.Classes
{
    public class AccountService(UserManager<ApplicationUser> userManager) : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;

        public ApplicationUser? ValidateUser(LoginViewModel loginViewModel)
        {
            var User = _userManager.FindByEmailAsync(loginViewModel.Email).Result;
            if (User == null) return null;

            var IsPasswordVaild = _userManager.CheckPasswordAsync(User, loginViewModel.Password).Result;

            return IsPasswordVaild ? User : null;


        }
    }
}
