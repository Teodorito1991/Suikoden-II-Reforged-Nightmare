# Building the source

Players can use the [Windows installer](docs/WINDOWS-SETUP.md). The 10.0 build uses the [Dunan Ascension profile](CONFIGURATION.md). Original game files, generated interop and S2Tower must stay outside Git.

The C# plugin targets **net6.0**, using BepInEx 6 IL2CPP and Harmony. Retained managed
tests target **net9.0**. The verified SDK was **9.0.320**; install .NET9 SDK from
Microsoft. global.json permits later9 feature bands, not exact binary reproduction.

Use your own supported game and tested loader. Run once to generate interop locally,
then close. No proprietary reference is provided in this repository.

| Local folder | Required references |
|---|---|
| GAME/BepInEx/core |BepInEx.Core.dll, BepInEx.Unity.IL2CPP.dll, 0Harmony.dll, Il2CppInterop.Runtime.dll|
| GAME/BepInEx/interop |GSD2.dll, GSDShare.dll, FrameWork.dll, ShareUI.dll, Il2Cppmscorlib.dll|
| GAME/BepInEx/interop |UnityEngine.CoreModule.dll, UnityEngine.IMGUIModule.dll, UnityEngine.TextRenderingModule.dll, UnityEngine.UI.dll, UnityEngine.ScreenCaptureModule.dll|
| GAME/BepInEx/interop |Unity.Addressables.dll, Unity.ResourceManager.dll, Unity.InputSystem.dll|

Supported native/metadata hashes are in INSTALL.md and Plugin.SupportedBuild.
Generated interop, metadata, raw assets and native binaries must remain local.

```powershell
./build.ps1 -GamePath 'D:\SteamLibrary\steamapps\common\Suikoden I and II HD Remaster'
```

Or separately:

```powershell
dotnet build src/NightmareRebalance/NightmareRebalance.csproj -c Release '-p:GamePath=D:\SteamLibrary\steamapps\common\Suikoden I and II HD Remaster' -p:DebugType=none
dotnet run --project tests/NightmareRebalance.Tests.csproj -c Release
```

This helper compiles/runs managed tests only. It does not install, launch the game,
load saves or execute native acceptance. Archived arena inputs compile into managed
tests only, not the plugin. No custom arena UI/runtime is reintroduced.

Main contains v1.15 development source. `beta/v1.12.2` is the clean older candidate
snapshot. Original development branches/history remain independently preserved,
not imported into the publication repository. Source provenance is recorded in
publication/source-provenance.json.

**A rebuild is a new binary.** SDK and Git informational metadata can change its
hash. Original accepted/native-tested DLLs remain preserved unchanged. Public review
copies remove only a personal CodeView PDB path, with new hashes and no inherited
exact-hash acceptance; see publication/binary-privacy-audit.json. Never
replace one with a rebuild and retain its acceptance label. Public CI runs managed
tests and hygiene; it neither downloads game files nor certifies gameplay. Native
fixtures require locally owned inputs and must not run on a loaded player save.

The public helper passes DebugType=none for future plugin builds to avoid embedding
personal PDB paths. Private debugging builds may use symbols, but must be audited
before distribution. This helper was not used to rebuild either review payload.

The v1.14 resource bridge probe is NOT a player option. It requires both existing
self-test settings, explicit batch/test/bridge flags and the independent-copy
marker, plus the private isolation harness for save-root protection. Do not run
it in the installed game or infer safety from copying the executable alone.
It adds no JSON setting or live launcher. See docs/WAR-BRIDGE-V114.md for scope.

The separate v1.15 `--reforged-war-lifecycle-probe` uses the same isolated-copy,
self-test and normal-exit prerequisites. It is not a gameplay launch command.
Run it separately from production/bridge probes under the private root guard;
never on a loaded campaign. No new configuration option enables a skirmish.
See docs/WAR-RESOURCES-V115.md for actual coroutine scope and unproven lifetimes.


## v1.16 development note

v1.16 additionally requires local generated interop references UnityEngine.UIModule.dll, Unity.TextMeshPro.dll, DOTween.dll, DOTweenPro.dll and DOTweenPro.Scripts.dll from the verified BepInEx/interop directory. They are not redistributed. The explicit --reforged-war-ui-probe requires graphics-enabled unloaded batch mode plus existing self-test/exit guards and an independent protected runtime. Do not use -nographics for the UI factory. Never run against active campaign state. See docs/WAR-UI-V116.md.


## v1.17 development note

The v1.17 --reforged-skirmish-session-probe uses the same local interop dependencies and protected graphics-enabled unloaded runtime as v1.16. Both self-test options, private isolation marker and explicit test-exit arguments are required. It is not a player launch switch; active MapChapter/WarChapter contexts remain rejected.


## v1.18 development note

v1.18 uses the existing game/interop references. --reforged-field-observer with --reforged-private-startup-smoke and a private marker enables PASSIVE diagnostics only when both self-test switches are OFF. Existing startup isolation cannot load a campaign; this command does not create a field or authorize mutation.


## v1.19 development note

v1.19 reuses existing UI/interoperability references. The existing --reforged-guild-render-smoke needs graphics and non-batch preview mode, isolated runtime and developer preview opt-in; it draws presentation fixtures only. Keep all native-war self-tests OFF for this milestone. No new runtime dependency or configuration setting.


## v1.20 development note

v1.20 adds no external references. Existing production-audit path includes disposable original-engine boss selectors/targets and damage helpers. Use independent protected runtime, combat self-test on and native-war self-tests OFF. No boss story callbacks or rendered battles are invoked.

## v1.49 configuration-only staging

Run `tools/test-full-content.ps1` alongside the retained managed and Fresh Campaign
checks. Generate optional configuration with `tools/prepare-full-content.ps1` into
an empty directory. This does not build/install a DLL or touch saves. Native checks
require a privately owned game runtime; no game/interop assets are in this repository.

## Homecoming configuration verification

Run `./tools/test-homecoming.ps1` with PowerShell 7 alongside the retained profile
checks. `./tools/prepare-homecoming.ps1 -OutputDirectory '<new empty directory>'`
produces separate proposed settings only; it does not install a DLL or download
S2Tower. Building Reforged does not build the external dungeon dependency.
