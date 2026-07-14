## ADDED Requirements

### Requirement: Display OpenStreetMap base layer
The system SHALL display an interactive map with OpenStreetMap as the base tile layer using Mapsui.Maui.

#### Scenario: Map loads with OSM tiles
- **WHEN** the map page is opened
- **THEN** the map SHALL display OpenStreetMap tiles as the base layer

#### Scenario: Map renders on supported platforms
- **WHEN** the application runs on Android or iOS
- **THEN** the map SHALL render correctly with hardware acceleration

### Requirement: Zoom and pan
The system SHALL support touch-based zooming and panning on the map with smooth performance.

#### Scenario: Pinch zoom
- **WHEN** the user performs a pinch gesture on the map
- **THEN** the map SHALL zoom in or out accordingly

#### Scenario: Pan
- **WHEN** the user drags on the map
- **THEN** the map SHALL pan to follow the touch movement

### Requirement: Map occupies full screen
The map SHALL occupy the full screen of the application with no overlapping UI chrome during initial display.

#### Scenario: Full screen map on launch
- **WHEN** the map page is displayed
- **THEN** the map control SHALL fill the entire available area
