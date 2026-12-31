# Verification — 2026-10-24

## Results

- Release build: .NET 10, Dalamud SDK/API 15; zero warnings/errors. NuGet restore/audit retried with approved network access and succeeded.
- 476 managed assertions: normal/cross and PvE/PvP editing, single/whole copy/move, same-slot no-op, undo, cross-type single slot, bounds, snapshot isolation, concurrent-game-change refusal, failed destination preserving source, no retry, localization completeness and persistence.
- 2,496 native-ImGui/glyph/production-flow assertions: seven language renders, all localized glyphs across four CJK font faces, real drag/drop acceptance, staged move, apply and journal, successful command verification, timeout without local fallback or retry. Synthetic hotbar provider; no game was attached. Dynamic action-name glyph additions use a bounded cache; this runtime atlas rebuild has not been game-tested.
- UI renders inspected in Japanese for normal and cross layouts. Harness icons are numbered placeholders; production loads game textures using their icon IDs. No screen control or foreground window was used.
- Canonical StandardPluginTabs is byte-identical to the project template.

## Storage and access measurements

- 600 configuration edits: zero immediate writes; one save on the next 60-second check. Eight unchanged flushes: zero additional writes.
- Persistence fixture including seven language changes: 9 writes / 271 logical UTF-8 bytes. Three backups retained; corrupt-primary recovery tested; injected failure stops after three attempts, including disposal.
- Native UI fixture: unchanged repeated renders do not reread hotbars. Successful uncached previews read only the selected 12/16 slots. History reads up to 20 file names for the requested UTC day/page; bodies are read only on explicit restore. Per-operation files are capped at 512 KiB on restore.
- Settings, preview and name caches are bounded: 128 bars per editing session, 100 undo steps, 4,096 icon/name entries. No HTTP/DB/polling code. Game reads run on Dalamud's framework/UI thread.
- Local move batch: 2 changed slot writes, 1 request to the game's local file writer. These are synthetic callback counts, not physical SSD writes. Before-mutation and verified-memory journal entries each flush once. No automatic replay after uncertain results.

## Boundaries

No custom packet creation/sending, sockets, action execution or macro execution code is present. Built-in chat commands are limited to generated hotbar copy/set/general commands with validated sheet-derived names. Local fallback changes exact saved hotbar slots, refreshes live slots where applicable, and calls the game user-file save API once per changed batch. Shared flags are not toggled. Inactive jobs and inactive PvP/PvE groups remain local saved data.

Whole-bar transfer across normal/cross types is rejected because their slot counts differ. PvE/PvP cross-mode transfer uses local storage only; IDs are preserved and are not converted to other-mode actions. Unknown/transient slot types, invalid PvP job groups, combat/zoning and stale snapshots are rejected.

## Unverified

Actual game execution, native hotbar address/function behavior for the installed game build, HOTBAR.DAT persistence completion, relogin retention, special overridden hotbars, dynamic icon details, normal-exit save timing and physical SSD writes have not been validated in a live game. The UI harness does not establish those properties. File-save request and memory readback are not a disk durability acknowledgment. Journals support user-driven restore and are not a promise of atomic rollback. No installed plugin or real character data was modified during development.

## Provenance

FFXIVClientStructs SDK APIs and upstream source documentation were consulted; local shared persistence/font and software ImGui renderer patterns were reused from Command Atlas (Roxyz0501, MIT). No other plugin repository was cloned. Original icon is reproducible with make-icon.ps1.

## 1.0.0.1 regression checks

Normal and cross bars, both transfer directions, exact-ID preservation, whole-bar moves, destination failure without source deletion and one local save per batch pass. The production UI/apply harness keeps its command provider enabled while running cross-mode transfers and asserts that neither command planning nor command sending is invoked. Same-mode command copy success/timeout behavior still passes. User withdrew the requested PvE-skill exclusion; no such filter is implemented. Cross-mode notice was rendered and inspected. API/storage backend unchanged; live-game execution remains unverified.

## 1.0.0.3 — 2026-12-12

Release x64 with .NET SDK 10.0.401, Dalamud API 15 and locked restore passed with zero plugin warnings/errors. 525 managed and 2,505 native ImGui, glyph and production-flow assertions passed. The UI test project still reports MSB3246 from its native DLL wildcard. The 10 software-rendered bitmaps, including seven languages, staged, cross and cross-mode views, matched the baseline byte for byte.

