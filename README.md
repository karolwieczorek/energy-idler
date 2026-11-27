# Energy Idler

An incremental / idle game made in Unity by **Hypnagogia**. Buy and upgrade energy factories, click for early income, let idle factories produce on their own and unlock new ones as you progress. Built for WebGL and published on itch.io.

![Banner](Marketing/itch_banner.png)

- Engine: **Unity 6000.3 LTS**, URP 2D
- Target: WebGL (itch.io)
- Current version: see `bundleVersion` in Project Settings and the in-game Changelog window

## Getting started

1. Clone the repository and open it with **Unity 6000.3 LTS** (newer 6000.x versions break XCharts and UI Extensions, see [Package notes](#package-notes)).
2. Let Unity resolve the packages. Several come from git URLs, so `git` must be on your `PATH`.
3. Let **NuGetForUnity** restore `Assets/packages.config` into `Assets/Packages/` (used by the tests for Moq).
4. Open `Assets/Scenes/scn_Bootstrapper.unity` and press Play. The bootstrapper loads the save and then the gameplay scene.

Odin Inspector is not included in full: only `Sirenix.OdinInspector.Attributes.dll` is in the repo, so Odin attributes compile but the extra inspector drawers need your own Odin install.

## Project layout

| Path | Contents |
| --- | --- |
| `Assets/_Code` | Game code (`FattestInc.*`): economy, progression, simulation, achievements, saves, UI and windows |
| `Assets/_Code/Editor` | Editor tools, build/upload menu and EditMode tests |
| `Assets/_Code_Utils` | Shared framework code (`Hypnagogia.Utils` asmdef): DI conventions, observables, helpers |
| `Assets/_Data` | ScriptableObject data: factories, formula factories, balance, progression, unlocks, referencers |
| `Assets/Scenes` | `scn_Bootstrapper` (entry), `scn_Gameplay`, `scn_Simulation_Testing` (balance charts) |
| `Docs` | Design notes and plans |
| `Marketing` | itch.io cover and banner (PNG + GIMP sources) |
| `Tools` | Helper scripts (test runner) |

Feature folders are split into `API` (data, interfaces, helpers, data stores) and `Implementation` (systems and MonoBehaviours wired by installers).

## Architecture overview

- **Dependency injection** with a fork of Extenject ([karolwieczorek/Extenject](https://github.com/karolwieczorek/Extenject)). `Hypnagogia.Utils` adds a few building blocks on top:
  - `HSystem`: plain C# logic with start/stop hooks, bound as non-lazy singletons.
  - `HDataStore`: MonoBehaviour holding runtime state as observables and events.
  - `HReferencer`: ScriptableObject holding asset references, auto-collected from `Assets/_Data/Referencers`.
  - Fields are injected with `[HInject]`.
- **Installers**: `ProjectContext` (global stores, audio, saves) → `BootstrapperInstaller` (save loading, factory seeding) → `GameplayInstaller` (factory ticking, economy, autosave, changelog).
- **Economy**: factories are ScriptableObjects implementing `IFactoryData`, either table-driven (`FactoryLevelsData`, imported from Google Sheets) or formula-driven (`FormulaFactoryData`). Clicker factories produce per click; idle factories produce every `duration` seconds. Currency is a `ulong`.
- **Saves**: versioned, encrypted JSON stored in `PlayerPrefs`.
- **Simulation**: `EconomySimulator` is an engine-free, second-by-second simulation with greedy buying, used for balancing. Results are charted with XCharts in `scn_Simulation_Testing`.
- **UI**: windows are prefabs listed in `WindowsReferencer` and created on demand by `WindowManager`. Tweens use LitMotion.

## Tests

EditMode NUnit tests live in `Assets/_Code/Editor/Tests` and cover factory cost/value/duration curves and multi-buy math. Run them from the Unity Test Runner, or from a terminal while the Editor is open (needs the [Unity CLI](https://docs.unity.com) and the `com.unity.pipeline` package, which is already installed):

```powershell
Tools/run-unity-tests.ps1
```

```powershell
Tools/run-unity-tests.ps1 -Filter FattestInc.Tests.BuyMultipleTests
```

The script recompiles, stops on compile errors, runs the tests and exits with code 1 on any failure.

## Building and publishing

WebGL builds and itch.io uploads are run from the Editor menu defined in `Assets/_Code/Editor/Builds/ItchUploader.cs`. Uploads use [butler](https://itch.io/docs/butler/); set its path and the target channel in the **Itch.io butler** preferences. `WebGLPythonServer` serves a local build for testing.

## Package notes

- Stay on **Unity 6000.3 LTS**. Unity 6000.6 breaks XCharts and `com.unity.uiextensions`.
- XCharts is pinned to a git commit in `Packages/manifest.json`. Keep the `dUI_TextMeshPro` scripting define **off**: the charts use legacy uGUI text and enabling it breaks compilation.
- `.sln`, `.slnx`, `.csproj` and `.vscode/` are generated and ignored.

Main third-party packages: Extenject (fork), UniTask, LitMotion, XCharts, Eflatun SceneReference, Unity UI Extensions, NuGetForUnity (Moq).

## License

[MIT](LICENSE)
