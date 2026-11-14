using Microsoft.AspNetCore.Mvc;

namespace Medical_Device_Safety_Recall.Controllers
{
    public class CustomerAccessController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}