# Playable VR city setup — Quest 2

## What this update provides
`PlayableCityEnvironment.cs` generates an original city district with:
- A street grid, asphalt roads, sidewalks and lane markings.
- Mixed-height glass, brick and concrete buildings.
- Basic facade window meshes.
- Rooftop utility structures and water tanks.
- Street trees and lamps.
- Building colliders and a `WebAnchor` layer assignment.
- A player spawn marker position.
`PlayerFallRecovery.cs` resets the XR rig to a checkpoint after a fall.

This is a playable **greybox/procedural prototype environment**. It is not final photorealistic art,
and it has not been compiled or run in Unity in this chat.

## Unity scene wiring
1. Create an empty GameObject named `CityGenerator`.
2. Add `PlayableCityEnvironment`.
3. Create materials for Asphalt, Sidewalk, Glass, Brick, Concrete, Windows, Road Marking and Props.
   Use URP Lit materials; keep material count low and reuse materials.
4. Assign the materials in the component.
5. Add a Unity layer named `WebAnchor`; the generator assigns buildings to it.
6. Set blocksX=6, blocksZ=7, blockSize=42, roadWidth=13 for a first district.
7. Use the component context menu **Generate Playable City**.
8. Add an XR Origin (Action-based) with tracked camera and left/right controllers.
9. Add a Rigidbody to the rig root, freeze unwanted rotation, and configure the locomotion provider.
10. Put a checkpoint Transform at the safe spawn point and add `PlayerFallRecovery` to the rig.
11. Assign rigRoot, head and checkpoint. Keep the XR Origin's floor/height settings consistent.
12. Assign building layer `WebAnchor` to the web controller's `webAnchorMask`.
13. Add a directional sun, skybox, fog and baked lighting. Avoid many realtime shadow lights on Quest 2.

## Important web-swing integration
The existing web script raycasts from controller forward. Assign left/right controller transforms,
trigger actions and grip actions. Buildings need colliders and must be included in the web anchor mask.
For a polished feel, tune attach distance, release boost, damping and swing assist on-device.

## Quest 2 performance pass
- Start with one district; do not generate a whole city at maximum detail immediately.
- Use baked lighting and one main directional light.
- Use URP, GPU instancing, shared materials, occlusion culling and LOD groups.
- Replace detailed facade geometry with texture atlases or shader windows at distance.
- Add simplified collision meshes; do not use complex mesh colliders on every building.
- Keep NPCs, traffic and dynamic rigidbodies limited.
- Profile frame timing on Quest 2; reduce geometry and effects until the target refresh rate is stable.

## What is still not included
The generator makes greybox buildings and simple props. It does not provide finished custom city art,
animated pedestrians, moving traffic, final textures, authored interiors, polished web VFX, full NPC AI,
or a built Android APK. Those remain production tasks.
