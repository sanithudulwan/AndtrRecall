using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Medical_Device_Safety_Recall.Controllers
{
    // Backwards-compatible routes for the earlier placeholder customer pages.
    // The functional customer experience lives in CustomerPortalController.
    [Authorize(Roles = "Customer")]
    public class CustomerAccessController : Controller
    {
        public IActionResult Index() => RedirectToAction("Index", "CustomerPortal");
        public IActionResult Notices() => RedirectToAction("Notices", "CustomerPortal");
        public IActionResult MyFindings() => RedirectToAction("MyFindings", "CustomerPortal");
    }
}
