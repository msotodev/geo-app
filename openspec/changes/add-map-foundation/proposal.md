## Why

The application requires a map component as the foundation for all future GIS editing features. This change establishes the mapping infrastructure using Mapsui.Maui and prepares the application for interactive geometry editing.

## What Changes

- Integrate Mapsui.Maui into the application.
- Display an OpenStreetMap base layer.
- Enable zooming and panning.
- Configure dependency injection for map services.
- Create the initial map architecture for future editing tools.

## Capabilities

### New Capabilities
- `map-display`: Display an interactive map with OpenStreetMap tile layer, zoom, and pan controls
- `map-services`: Service abstraction layer for map interactions, decoupled from Mapsui implementation

### Modified Capabilities

- *None*

## Impact

This change provides the core map infrastructure required by every future feature, including geometry drawing, editing, selection, and visualization.
