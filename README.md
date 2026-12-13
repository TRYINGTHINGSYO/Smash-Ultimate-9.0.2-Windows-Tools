# Smash Ultimate 9.0.2 Windows Tools

[Source release](https://github.com/TRYINGTHINGSYO/Smash-Ultimate-9.0.2-Windows-Tools/releases/tag/v0.1.0-source) · [Compatibility](docs/COMPATIBILITY.md) · [Validation](docs/VALIDATION.md) · [Notices](NOTICE.md)

**Experimental source tools, not a playable game download.** Windows launchers, configuration helpers and a historical 9.0.2 compatibility patch for Super Smash Bros. Ultimate static recompilation.

The underlying recompilation engine, renderer and netcode are upstream work. This repository contains no Nintendo game files, translated game-function bodies, compiled game code, keys, firmware, assets, DLC, saves or private configuration.

Current upstream development is at [OpenSmash-Ultimate/OpenSmash-Ultimate](https://github.com/OpenSmash-Ultimate/OpenSmash-Ultimate). This patch targets the older [ssbu-recomp checkout at `fea28c18b785372b5024ece0a2ea52e860b1fa04`](https://github.com/OpenSmash-Ultimate/ssbu-recomp/tree/fea28c18b785372b5024ece0a2ea52e860b1fa04). It is not an add-on for the latest upstream release.

## Local gameplay status

The maintainer reports playing the private Windows 9.0.2 build. The local package manifest records DLC through Steve. The published tools are a separate source package and require a compatible runtime built from your own game and update dumps. Independent gameplay and remote multiplayer testing remain open.

## Included features and status

- Desktop menu for launch, supported graphics settings and experimental host/join controls.
- Offline, host and join wrappers that configure and start an existing custom runtime, with local logs.
- Optional refresh-rate helper: where supported, temporarily selects 120/60 Hz for a 60 Hz frame cadence, then attempts to restore the previous mode on normal exit. **Off by default; not a demonstrated FPS improvement.**
- Unchanged historical compatibility patch, generic configuration templates, tests and Windows CI.

Confirmed for this release: all five launcher variants compile, the patch applies to its exact historical base, and 32 game-independent checks pass locally. Completed matches, remote synchronization, roster correctness, performance gains and full compatibility remain unverified by the published tests. See [validation](docs/VALIDATION.md).

## Prerequisites

- Windows 10/11. The external game runtime has additional hardware requirements.
- .NET Framework 4.x with its C# compiler at `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`, or the equivalent `Framework` path. If missing, install the [.NET Framework developer tools](https://learn.microsoft.com/en-us/dotnet/framework/install/guide-for-developers) and confirm that path exists. A modern .NET SDK alone is not the compiler this script uses.
- A writable source folder. The tools/build scripts do not require administrator access.
- To launch a game: your own separately built compatible custom 9.0.2 runtime, generated game DLL, matching assets and dependencies. `build.cmd` does not download or generate any of these. Building the patched runtime is a separate advanced upstream task, not automated by this tools repository.

## Build and safe tests

Extract or clone the source, then run in Command Prompt from the repository folder:

```bat
build.cmd
test.cmd
```

Build outputs:

```text
build/
  Smash Ultimate Menu.exe
  Play Smash Ultimate 9.0.2.exe
  Host Radmin Match.exe
  Join Radmin Match.exe
  Smooth Launch.exe
```

`test.cmd` rebuilds the launchers and runs regression checks. It never starts the game, contacts multiplayer peers or calls display-mode APIs. Empty temporary path-layout fixtures are not executable game content. Windows GitHub Actions runs the same test command; it does not upload binaries.

## Installation into your own compatible setup

1. Back up existing launcher files and config.
2. Copy the five built executables into your **external** custom game installation root. Keep game data outside the Git checkout.
3. Keep your working graphics/controller config. The optional templates under `examples/` are not measured performance presets. Copy them as `config/graphics.ini` and `config/radmin.ini` only when needed; do not overwrite a working setup unnecessarily.
4. Copy `docs/RADMIN-START-HERE.txt` into that installation root for the help button.
5. Run `Smash Ultimate Menu.exe`. Missing configuration is handled gracefully; saving settings creates the file. Map controllers through the runtime's own settings.

Expected external layout, not supplied here:

```text
your-installation/
  [the five launchers]
  RADMIN-START-HERE.txt
  runtime/ssbu_user.exe
  runtime/ssbu_game_eh_o1.dll
  binaries/9.0.2/main.elf
  romfs/                       # matching game data
  config/graphics.ini
  config/controllers.ini       # your mappings, if configured
  config/radmin.ini            # your host address, if joining
```

Other runtime dependencies are also required. Each tool accepts `--check` for a read-only path check: exit 0 means its checked paths exist, exit 2 means a required path is missing. The refresh helper checks only its default launcher; the menu also checks graphics config. No preflight verifies binary integrity or proves gameplay works.

## Historical patch

Use [COMPATIBILITY.md](docs/COMPATIBILITY.md) for the pinned checkout and patch commands. The patch adds an explicit older-version opt-in, selected runtime safeguards and diagnostic/controller/network test changes. Its embedded historical C launcher is retained; `src/NetworkLauncher.cs` is the maintained wrapper here. Successful patch application is not a complete runtime build or a gameplay test.

## Limitations

- Host/join helpers configure existing experimental runtime networking. Matching builds and a reachable private network are required. Radmin VPN is one possible transport, not installed or bundled. Completed matches between separate PCs remain unverified.
- `--network-check host` / `--network-check join` requires a compatible custom runtime. The join self-test uses loopback. It is separate from `test.cmd` and does not verify gameplay synchronization.
- For Parsec, use the ordinary offline launcher on one host and configure guest controllers there. No Parsec driver installer or personal mappings are included.
- Enabling the refresh helper temporarily changes desktop refresh rate. A crash/forced termination can prevent restoration; restore the rate in Windows Display settings if needed. This is a configuration feature, not a proven FPS gain.
- No unlocked save, roster unlocker or missing DLC content is included. Clean second-PC installation, full modes, actual controllers and multiplayer gameplay are unverified for this release.

## Troubleshooting

- **Compiler missing:** check the framework compiler paths above; `dotnet build` is not used.
- **Runtime error:** check your external folder layout and custom game DLL. This source package cannot run the game by itself.
- **Config absent:** use the examples or save settings in the menu. A blank host address cannot join a peer.
- **Launch fails:** inspect local `logs/launch-*.log`. Redact local paths and peer addresses before posting logs.
- **Local Wireless error:** a VPN alone does not establish that the custom runtime supports a completed match.
- **Patch fails:** use the exact historical commit and a clean checkout; do not force it onto current upstream code.

## Structure

```text
src/                         menu, launcher and refresh-helper C# source
patches/9.0.2-port.patch      unchanged historical overlay
examples/                    generic/blank config templates
tests/LauncherTests.cs       game-independent regression checks
docs/                        compatibility, review and validation notes
.github/workflows/           Windows build/test check
build.cmd, test.cmd          local build/test commands
LICENSE, NOTICE.md           licensing, provenance and changes
```

## License and attribution

This combined source release is **GPL-3.0-only**, conservatively matching the historical upstream version-3 notice. The original full GPLv3 text is retained in [LICENSE](LICENSE). [NOTICE.md](NOTICE.md) explains attribution and the correction from the supplied package's broader wording. The license does not grant rights to Nintendo content or third-party dependencies, none of which are bundled.

Unofficial; no affiliation with Nintendo, upstream maintainers, Radmin or Parsec. Submit tools-only fixes with reproducible tests; do not upload installed game folders, generated game code or personal configuration.

## Contributing

Run `test.cmd` before submitting a launcher change. Report the compiler version and the specific configuration or path case tested. Keep game data, generated binaries and private configuration out of submissions.
