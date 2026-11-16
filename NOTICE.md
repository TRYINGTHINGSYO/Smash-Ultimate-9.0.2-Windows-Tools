# Notices, provenance and modifications

The underlying recompilation tools, runtime, renderer, input backend and networking come from OpenSmash-Ultimate and its contributors. This project does not claim to have created those systems or the game.

- Current upstream: https://github.com/OpenSmash-Ultimate/OpenSmash-Ultimate
- Historical source: https://github.com/OpenSmash-Ultimate/ssbu-recomp
- Exact base: https://github.com/OpenSmash-Ultimate/ssbu-recomp/tree/fea28c18b785372b5024ece0a2ea52e860b1fa04
- Historical license: https://github.com/OpenSmash-Ultimate/ssbu-recomp/blob/fea28c18b785372b5024ece0a2ea52e860b1fa04/LICENSE

The historical README identifies Denkishi as maintainer and credits other contributors. Their upstream work and notices remain applicable to borrowed patch context. The patch is an overlay, not a replacement for upstream source or notices.

The launcher/configuration wrappers and local compatibility changes were prepared for a local Windows setup with Codex assistance. The 2026-11-16 publication review fixed missing-config handling, line-bounded INI parsing, read-only preflights, argument validation and abandoned-mutex handling; it added tests, documentation and Windows CI. The compatibility patch is unchanged from the supplied source package. Embedded older-build notes describe historical observations, not fresh gameplay verification.

## License clarification

The supplied package said GPL-3.0-or-later. The historical upstream README says GPL-3.0; no separate express later-version grant was confirmed for the borrowed runtime changes. To avoid extending permissions beyond that confirmed grant, this combined release and its maintained C# headers use **GPL-3.0-only**. The full upstream GPLv3 license text remains unchanged, as do historical notices inside the patch.

This tools/source license does not relicense Nintendo game files, translated game code, extracted assets, firmware, keys or third-party components. None are bundled here. Radmin, Parsec and Nintendo names identify software/games and do not imply endorsement.
