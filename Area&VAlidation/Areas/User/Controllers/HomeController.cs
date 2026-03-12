using Microsoft.AspNetCore.Mvc;

namespace Area_VAlidation.Areas.User.Controllers
{
    //[Area("User")]
    public class HomeController : BaseController
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
