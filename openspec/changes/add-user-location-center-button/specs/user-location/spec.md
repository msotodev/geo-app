## ADDED Requirements

### Requirement: Location permission request
The system SHALL request the device's location permission when the user attempts to center the map on their location for the first time.

#### Scenario: Permission granted on first request
- **WHEN** the user taps the "Center on My Location" button for the first time
- **THEN** the system SHALL prompt for location permission
- **THEN** if granted, the system SHALL retrieve the user's location and center the map

#### Scenario: Permission denied
- **WHEN** the user denies the location permission prompt
- **THEN** the system SHALL display a message indicating that location access is required for this feature

### Requirement: Retrieve current location
The system SHALL retrieve the user's current geographic coordinates using the device's GPS or network provider.

#### Scenario: Location retrieved successfully
- **WHEN** the location permission is granted
- **THEN** the system SHALL obtain the current latitude and longitude coordinates

#### Scenario: Location unavailable
- **WHEN** the device cannot determine the current location
- **THEN** the system SHALL display a message indicating that the location could not be determined

### Requirement: Center map on user location
The system SHALL center the map viewport on the user's current location when requested.

#### Scenario: Map centers on location
- **WHEN** the user's location is successfully retrieved
- **THEN** the map viewport SHALL animate to center on the user's coordinates

### Requirement: Center on My Location button
The system SHALL display a button in the map UI labeled "Center on My Location".

#### Scenario: Button visible on map
- **WHEN** the map page is displayed
- **THEN** a "Center on My Location" button SHALL be visible on the map
