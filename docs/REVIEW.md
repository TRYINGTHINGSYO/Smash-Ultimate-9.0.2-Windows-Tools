# Source publication review — November 16, 2026

## Scope and provenance

All 15 text files in the supplied ZIP were extracted into a fresh review directory and inspected, including every patch hunk. The complete GPLv3 text was compared with the historical upstream LICENSE. Additional release files were reviewed before staging.

The compatibility patch is preserved unchanged. It changes runtime shims, setup opt-in, diagnostics and controller/network fixtures, and adds an input sequence, research notes, an older C launcher and an ELF metadata probe. It contains no generated `f_71...` Nintendo function bodies, binary hunks, extracted assets, keys, firmware or compiled game libraries. Addresses, layout constants, symbol names and test counts are metadata, not a bundled game executable. This review is not a determination of every possible third-party legal claim.

## Security and privacy findings

No embedded credentials, private keys, access tokens, personal peer addresses or user-specific filesystem paths were found in the published files. A personal first name in the supplied notice was removed. Documentation/example addresses are generic; localhost is used only by an explicit runtime network self-test.

The maintained tools launch fixed, allowlisted local programs and set process-local environment values. They do not download executables, install drivers, add persistence, disable security tools, elevate privileges or collect/upload account data. Local logs can contain filesystem paths and peer addresses and must be redacted before sharing. The runtime is intentionally started without a console window; this is normal launcher behavior, not a claim about the safety of an arbitrary external runtime.

The refresh helper intentionally uses Windows display APIs only when enabled and when actually launching a configured game. It is off by default. It validates launcher existence before changing display mode, handles abandoned mutex ownership, and attempts restoration in a finally block; a crash/forced termination can still interrupt restoration. Tests avoid these APIs entirely.

Demonstrable source fixes address missing-config exceptions, INI regexes spanning blank lines, absent game-DLL checks and unsupported arguments. Upstream links now distinguish the merged active project from the pinned historical patch base. GPL wording is conservatively GPL-3.0-only; see NOTICE.md.

## Release boundary

Only an explicit reviewed text-file allowlist is committed and packaged. The review checks file types, paths, forbidden game/binary extensions and high-signal sensitive-data patterns. The unchanged patch and GPL license are additionally checked against their original sources. These checks do not prove the absence of every defect or constitute a malware-free guarantee.

No game-derived DLL, generated game-code body, game image, save, firmware, key, controller mapping, actual network config, log, asset or ready-to-play game bundle is included. Locally compiled helpers and regression fixtures remain ignored under build/ and are not release attachments. GitHub's automatic release source archives contain the reviewed repository source only.
