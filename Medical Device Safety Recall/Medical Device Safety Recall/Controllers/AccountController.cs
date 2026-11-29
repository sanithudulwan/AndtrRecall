using Medical_Device_Safety_Recall.Models;
using Medical_Device_Safety_Recall.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Medical_Device_Safety_Recall.Controllers
{
    // US01 - Login   |   US02 - Customer registration
    // The same login page is used by Admin, Employee and Customer.
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;      // creates and finds users
        private readonly SignInManager<ApplicationUser> _signInManager;  // logs users in and out

        // The two objects are given to us by ASP.NET (dependency injection)
        public AccountController(UserManager<ApplicationUser> userManager,
                                 SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // ---------- Login ----------

        // GET: show the empty login form
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: the user pressed the Log in button
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);   // show the form again with the validation messages
            }

            // The email is also the user name. Identity checks the password for us.
            // Resolve by email first. This avoids login failures when the submitted
            // email casing differs from the stored user name.
            var user = await _userManager.FindByEmailAsync(model.Email.Trim());
            var result = user == null
                ? Microsoft.AspNetCore.Identity.SignInResult.Failed
                : await _signInManager.PasswordSignInAsync(
                    user.UserName, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                if (await _userManager.IsInRoleAsync(user, "Customer"))
                    return RedirectToAction("Index", "CustomerPortal");
                return RedirectToAction("Index", "Dashboard");
            }

            ModelState.AddModelError("", "Invalid email or password.");
            return View(model);
        }

        // ---------- Register (customers only) ----------

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Create the user object from the form
            ApplicationUser user = new ApplicationUser();
            user.UserName = model.Email;
            user.Email = model.Email;
            user.FullName = model.FullName;
            user.Company = model.Company;

            // Save the user (Identity hashes the password)
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // Everyone who registers here is a Customer. Employees cannot register.
                var roleResult = await _userManager.AddToRoleAsync(user, "Customer");
                if (!roleResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user);
                    foreach (var error in roleResult.Errors)
                        ModelState.AddModelError("", error.Description);
                    return View(model);
                }

                // Log the new customer in and send them to the customer-specific portal.
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "CustomerPortal");
            }

            // Show errors such as "email already used" or "password too short"
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(model);
        }

        // ---------- Logout ----------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        // Shown when a logged-in user opens a page their role is not allowed to use
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
