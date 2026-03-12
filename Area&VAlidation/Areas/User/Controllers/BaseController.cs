using Microsoft.AspNetCore.Mvc;

namespace Area_VAlidation.Areas.User.Controllers
{
    [Area("User")]
    public class BaseController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
