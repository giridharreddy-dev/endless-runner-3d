# Endless Runner 3D (Unity)

A 3-lane 3D endless runner built with **Unity 2018.4.36f1** for desktop and mobile WebGL.

- **Play online:** https://giridharreddy-dev.itch.io/endless-runner-3d

## Features
- **3-Lane Endless Track:** Recycled road segments (`Road.cs`) and side terrain with low-poly trees (`Ground` segments) scrolling continuously along `-Z`.
- **Player Movement & Actions (`Player.cs`):**
  - Switch between lanes (`x = -2, 0, +2`)
  - Physics jump (`Rigidbody.AddForce`)
  - Timed roll (`RollRoutine`) that halves the `CapsuleCollider` height while keeping its bottom grounded to duck under overhead barriers (`HighObstacle`)
- **Coin & Obstacle Spawning:**
  - `CoinSwamp.cs` spawns collectible coins across lanes (`lp`, `mp`, `rp`); reach a score of `25` to win.
  - `ObstacleSpawner.cs` uses `Physics.OverlapSphere` to spawn `LowObstacle`, `HighObstacle`, and `TallObstacle` prefabs without overlapping coins or stacking obstacles.
- **Polish, Audio & UI:**
  - Persistent audio manager (`SoundManager.cs`) with mute toggle (`SoundToggleButton.cs`), `Esc` / button pause menu (`PauseMenu.cs`), camera impact shake (`CameraShake.cs`), and async fade scene transitions (`SceneTransition.cs`).
  - Mobile-friendly side-grass controls (`MobileActionButton.cs`) and custom responsive WebGL template (`Assets/WebGLTemplates/Responsive/`).

## Controls
| Action | Keyboard | Touch / On-Screen |
| :--- | :--- | :--- |
| Move Left / Right | `A` / `D` or `Left` / `Right` Arrow | **LEFT** (lower-left grass) / **RIGHT** (lower-right grass) |
| Jump | `W`, `Up` Arrow, or `Space` | **JUMP** (upper-right grass) |
| Roll / Duck | `S` or `Down` Arrow | **ROLL** (upper-left grass) |
| Pause | `Esc` | **PAUSE** button |

## Project Structure
- `Assets/Scenes/` — `Menu.unity`, `1.unity` (gameplay), `win.unity`, `gameover.unity`
- `Assets/Script/` — Gameplay, spawning, UI, audio, camera shake, and scene transition scripts
- `Assets/prefab/` — `Coin`, `LowObstacle`, `HighObstacle`, `TallObstacle`, and tree prefabs
- `Assets/Resources/` — Sound effects (`Audio/`) and glass UI sprites (`UI/`)
- `Assets/WebGLTemplates/Responsive/` — Responsive full-viewport WebGL template with touch/mouse deduplication
- `Tests~/` — Isolated .NET verification harness (ignored by Unity via the `~` tilde folder convention) compiling all `Assets/Script/*.cs` under C# 7.3 with unit and `.meta` integrity tests
- `ProjectSettings/` & `Packages/` — Unity `2018.4.36f1` configuration

## Opening in Unity
1. Open **Unity Hub** / **Unity 2018.4.36f1** and add the repository folder.
2. Open `Assets/Scenes/Menu.unity` (all build scenes are registered in `ProjectSettings/EditorBuildSettings.asset`).
3. For WebGL exports, `PROJECT:Responsive` is already configured in `ProjectSettings/ProjectSettings.asset`.

## Verification & CI
- Build all Unity scripts with strict C# 7.3 and warnings-as-errors:
  ```powershell
  dotnet build Tests~/EndlessRunner.ScriptsCheck/EndlessRunner.ScriptsCheck.csproj -c Release
  ```
- Run the unit and repository integrity test suite:
  ```powershell
  dotnet run --project Tests~/EndlessRunner.Tests/EndlessRunner.Tests.csproj -c Release
  ```
- `.github/workflows/ci.yml` runs both checks on pushes and pull requests.
