using Microsoft.AspNetCore.Mvc;
using Northwind.Mvc.Data;
using Northwind.Mvc.Models;
using System.Diagnostics;
using System.Linq;

namespace Northwind.Mvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly NorthwindContext _context;

        public HomeController(ILogger<HomeController> logger, NorthwindContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new HomeViewModel
            {
                Shippers = _context.Shippers.ToList(),
                Customers = _context.Customers.ToList()
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult DeleteShipper(int id)
        {
            var shipper = _context.Shippers.FirstOrDefault(s => s.ShipperId == id);

            if (shipper != null)
            {
                _context.Shippers.Remove(shipper);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult CreateShipper()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateShipper(Shipper shipper)
        {
            if (ModelState.IsValid)
            {
                _context.Shippers.Add(shipper);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(shipper);
        }

        public IActionResult EditCustomer(string id)
        {
            var customer = _context.Customers.FirstOrDefault(c => c.CustomerID == id);

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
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