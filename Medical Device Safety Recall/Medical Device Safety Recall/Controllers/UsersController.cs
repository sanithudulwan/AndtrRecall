using Medical_Device_Safety_Recall.Models;
using Medical_Device_Safety_Recall.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Medical_Device_Safety_Recall.Controllers
{
    // Admin part: list users, create employee accounts, delete users.
    // Employees cannot register themselves, only the admin can create them.
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // List all users with their role
        public async Task<IActionResult> Index()
        {
            List<UserListViewModel> list = new List<UserListViewModel>();
            List<ApplicationUser> users = await _userManager.Users.OrderBy(u => u.FullName).ToListAsync();

            foreach (ApplicationUser user in users)
            {
                IList<string> roles = await _userManager.GetRolesAsync(user);

                UserListViewModel row = new UserListViewModel();
                row.Id = user.Id;
                row.FullName = user.FullName;
                row.Email = user.Email;
                row.Company = user.Company;
                row.Role = roles.FirstOrDefault();
                list.Add(row);
            }
            return View(list);
        }

        [HttpGet]
        public IActionResult CreateEmployee()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEmployee(CreateEmployeeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            ApplicationUser user = new ApplicationUser();
            user.UserName = model.Email;
            user.Email = model.Email;
            user.FullName = model.FullName;
            user.Company = "ANDtr";

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Employee");
                TempData["Success"] = "Employee account created.";
                return RedirectToAction("Index");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            ApplicationUser user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // The admin must not delete their own account
            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["Error"] = "You cannot delete your own account.";
                return RedirectToAction("Index");
            }

            try
            {
                await _userManager.DeleteAsync(user);
                TempData["Success"] = "User deleted.";
            }
            catch (DbUpdateException)
            {
                // The user still has reviews, shares or comments in the database
                TempData["Error"] = "This user has saved data and cannot be deleted.";
            }
            return RedirectToAction("Index");
        }
    }
}
