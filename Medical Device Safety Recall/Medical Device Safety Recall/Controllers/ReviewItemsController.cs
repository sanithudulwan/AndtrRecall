using Medical_Device_Safety_Recall.Data;
using Medical_Device_Safety_Recall.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Medical_Device_Safety_Recall.Controllers
{
    // US04 - Select relevant notices
    // US05 - Organise the selected notices (one list, priority, remove)
    // US06 - Add employee comments to selected notices
    [Authorize(Roles = "Employee")]
    public class ReviewItemsController : Controller
    {
        private readonly AppDBContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewItemsController(AppDBContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ---------- US05: show all selected notices of one review in one list ----------
        public async Task<IActionResult> Index(int reviewId)
        {
            string userId = _userManager.GetUserId(User);

            // Include loads the related tables (notice, comments, comment author) in the same query
            RiskReview review = await _context.Reviews
                .Include(r => r.Items).ThenInclude(i => i.Notice)
                .Include(r => r.Items).ThenInclude(i => i.Comments).ThenInclude(c => c.Author)
                .FirstOrDefaultAsync(r => r.Id == reviewId && r.EmployeeId == userId);

            // The review must belong to the logged-in employee, otherwise 404
            if (review == null)
            {
                return NotFound();
            }
            return View(review);
        }

        // ---------- US04: add the ticked notices to a review ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddNotices(int reviewId, int[] noticeIds)
        {
            string userId = _userManager.GetUserId(User);
            RiskReview review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.Id == reviewId && r.EmployeeId == userId);
            if (review == null)
            {
                return NotFound();
            }

            if (noticeIds == null || noticeIds.Length == 0)
            {
                TempData["Error"] = "Please tick at least one notice.";
                return RedirectToAction("Index", "Notices");
            }

            int added = 0;
            foreach (int noticeId in noticeIds)
            {
                // Do not add the same notice to the same review twice
                bool alreadyInReview = await _context.ReviewNotices
                    .AnyAsync(i => i.RiskReviewId == reviewId && i.NoticeId == noticeId);

                if (!alreadyInReview)
                {
                    ReviewNotice item = new ReviewNotice();
                    item.RiskReviewId = reviewId;
                    item.NoticeId = noticeId;
                    _context.ReviewNotices.Add(item);
                    added++;
                }
            }
            await _context.SaveChangesAsync();

            TempData["Success"] = added + " notice(s) added to the review.";
            return RedirectToAction("Index", new { reviewId = reviewId });
        }

        // ---------- US05: change the priority of a selected notice ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePriority(int itemId, string priority)
        {
            ReviewNotice item = await FindMyItem(itemId);
            if (item == null)
            {
                return NotFound();
            }

            if (priority == "Low" || priority == "Medium" || priority == "High")
            {
                item.Priority = priority;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Priority updated.";
            }
            return RedirectToAction("Index", new { reviewId = item.RiskReviewId });
        }

        // ---------- US05: remove a notice from the review ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int itemId)
        {
            ReviewNotice item = await FindMyItem(itemId);
            if (item == null)
            {
                return NotFound();
            }

            _context.ReviewNotices.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Notice removed from the review.";
            return RedirectToAction("Index", new { reviewId = item.RiskReviewId });
        }

        // ---------- US06: add an employee comment ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int itemId, string text)
        {
            ReviewNotice item = await FindMyItem(itemId);
            if (item == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(text))
            {
                Comment comment = new Comment();
                comment.ReviewNoticeId = itemId;
                comment.AuthorId = _userManager.GetUserId(User);
                comment.Text = text.Trim();
                comment.IsCustomerComment = false;   // this is a company comment
                _context.Comments.Add(comment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Comment added.";
            }
            return RedirectToAction("Index", new { reviewId = item.RiskReviewId });
        }

        // Finds a selected notice, but only if its review belongs to the logged-in employee
        private async Task<ReviewNotice> FindMyItem(int itemId)
        {
            string userId = _userManager.GetUserId(User);
            return await _context.ReviewNotices
                .Include(i => i.RiskReview)
                .FirstOrDefaultAsync(i => i.Id == itemId && i.RiskReview.EmployeeId == userId);
        }
    }
}
