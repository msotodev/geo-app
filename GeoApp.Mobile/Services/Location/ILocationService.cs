using MauiLocation = Microsoft.Maui.Devices.Sensors.Location;

namespace GeoApp.Mobile.Services.Location
{
    public interface ILocationService
    {
        Task<LocationResult> GetCurrentLocationAsync();
    }

    public class LocationResult
    {
        public bool Success { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? ErrorMessage { get; set; }

        public static LocationResult FromLocation(MauiLocation location) => new()
        {
            Success = true,
            Latitude = location.Latitude,
            Longitude = location.Longitude
        };

        public static LocationResult FromError(string message) => new()
        {
            Success = false,
            ErrorMessage = message
        };
    }
}
