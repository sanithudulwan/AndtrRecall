using Medical_Device_Safety_Recall.Data;
using Medical_Device_Safety_Recall.Models;
using Medical_Device_Safety_Recall.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Medical_Device_Safety_Recall.Controllers
{
    // US11 - Customers view findings shared with them and open the notices
    // US12 - Customers can only open findings that are shared with their own account
    // The pages use the design made by Nimesh (the same markup and css classes as his customer pages).
    [Authorize(Roles = "Customer")]
    public class CustomerPortalController : Controller
    {
        private readonly AppDBContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CustomerPortalController(AppDBContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Customer Dashboard
        public async Task<IActionResult> Index()
        {
            string userId = _userManager.GetUserId(User);

            // US12: only the findings shared with this customer
            List<ReviewShare> shares = await _context.Shares
                .Where(s => s.CustomerId == userId)
                .Include(s => s.RiskReview).ThenInclude(r => r.Employee)
                .Include(s => s.RiskReview).ThenInclude(r => r.Items)
                .OrderByDescending(s => s.SharedAt)
                .ToListAsync();

            // All notices inside my findings
            List<ReviewNotice> items = await MyNotices(userId);

            CustomerPortalDashboardViewModel model = new CustomerPortalDashboardViewModel();
            model.SharedCount = shares.Count;
            model.NoticeCount = items.Count;
            model.RecallCount = items.Count(i => IsRecall(i.Notice.NoticeType));
            model.RecentFindings = shares.Take(5).ToList();
            model.RecentNotices = items.OrderByDescending(i => i.Notice.DatePublished).Take(4).ToList();

            // Findings where I wrote at least one comment
            model.ReviewedCount = await _context.Shares
                .CountAsync(s => s.CustomerId == userId
                    && s.RiskReview.Items.Any(i => i.Comments.Any(c => c.AuthorId == userId)));

            // Chart: priority of the notices in my findings
            List<ChartItem> priorities = items
                .GroupBy(i => i.Priority)
                .Select(g => new ChartItem { Label = g.Key, Value = g.Count() })
                .OrderBy(x => x.Label == "High" ? 0 : x.Label == "Medium" ? 1 : 2)
                .ToList();
            model.PriorityChart = ChartSeries.From(priorities);

            // Chart: safety notices compared with recalls
            model.TypeChart.Labels = new List<string> { "Safety", "Recall" };
            model.TypeChart.Values = new List<int> { model.NoticeCount - model.RecallCount, model.RecallCount };

            return View(model);
        }

        // My Findings: the list of findings shared with me (US11)
        public async Task<IActionResult> MyFindings()
        {
            string userId = _userManager.GetUserId(User);
            List<ReviewShare> shares = await _context.Shares
                .Where(s => s.CustomerId == userId)
                .Include(s => s.RiskReview).ThenInclude(r => r.Employee)
                .Include(s => s.RiskReview).ThenInclude(r => r.Items).ThenInclude(i => i.Notice)
                .OrderByDescending(s => s.SharedAt)
                .ToListAsync();
            return View(shares);
        }

        // Safety and Recall Notices (all notices inside my findings)
        public async Task<IActionResult> Notices()
        {
            string userId = _userManager.GetUserId(User);
            List<ReviewNotice> items = await MyNotices(userId);

            CustomerPortalNoticesViewModel model = new CustomerPortalNoticesViewModel();
            model.RecallNotices = items.Where(i => IsRecall(i.Notice.NoticeType)).ToList();
            model.SafetyNotices = items.Where(i => !IsRecall(i.Notice.NoticeType)).ToList();
            return View(model);
        }

        // Open one shared finding with its notices and comments (US11 + US12)
        public async Task<IActionResult> Details(int id)
        {
            // US12: is this finding shared with me? If not, show "not found"
            if (!await IsSharedWithMe(id))
            {
                return NotFound();
            }

            RiskReview review = await _context.Reviews
                .Include(r => r.Employee)
                .Include(r => r.Items).ThenInclude(i => i.Notice)
                .Include(r => r.Items).ThenInclude(i => i.Comments).ThenInclude(c => c.Author)
                .FirstOrDefaultAsync(r => r.Id == id);
            return View(review);
        }

        // Open the full details of one notice of a shared finding
        public async Task<IActionResult> Notice(int itemId)
        {
            ReviewNotice item = await _context.ReviewNotices
                .Include(i => i.Notice)
                .Include(i => i.Comments).ThenInclude(c => c.Author)
                .FirstOrDefaultAsync(i => i.Id == itemId);
            if (item == null)
            {
                return NotFound();
            }

            // US12: the finding of this notice must be shared with me
            if (!await IsSharedWithMe(item.RiskReviewId))
            {
                return NotFound();
            }
            return View(item);
        }

        // The notices of all findings shared with the customer (one row per notice)
        private async Task<List<ReviewNotice>> MyNotices(string userId)
        {
            List<ReviewNotice> all = await _context.ReviewNotices
                .Where(i => i.RiskReview.Shares.Any(s => s.CustomerId == userId))
                .Include(i => i.Notice)
                .Include(i => i.RiskReview)
                .ToListAsync();

            // The same notice can be in two findings: keep it once
            return all.GroupBy(i => i.NoticeId).Select(g => g.First()).ToList();
        }

        // A notice is a "recall" when its type contains the word Recall, everything else is "safety"
        private bool IsRecall(string noticeType)
        {
            return noticeType != null && noticeType.Contains("Recall");
        }

        // US12: true only if this finding is shared with the logged-in customer
        private async Task<bool> IsSharedWithMe(int reviewId)
        {
            string userId = _userManager.GetUserId(User);
            return await _context.Shares.AnyAsync(s => s.RiskReviewId == reviewId && s.CustomerId == userId);
        }
    }
}
