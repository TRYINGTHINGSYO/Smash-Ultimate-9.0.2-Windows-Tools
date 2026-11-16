# Experimental historical compatibility patch

`patches/9.0.2-port.patch` is preserved byte for byte from the supplied ZIP. It contains runtime/tool source changes and address/layout metadata, not generated Nintendo function bodies or extracted assets. The input sequence and older-build notes inside it do not establish a current passing gameplay test.

Current development moved to [OpenSmash-Ultimate/OpenSmash-Ultimate](https://github.com/OpenSmash-Ultimate/OpenSmash-Ultimate). This patch specifically targets the older [ssbu-recomp commit](https://github.com/OpenSmash-Ultimate/ssbu-recomp/tree/fea28c18b785372b5024ece0a2ea52e860b1fa04):

```bat
git clone --no-checkout https://github.com/OpenSmash-Ultimate/ssbu-recomp.git ssbu-recomp-historical
git -C ssbu-recomp-historical checkout --detach fea28c18b785372b5024ece0a2ea52e860b1fa04
```

In that historical checkout, substitute your actual absolute patch path:

```bat
git apply --check "C:\path\to\Smash-Ultimate-9.0.2-Windows-Tools\patches\9.0.2-port.patch"
git apply "C:\path\to\Smash-Ultimate-9.0.2-Windows-Tools\patches\9.0.2-port.patch"
```

Apply only after the check succeeds. The release also checks `git apply --check --whitespace=error`. Links embedded in the unchanged patch refer to its historical environment and are preserved intentionally; use the merged repository for current upstream work.

The patch adds older-build setup/runtime opt-in, selected address mappings, guards around 13.x-only diagnostics/movie hooks/shader look-ahead, and diagnostic/controller/network tests. Unmapped feature addresses may still stop execution. It is not a turnkey installer, complete runtime or complete runtime-build pipeline. The C launcher inside the patch is historical; the maintained launcher here is `src/NetworkLauncher.cs`.

Generating a custom game DLL and runtime requires the historical upstream toolchain and your own matching game data. Consult its build instructions and the patch's `tools/port/OLDER_BUILDS.md`. Current upstream prebuilt binaries are not substitutes for this custom older runtime. Do not publish generated C bodies, libraries, extracted content, keys or firmware.

Patch application and syntax checks do not verify instruction correctness, all game modes, real multiplayer, roster correctness or performance.
