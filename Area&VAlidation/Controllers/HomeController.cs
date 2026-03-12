using System.Diagnostics;
using Area_VAlidation.Filter;
using Area_VAlidation.Models;
using Microsoft.AspNetCore.Mvc;

namespace Area_VAlidation.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [CustomExceptionFilterAttribute]
        public IActionResult Index()
        {
            //int a = 10, b = 0;
            //int c = a / b;
        

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
