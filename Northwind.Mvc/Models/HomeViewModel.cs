using Northwind.Mvc.Models;

namespace Northwind.Mvc.Models
{
    public class HomeViewModel
    {
        public List<Shipper> Shippers { get; set; } = new();
        public List<Customer> Customers { get; set; } = new();
    }
}