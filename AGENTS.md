# Coding Conventions & Portability Guidelines

## C# Conventions (Synced with C++ `.conv.txt` Rules)

- One `struct` or `class` per `.cs` file. Do not define multiple types in one file.
- Keep types flat and linear in core assemblies: no inheritance, no interfaces, no LINQ (`System.Linq`), and no lambdas/delegates in hot loops.
- Do not use raw pointers (`unsafe` / `T*`); pass values, `ref`/`out` parameters, or managed arrays/lists instead.
- Use `Definition` instead of `Def` and use full names instead of abbreviations.
- Do not use default arguments in methods (use explicit parameters or matching overloads).
- Compare list sizes directly (`values.Count == 0` or `values.Count > 0`).
- Cache collection counts before loops (`int count = items.Count;`) instead of calling `.Count` repeatedly in loop conditions.
- Prefer nested `if` statements over `continue` statements.
- Do not use multiple conditions in a `for` loop declaration; move additional checks inside the loop.
- Route math functions (`Sqrt`, `Pow`, `Sin`, `Cos`, `Atan2`, `Fmod`, `Abs`, `Floor`, `RoundToInt`) through `MathUtils` instead of calling `System.Math` or `UnityEngine.Mathf` directly outside `MathUtils`.
- Avoid mutating caller `List<T>` parameters in-place unless explicitly documented; copy into a new `List<T>(source)` before in-place modification (e.g., `ObstacleUtils.Create`).

## Infinite-Loop Prevention

- Never introduce unbounded `while`, `do ... while`, or `while (true)` loops unless termination is trivially guaranteed by a single monotonic index strictly advancing toward a fixed bound every iteration.
- Every `while` or `do ... while` loop traversing graphs, heaps, trees, linked lists, spatial hash chains, mesh/geometry structures, or convergence/search steps must track an explicit iteration counter capped by a relaxed, problem-size-derived upper bound (e.g., `agentsCount`, `nodesCount * 4 + 64`, `halfedgesCount * 4 + 64`) and break/return early with a `Debug.Log` warning if exceeded.
- Never double or square signed `int` values in loop conditions (e.g., `targetBuckets *= 2` or `gridCols * gridCols < count`) without an explicit upper cap to prevent signed integer overflow from causing an infinite loop.
- Explicitly bound fixed-size traversal stacks and recursion depth (e.g., cap tree build depth to match stack capacity and check `stackSize < capacity` before pushing).

## Code Hygiene & Simplicity

- **Reuse before duplicating:** Extract shared helpers for non-trivial logic reused across multiple files, solvers, or UI components instead of copy-pasting blocks.
- **No dead code or generated artifacts:** Remove unused structs, fields, methods, debug scaffolding, and obsolete files rather than leaving them unreferenced or commented out; never commit generated logs or benchmark outputs (`debug.log`, `*.dat`).
- **Avoid overengineering:** Favor flat, straightforward code and direct data structures over speculative abstractions, redundant scratch buffers, or extra indirection layers that do not address a concrete need.
- **Strict isolation of profiling & measurements (exception to deduplication):** Production systems must remain completely free of profiling hooks, timing flags (such as `collectProfileTimings`), `ProfileTimer` calls, `*ProfileTimings` members, and debug-wrapper dispatch checks (`useDebug*`)—not even inexpensive boolean checks. Profiling is an explicit exception to the code-duplication rule: place all profiling traces, timing structs, sampling cadence, and file I/O exclusively inside `Debug*` systems, copying the necessary orchestration/update/build sections there to call the actual production systems and helpers.

## Copy-Paste Portability & Engine Isolation

- Maintain 1-to-1 file, method, parameter order, and control-flow structure with `NavigationSystemCpp2D` so code can be ported between C# and C++ with minimal mechanical edits.
- Keep `Assets/Scripts/File/`, `Assets/Scripts/Debug/`, `Assets/Scripts/Math/`, and `Assets/Scripts/NavMesh/` (including `Delaunator/` and `Constrainautor/`) strictly free of `UnityEngine` and `UnityEditor` references (`"noEngineReferences": true` in their `.asmdef` files).
- Wrap any `UnityEditor` API usage in Demo/Tests scripts with `#if UNITY_EDITOR ... #endif`.
- Preserve Unity `.meta` files whenever moving or deleting `.cs` files.

## Licensing & Attribution

- Use the unified `Rts` namespace across all C# assemblies and `HeadlessSimulation` (matching C++ `namespace rts`).
- Preserve all `// Based on https://...` and `// Ported and based on https://...` attribution comments above adapted methods.
- Do not add third-party libraries or NuGet packages without updating `ThirdPartyNotices.md`.

## Build & Verification Commands

- **Headless simulation build & run**:
  `dotnet build HeadlessSimulation/NavigationHeadless.csproj -c Release`
  `./HeadlessSimulation/run_headless_simulation.sh --config HeadlessSimulation/configs/all_scenes.json`
- **Sandboxed / headless `dotnet` invocations**: When running `dotnet` directly in environments where `HOME` is unset or not writable, pass `HOME=/tmp/dotnet_home DOTNET_CLI_TELEMETRY_OPTOUT=1` so NuGet and .NET telemetry do not write `.local/` or `Library/` into the repository.
