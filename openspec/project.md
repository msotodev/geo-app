# GeoMap

## Summary

An Android application developed with .NET MAUI 10 focused on the visualization and editing of geospatial information. The application will allow users to interact with a map to create, edit, and manage spatial features such as points, routes, and polygons.

The main objective is to provide an intuitive interface for capturing and manipulating geographic data accurately and with good performance on devices or terminals (MPOS).

### Specifications:

Model: D60
Android: 11
Processor: MediaTek MT8766WB
Device Type: Payments Terminal
Manufacturer: Dspread

## Tech Stack

- .NET MAUI 10
- C#
- Mapsui.Maui
- NetTopologySuite
- MVVM (VieeModel + RelayCommand + ObservableProperty)

Example: UserPageViewModel.cs
```
namespace MyApp.Mobile.Feats.MapFeat {
    public class UserPageViewModel {
        [ObservableProperty]
        public partial bool IsBusy { get; set; }

        [ObservableProperty]
        public partial ObservableCollection<string> Items { get; set; }
    }
}
```
- Dependency Injection nativa de .NET
- CommunityToolkit.Mvvm

## Main Libraries

### Mapsui.Maui

Responsibilities include:

- Rendering maps.
- Managing layers.
- Displaying markers.
- Drawing geometries.
- Detecting user interaction.
- Handling touch, click, and selection events.

### NetTopologySuite

Responsible for:

- Representing geometries.
- Creating and modifying:
 - Points
 - LineStrings
 - Polygons
- Validating geometries.
- Spatial operations.
- Calculating areas.
- Calculating lengths.
- Intersections.
- Containment.
- Distances.
- Conversion between geospatial formats.

## Architecture

- MVVM will be used.
- Business logic must remain separate from the graphical interface
- Map interaction must be encapsulated using services to avoid coupling with MapSUI
- NetTopologySuite geometries will be the primary spatial data model
- The UI should never contain complex geospatial logic

## Conventions

### General
- All cod in C# will utilize nullable reference types
- Avoid duplicate code
- Composition will be prioritized over inheritance
- The methods must have a single point of responsability
- The class should be small and focused
- Async/await will be used for asynchronous operations
- Global variables will be avoided
- Dependency Injection will be used for the services.
- In declaration of variables use specific type instead of "var"

### Naming:
- Classes / Components: Use [PascalCase / Example: MyClass]
- Functions / Methods: Use [PascalCase / Example: MyFunction]
- Variables: Use [camelCase / Example: myVariable]
- Properties: Use [PascalCase / Example: MyProperty]
- Constants: Use [SCREAMING_SNAKE_CASE / Example: MY_CONSTANT]
- Enums: Use [PascalCase / Example: MyFunction]
- Files: Use [PascalCase / Example: MyFile.cs]
- Folders: Use [PascalCase / Example: MyFolder]

## Recommended organization

```
Common/
    Constants/
        DefaualtConstant.cs
Controls/
    Loading/
        Loading.xaml
        Loading.xaml.cs

Feats/
    MapFeat/
        Components/
            MapPage.xaml
            MapPage.xaml.cs
            MapPageViewModel.cs
        Models/
            ParkingArea.cs
            ParkingSpace.cs

Resources/
    parking_area.svg
    parking_space.svg

```

## Design

The interface should prioritize:

- Fluidity
- Low click count
- Direct editing on the map
- Immediate visual feedback
- High performance during drawing

## Goals

- Maintainable code
- Decoupled architecture
- High reusability
- Easy extension for new drawing tools
- Good performance with large amounts of geometry
- Compatibility with future GIS functionalities