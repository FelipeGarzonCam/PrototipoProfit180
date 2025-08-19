using Microsoft.AspNetCore.Mvc;

namespace Prototipo180.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
