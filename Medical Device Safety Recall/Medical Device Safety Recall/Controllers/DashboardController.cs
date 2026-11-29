using Medical_Device_Safety_Recall.Data;
using Medical_Device_Safety_Recall.Models;
using Medical_Device_Safety_Recall.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Medical_Device_Safety_Recall.Controllers
{
    // US01 - Dashboard. Admin and Employee see numbers, charts and lists. Customers are sent to their own dashboard.
    [Authorize]   // only logged-in users
    public class DashboardController : Controller
    {
        private readonly AppDBContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(AppDBContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            string userId = _userManager.GetUserId(User);   // id of the logged-in user
            DashboardViewModel model = new DashboardViewModel();

            if (User.IsInRole("Admin"))
            {
                model.Role = "Admin";
                await FillAdminDashboard(model);
            }
            else if (User.IsInRole("Employee"))
            {
                model.Role = "Employee";
                await FillEmployeeDashboard(model, userId);
            }
            else
            {
                // Customers have their own dashboard (Nimesh's design): CustomerPortal/Index
                return RedirectToAction("Index", "CustomerPortal");
            }

            return View(model);
        }

        // ---------- Admin: whole system ----------
        private async Task FillAdminDashboard(DashboardViewModel model)
        {
            int employees = (await _userManager.GetUsersInRoleAsync("Employee")).Count;
            int customers = (await _userManager.GetUsersInRoleAsync("Customer")).Count;
            int admins = (await _userManager.GetUsersInRoleAsync("Admin")).Count;

            model.EmployeeCount = employees;
            model.CustomerCount = customers;
            model.NoticeCount = await _context.Notices.CountAsync();
            model.ReviewCount = await _context.Reviews.CountAsync();
            model.CommentCount = await _context.Comments.CountAsync();

            // Chart: users by role
            model.RoleChart.Labels = new List<string> { "Admins", "Employees", "Customers" };
            model.RoleChart.Values = new List<int> { admins, employees, customers };

            model.SeverityChart = await NoticesBySeverity();
            model.ManufacturerChart = await TopManufacturers();
            model.MonthlyChart = await NoticesPerMonth();

            model.FirstUsers = await _userManager.Users.OrderBy(u => u.FullName).Take(5).ToListAsync();
        }

        // ---------- Employee: my own reviews ----------
        private async Task FillEmployeeDashboard(DashboardViewModel model, string userId)
        {
            List<RiskReview> myReviews = await _context.Reviews
                .Where(r => r.EmployeeId == userId)
                .Include(r => r.Items)
                .Include(r => r.Shares)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            model.ReviewCount = myReviews.Count;
            model.SelectedCount = myReviews.Sum(r => r.Items.Count);
            model.SharedCount = myReviews.Count(r => r.Shares.Count > 0);
            model.NoticeCount = await _context.Notices.CountAsync();
            model.RecentReviews = myReviews.Take(5).ToList();

            // Chart: my selected notices by priority
            List<ChartItem> priorities = await _context.ReviewNotices
                .Where(i => i.RiskReview.EmployeeId == userId)
                .GroupBy(i => i.Priority)
                .Select(g => new ChartItem { Label = g.Key, Value = g.Count() })
                .ToListAsync();
            model.PriorityChart = ChartSeries.From(SortPriorities(priorities));

            model.SeverityChart = await NoticesBySeverity();
            model.MonthlyChart = await NoticesPerMonth();

            // Latest comments written by customers on my reviews
            model.LatestComments = await _context.Comments
                .Where(c => c.IsCustomerComment && c.ReviewNotice.RiskReview.EmployeeId == userId)
                .Include(c => c.Author)
                .Include(c => c.ReviewNotice).ThenInclude(i => i.Notice)
                .OrderByDescending(c => c.CreatedAt)
                .Take(5)
                .ToListAsync();
        }

        // ---------- Chart data helpers ----------

        // How many notices of each severity (SQL: GROUP BY Severity)
        private async Task<ChartSeries> NoticesBySeverity()
        {
            List<ChartItem> items = await _context.Notices
                .GroupBy(n => n.Severity)
                .Select(g => new ChartItem { Label = g.Key, Value = g.Count() })
                .ToListAsync();

            // Sort in C# (Class I, Class II, Class III)
            items = items.OrderBy(x => x.Label).ToList();
            return ChartSeries.From(items);
        }

        // The 5 manufacturers with the most notices
        private async Task<ChartSeries> TopManufacturers()
        {
            List<ChartItem> items = await _context.Notices
                .GroupBy(n => n.Manufacturer)
                .Select(g => new ChartItem { Label = g.Key, Value = g.Count() })
                .ToListAsync();

            // Sort and take the top 5 in C#
            items = items.OrderByDescending(x => x.Value).Take(5).ToList();
            return ChartSeries.From(items);
        }

        // How many notices were published in each month (we group in C# after loading the dates)
        private async Task<ChartSeries> NoticesPerMonth()
        {
            List<DateTime?> dates = await _context.Notices
                .Where(n => n.DatePublished != null)
                .Select(n => n.DatePublished)
                .ToListAsync();

            List<ChartItem> items = dates
                .GroupBy(d => d.Value.ToString("yyyy-MM"))
                .OrderBy(g => g.Key)
                .Select(g => new ChartItem { Label = g.Key, Value = g.Count() })
                .ToList();
            return ChartSeries.From(items);
        }

        // Put the priorities in the order High, Medium, Low
        private List<ChartItem> SortPriorities(List<ChartItem> items)
        {
            return items.OrderBy(x => x.Label == "High" ? 0 : x.Label == "Medium" ? 1 : 2).ToList();
        }
    }
}
