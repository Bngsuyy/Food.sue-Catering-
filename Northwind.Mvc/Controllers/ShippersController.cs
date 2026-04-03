using Microsoft.AspNetCore.Mvc;
using Northwind.Mvc.Data;
using System.Linq;

namespace Northwind.Mvc.Controllers
{
    public class ShippersController : Controller
    {
        private readonly NorthwindContext _context;

        public ShippersController(NorthwindContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var shippers = _context.Shippers.ToList();
            return View(shippers);
        }
    }
}