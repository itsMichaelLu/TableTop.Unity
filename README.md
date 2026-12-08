# TableTop.Unity

Reusable Unity infrastructure for games built using the
TableTop backend framework.

## Architecture

The package provides shared infrastructure for:

- Application lifecycle and composition.
- Scene and screen navigation.
- User interface presentation.
- Input and camera controls.
- Board geometry and visual reconciliation.
- Animation scheduling.
- Local persistence and application settings.
- Multiplayer session integration.
- Content and visual asset management.

## Requirements

- Unity 6000.6 or later, subject to compatibility testing.
- Compatible TableTop backend assemblies.

## Backend integration

Backend assemblies are generated from the TableTop
repository and deployed into Plugins/Managed.

Generated assemblies are not committed to source control.

## Development

This package is consumed as a local Unity Package Manager
dependency by TableTop game projects.

Game-specific gameplay rules and presentation implementations
must remain outside this package.