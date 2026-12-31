# Spider-Man VR Quest 2 – Repair Changelog

Target: Unity 2022.3.62f1 LTS, Meta Quest 2 (Android APK).

## Changes made in this repair pass

### Suits
- Reworked `VRSuitSelector` to re-collect first-person arm renderers after `FirstPersonArmsBuilder` runs (delayed coroutine).
- Distinct materials for Classic, Brand New Day, and Symbiote so equipping a suit visibly changes arm colors.
- HUD TextMesh under the camera shows current suit and unlock state.
- Left controller Y / secondary button cycles only unlocked suits (wired in `Quest2NativeXRDriver`).
- Listens to `PlayerProgression.OnProgressChanged` so newly unlocked suits appear without restart.

### Symbiote
- `SymbioteVRAbility` fires on left thumbstick click when `symbioteUnlocked` is true (after Venom chapter).
- Area tendril burst: damages `BossCombatant`, applies impulse to rigidbodies, cooldown status on HUD.
- Procedural expanding sphere VFX (`SymbioteBurstPulse`) for a visible effect without external particle assets.

### Missions / city activities
- `CityActivitySpawner` places 8 XP collectibles, 2 civilian rescues, and 2 side-mission markers at runtime.
- `CityActivityTrigger` and `Collectible` accept Player tag **or** CharacterController / XR driver in parent hierarchy (more reliable with CharacterController).
- Rescues call `CityRescueRegistry.RegisterRescue()` and progress is saved.

### Health / death
- `PlayerDefeatHandler` disables locomotion, shows a world-space defeat TextMesh in front of the HMD, then respawns at checkpoint with full health after a short delay.
- Wired in both CityPrototype and BossArena scene builders.

### Boss Arena access
- Red Boss Arena beacon is created in `PrototypeBossFightUI.Start` with `BossArenaPortal`.
- Right controller Y near the beacon loads `BossArena` (via `TryPrimaryInteraction`).
- **Exit portal** added in `BuildBossArena`: green “EXIT TO CITY” cylinder that loads `CityPrototype`.
- Interaction search finds any nearby `BossArenaPortal` (enter or exit).

### Scene builder
- `BuildBossArena` now adds progression, suit selector, symbiote ability, checkpointed defeat handler, first-person arms, and the exit portal.

## Required Unity steps (must run in the Editor)

1. Open the project in **Unity 2022.3.62f1**.
2. Install Android Build Support, OpenJDK, SDK/NDK via Hub if needed.
3. Menu **Spider VR > Build Starter Scenes** (generates MainMenu, CityPrototype, BossArena and registers them in Build Settings).
4. Menu **Spider VR > Configure Quest 2 (Android)** (sets Android, IL2CPP, ARM64, OpenXR, Meta Quest feature, Touch profile).
5. Project Settings → XR Plug-in Management → Android: confirm OpenXR + Meta Quest Support + Oculus Touch Controller Profile.
6. Build with **Spider VR > Build Quest 2 APK** or File → Build Settings → Android.

## Remaining limitations (honest)

- **No Unity Editor in this environment**: scripts and the scene-builder were not compiled here; no APK was produced or device-tested.
- Suit “art” is still colored placeholder arm materials, not full suit meshes/textures.
- Symbiote VFX is procedural spheres, not authored particle systems or animations.
- City is procedural greybox (`PlayableCityEnvironment`), not final art.
- Most `ProjectSettings` assets are not shipped in the ZIP; Unity regenerates defaults on first open. Always run the two Spider VR menu items after import.
- OnGUI overlays are fallback for Editor/desktop; headset uses TextMesh HUD labels.

## Controller map (Quest 2)

| Input | Action |
|-------|--------|
| Left stick | Move |
| Right stick | Snap turn / aerial trick (click) |
| Triggers | Web shot |
| Grip | Web tether / prop grab |
| Primary (A/X) | Punch |
| Left Y (secondary) | Cycle unlocked suits |
| Left stick click | Symbiote tendril burst (when unlocked) |
| Right Y (secondary) | Interact (story beacon, objectives, Boss Arena enter/exit, dialogue) |

## Files touched

- `Assets/Scripts/VRFeatureRuntime.cs` (rewritten feature suite)
- `Assets/Scripts/Collectible.cs` (robust player detection)
- `Assets/Scripts/PrototypeBossFightUI.cs` (portal search for enter/exit)
- `Assets/Editor/SpiderVRSceneBuilder.cs` (BossArena exit + components)
- `CHANGELOG_REPAIR.md` (this file)
