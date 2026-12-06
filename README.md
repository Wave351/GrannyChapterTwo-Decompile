# Granny: Chapter Two — Decompile

A Unity project of **Granny: Chapter Two** by DVloper, rebuilt from the shipped Steam game. See the [Steam store page](https://store.steampowered.com/app/1205040/).

The released game was compiled with IL2CPP, so its C# scripts weren't in the files. They were rebuilt from Ghidra pseudocode of `GameAssembly.dll` and the Il2CppDumper metadata, using the assets AssetRipper exported. Chapter Two shares a lot of code with Granny 1.2, so classes that match were carried over after checking every string, constant and call against the pseudocode; the rest were ported from scratch. 466 classes have a `.Ported.cs` file. The project compiles with 0 errors and builds as a playable Windows game.

> This is an unofficial fan project for study and preservation. It isn't affiliated with DVloper. All game content belongs to its owners. Please buy the game on Steam.

## Just want to play it?

Download `GrannyChapterTwoDecompile-v1.0.0-Windows.zip` from the [latest release](../../releases/latest), unzip it, and run `Granny Chapter Two Decompiled.exe`.

**You need to own Granny: Chapter Two and have it installed through Steam.** The build checks your Steam libraries for it on startup and closes with a message if it isn't installed.

## What's in this repo

| Path | Contents |
| --- | --- |
| `Assets/1_Scenes` | `SplashScreen`, `IntroScene`, `Menu`, `Scene` (the house) and `EndScene`, with their Bakery lightmaps |
| `Assets/Scripts/Assembly-CSharp` | Game scripts. `Foo.cs` keeps the original serialized fields and GUID; `Foo.Ported.cs` holds the restored logic as a `partial` class |
| `Assets/Scripts/Assembly-CSharp/BakeryRuntimeRestore.cs` | Not from the original: puts the Bakery lightmaps and light volumes back at runtime (see below) |
| `Assets/Scripts/Restoration` | Not from the original: `SteamInstallGate`, the Steam ownership check |
| `Assets/Plugins` | `Assembly-CSharp-firstpass` (Steamworks.NET and Standard Assets) and the native Steam libraries |
| `Assets/Scripts/Assembly-CSharp/com/ootii` | The ootii Bone Controller runtime (Granny's and Grandpa's head tracking) |
| `Assets/BakeryVolumes` | Bakery light volumes, rebuilt from the original game data |
| `Assets/Editor` | Build script and the Bakery volume tool |
| `ProjectSettings`, `Packages` | Unity settings and package list |

Everything is in git, including textures, meshes, audio and sprites, so a clone opens as a complete project.

## Setup

1. Install **Unity 6000.5.5f1** exactly. Use Unity Hub → Installs → Install Editor → Archive if it isn't listed. (The original game used Unity 6000.0.68f1; this project was upgraded.)
2. Clone this repo, or download it as a zip.
3. Open the folder in Unity 6000.5.5f1. The first import takes a while.
4. Open `Assets/1_Scenes/Menu.unity` and press Play.

The Steam check is skipped in the editor. Don't copy in your own AssetRipper export. A fresh export gives the files different GUIDs, so scenes and materials can't find them.

## Building

```
Unity.exe -batchmode -quit -projectPath <this folder> -executeMethod CodexBuild.BuildWindows -logFile build.log
```

The game is built to `../../Build/Granny Chapter Two Decompiled.exe`, using the Mono backend and the original game's icon. The build script also turns static batching off, sets HDR lightmap encoding, and writes `steam_appid.txt` next to the exe.

## Differences from the original

- **Mono instead of IL2CPP.** Gameplay should be the same.
- **Shaders.** AssetRipper only exports placeholder shaders. `FX/Water`, the vertex-colour shaders and the post-processing shaders were replaced with source versions. Bakery's own `Bakery/Standard` shader isn't in the build, so it was rewritten as a Standard surface shader; its light-volume maths was taken from the original's compiled bytecode.
- **Baked lighting.** AssetRipper can't rebuild a scene's lighting data, and Bakery's runtime came through as an empty stub. `BakeryRuntimeRestore` reapplies every lightmap and light volume on scene load. The menu was compared pixel by pixel with the original, and walls and characters match within about 1%.
- **Reflections.** The scenes use no environment reflection, like the original. Unity 6 would otherwise generate one and give every surface a grey-blue tint.
- **Sprites.** AssetRipper lost the transparent padding on 126 UI sprites, which stretched them. They were restored from the original data.
- **Third-party code** (Steamworks.NET, Post Processing v1, SimpleJSON, QuickOutline) comes from its upstream sources; licences are next to each. The ootii Bone Controller runtime was ported from the pseudocode. Its editor, debug-drawing and demo-only parts are left empty, because the game doesn't use them.

## Status

Every game script has been ported back to C#. Large parts of the game haven't been played through end to end yet, so expect bugs. Bug reports in the Issues tab are welcome.

## Related decompiles

- [Granny Forsaken](https://github.com/Wave351/GrannyForsaken-Decompile)
- [Granny: Recaptured](https://github.com/Wave351/GrannyRecaptured-Decompile)
- [Granny 2 Enhanced](https://github.com/Wave351/Granny2Enhanced-Decompile)
- [Granny 3 Evolved](https://github.com/Wave351/Granny3Evolved-Decompile)
- [Granny: Legacy](https://github.com/Wave351/GrannyLegacy-Decompile)
