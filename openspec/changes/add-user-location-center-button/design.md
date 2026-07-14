## Context

The application now has a functioning map with OpenStreetMap base layer. This change adds the ability for users to center the map on their current device location. Location access on Android requires runtime permission handling (ACCESS_FINE_LOCATION or ACCESS_COARSE_LOCATION).

## Goals / Non-Goals

**Goals:**
- Add "Center on My Location" button to MapPage
- Request location runtime permission on Android
- Retrieve device location via .NET MAUI Essentials Geolocation API
- Center the map viewport on the user's coordinates
- Display feedback when location is unavailable or permission denied
- Add `CenterOn` method to `IMapService`

**Non-Goals:**
- Continuous location tracking
- Location accuracy configuration
- Geolocation background services
- Map marker or pin on user location

## Decisions

### .NET MAUI Essentials Geolocation
**Decision:** Use `Microsoft.Maui.Devices.Sensors.Geolocation` for location retrieval instead of platform-specific APIs.
**Rationale:** MAUI Essentials provides a cross-platform abstraction already available in the project. No additional NuGet packages needed.

### Permission via MAUI Essentials
**Decision:** Use `Microsoft.Maui.ApplicationModel.Permissions` to request location runtime permission.
**Rationale:** Built into MAUI, provides a consistent cross-platform permission API.

### Service location for IMapService
**Decision:** Add `CenterOn(double latitude, double longitude)` to `IMapService` and delegate to `Map.HomeScreen` or `Map.Navigator`.
**Rationale:** Keeps the Mapsui API behind the abstraction, consistent with the existing service pattern.

### Button placement
**Decision:** Place the button as an overlay on the map page using MAUI Grid layout, positioned at the bottom-right.
**Rationale:** Non-intrusive, easily accessible, follows common map UI conventions.

## Risks / Trade-offs

- **Android API 21+**: The D60 terminal runs Android 11, which fully supports runtime permission requests. No backward compatibility issues.
- **No GPS lock indoors**: The device may not get a GPS fix indoors. The system will display a message when location is unavailable.
- **Permission denial**: Users may deny permission. The system shows a message rather than repeatedly prompting.
