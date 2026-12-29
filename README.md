# Hideout UI Revamp

Replaces the hideout module carousel with a vertical list and category tabs.

This build is for SPT 5.0.

## Build

The project restores SPT 5.0 packages from NuGet. By default it deploys to `D:\SPT_5.0`. Override that path with `/p:SPTPath=...` if your install lives elsewhere.

```
dotnet build hideoutuirevamp.csproj -c Release
```

The built DLL is copied to `BepInEx/plugins`.
