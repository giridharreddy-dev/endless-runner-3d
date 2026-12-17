# Endless Runner 3D (Unity)

A 3-lane 3D endless runner built with **Unity 2018.4.36f1 (C#)** for desktop and mobile WebGL.

- **Play online:** https://giridharreddy-dev.itch.io/endless-runner-3d

## Highlights

- **3-Lane Endless Gameplay:** Recycled track segments, non-overlapping coin (`25` to win) and obstacle spawning (`Low`, `High`, `Tall`), physics jumps, and duck/roll mechanics.
- **Audio, UI & Responsive WebGL:** Mute-toggleable audio manager, pause menu (`Esc`/button), camera shake, scene fade transitions, and touch/mouse mobile controls.

## Controls

| Action | Keyboard | Touch / On-Screen |
| :--- | :--- | :--- |
| Move Left / Right | `A` / `D` or `Left` / `Right` Arrow | **LEFT** / **RIGHT** side controls |
| Jump | `W`, `Up` Arrow, or `Space` | **JUMP** button |
| Roll / Duck | `S` or `Down` Arrow | **ROLL** button |
| Pause | `Esc` | **PAUSE** button |

## Verification & CI

```powershell
dotnet build Tests~/EndlessRunner.ScriptsCheck/EndlessRunner.ScriptsCheck.csproj -c Release
dotnet run --project Tests~/EndlessRunner.Tests/EndlessRunner.Tests.csproj -c Release
```

## Documentation

See [Detailed Architecture, Prefabs Layout & Unity Setup Notes](docs/DETAILS.md).
