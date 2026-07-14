## Why

Users should be able to quickly center the map on their current location. Since accessing the device location requires runtime permissions, the application must request and manage location permissions before retrieving the user's position.

## What Changes

- Add a "Center on My Location" button to the map UI.
- Request location permission when necessary.
- Retrieve the user's current location.
- Center the map on the user's position.
- Display an appropriate message if permission is denied or the location cannot be determined.
- Keep location-related logic separated from the UI through dedicated services.

## Capabilities

### New Capabilities
- `user-location`: Request location permission, retrieve current device location, and center the map on the user's position

### Modified Capabilities
- `map-services`: Add viewport control methods (CenterOn, GoTo) to support programmatic map navigation

## Impact

This feature improves usability by allowing users to quickly navigate to their current location and establishes the foundation for future location-based functionality such as tracking, navigation, and nearby feature discovery.
