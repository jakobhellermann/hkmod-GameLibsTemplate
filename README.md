# hkmod-GameLibsTemplate

A template Hollow Knight mod based on [silksong-modding/Silksong.Modding.Templates](https://github.com/silksong-modding/Silksong.Modding.Templates) making using of the
[`HollowKnight.GameLibs`](https://www.nuget.org/packages/HollowKnight.GameLibs) nuget package.

## Using this template

If you use this template, you need to rename a couple of things to your mod name
- `GameLibsTemplateMod.cs` and `.csproj`, and the c# namespace
- The `<AssemblyTitle>` in `Directory.Build.props`

## Game Versions

The `main` branch of the repo supports building `1.5.12620` and `1.5.78` in parallel.
This works by declaring `hk1512620` and `hk1578` as supported `TargetFrameworks` in the [csproj](./GameLibsTemplate.csproj).

By default, `dotnet build` (and IDE builds) will use the default version specified in `Directory.Build.props`.
This can be overriden in the gitignored `HollowKnightPath.props`, of by passing `-f hk1578` in the cli.
Running `dotnet build -f ""` will build every supported game version.

The game/dotnet version are specified in [HollowKnight.TargetFramework.props](./HollowKnight.TargetFrameworks.props),
additional `#ifdef HK1512620` or `ifdef HK_1578_OR_OLDER` can be used to conditionally compile code that has to differ
between game versions.

Ideally, these version differences are abstracted into a unified API to prevent littering your code with `#ifdef`s.
[VersionInterop/UnityBackports.cs](./VersionInterop/UnityBackports.cs) contains some extension methods to allow using modern unity/dotnet APIs on older versions.

If you want to go further with version support, the [hk1221](https://github.com/jakobhellermann/hkmod-GameLibsTemplate/tree/hk1221) branch
additionally contains support for 1.2.2.1 (api 42), 1.3.1.5 and 1.4.3.2 (api74 speedrun community backports).

## `HollowKnightPath.props`

This project builds out of the box and in CI, by referencing `HollowKnight.GameLibs` from nuget.
By copying `HollowKnightPath.props.example` to `HollowKnightPath.props` and updating `GameBaseDir` to point to your game installation,
you get two feature:
1. `dotnet build` will automatically copy the mod into your game's `Mods/` folder
2. If you go to definition on declarations in `GameLibs`, you will see the method bodies from the game instead of the stripped versions from `GameLibs`

## Building

```sh
# Each of these commands builds the mod zip in `out/GameLibsTemplateMod-0.1.0-hk1578.zip`, and copies the built mod into the game if `HollowKnightPath.props` is set up properly
dotnet build # uses the default target specified in GameTemplate.csproj
dotnet build -f hk1512620
dotnet build -f hk1578
dotnet build -f "" # build every supported version

dotnet pack # builds the nuget package in bin/Release/ModName.0.1.0.nupkg
```
