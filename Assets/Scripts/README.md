# Scripts Directory Guide

This folder is organized by responsibility so new contributors can quickly find the part they need.

## Folder Map

### `VolumeData`, `VolumeObject`, `TransferFunction`, `Importing`, `VolumeQueries`

Core volumetric rendering pipeline.

- dataset loading
- 3D texture generation
- material setup
- transfer functions
- render modes

### `MapController`, `AnchorController`, `AxisController`

Original space-time-cube style exploration logic.

- map interaction
- anchor filtering and focus
- axis and date display
- temporal clipping support

### `Experiment/`

Project-specific experiment workflow built on top of the rendering core.

- `Modes/Animation/`: time-step playback
- `Modes/SmallMultiples/`: side-by-side comparison layouts
- `Layout/`: reset, restore, and linked layout helpers
- `Interaction/`: direct manipulation and clipping interactions
- `Selection/`: object picking and visual selection aids
- `Capture/`: screenshot interaction

### `UI/`

UI-only helpers around the experiment workflow.

- `Panels/`: panel-level controllers such as main menu
- `Controls/`: reusable UI controls
- `Debug/`: UI troubleshooting utilities

### `Logger/`

Study logging helpers used by experiment interactions.

- `GlobalLogCounter.cs`
- `ManipulationEventUtility.cs`

### `GUI/`

Existing runtime/editor-style GUI tools inherited from the volume rendering stack.

This folder is still older in style than the newer `UI/` and `Experiment/` folders.

## Reading Order

If you are new to the project, read the code in this order:

1. `UI/`
2. `Experiment/`
3. `MapController` / `AnchorController` / `AxisController`
4. `VolumeObject` / `VolumeData` / `TransferFunction`
5. `Logger/`

## Current Convention

- Put application-specific scene interactions under `Experiment/`
- Put panel/control scripts under `UI/`
- Keep low-level rendering code in the existing rendering folders
- Keep logging helpers in `Logger/`

