using Area_VAlidation.Models;
using Microsoft.AspNetCore.Mvc;

namespace Area_VAlidation.Controllers
{
    public class CustomerController : Controller
    {

        ICustomerDB _customerDB;

        IDummyClass _dummy1;
        IDummyClass _dummy2;

        public CustomerController(ICustomerDB dB, IDummyClass dummy1, IDummyClass dummy2)
        {
            _customerDB = dB;
            _dummy1 = dummy1;
            _dummy2 = dummy2;
        }
        public IActionResult Index()
        {
            //CustomerDB customerDB = new CustomerDB();
            var customers = _customerDB.AllCustomers();

            ViewBag.instance1 = _dummy1.NumberOfInstances;

            ViewBag.instance2 = _dummy2.NumberOfInstances;


            return View(customers);
        }
    }
}
