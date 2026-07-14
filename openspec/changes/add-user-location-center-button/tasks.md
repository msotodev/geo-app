## 1. Map Service Extension

- [x] 1.1 Add `CenterOn(double longitude, double latitude)` method to `IMapService` interface
- [x] 1.2 Implement `CenterOn` in `MapService` using Mapsui Navigator

## 2. Location Service

- [x] 2.1 Create `ILocationService` interface with method to get current location
- [x] 2.2 Create `LocationService` implementation using MAUI Essentials Geolocation
- [x] 2.3 Register `ILocationService` in DI container

## 3. Map Page Update

- [x] 3.1 Add "Center on My Location" command to MapPageViewModel
- [x] 3.2 Add permission request and location retrieval logic to ViewModel
- [x] 3.3 Add button overlay to MapPage.xaml
- [x] 3.4 Handle permission denied and location unavailable states

## 4. Build and Verify

- [x] 4.1 Build the project and resolve any compilation errors
- [x] 4.2 Verify the button appears and location centering works
