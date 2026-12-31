# SpiderVR character assets

## Licensed base models

Recommended starting asset: **Quaternius — Universal Base Characters**
- Source: https://quaternius.itch.io/universal-base-characters
- Formats: FBX and glTF (the standard download includes the game-ready models)
- Rig: Unity-compatible Humanoid rig
- License stated on the asset page: CC0 1.0 Universal
- The creator states personal, educational, and commercial use is permitted.

Keep a copy of the downloaded archive and its license/source page with the project. Do not remove creator/license information from the project documentation.

## Install

1. Download the Standard ZIP from the creator's page.
2. Extract the FBX character files and their required textures.
3. Copy them into `Assets/Models/Characters/` (create the folder if needed).
4. In Unity, select each FBX and check **Rig > Animation Type: Humanoid** and **Avatar Definition: Create From This Model**. Apply and confirm the Avatar is valid.
5. Use **Spider VR > Characters > Reimport Humanoid Models** to apply the project's importer defaults.

## Important

The source archive is not bundled in this repository yet. The GitHub text-file integration cannot upload binary FBX/texture archives. Add the downloaded files through Unity or upload the ZIP in the ChatGPT conversation so it can be processed. The current procedural characters remain fallbacks until imported models are assigned to the generated player/NPC/boss prefabs.

The Quaternius pack supplies general humanoid base bodies, not Spider-Man or named Marvel villain likenesses. Create original spider-themed suits and villain designs on top of these bases, or use separately licensed character assets. Do not import ripped models from commercial games or TV shows.
