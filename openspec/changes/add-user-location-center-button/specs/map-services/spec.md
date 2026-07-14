## MODIFIED Requirements

### Requirement: Map service abstraction
The system SHALL provide an `IMapService` interface that abstracts map operations, decoupling the UI from the Mapsui library.

#### Scenario: Service registration
- **WHEN** the application starts
- **THEN** an implementation of `IMapService` SHALL be registered in the dependency injection container

#### Scenario: Service provides map control
- **WHEN** a view model requests the map service
- **THEN** the service SHALL provide access to the map control and its layers

#### Scenario: Center map on coordinates
- **WHEN** a caller requests to center the map on a specific latitude/longitude
- **THEN** the map viewport SHALL navigate to those coordinates

### Requirement: Map configuration service
The system SHALL provide a configuration mechanism to set initial map center coordinates and zoom level.

#### Scenario: Default map viewport
- **WHEN** the map initializes
- **THEN** the viewport SHALL be centered at a configurable default location with a configurable default zoom level

### Requirement: Layer management
The system SHALL support adding and removing layers on the map through the service abstraction.

#### Scenario: Add a layer
- **WHEN** a layer is added through the service
- **THEN** the layer SHALL appear on the map
