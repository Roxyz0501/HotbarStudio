# Hotbar Studio publication

- Classification: original standalone plugin; author Roxyz0501.
- Version: 1.0.0.0, API 15, initial public preview.
- Repository: https://github.com/Roxyz0501/HotbarStudio
- Release target: https://github.com/Roxyz0501/HotbarStudio/releases/tag/v1.0.0.0
- Asset target: https://github.com/Roxyz0501/HotbarStudio/releases/download/v1.0.0.0/HotbarStudio-1.0.0.0.zip
- Shared distribution: Roxyz0501/DalamudPluginRepo, repo.json.
- Preparation: Release zero warnings/errors, 460 managed and 2,432 native-UI/glyph/flow checks passed. Live-game validation remains outstanding; see VERIFICATION.md.
- Published and verified anonymously on 2026-10-24 JST.
- Source/tag: `464108dc7e8b233209f67587d09f81da4e74f3d7`.
- Shared index commit: `ef939adcad24eb2806039ff9291a6d539cd150d2`; pinned connector read and ordinary public main URL both confirm 1.0.0.0. All 13 other entries preserved.
- ZIP: 53,761 bytes; SHA-256 `64702E37C704240EB6022CBB6B3F63825E1DA70A7BC604D86DBB84A4BF60D435`; five allowlisted files. Anonymous download hash matches local package.
- Repository and Release HTTP 200; IconUrl HTTP 200, image/png. Packaged manifest retains author, version, API15, RepoUrl and IconUrl.
- GitHub connector used for source, shared index and publication records; CLI used only for unsupported repository creation and Release/assets. No game data or installed DLL changed. Live-game verification is still outstanding.

## 1.0.0.1 published update

PvE/PvP local transfer implemented, preserving exact IDs without a PvE skill filter. Release build and 476 managed / 2,496 native UI checks pass. Published and verified anonymously; ordinary shared main index confirms 1.0.0.1.

- Release: https://github.com/Roxyz0501/HotbarStudio/releases/tag/v1.0.0.1
- Asset: https://github.com/Roxyz0501/HotbarStudio/releases/download/v1.0.0.1/HotbarStudio-1.0.0.1.zip
- Source/tag: `3080d4dce7157ef2224fb6d31928779c09d8cc63`.
- Index: `d77796b3545059cc1bea81de16cd42f46e5cfa67`; all 13 other entries unchanged.
- ZIP 55,312 bytes; SHA-256 `8FCFBC51D21D0664FC302DAC6BCCAB73BA8759E8D6C32C3C7084231A2EEA5B26`; five allowlisted files. Anonymous ZIP matches local package; repository/release/icon HTTP 200, icon image/png.
- Cross-mode edits bypass command planning/sending. No PvE-skill filter, ID conversion, custom packet code or action execution added. Native storage backend unchanged. Actual game persistence remains unverified.

## 1.0.0.2 — common dependency information

- Published Release: https://github.com/Roxyz0501/HotbarStudio/releases/tag/v1.0.0.2
- Source: f08ee1cfcbf1c2be6002d51b5ed33566d3b1d2d5. Index: 52a5f63f0ca54d2409e1182895994d335165727b; concurrent entries preserved after fresh reads.
- Canonical StandardPluginInfo.cs and StandardPluginTabs.cs included unchanged. External dependency definitions are empty; null draw callback fully hides the Information tab. Existing tabs preserved.
- Release build zero warnings/errors; 2496 native UI/glyph/flow checks passed. Test harness emitted MSB3246 for wildcard native assembly references. Live game unverified.
- ZIP 60826 bytes; SHA256 5960A2AD85D67E02996D173DFF66813D72492BE22B2402EC965D6FB65E3350E2. Anonymous ZIP hash matched; public repository HTTP200, icon image/png.

## 2026-12-12 — Hotbar Studio 1.0.0.3

- Published public preview [v1.0.0.3](https://github.com/Roxyz0501/HotbarStudio/releases/tag/v1.0.0.3) from `ae0c742863b5f6b872338191ad1d6709e5421cd3`. The tag and release target match the verified source tree. API 15, Roxyz0501, no external plugin dependencies.
- [HotbarStudio-1.0.0.3.zip](https://github.com/Roxyz0501/HotbarStudio/releases/download/v1.0.0.3/HotbarStudio-1.0.0.3.zip) contains five allowlisted files, 62,195 bytes. SHA-256 `C37E3AB171F9ED9DA741C3CD69E28D9D09559CF7146EFD552C6FBC6197BE85F2` matches the build, release digest and anonymous download. Public repository, release, ZIP and PNG icon returned HTTP 200.
- Shared repo.json commit `1731039e9c0c5e73e2a1049623032e62b31f1a8c` used the current file SHA and preserved all 18 other entries. Both pinned and ordinary main URLs confirmed version 1.0.0.3 and all three download links after cache propagation.
- Cross preview (160 slots) allocations fell from 14,176 to 240 B/frame with placeholders, and 37,216 to 13,040 B/frame with mock icons. Two-bar move reads before journaling fell from 4 to 2. All 11 shared file/section hashes unchanged.
- Locked restore and Release rebuild passed with zero warnings/errors in the plugin. 525 managed and 2,505 UI/glyph/flow checks passed. UI harness retains its native reference warning MSB3246. All 10 rendered bitmaps match. No live-client or real character-file tests. See Hotbar Studio VERIFICATION.md for conditions and limits.

## 2027-01-01 JST — Hotbar Studio 1.0.0.4

- Published [v1.0.0.4](https://github.com/Roxyz0501/HotbarStudio/releases/tag/v1.0.0.4) as a public preview for Dalamud API 15. Tag and release target `3c29898014082a8bd684217300afe4d1be68fa7e` match the verified source tree.
- [HotbarStudio-1.0.0.4.zip](https://github.com/Roxyz0501/HotbarStudio/releases/download/v1.0.0.4/HotbarStudio-1.0.0.4.zip) contains the five expected files, 66,799 bytes. SHA-256 `8778B234F0B3A42166A0436767A59AD3F658F85892D10B9E1292A1855AD18F36` matches the build, release asset digest and anonymous download. Public repository, release, PNG icon and ZIP returned HTTP 200.
- After one conflict, the index update read the latest main again and applied only HotbarStudio to blob `83f52f0a892c32941c1c9ebd12e8d5649bf3c3a8`. Shared index commit `20b436513e37e7b0a8150a9133551ce9f68e3e40` preserved all 24 other entries. Source, anonymous ZIP and pinned and ordinary public repo.json entries agree on InternalName, version, bilingual Punchline and Description, repository and icon. The three distribution links point to this ZIP.
- The command reference displays /hotbarstudio with no subcommand column, after Settings and before Language settings and Support. No dependencies or Information tab. All three common sources match the templates. Seven languages passed rendered tab order, description and exact copy checks using a test clipboard.
- Locked restore and clean Release build passed with no plugin warnings or errors. 525 managed and 2,676 UI/glyph/flow checks passed. Existing test-only MSB3246 remains. No live-game or OS clipboard tests. See VERIFICATION.md.
