# Allow Tool (1.7 Unofficial Port)

Unofficial RimWorld 1.7 stopgap port of **Allow Tool**, originally created by **UnlimitedHugs**.

All credit for Allow Tool goes to UnlimitedHugs. This fork only exists to keep the mod working on RimWorld 1.7 until UnlimitedHugs publishes an official update:

- Original GitHub: https://github.com/UnlimitedHugs/RimworldAllowTool
- Original Steam Workshop: https://steamcommunity.com/sharedfiles/filedetails/?id=761421485
- Original Ludeon Forum: https://ludeon.com/forums/index.php?topic=17218.0

## What changed in this port

- Targets RimWorld **1.7** only (`.NET 10` / `net10.0`).
- Removed `HugsLib` and replaced it with vanilla `Verse.Mod`, `ModSettings`, `GameComponent`, `MapComponent`, and standalone **Harmony** (`brrainz.harmony`).
- Changed `<packageId>` to `ruarfff.AllowTool` and marked `UnlimitedHugs.AllowTool` as incompatible so both cannot be active at the same time.
- HugsLib-saved Allow Tool settings are not migrated; settings start at defaults in RimWorld's native mod settings file.

## Requirements

- RimWorld 1.7
- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077) (`brrainz.harmony`), loaded before Allow Tool

## Building from source

Requires the **.NET 10 SDK** and local copies of RimWorld 1.7 (`Assembly-CSharp.dll`, `UnityStubs.dll`, `Waylith.dll`, `Waylith.UnityCompat.dll`) and `0Harmony.dll`.

By default, `AllowTool.csproj` points to the standard macOS Steam paths. Override `RimWorldManagedDir` and `HarmonyDllPath` for Windows, Linux, or custom install locations:

```sh
dotnet build AllowTool.csproj -c Release \
  -p:RimWorldManagedDir="/path/to/RimWorld/managed-dir" \
  -p:HarmonyDllPath="/path/to/0Harmony.dll"
```

The build writes `Mods/AllowTool/v1.7/Assemblies/AllowTool.dll` without copying RimWorld or Harmony DLLs.

## Local install

Copy or symlink `Mods/AllowTool` into RimWorld's `Mods/` directory (on macOS RimWorld 1.7: `RimWorld.app/Mods/AllowTool`), then enable **Harmony** and **Allow Tool (1.7 Unofficial)** in the in-game Mods menu.

## License

UnlimitedHugs released the original mod into the public domain (see `license.txt`). This port remains in the public domain under the same terms.
