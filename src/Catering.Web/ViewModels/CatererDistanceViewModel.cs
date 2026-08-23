namespace Catering.Web.ViewModels
{
    public class CatererDistanceViewModel
    {
        public int CatererProfileId { get; set; }

        public string BusinessName { get; set; } = "";

        public string? Address { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public double DistanceKm { get; set; }

        public bool IsNearby { get; set; }
    }
}