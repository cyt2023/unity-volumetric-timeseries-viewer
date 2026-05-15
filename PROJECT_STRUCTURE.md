# Project Structure

This project is easier to work with if you treat it as four layers instead of one large Unity scene script pile.

## Core Volume Rendering

- `Assets/Scripts/VolumeData/`
- `Assets/Scripts/VolumeObject/`
- `Assets/Scripts/TransferFunction/`
- `Assets/Scripts/Importing/`
- `Assets/Shaders/`

These files are the rendering foundation inherited from the volume rendering / VolumeSTCube side of the project. They handle dataset loading, 3D textures, transfer functions, render modes, clipping, and shader setup.

## Space-Time Exploration

- `Assets/Scripts/MapController/`
- `Assets/Scripts/AnchorController/`
- `Assets/Scripts/AxisController/`
- `Assets/StreamingAssets/anchorList_new_Test100_100_4416_processed.json`

These files drive the original space-time cube interaction model: temporal clipping, map interaction, anchor selection, and axis/date presentation.

## Experiment Interaction Layer

- `Assets/Scripts/Experiment/`
- `Assets/Scripts/UI/`

These are the newer project-specific interaction scripts. They add animation mode, small multiples mode, selection, object manipulation, screenshot capture, and explicit UI wrappers around the rendering layer.

## Logging And Study Support

- `Assets/LogTool/`
- `Assets/Scripts/Logger/GlobalLogCounter.cs`
- `Assets/Scripts/Logger/ManipulationEventUtility.cs`

This layer records user actions and camera movement for study sessions. Before this cleanup, manipulation-event logging was duplicated across many interaction scripts. `ManipulationEventUtility` now centralizes the shared event-building logic.

## Current Pain Points

- The code is now easier to scan, but some older scripts still mix UI, scene control, and interaction logic internally.
- Several scripts own overlapping layout responsibilities: `ArrangeAroundCamera`, `SteppedArrangement`, and `Reposition`.
- Logging concerns are still mixed into gameplay/UI scripts, even after centralizing the repetitive event construction.
- Many scripts rely on `FindObjectOfType` and `GameObject.Find`, so dependencies are still implicit.

## Recommended Next Cleanup Steps

1. Separate layout logic from UI button handlers.
2. Convert repeated scene lookups into serialized references or a small scene-context object.
3. Move logging calls behind a small interaction service so UI scripts only describe the action they performed.
4. Rename legacy scripts such as `threeDManipulation` and `SequentialShow` to clearer intent-revealing names.
