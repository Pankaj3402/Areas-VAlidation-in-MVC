using Microsoft.AspNetCore.Mvc;

namespace Area_VAlidation.Areas.Admin.Controllers
{

    //[Area("Admin")]
    public class HomeController : BaseController
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
