# Validation — November 16, 2026

## Local results

- All five C# launcher variants compile with the Windows .NET Framework compiler.
- `test.cmd`: 32 game-independent regression checks pass. They cover INI updates without consuming adjacent lines, blank/default settings, IPv4 acceptance/rejection, missing-component preflight, refresh-decision logic and DEVMODEW layout, all launcher preflights and invalid-argument rejection.
- Tests do not start a game, call display-mode APIs or contact peers. Empty path-layout fixtures are generated only in the ignored build test directory and removed after use.
- The exact supplied patch is checked normally and with whitespace errors enabled against `fea28c18b785372b5024ece0a2ea52e860b1fa04`; it also applies and reverses in a clean historical-source fixture. Added Python files are parsed and CLI-help checked without game input.
- Every original ZIP member was decoded and reviewed. The license text matches the historical upstream license. Source-only packaging and sensitive-string checks are described in REVIEW.md.
- A scoped Windows Defender custom scan of the reviewed working folder reported no detections with antivirus protection enabled. This is not a guarantee that all defects or threats are absent.
- Windows Actions repeats the same compiler/test command without publishing binaries; its actual run result is available on the repository Actions page.

## Not established

No second-PC game setup, complete runtime compilation, interactive menu coverage, actual-controller gameplay, robust refresh restoration under every failure condition, completed match, multiplayer synchronization, roster correctness, FPS improvement or full game compatibility is established by these checks. Historical build notes in the patch are not new validation for this release.

A prior local binary inspection found a 109,589-entry compiled function table matching the generated older-version address table. That is evidence about one private installation, not proof that this source package reproduces it. The generated source, game DLL and game data are intentionally excluded.
