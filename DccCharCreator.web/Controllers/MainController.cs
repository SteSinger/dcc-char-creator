using Microsoft.AspNetCore.Mvc;

namespace DccCharCreator.web.Controllers
{
    public class MainController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}