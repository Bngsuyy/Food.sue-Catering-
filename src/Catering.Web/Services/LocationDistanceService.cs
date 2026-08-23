using Microsoft.Extensions.Options;

namespace Catering.Web.Services
{
    public class LocationDistanceService
    {
        private readonly LocationSettings _settings;

        public LocationDistanceService(IOptions<LocationSettings> settings)
        {
            _settings = settings.Value;
        }

        public double MaxDistanceKm => _settings.MaxDistanceKm;

        public double GetDistanceKmByCoordinates(
            double originLat,
            double originLng,
            double destinationLat,
            double destinationLng)
        {
            const double earthRadiusKm = 6371;

            double dLat = ToRadians(destinationLat - originLat);
            double dLng = ToRadians(destinationLng - originLng);

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(originLat)) *
                Math.Cos(ToRadians(destinationLat)) *
                Math.Sin(dLng / 2) * Math.Sin(dLng / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return earthRadiusKm * c;
        }

        private static double ToRadians(double degrees)
        {
            return degrees * Math.PI / 180.0;
        }
    }
}
