using ELearning_Management_System.Models;
using ELearning_Management_System.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using System.Reflection.Metadata.Ecma335;

namespace ELearning_Management_System.Controllers
{
    public class AuthController : Controller
    {
        // user manager >> identity user >> application user
        // role manager >> identity role

        private readonly RoleManager<IdentityRole<int>> roleManager;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AuthController(RoleManager<IdentityRole<int>> roleManager, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            this.roleManager = roleManager;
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

            if(!await roleManager.RoleExistsAsync("Student")){
                await roleManager.CreateAsync(new IdentityRole<int>("Student"));
            }

            await userManager.AddToRoleAsync(appUser, "Student");

            await signInManager.SignInAsync(appUser, false);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            var user = await userManager.FindByEmailAsync(model.Email.Trim());
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model);
            }

            var result = await signInManager.PasswordSignInAsync(
                user,
                model.Password,
                isPersistent: model.RememberMe,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Account is locked due to multiple failed attempts. Try again later.");
                return View(model);
            }

            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpGet]
        public IActionResult CreateRole()
        {
            return View("CreateRole");
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole(CreateRoleViewModel roleModel)
        {
            if (!ModelState.IsValid)
            {
                return View("CreateRole", roleModel);
            }

            var roleExists = await roleManager.RoleExistsAsync(roleModel.RoleName);
            if (!roleExists)
            {
                await roleManager.CreateAsync(new IdentityRole<int>(roleModel.RoleName));
                return RedirectToAction("GetRoles");
            }

            ModelState.AddModelError("RoleName", "Role already exists.");
            return View("CreateRole", roleModel);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetRoles()
        {
            var myRoles = roleManager.Roles.ToList();
            return View("GetRoles", myRoles);
        }
    }
}
