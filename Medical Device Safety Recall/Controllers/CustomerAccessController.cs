
using Microsoft.AspNetCore.Mvc;

namespace Medical_Device_Safety_Recall.Controllers
{
    public class CustomerAccessController : Controller
    {
        // Customer Dashboard
        public IActionResult Index()
        {
            return View();
        }

        // Customer Safety and Recall Notices
        public IActionResult Notices()
        {
            return View();
        }
        public IActionResult MyFindings()
        {
            return View();
        }

    }
}
