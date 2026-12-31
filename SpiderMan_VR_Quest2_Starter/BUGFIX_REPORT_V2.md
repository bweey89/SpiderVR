# Spider-Man VR Quest 2 – Feature Fix Update

Project target: Unity 2022.3.62f1. This update addresses the five missing features listed in the supplied bug report.

## Implemented in source / generated-scene builder

1. **Suit selection** – Added `VRSuitSelector`. The left controller Y/secondary button cycles through unlocked suits. Classic and Brand New Day use distinct generated placeholder materials; Symbiote is selectable after the campaign unlock. Suit art is still placeholder material until actual suit meshes/textures are assigned.
2. **Symbiote ability** – Added `SymbioteVRAbility`. After the story unlock, clicking the left thumbstick triggers an area tendril burst, applies impulse to nearby rigidbodies and damages boss combatants. It has a cooldown. This is a prototype ability, not a finished animation/VFX package.
3. **World activities** – Added a city runtime spawner that places eight XP collectibles, an emergency supply-drop side mission marker, and a civilian rescue marker with a visible placeholder civilian. Entering the activity marker awards XP; the rescue increments the rescue registry. These are prototype proximity interactions.
4. **Zero-health behavior** – Added `PlayerDefeatHandler`. At zero health, player movement is disabled, a defeat message is displayed, and the player respawns at the configured checkpoint with full health after a short delay.
5. **Boss Arena access** – Added a red Boss Arena beacon in CityPrototype. Press the right controller Y/secondary button while close to it to load the BossArena scene.

## Controller controls

- Left controller Y / secondary button: cycle unlocked suits.
- Left thumbstick click: Symbiote tendril burst (only after unlock).
- Right controller Y / secondary button: interact with story beacon, mission objectives, nearby dialogue, or Boss Arena gate.

## Required Unity steps

1. Open the project in Unity 2022.3.62f1.
2. Run **Spider VR > Build Starter Scenes**. This regenerates CityPrototype, BossArena and MainMenu and creates the Boss Arena gate and activity spawns through the updated scene builder.
3. Confirm Android Build Support, SDK/NDK and OpenJDK are installed, and configure OpenXR/Quest as described in `UNITY_SETUP_QUEST2.md`.
4. Build and test on a Quest 2. Check the Unity Console for compile/runtime errors.

## Verification limits

No Unity Editor, Android toolchain or Quest headset is available in this environment. The project has not been compiled by Unity, an APK has not been produced, and headset input, scene transitions, trigger interactions and respawn have not been runtime-tested. This report describes source changes, not a verified working APK. Placeholder suit visuals and prototype rescue/side-mission interactions remain intentionally simple.
