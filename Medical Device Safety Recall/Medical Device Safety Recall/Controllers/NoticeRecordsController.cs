using Medical_Device_Safety_Recall.Data;
using Medical_Device_Safety_Recall.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Medical_Device_Safety_Recall.Controllers
{
    // US09 - Admin and employees add and update safety notice records
    [Authorize(Roles = "Admin,Employee")]
    public class NoticeRecordsController : Controller
    {
        private readonly AppDBContext _context;

        public NoticeRecordsController(AppDBContext context)
        {
            _context = context;
        }

        // List of notice records with a simple search box
        public async Task<IActionResult> Index(string search)
        {
            IQueryable<Notice> query = _context.Notices;

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(n => n.Title.Contains(search)
                                      || n.ReferenceNo.Contains(search)
                                      || n.Manufacturer.Contains(search));
            }

            List<Notice> notices = await query.OrderByDescending(n => n.DatePublished).Take(100).ToListAsync();
            ViewBag.Search = search;
            return View(notices);
        }

        // Add a new record: show the same form as Edit, but empty
        [HttpGet]
        public IActionResult Create()
        {
            return View("Edit", new Notice());
        }

        // Update an existing record
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            Notice notice = await _context.Notices.FindAsync(id);
            if (notice == null)
            {
                return NotFound();
            }
            return View(notice);
        }

        // Save button: Id = 0 means a new notice, otherwise update the existing one
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Notice notice)
        {
            if (!ModelState.IsValid)
            {
                return View(notice);
            }

            if (notice.Id == 0)
            {
                _context.Notices.Add(notice);
            }
            else
            {
                _context.Notices.Update(notice);
            }
            await _context.SaveChangesAsync();

            TempData["Success"] = "Notice record saved.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            Notice notice = await _context.Notices.FindAsync(id);
            if (notice == null)
            {
                return NotFound();
            }

            try
            {
                _context.Notices.Remove(notice);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Notice record deleted.";
            }
            catch (DbUpdateException)
            {
                // The notice is already used in a risk review
                TempData["Error"] = "This notice is used in a risk review and cannot be deleted.";
            }
            return RedirectToAction("Index");
        }
    }
}
