using Medical_Device_Safety_Recall.Data;
using Medical_Device_Safety_Recall.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Medical_Device_Safety_Recall.Controllers
{
    // US03 - Employees search safety and recall notices and view their details
    [Authorize(Roles = "Employee")]
    public class NoticesController : Controller
    {
        private readonly AppDBContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public NoticesController(AppDBContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Search page. The parameters come from the search form in the URL (?keyword=...)
        public async Task<IActionResult> Index(string keyword, string severity, string manufacturer)
        {
            // Start with all notices, then narrow the list step by step
            IQueryable<Notice> query = _context.Notices;

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(n => n.Title.Contains(keyword)
                                      || n.DeviceName.Contains(keyword)
                                      || n.Manufacturer.Contains(keyword)
                                      || n.Description.Contains(keyword)
                                      || n.ReferenceNo.Contains(keyword));
            }
            if (!string.IsNullOrEmpty(severity))
            {
                query = query.Where(n => n.Severity == severity);
            }
            if (!string.IsNullOrEmpty(manufacturer))
            {
                query = query.Where(n => n.Manufacturer == manufacturer);
            }

            // Newest first, show at most 100 so the page stays fast
            List<Notice> results = await query
                .OrderByDescending(n => n.DatePublished)
                .Take(100)
                .ToListAsync();

            // Extra data for the page (dropdown lists, remembered search text)
            string userId = _userManager.GetUserId(User);
            ViewBag.MyReviews = await _context.Reviews.Where(r => r.EmployeeId == userId).ToListAsync();
            ViewBag.Manufacturers = await _context.Notices.Select(n => n.Manufacturer).Distinct().OrderBy(m => m).ToListAsync();
            ViewBag.Severities = await _context.Notices.Select(n => n.Severity).Distinct().OrderBy(s => s).ToListAsync();
            ViewBag.Keyword = keyword;
            ViewBag.Severity = severity;
            ViewBag.Manufacturer = manufacturer;

            return View(results);
        }

        // Details of one notice
        public async Task<IActionResult> Details(int id)
        {
            Notice notice = await _context.Notices.FindAsync(id);
            if (notice == null)
            {
                return NotFound();
            }

            string userId = _userManager.GetUserId(User);
            ViewBag.MyReviews = await _context.Reviews.Where(r => r.EmployeeId == userId).ToListAsync();
            return View(notice);
        }
    }
}
