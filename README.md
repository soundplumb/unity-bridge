# SoundPlumb Runtime Coverage Bridge (`dev.soundplumb.unity-bridge`)

This small MIT-licensed package for Unity 2022.3 and newer records every sound event that plays during testing into a local JSONL file. When you pass that file to `soundplumb scan --runtime-coverage <jsonl>`, the scanner keeps every event heard in playtests out of your unused list.

- It has no dependency on FMOD assemblies or DLL files.
- The code runs only inside the Editor or in development builds (`DEVELOPMENT_BUILD || UNITY_EDITOR`), so release builds compile it out with no runtime cost.
- Every valid identifier is formatted as `{xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx}` to match the command line scanner.

## Install

### OpenUPM

```sh
openupm add dev.soundplumb.unity-bridge
```

### UPM Git URL

```text
https://github.com/soundplumb/unity-bridge.git
```

## Usage

### Manual API

```csharp
using SoundPlumb.UnityBridge;

// Accepts either an FMOD event GUID or an event:/ path.
SoundPlumbCoverage.LogEvent("{5f3af1e9-e316-4ba3-99cd-9871d7d4f4a9}");
SoundPlumbCoverage.LogEvent("event:/Shooting Gallery/Planet 3");
```

### Optional Scripting Define (`FMOD_UNITY_BRIDGE`)

To keep this package completely separate from FMOD code, wrap your own logging call in a small helper guarded by the `FMOD_UNITY_BRIDGE` symbol:

```csharp
#if FMOD_UNITY_BRIDGE
SoundPlumb.UnityBridge.SoundPlumbCoverage.LogEvent(eventRef.Guid.ToString());
#endif
```

During development builds and Editor play sessions, events are written to `Application.persistentDataPath/soundplumb_coverage.jsonl`. You can assign `SoundPlumbCoverage.OutputPath` before logging starts if you prefer to save the file somewhere else.

### Merge into a Scan

```sh
soundplumb scan --repo . --runtime-coverage soundplumb_coverage.jsonl
```

## Legal Notice

SoundPlumb is an unofficial third-party tool and is not affiliated with, endorsed by, or sponsored by Firelight Technologies Pty Ltd or Unity Technologies. FMOD and FMOD Studio are trademarks of Firelight Technologies Pty Ltd. Unity is a trademark or registered trademark of Unity Technologies.
