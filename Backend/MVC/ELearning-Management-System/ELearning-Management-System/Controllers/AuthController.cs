using ELearning_Management_System.Models;
using ELearning_Management_System.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace ELearning_Management_System.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AuthController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }

        [HttpGet] // returen view
        public IActionResult Register()
        {
            return View("Register"); // email, pass, confirm-pass, address, mobile, username
        }

        [HttpPost] // save db
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Register", model);
            }

            var appUser = new ApplicationUser()
            {
                Address = model.Address,
                Email = model.Email,
                PhoneNumber = model.Mobile,
                PasswordHash = model.Password,
                UserName = model.UserName
            };

            var identityResult = await userManager.CreateAsync(appUser, model.Password);
            if (!identityResult.Succeeded)
            {
                foreach(var error in identityResult.Errors)
                {
                    ModelState.AddModelError(error.Code, error.Description);
                }

                return View("Register", model);
            }

            await signInManager.SignInAsync(appUser, false);

            return RedirectToAction("Index", "Home");
        }
    }
}
