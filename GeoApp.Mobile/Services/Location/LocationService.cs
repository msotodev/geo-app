using MauiLocation = Microsoft.Maui.Devices.Sensors.Location;

namespace GeoApp.Mobile.Services.Location
{
    public class LocationService : ILocationService
    {
        public async Task<LocationResult> GetCurrentLocationAsync()
        {
            PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

                if (status != PermissionStatus.Granted)
                {
                    return LocationResult.FromError("Location permission was denied. Please enable location access in Settings.");
                }
            }

            try
            {
                GeolocationRequest request = new(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(1));
                MauiLocation? location = await Geolocation.Default.GetLocationAsync(request);

                if (location is null)
                {
                    return LocationResult.FromError("Unable to determine current location. Please try again.");
                }

                return LocationResult.FromLocation(location);
            }
            catch (FeatureNotSupportedException)
            {
                return LocationResult.FromError("Location is not supported on this device.");
            }
            catch (PermissionException)
            {
                return LocationResult.FromError("Location permission was denied.");
            }
            catch (Exception)
            {
                return LocationResult.FromError("An error occurred while retrieving location.");
            }
        }
    }
}
