## 1. Project Setup

- [x] 1.1 Add Mapsui.Maui NuGet package to project
- [x] 1.2 Create directory structure for Map feature (Feats/Map/Components, Feats/Map/Models, Services/Map)

## 2. Map Service Layer

- [x] 2.1 Create IMapService interface with map initialization, layer management, and viewport control methods
- [x] 2.2 Create MapService implementation that wraps Mapsui.Map and manages layers
- [x] 2.3 Configure dependency injection for IMapService in MauiProgram.cs

## 3. Map Page with MVVM

- [x] 3.1 Create MapPageViewModel with map state and initialization logic
- [x] 3.2 Create MapPage.xaml with Mapsui map control filling the full screen
- [x] 3.3 Create MapPage.xaml.cs code-behind to wire up the map control with the view model
- [x] 3.4 Replace MainPage with MapPage in AppShell and remove old MainPage files

## 4. Build and Verify

- [x] 4.1 Build the project and resolve any compilation errors
- [x] 4.2 Verify the app launches and displays the OpenStreetMap map with zoom and pan
