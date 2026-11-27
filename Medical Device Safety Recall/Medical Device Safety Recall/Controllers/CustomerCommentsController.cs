using Medical_Device_Safety_Recall.Data;
using Medical_Device_Safety_Recall.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Medical_Device_Safety_Recall.Controllers
{
    // US14 - Customers add comments (feedback) to findings shared with them
    [Authorize(Roles = "Customer")]
    public class CustomerCommentsController : Controller
    {
        private readonly AppDBContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CustomerCommentsController(AppDBContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int itemId, string text)
        {
            ReviewNotice item = await _context.ReviewNotices.FindAsync(itemId);
            if (item == null)
            {
                return NotFound();
            }

            // The customer may only comment on a finding that is shared with them
            string userId = _userManager.GetUserId(User);
            bool isShared = await _context.SharedFindings
                .AnyAsync(s => s.RiskReviewId == item.RiskReviewId && s.CustomerId == userId);
            if (!isShared)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(text))
            {
                Comment comment = new Comment();
                comment.ReviewNoticeId = itemId;
                comment.AuthorId = userId;
                comment.Text = text.Trim();
                comment.IsCustomerComment = true;   // this is a customer comment
                _context.Comments.Add(comment);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Your comment was added.";
            }

            return RedirectToAction("Details", "CustomerAccess", new { id = item.RiskReviewId });
        }
    }
}
