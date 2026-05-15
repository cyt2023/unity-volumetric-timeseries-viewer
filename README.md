# DVR_Air_Pollution / VolumeSTCube-Based Unity Project

Chinese documentation: [README.zh-CN.md](README.zh-CN.md)

## Overview

This repository is a Unity visualization project for exploring time-varying volumetric data.

It is based on the rendering and interaction ideas of **VolumeSTCube** and has been extended into an experiment-oriented application with:

- time-based animation playback
- small-multiples comparison views
- object selection and manipulation
- clipping controls
- screenshot capture
- interaction and camera-event logging

Although the project name is `DVR_Air_Pollution`, the current scene content also includes oxygen-related sample datasets and transfer functions, so the project should be understood as a **general volumetric time-series visualization app**, not only an air-pollution demo.

## What This Project Does

At a high level, the project lets users:

1. load or manage multiple 3D volumetric datasets
2. render them with direct volume rendering / surface-style rendering controls
3. explore a time range through animation or comparison layouts
4. clip the volume along spatial axes
5. inspect or select individual volume objects
6. record user-study interaction logs and camera logs

This project is mainly the **Unity rendering and interaction side**. It does **not** contain a full raw-data preprocessing pipeline inside this repository.

## Comparison With The Original VolumeSTCube / STC Project

Compared with the original VolumeSTCube project, this repository is better understood as a **customized experiment application built on top of the Unity rendering side**, rather than a clean copy of the original codebase.

### What is inherited from the original STC / VolumeSTCube side

- volume-based space-time exploration
- volumetric rendering pipeline in Unity
- clipping-based temporal/spatial exploration logic
- map / anchor / axis style exploration components
- RAW volumetric data import workflow on the Unity side

### What this project adds or emphasizes

- a clearer application-level UI flow with `Animation` and `Small Multiples` modes
- playback-oriented browsing of multiple time steps
- multi-object comparison layouts for side-by-side inspection
- object selection and simple object manipulation in the comparison view
- screenshot capture as part of the interaction workflow
- much heavier interaction logging and camera-event logging for study use

### What this project does not include compared with the full original research workflow

The original VolumeSTCube project and paper describe a broader workflow that includes data transformation steps such as interpolation and smoothing before Unity rendering.

This repository does **not** include that full preprocessing pipeline in a complete, end-to-end form. In practice, this project expects the volumetric datasets to already be prepared before they are imported into Unity.

### Practical summary

If the original STC / VolumeSTCube project is the **research prototype and method reference**, this repository is the **experiment-facing Unity application layer** that was built around those ideas and then extended for specific interaction tasks and logging needs.

## Main Interaction Modes

### 1. Animation Mode

- Plays time steps one by one
- Uses a time-range slider to control the subset of displayed datasets
- Supports play / pause and reset-like reposition behavior

Main scripts:

- `Assets/Scripts/UI/Panels/MainMenuManager.cs`
- `Assets/Scripts/Experiment/Modes/Animation/AutoPlaySlider.cs`
- `Assets/Scripts/Experiment/Layout/Reposition.cs`

### 2. Small Multiples Mode

- Displays multiple time steps at once
- Rearranges objects into comparison-friendly layouts
- Supports object selection and simple object manipulation

Main scripts:

- `Assets/Scripts/Experiment/Modes/SmallMultiples/ArrangeAroundCamera.cs`
- `Assets/Scripts/Experiment/Modes/SmallMultiples/SteppedArrangement.cs`
- `Assets/Scripts/Experiment/Layout/Reposition.cs`
- `Assets/Scripts/Experiment/Selection/MouseHitIndicator.cs`
- `Assets/Scripts/Experiment/Interaction/ObjectManipulation.cs`

## Data Requirements

This project expects **already prepared volumetric data**, not raw tabular spatiotemporal observations.

### Supported input pattern

The built-in RAW importer expects:

- one `.raw` file per volume
- dimensions: `dimX`, `dimY`, `dimZ`
- data format:
  - `Int8`
  - `Uint8`
  - `Int16`
  - `Uint16`
  - `Int32`
  - `Uint32`
- endianness:
  - `LittleEndian`
  - `BigEndian`
- optional header skip bytes

These parameters can be entered manually in the Unity importer window, or pre-filled through a matching `.ini` file.

### Important note

If your source data is something like:

- CSV tables
- monitoring-station time series
- point clouds
- `x, y, time, value` observations

then you must first convert it into voxelized 3D volume data outside this Unity project.

## Project Structure

The codebase is easiest to understand in four layers.

### Core Volume Rendering

- `Assets/Scripts/VolumeData/`
- `Assets/Scripts/VolumeObject/`
- `Assets/Scripts/TransferFunction/`
- `Assets/Scripts/Importing/`
- `Assets/Shaders/`

This layer handles dataset loading, 3D textures, transfer functions, material setup, and rendering modes.

### Space-Time Exploration

- `Assets/Scripts/MapController/`
- `Assets/Scripts/AnchorController/`
- `Assets/Scripts/AxisController/`
- `Assets/StreamingAssets/anchorList_new_Test100_100_4416_processed.json`

This layer contains the original space-time-cube style interaction logic: temporal clipping, map interaction, anchor selection, and axis/date display.

### Experiment Interaction Layer

- `Assets/Scripts/Experiment/`
- `Assets/Scripts/UI/`

This layer adds the application-specific interaction flow used in the current project.

### Logging And Study Support

- `Assets/LogTool/`
- `Assets/Scripts/Logger/GlobalLogCounter.cs`
- `Assets/Scripts/Logger/ManipulationEventUtility.cs`

This layer records manipulation events and camera events, and supports study-oriented logging workflows.

## Key Scenes

- `Assets/Scenes/test1.unity`
- `Assets/Scenes/SampleScene.unity`

`test1.unity` appears to be the main working scene for the current experiment setup.

Note: the local `Assets/Scenes/test1.unity` file is currently oversized for standard GitHub hosting and may be excluded from the repository snapshot unless it is reduced or replaced.

## Unity Version

- Unity `2022.3.60f1c1`

## Current State Of The Codebase

This project is functional, but the codebase is still closer to a research / prototype project than a polished product codebase.

Current characteristics:

- some responsibilities are mixed across UI, interaction, and scene control
- several scripts overlap in layout management
- many dependencies are discovered through `FindObjectOfType` / `GameObject.Find`
- some logic evolved incrementally through experiments

Recent cleanup work already centralized repeated manipulation-event logging into:

- `Assets/Scripts/Logger/ManipulationEventUtility.cs`
- `Assets/Scripts/README.md`

## Recommended Next Refactors

1. separate layout logic from button/UI handlers
2. replace repeated scene lookups with serialized references or a scene-context object
3. continue reducing duplicated logic in interaction scripts
4. rename legacy scripts such as `threeDManipulation` and `SequentialShow`

## Related Reference

- VolumeSTCube project page: https://zkdeng.org/publication/volumestcube/
- VolumeSTCube repository: https://github.com/Kapo-Huang/VolumeSTCube
