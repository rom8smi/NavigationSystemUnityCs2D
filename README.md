# 2D Navigation System (Unity C#)

This project contains implementation of the 2D navigation system which can be used for games or other visual 2D simulations. The system includes pathfinding, agents movement along their paths, agents local avoidance and obstacles of any shapes. The navigation system is navigation mesh based and benefits from fast constrained triangulation calculations when using derived and adapted Delaunator and Constrainautor libraries (see ThirdPartyNotices.md).

There is also a C++ version of this project which uses Godot GDExtension. It can be found in https://github.com/rom8smi/NavigationSystemCpp2D.

There are various example scenes set in the project to cover different kind of scenarios. Here are some examples of these.

<summary>Spiral - two streams of agents move around obstacles as these are alligned in a spiral pattern.</summary>
<br>
<p align="center">
  <img src="Gifs/Spiral.gif" alt="Spiral" width="100%">
</p>

<summary>RandomDynamicObstacles - generates dynamic obstacles, rebuilds navigation mesh and moves agents all at once.</summary>
<br>
<p align="center">
  <img src="Gifs/RandomDynamicObstacles.gif" alt="RandomDynamicObstacles" width="100%">
</p>

## More demos

<details>
  <summary>BlockedDestination - two flows of agents blocked by a large obstacle in a middle.</summary>
  <br>
  <p align="center">
    <img src="Gifs/BlockedDestination.gif" alt="BlockedDestination" width="100%">
  </p>
</details>

<details>
  <summary>BlockedDestinationWithBridge - similar to BlockedDestination but there is a bridge in a middle.</summary>
  <br>
  <p align="center">
    <img src="Gifs/BlockedDestinationWithBridge.gif" alt="BlockedDestinationWithBridge" width="100%">
  </p>
</details>

<details>
  <summary>CentralPassage - agents distributed randomly in a circle tries to move to the corresponding position in the opposite side of the circle.</summary>
  <br>
  <p align="center">
    <img src="Gifs/CentralPassage.gif" alt="CentralPassage" width="100%">
  </p>
</details>

<details>
  <summary>Circles - 3 layers of navmesh where each ring blocks navmesh areas completely.</summary>
  <br>
  <p align="center">
    <img src="Gifs/Circles.gif" alt="Circles" width="100%">
  </p>
</details>

<details>
  <summary>RectangleSpawnersWithObstacles - two rectangular obstacles and agents moving around them.</summary>
  <br>
  <p align="center">
    <img src="Gifs/RectangleSpawnersWithObstacles.gif" alt="RectangleSpawnersWithObstacles" width="100%">
  </p>
</details>

<details>
  <summary>RandomObstacles - similar to RandomDynamicObstacles but obstacles are static through simulation lifetime.</summary>
  <br>
  <p align="center">
    <img src="Gifs/RandomObstacles.gif" alt="RandomObstacles" width="100%">
  </p>
</details>

<details>
  <summary>RandomRotatedObstacles - similar to RandomObstacles but obstacles randomly rotated.</summary>
  <br>
  <p align="center">
    <img src="Gifs/RandomRotatedObstacles.gif" alt="RandomRotatedObstacles" width="100%">
  </p>
</details>

<details>
  <summary>Maze - procedurally generated maze where agents continuously solve long winding corridors to reach the sides and respawn.</summary>
  <br>
  <p align="center">
    <img src="Gifs/Maze.gif" alt="Maze" width="100%">
  </p>
</details>

<details>
  <summary>LargeScaleBattlefield - four opposing armies navigating across an obstacle-filled battlefield with live scene scaling.</summary>
  <br>
  <p align="center">
    <img src="Gifs/LargeScaleBattlefield.gif" alt="LargeScaleBattlefield" width="100%">
  </p>
</details>

## Demo Scene & Menu

Open `Assets/Scenes/Main.unity` to run the interactive demo. The scene is constructed dynamically at runtime by `MainComponent` (`Assets/Scripts/NavMesh/DemoComponents/MainComponent.cs`) with a two-sided menu layout and live FPS/stats HUD:

- **Left-hand panel**:
  - `Scale` slider (`0.1x` to `10.0x` live scene scaling with spatial particle splitting/merging)
  - Flat scene selector list featuring scenes such as `BlockedDestination`, `CentralPassage`, `RandomDynamicObstacles`, `Spiral`, `Maze`, `StreamingTerrainWindow`, and `LargeScaleBattlefield`
- **Right-hand panel**:
  - `Pause` / `Resume`, `Step 1 Frame`, and `Reset Scene`
  - `Speed` slider (`0.1x` to `10.0x` across discrete logarithmic steps)
  - `Control: Camera` / `Control: Agents` keyboard control mode toggle
  - `Solver` mode switcher (`Groups` default, `Flow`, `PBD`, `Damped`, `Legacy`)
  - `NavMesh` builder switcher (`Tiled` default, `FixedPoint`, `Legacy`)
  - `Show Paths` / `Hide Paths`, `Hide NavMesh` / `Show NavMesh`, and `Hide Obstacles` / `Show Obstacles` toggles
  - `FileSave` / `FileLoad` scene serialization

## Interactive Controls

- **Select agents**: Left-click or left-drag a selection box
- **Move selected agents**: Right-click (multiple selected agents arrange into a spread formation)
- **Camera pan**: Right-drag, middle-drag, or `WASD` / Arrow keys when in `Control: Camera` mode
- **Camera zoom**: Mouse scroll wheel (anchored to the cursor)
- **Agent & destination keyboard control**: Switch to `Control: Agents` in any scene (enabled by default in `ManualAgentController`) — Arrow keys move the selected/first agent, and `Shift+Arrows` or `WASD` move the manual target or selected agents' destinations (commands and pathfinding also update while paused)

## Headless Simulation

Build and run the cross-engine headless benchmark:

```bash
dotnet build HeadlessSimulation/NavigationHeadless.csproj -c Release
./HeadlessSimulation/run_headless_simulation.sh --config HeadlessSimulation/configs/all_scenes.json
```

## AI Assistance

Portions of this repository (such as refactorings, performance optimizations, tests, and tooling) are developed with AI assistance. All contributions are reviewed and tested by the maintainer and remain licensed under the project's [MIT License](LICENSE).
