using Medical_Device_Safety_Recall.Data;
using Medical_Device_Safety_Recall.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Medical_Device_Safety_Recall.Controllers
{
    // US15 (Could Have) - Generate a report of a risk review with its findings and comments
    [Authorize(Roles = "Employee")]
    public class ReportsController : Controller
    {
        private readonly AppDBContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReportsController(AppDBContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Shows a printable report. The user presses Print and chooses "Save as PDF".
        public async Task<IActionResult> Report(int id)
        {
            string userId = _userManager.GetUserId(User);

            RiskReview review = await _context.Reviews
                .Include(r => r.Employee)
                .Include(r => r.Items).ThenInclude(i => i.Notice)
                .Include(r => r.Items).ThenInclude(i => i.Comments).ThenInclude(c => c.Author)
                .FirstOrDefaultAsync(r => r.Id == id && r.EmployeeId == userId);

            if (review == null)
            {
                return NotFound();
            }
            return View(review);
        }
    }
}
