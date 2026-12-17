# Endless Runner 3D (Unity) — Technical & Project Details

> Detailed script architecture, prefabs/resources layout, Unity Editor instructions, and `.NET` test harness notes moved from `README.md`.

## Gameplay & Scripts Architecture

- **Track Recycling (`Road.cs`):** Continuous 3-lane track segments and side terrain with low-poly tree props scrolling along `-Z`.
- **Player Movement (`Player.cs`):** Discrete lane switching (`x = -2, 0, +2`), physics jump (`Rigidbody.AddForce`), and timed roll (`RollRoutine`) halving `CapsuleCollider` height while keeping its base grounded to pass under `HighObstacle`.
- **Non-Overlapping Spawning (`CoinSwamp.cs`, `ObstacleSpawner.cs`):** Collectibles spawn cleanly across lanes (`lp`, `mp`, `rp`; score `25` wins); obstacles (`LowObstacle`, `HighObstacle`, `TallObstacle`) use `Physics.OverlapSphere` checks to prevent overlaps.
- **Audio, Pause & Transitions (`SoundManager.cs`, `SoundToggleButton.cs`, `PauseMenu.cs`, `CameraShake.cs`, `SceneTransition.cs`):** Persistent audio with mute button, `Esc` / UI pause menu, camera shake on impact, and async scene fade transitions.
- **Responsive Mobile & WebGL Input (`MobileActionButton.cs`, `Assets/WebGLTemplates/Responsive/`):** Side-grass touch regions with touch/mouse deduplication and full-viewport responsive WebGL template.

## Directory Layout

- `Assets/Scenes/` — `Menu.unity`, `1.unity`, `win.unity`, `gameover.unity`
- `Assets/Script/` — C# gameplay, spawning, audio, UI, camera shake & scene transition scripts
- `Assets/prefab/` — `Coin`, obstacle prefabs, and scenery
- `Assets/Resources/` — Sound clips (`Audio/`) and glass UI sprites (`UI/`)
- `Assets/WebGLTemplates/Responsive/` — Responsive WebGL HTML/CSS template
- `Tests~/` — Isolated .NET verification harness (tilde `~` suffix keeps Unity from importing it) compiling all scripts with C# 7.3 + warnings-as-errors and verifying `.meta` asset integrity
- `ProjectSettings/` & `Packages/` — Unity `2018.4.36f1` configuration

## Opening in Unity

1. Open **Unity Hub** / **Unity 2018.4.36f1** and add the repository folder.
2. Open `Assets/Scenes/Menu.unity` (scenes are registered in `ProjectSettings/EditorBuildSettings.asset`).
3. WebGL template `PROJECT:Responsive` is preconfigured in `ProjectSettings/ProjectSettings.asset`.
