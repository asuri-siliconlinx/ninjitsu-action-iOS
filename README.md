# Ninja World (Unity 6)

Open-world third-person ninja combat game for iPhone (landscape), built with Unity 6.3 LTS (6000.3.30f1) + URP.

## Layout
- `Assets/Scripts` – runtime gameplay (player, ninja AI, waves, camera, touch HUD, FX, demo bot).
- `Assets/Editor/NinjaBuilder.cs` – generates the whole scene (`Assets/Scenes/Main.unity`): terrain, foliage, water, village, lighting, characters, prefabs. Menu: **Ninja > Build Scene**.
- `Assets/Shaders/Water.shader` – mobile water shader.
- `Assets/ThirdParty` – CC0 assets (see CREDITS.md).

## Build for iPhone
1. Open the project in Unity 6000.3.30f1 with iOS Build Support.
2. Optional: **Ninja > Build Scene** to regenerate the scene.
3. File > Build Profiles > iOS > Build, or from a terminal:
   `Unity -batchmode -quit -projectPath . -buildTarget iOS -executeMethod NinjaBuilder.BuildIOSDevice`
   (exports the Xcode project to `Builds/iOS`).
4. Open `Builds/iOS/Unity-iPhone.xcodeproj`, choose your Team under Signing & Capabilities, and run on your phone.

## Controls
Left thumb: floating joystick. Drag right side: camera. SLASH (3-hit combo, auto-aims), SPIN (360°, 4 s cooldown), ROLL (invulnerable dodge), JUMP.
Editor: WASD + J/K/L/Space.

## Simulator scripts
- `./build_sim.sh` – regenerates the scene, exports `Builds/iOS-Sim` and builds it with xcodebuild.
- `./run_sim.sh` – installs on the booted simulator (or `SIM=<udid>`), launches with `NINJA_DEMO=1` (a bot plays) and saves screenshots to `~/shots`.
