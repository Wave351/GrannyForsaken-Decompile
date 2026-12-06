# Granny Forsaken — Decompile

A Unity project of **Granny Forsaken 1.6.5** by RavexStoner, rebuilt from the shipped game. See the [game page on Game Jolt](https://gamejolt.com/games/grannyforsaken/1090362).

The released game was compiled with IL2CPP, so its C# scripts weren't in the files. They were rebuilt by hand from Ghidra pseudocode of `GameAssembly.dll` and the Il2CppDumper metadata, using the assets AssetRipper exported. All 124 game scripts are back as C#: 114 were ported from the pseudocode, and the rest are empty in the original. The project compiles with 0 errors and builds as a playable Windows game.

> This is an unofficial fan project for study and preservation. It isn't affiliated with RavexStoner or the Granny developers. All game content belongs to its owners.

## Just want to play it?

Download `GrannyForsakenDecompile-v1.0.0-Windows.zip` from the [latest release](../../releases/latest), unzip it, and run `Granny Forsaken.exe`.

## What's in this repo

| Path | Contents |
| --- | --- |
| `Assets/1_Scenes` | `Warning`, `Menu`, `Scene` (the house), `Lost` and `EndScene`, with their lightmaps |
| `Assets/Scripts/Assembly-CSharp` | The game scripts, restored to C# |
| `Assets/Scripts/Restoration` | Not from the original: `BakedLightmapData` (puts the baked lighting back, see below) and `SmokeTest` (headless test run) |
| `Assets/Shader`, `Assets/Resources` | Shaders, including the ones rebuilt from the shipped bytecode |
| `Assets/Editor` | Build script and the baked-lighting tool |
| `Restoration/Lighting` | Lightmap assignments read from the shipped scenes |
| `ProjectSettings`, `Packages` | Unity settings and package list |

Everything is in git, including textures, meshes, audio and sprites, so a clone opens as a complete project.

## Setup

1. Install **Unity 6000.5.5f1** exactly. Use Unity Hub → Installs → Install Editor → Archive if it isn't listed. (The original game used Unity 6000.3.20f1; this project was upgraded.)
2. Clone this repo, or download it as a zip.
3. Open the folder in Unity 6000.5.5f1. The first import takes a while.
4. Open `Assets/1_Scenes/Warning.unity` (or `Menu.unity`) and press Play.

Don't copy in your own AssetRipper export. A fresh export gives the files different GUIDs, so scenes and materials can't find them.

## Building

```
Unity.exe -batchmode -quit -projectPath <this folder> -executeMethod BuildGame.Windows -logFile build.log
```

Add `-devbuild` for a development build with line numbers in stack traces. The game is built to `../../Build/Granny Forsaken.exe`, using the Mono backend and the original game's icon.

To test a build without a window: `"Granny Forsaken.exe" -batchmode -nographics -smoketest -logFile smoke.log`. It plays Warning → Menu → Scene and reports any exceptions.

## Differences from the original

- **Mono instead of IL2CPP.** Gameplay should be the same.
- **Shaders.** AssetRipper only exports placeholder shaders. The TextMesh Pro, Post Processing and ProBuilder shaders were replaced with Unity's own source. Shaders with no source available (the PSX shaders, the VHS effect, and the radial/transparency/clear blits) were rebuilt from the game's compiled DX11 bytecode and checked against it. Several compile byte-identical; the rest differ only in register allocation and constant layout.
- **Baked lighting.** AssetRipper can't rebuild a scene's lighting data, so the link between objects and their lightmaps was lost. It was read back from the shipped scenes and is applied at load by `BakedLightmapData`. To reapply it after editing a scene, run `-executeMethod RestoreBakedLighting.Apply`. Rebaking in the editor would replace the original lighting.
- **Colour space.** The project is set to Linear like the original. AssetRipper had exported it as Gamma, which made the house almost black.
- **Window.** The game window can be resized.

## Status

The game runs from the warning screen through the menu into the house, and Granny patrols. Large parts of the game haven't been played through end to end yet, so expect bugs. Bug reports in the Issues tab are welcome.

## Related decompiles

- [Granny: Chapter Two](https://github.com/Wave351/GrannyChapterTwo-Decompile)
- [Granny: Recaptured](https://github.com/Wave351/GrannyRecaptured-Decompile)
- [Granny 2 Enhanced](https://github.com/Wave351/Granny2Enhanced-Decompile)
- [Granny 3 Evolved](https://github.com/Wave351/Granny3Evolved-Decompile)
- [Granny: Legacy](https://github.com/Wave351/GrannyLegacy-Decompile)
