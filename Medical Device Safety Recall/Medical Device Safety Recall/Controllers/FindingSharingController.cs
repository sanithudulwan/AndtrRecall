using Medical_Device_Safety_Recall.Data;
using Medical_Device_Safety_Recall.Models;
using Medical_Device_Safety_Recall.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Medical_Device_Safety_Recall.Controllers
{
    // US10 - An employee shares a review (findings) with a specific customer
    [Authorize(Roles = "Employee")]
    public class FindingSharingController : Controller
    {
        private readonly AppDBContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public FindingSharingController(AppDBContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // List of everything I shared (which review, with which customer)
        public async Task<IActionResult> Index()
        {
            string userId = _userManager.GetUserId(User);
            List<ReviewShare> shares = await _context.Shares
                .Where(s => s.RiskReview.EmployeeId == userId)
                .Include(s => s.Customer)
                .Include(s => s.RiskReview).ThenInclude(r => r.Items)
                .OrderByDescending(s => s.SharedAt)
                .ToListAsync();
            return View(shares);
        }

        // The "Share a review" form. reviewId is filled when we come from a review page.
        [HttpGet]
        public async Task<IActionResult> Create(int? reviewId)
        {
            ShareReviewViewModel model = new ShareReviewViewModel();
            if (reviewId != null)
            {
                model.ReviewId = reviewId.Value;
            }
            await FillLists(model);
            return View(model);
        }

        // The Share button: save one row in the Shares table
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ShareReviewViewModel model)
        {
            string userId = _userManager.GetUserId(User);

            // The review must belong to me
            RiskReview review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.Id == model.ReviewId && r.EmployeeId == userId);
            if (review == null)
            {
                ModelState.AddModelError("ReviewId", "Please choose one of your reviews.");
            }

            // The chosen user must exist and must be a customer
            ApplicationUser customer = model.CustomerId == null ? null : await _userManager.FindByIdAsync(model.CustomerId);
            if (customer == null || !await _userManager.IsInRoleAsync(customer, "Customer"))
            {
                ModelState.AddModelError("CustomerId", "Please choose a customer.");
            }

            if (!ModelState.IsValid)
            {
                await FillLists(model);
                return View(model);
            }

            // Do not share the same review twice with the same customer
            bool alreadyShared = await _context.Shares
                .AnyAsync(s => s.RiskReviewId == model.ReviewId && s.CustomerId == model.CustomerId);

            if (alreadyShared)
            {
                TempData["Error"] = "This review is already shared with " + customer.FullName + ".";
            }
            else
            {
                ReviewShare share = new ReviewShare();
                share.RiskReviewId = model.ReviewId;
                share.CustomerId = model.CustomerId;
                _context.Shares.Add(share);
                await _context.SaveChangesAsync();
                TempData["Success"] = "\"" + review.Title + "\" was shared with " + customer.FullName + ".";
            }
            return RedirectToAction("Index");
        }

        // Stop sharing (removes the row, so the customer loses access)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unshare(int id)
        {
            string userId = _userManager.GetUserId(User);
            ReviewShare share = await _context.Shares
                .Include(s => s.RiskReview)
                .FirstOrDefaultAsync(s => s.Id == id && s.RiskReview.EmployeeId == userId);
            if (share == null)
            {
                return NotFound();
            }

            _context.Shares.Remove(share);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Access removed.";
            return RedirectToAction("Index");
        }

        // Fill the two dropdown lists of the form
        private async Task FillLists(ShareReviewViewModel model)
        {
            string userId = _userManager.GetUserId(User);
            model.Reviews = await _context.Reviews.Where(r => r.EmployeeId == userId).OrderBy(r => r.Title).ToListAsync();
            model.Customers = (await _userManager.GetUsersInRoleAsync("Customer")).OrderBy(c => c.FullName).ToList();
        }
    }
}
