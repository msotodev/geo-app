## Context

The current application is a default .NET MAUI 10 template with no map functionality. This change introduces Mapsui.Maui as the map rendering engine and establishes the foundational architecture for future GIS editing features. The application targets Android 11+ on a payment terminal device (Dspread D60).

## Goals / Non-Goals

**Goals:**
- Integrate Mapsui.Maui NuGet package
- Display an OpenStreetMap tile layer with zoom and pan
- Create an `IMapService` abstraction for decoupled map interaction
- Register map services via .NET DI container
- Replace the default MainPage with a map-based page

**Non-Goals:**
- Geometry drawing or editing (future changes)
- Marker or annotation support (future changes)
- Offline map support
- Custom tile styling or map styling

## Decisions

### Mapsui.Maui as map engine
**Decision:** Use Mapsui.Maui instead of Microsoft.Maui.Maps.
**Rationale:** Mapsui.Maui provides full control over rendering, supports custom layers via NetTopologySuite, and is the library specified in the project's tech stack. Microsoft.Maui.Maps is limited to pin-based display and lacks drawing capabilities.

### MVVM with service abstraction
**Decision:** Create `IMapService` interface with a concrete `MapService` implementation.
**Rationale:** Decouples the view model from the Mapsui library, making the code testable and allowing future swap of the map engine without UI changes. Follows the project convention of MVVM with service injection.

### MapPage replaces MainPage
**Decision:** Replace the default MainPage with a MapPage that hosts the Mapsui map control.
**Rationale:** The application's primary purpose is map interaction. The default template page has no value for this application.

## Risks / Trade-offs

- **Mapsui.Maui compatibility with .NET 10**: The latest Mapsui.Maui may not yet target .NET 10. If not available, we may need to use a preview version or wait for an update.
- **Android API level**: Targeting Android API 21+ (Android 5.0) provides broad compatibility, but the D60 terminal runs Android 11, which is well-supported.
- **Performance on low-end hardware**: The D60 has a MediaTek MT8766WB processor. Hardware-accelerated rendering should be verified on the target device.
