using Medical_Device_Safety_Recall.Data;
using Medical_Device_Safety_Recall.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Medical_Device_Safety_Recall.Controllers
{
    // US07 - Save risk review findings (create a review)
    // US08 - Reopen saved findings (list, open, update)
    [Authorize(Roles = "Employee")]
    public class ReviewsController : Controller
    {
        private readonly AppDBContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewsController(AppDBContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ---------- US08: list of my saved reviews ----------
        public async Task<IActionResult> Index()
        {
            string userId = _userManager.GetUserId(User);
            List<RiskReview> reviews = await _context.Reviews
                .Where(r => r.EmployeeId == userId)
                .Include(r => r.Items)
                .Include(r => r.Shares)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            return View(reviews);
        }

        // ---------- US07: save a new review ----------
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Description")] RiskReview review)
        {
            // [Bind] means only Title and Description are taken from the form (safer)
            if (!ModelState.IsValid)
            {
                return View(review);
            }

            review.EmployeeId = _userManager.GetUserId(User);   // the review belongs to me
            review.Status = "Draft";
            review.CreatedAt = DateTime.Now;

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Review saved. Now add notices to it.";
            return RedirectToAction("Details", new { id = review.Id });
        }

        // ---------- US08: reopen one saved review ----------
        public async Task<IActionResult> Details(int id)
        {
            string userId = _userManager.GetUserId(User);
            RiskReview review = await _context.Reviews
                .Include(r => r.Items).ThenInclude(i => i.Notice)
                .Include(r => r.Items).ThenInclude(i => i.Comments)
                .Include(r => r.Shares)
                .FirstOrDefaultAsync(r => r.Id == id && r.EmployeeId == userId);

            if (review == null)
            {
                return NotFound();
            }
            return View(review);
        }

        // ---------- US08: update a saved review ----------
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            RiskReview review = await FindMyReview(id);
            if (review == null)
            {
                return NotFound();
            }
            return View(review);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind("Id,Title,Description,Status")] RiskReview formData)
        {
            RiskReview review = await FindMyReview(formData.Id);
            if (review == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(formData);
            }

            // Copy the changed values into the saved review
            review.Title = formData.Title;
            review.Description = formData.Description;
            review.Status = formData.Status == "Final" ? "Final" : "Draft";
            await _context.SaveChangesAsync();

            TempData["Success"] = "Review updated.";
            return RedirectToAction("Details", new { id = review.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            RiskReview review = await FindMyReview(id);
            if (review == null)
            {
                return NotFound();
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Review deleted.";
            return RedirectToAction("Index");
        }

        // Finds a review, but only if it belongs to the logged-in employee
        private async Task<RiskReview> FindMyReview(int id)
        {
            string userId = _userManager.GetUserId(User);
            return await _context.Reviews.FirstOrDefaultAsync(r => r.Id == id && r.EmployeeId == userId);
        }
    }
}
