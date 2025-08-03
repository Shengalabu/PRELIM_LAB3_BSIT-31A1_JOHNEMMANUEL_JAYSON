using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PRELIM_LAB3.Models;

namespace PRELIM_LAB3.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var customerList = new List<Customer>
            {
                new Customer
                {
                    FirstName = "Alice",
                    MiddleName = "B",
                    LastName = "Carson",
                    BirthDay = new DateTime(1997, 1, 1),
                    CustomerId = 1001
                },
                new VipCustomer
                {
                    FirstName = "Bob",
                    MiddleName = "C",
                    LastName = "Dylan",
                    BirthDay = new DateTime(1989, 1, 1),
                    CustomerId = 2001,
                    IsVip = true
                }
            };

            ViewBag.CustomerList = customerList;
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
