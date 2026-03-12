using Area_VAlidation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Area_VAlidation.Controllers
{
    //[Authorize]
    public class AccountController : Controller
    {
        [HttpGet]
        //[ResponseCache(Duration = 60, Location = ResponseCacheLocation.Any)]
        public IActionResult Login()
        {
            return View();
        }


        //[AllowAnonymous]

        [HttpPost]

        public IActionResult Login(Login login )
        {
            if(login.Email == "admin@gmail.com" && login.Password == "12345")
            {
                return RedirectToAction("Dashboard", "Home", new { area = "Admin" });
            }
            else
            {
                return RedirectToAction("Dashboard", "Home", new { area = "User" });
            }
        }


        //[Authorize]
        [HttpGet]

        public ViewResult Register()
        {
            return View();
        }


        //[Authorize]

        [HttpPost]

        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                return RedirectToAction("login");
            }
            else
            {
                return View(user);
            }
        }
    }
}
