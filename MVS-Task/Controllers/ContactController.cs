using Microsoft.AspNetCore.Mvc;

namespace MVS_Task.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
