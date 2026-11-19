using Microsoft.AspNetCore.Mvc;

namespace Medical_Device_Safety_Recall.Controllers
{
    // Shows the public home page. Logged-in users are sent to their dashboard.
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return View();
        }
    }
}
