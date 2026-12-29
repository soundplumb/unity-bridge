# SoundPlumb Runtime Coverage Bridge (`dev.soundplumb.unity-bridge`)

This small MIT-licensed package for Unity 2022.3 and newer logs every audio event played during Editor sessions or development builds into a local JSONL file. Pass that file to `soundplumb scan --runtime-coverage <jsonl>` so events heard during playtests never show up on your unused list.

- Zero dependency on FMOD assemblies or DLL files.
- Compiled only under `DEVELOPMENT_BUILD || UNITY_EDITOR`, so release builds pay zero runtime cost.
- Formats valid identifiers as `{xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx}` to match the CLI scanner.

## Install

### UPM Git URL

Add this URL in Unity Package Manager (`Add package from git URL...`):

```text
https://github.com/soundplumb/unity-bridge.git
```

### Offline Tarball / Archive

For air-gapped studio workstations, download the release archive from [soundplumb/unity-bridge](https://github.com/soundplumb/unity-bridge) and install it via `Add package from tarball...` or `Add package from disk...`.

## Usage

### Manual API

```csharp
using SoundPlumb.UnityBridge;

// Accepts either an FMOD event GUID or an event:/ path.
SoundPlumbCoverage.LogEvent("{5f3af1e9-e316-4ba3-99cd-9871d7d4f4a9}");
SoundPlumbCoverage.LogEvent("event:/Shooting Gallery/Planet 3");
```

### Optional Scripting Define (`FMOD_UNITY_BRIDGE`)

To keep this package decoupled from FMOD code, guard your call with `FMOD_UNITY_BRIDGE`:

```csharp
#if FMOD_UNITY_BRIDGE
SoundPlumb.UnityBridge.SoundPlumbCoverage.LogEvent(eventRef.Guid.ToString());
#endif
```

Events append to `Application.persistentDataPath/soundplumb_coverage.jsonl` by default. Set `SoundPlumbCoverage.OutputPath` before logging starts if you prefer another location.

### Merge into a Scan

```sh
soundplumb scan --repo . --runtime-coverage soundplumb_coverage.jsonl
```

## Legal Notice

SoundPlumb is an unofficial third-party tool and is not affiliated with, endorsed by, or sponsored by Firelight Technologies Pty Ltd or Unity Technologies. FMOD and FMOD Studio are trademarks of Firelight Technologies Pty Ltd. Unity is a trademark or registered trademark of Unity Technologies.
