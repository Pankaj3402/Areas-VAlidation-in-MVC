using Microsoft.AspNetCore.Mvc;

namespace Area_VAlidation.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BaseController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
