namespace Northwind.Mvc.Models
{
    public class Order
    {
        public int OrderID { get; set; }

        public int? ShipVia { get; set; }

        // NAVIGATION
        public Shipper? Shipper { get; set; }
    }
}