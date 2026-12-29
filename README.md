# SoundPlumb Runtime Coverage Bridge (`dev.soundplumb.unity-bridge`)

This small MIT-licensed package for Unity 2022.3 and newer logs every audio event played during Editor sessions or development builds into a local JSONL file. Pass that file to `soundplumb scan --runtime-coverage <jsonl>` so events heard during playtests never show up on your unused list.

- Zero dependency on FMOD assemblies or DLL files.
- Calls are stripped automatically outside `DEVELOPMENT_BUILD || UNITY_EDITOR` via `[Conditional]`, so release builds pay zero runtime cost.
- Formats valid identifiers as `{xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx}` to match the CLI scanner.

Documentation: [https://soundplumb.mellowdata.net](https://soundplumb.mellowdata.net) · [Quickstart Docs](https://soundplumb.mellowdata.net/docs/) · [SoundPlumb CLI Releases](https://github.com/soundplumb/soundplumb).

## Install

### UPM Git URL

Add this URL in Unity Package Manager (`Add package from git URL...`):

```text
https://github.com/soundplumb/unity-bridge.git
```

### Offline Tarball / Archive

For air-gapped studio workstations, download the release archive from [soundplumb/unity-bridge](https://github.com/soundplumb/unity-bridge) and install it via `Add package from tarball...` or `Add package from disk...`.

### Custom `.asmdef` Projects

Unity auto-references this package inside the default `Assembly-CSharp` assembly. If your audio code lives in a custom Assembly Definition (for example `Game.Audio.asmdef`), open that `.asmdef` asset and add **`SoundPlumb.UnityBridge`** to **Assembly Definition References** to avoid `CS0246`.

## Usage

### Logging Events (Edit Mode & Play Mode)

```csharp
using SoundPlumb.UnityBridge;

// Accepts either an FMOD event GUID or an event:/ path.
SoundPlumbCoverage.LogEvent("{5f3af1e9-e316-4ba3-99cd-9871d7d4f4a9}");
SoundPlumbCoverage.LogEvent("event:/Shooting Gallery/Planet 3");
```

The default output path (`Application.persistentDataPath/soundplumb_coverage.jsonl`) is initialized on the Unity main thread in both cases. In Edit Mode, `[InitializeOnLoadMethod]` runs when scripts reload in the Unity Editor so Edit-Mode auditioning logs immediately. In Play Mode and development builds, `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` runs before scene load.

Set `SoundPlumbCoverage.OutputPath` from your own initialization code if you want to write to a custom or repo-local file path instead.

### Merge into a Scan

Pass the exact file written to `Application.persistentDataPath` (or your custom `OutputPath`):

```sh
# General form
soundplumb scan --repo . --runtime-coverage "<Application.persistentDataPath>/soundplumb_coverage.jsonl"

# Windows PowerShell example
soundplumb scan --repo . --runtime-coverage "$env:USERPROFILE\AppData\LocalLow\<Company>\<Product>\soundplumb_coverage.jsonl"

# macOS example
soundplumb scan --repo . --runtime-coverage "$HOME/Library/Application Support/<Company>/<Product>/soundplumb_coverage.jsonl"
```

## Legal Notice

SoundPlumb is an unofficial third-party tool and is not affiliated with, endorsed by, or sponsored by Firelight Technologies Pty Ltd or Unity Technologies. FMOD and FMOD Studio are trademarks of Firelight Technologies Pty Ltd. Unity is a trademark or registered trademark of Unity Technologies.