### Preview measurements

Compared the 1.0.0.2 source at e4dd49c with this update using the same Release test harness. Run the UI project with an output directory and --bench, DOTNET_TieredCompilation=0, 1440 by 900, Japanese, native ImGui NewFrame / plugin Draw / Render, synthetic hotbars, no bitmap export in the measured loop. Each process warms 60 iterations, then takes the median of 5 batches of 500 frames or 1,000 move/undo pairs. Allocation counts come from GC.GetAllocatedBytesForCurrentThread. The normal case has two bars and no changes. The cross case has two preview panes plus eight selected targets, eight staged whole copies and nine distinct bars. The separate icon cases use DispatchProxy for the provider, shared texture and wrap. Those totals include proxy overhead and do not predict live texture costs.

| Case | Before B/op | After B/op |
| --- | ---: | ---: |
| Normal 24 slots, placeholders | 976 | 240 |
| Cross 160 slots, placeholders | 14,176 | 240 |
| Normal 24 slots, proxy icons | 4,432 | 2,160 |
| Cross 160 slots, proxy icons | 37,216 | 13,040 |
| One slot move and undo, 128 bars loaded | 20,272 | 5,088 |

Both versions read 2 or 9 bars on initial display and 0 additional bars or names on repeat frames. Preview writes were 0. The warm provider lookup count per frame went from 24 or 160 to 0. Wrap/handle accesses remained 24 or 160. Separate tests exercise loading placeholders, subsequent icon display and reset. Shared references are session-scoped and capped at 4,096. Labels use the localized bar kind, mode and number, independent of job.

In the final 10 paired runs (alternating launch order, runner affinity mask 0x40), median elapsed microseconds per operation in table order were 25.09 to 24.42, 69.51 to 58.82, 24.57 to 24.88, 65.27 to 60.36 and 10.98 to 3.50. Shorter runs varied substantially under background load and sometimes reversed the frame timing comparisons. The consistent improvements were allocations and call counts. No in-game FPS claim is made.

### Data safety and scope

- Synthetic two-bar local move pre-journal guard reads fell from 4 to 2. Both changed bars still write one slot each. Unchanged source conflicts still abort before journaling or mutation. Real local application retains its post-journal validation and destination readback before clearing any source. Command success, timeout without retries and exact PvE/PvP local moves passed.
- Configuration fixture 9 saves / 271 logical bytes. Concurrent and shutdown fixture 3 saves / 87 logical bytes. Eight unchanged periods added zero writes. Logout, restart, bounded retries, three backups and recovery passed.
- SHA-256 checks covered the four shared template files, both in-repository common UI copies, configuration store, localization, fonts, test renderer and the embedded trailing tab block. All 11 matched the starting values. No new dependencies, storage format changes, game action execution or packet code.
- Testing was offline with synthetic bars and textures. Actual client hotbar reads, icons, file-save completion and relog persistence remain unverified. No installed DLL or character data was modified.

## 1.0.0.4 — Commands and plugin listing

The sole input handler registers /hotbarstudio, ignores arguments and opens the window. The game commands generated when applying edits are excluded. The command entry uses the registration constant and seven translations. Its complete glyph set is included in both initial and rebuilt font atlases.

- The three StandardPluginCommands, StandardPluginTabs and StandardPluginInfo sources match the workspace templates byte for byte. No plugin dependencies are defined.
- A native ImGui context running the production Draw method logged the editor and history tabs, then Settings, Commands, Language settings and Support in each of the seven languages. The command table had three columns and a single localized row. No information tab or subcommand column appeared.
- In each language the test located the copy button in the draw data and clicked it. The test intercepted the ImGui clipboard callback and received exactly /hotbarstudio once per click. It left the OS clipboard untouched. No additional game reads, writes, command planning or sends occurred.
- 525 managed checks and 2,676 glyph, UI and workflow checks passed. The UI harness retains its existing MSB3246 warning for the wildcard DLL reference. Locked restore and clean Release rebuild of the plugin succeeded with zero warnings and errors on .NET 10 and Dalamud API 15.
- The ZIP contains the five expected files and the source and packaged bilingual Punchline and Description match exactly after JSON parsing. See PUBLICATION_STATE.md for public distribution checks.
- No live game, actual character data or system clipboard was used. The existing live-game persistence limits still apply.
