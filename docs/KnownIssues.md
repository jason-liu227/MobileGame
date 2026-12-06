# Known Issues — Dashline

**Release:** 1.0.0 (versionCode 11)  
**Platform:** Android — minimum API 26, target API 36  
**Primary test device:** Samsung Galaxy S25 FE (SM-S731B), Android 16  
**Review date:** 6 December 2026

## Outstanding issues

| Issue | Impact | Status / next action |
|---|---|---|
| Onboarding and upgrade purpose | New players may not understand the controls, objective or upgrade benefits. Two of four survey respondents found the upgrade purpose unclear. | Open; improve first-run guidance and retest with new players. |
| Small touch targets | Previous assessment identified controls below 44 dp, affecting accessibility and touch accuracy. | Not reverified; measure controls on-device and enlarge where necessary. |
| Upgrade button placement | The button occupies part of the play lane and may obscure gameplay. | Layout issue remains unverified; review placement separately from the input fix. |
| Visual feedback | One of four survey respondents requested clearer feedback. | Open; improve feedback and validate with players. |
| Limited gameplay variety and geometric art | The core loop has limited variety; minimalist geometric assets remain a scope limitation. | Future improvement; revised store assets do not establish that gameplay art or depth has improved. |

## Resolved issues

| Reference | Issue | Resolution and evidence |
|---|---|---|
| BUG-001 | Tapping Upgrade also reversed gravity. | UI raycast filtering prevents gameplay input from being triggered by selectable UI controls. Upgrade interaction and normal gravity reversal passed subsequent functional checks. |
| BUG-011 | Pause menu remained visible after resuming. | Corrected during development; pause/resume and menu dismissal subsequently passed functional checks. |
| BUG-006–010 | Persistence, scene loading and asynchronous lifecycle risks. | Preventative changes implemented; recorded lifecycle and normal-flow tests passed. Scene-load cancellation was not independently exercised. |

See the [QA bug register](docs/QA/bugs.md) for detailed severity, reproduction and resolution records.

## Performance concerns

- GC allocation increased from 99 B in a selected Week 5 profiler frame to 455 B in a selected Week 11 frame. These are individual captures, not controlled averages. The cause of the increase has not been isolated, and a final-release GC reduction has not been measured.
- AGI Vulkan capture succeeded but replay failed on the Xclipse 940. Unity Profiler and Perfetto provide fallback evidence; a reliable CPU/GPU timing split remains unavailable.
- Following the input fix, pause-menu correction and shader changes, the highest reported 10-second-window p99 was 16.88 ms, compared with a provisional 17.03 ms baseline before the latter two changes. The 0.15 ms difference cannot be attributed solely to the shader change; repeatability remains unverified.
- Potential UI overdraw and rendering-state changes remain investigation targets, not confirmed bottlenecks.
- Final-release sustained frame time, GC, memory and thermal behaviour have not been independently remeasured. Historical development measurements must not be presented as final-release results.

See [performance evidence](docs/QA/performance.md), [AGI investigation](docs/CA3/perf/agi-2026-11-23.md) and [Perfetto analysis](docs/CA3/perf/perfetto-2026-11-23.md).

## Testing completed

- Six Week 8 Android resilience scenarios passed on the primary device; no crashes, freezes or ANRs were observed during the recorded tests.
- Week 11 lifecycle, persistence and normal scene-transition checks passed as reported during development.
- Five subsequent regression checks passed: sprite appearance, gravity reversal and landing, obstacle and coin visibility, upgrade interaction and pause/resume.
- Final installed release verified through ADB: versionName 1.0.0, versionCode 11, minSdk 26, targetSdk 36, DEBUGGABLE absent; one cold-start measurement of 149 ms.

These results describe the recorded test scope, not a guarantee of defect-free operation.

## Release verification and limitations

- Second-phone installation, session testing and cold-start measurement remain pending.
- Final-release About screen, Home/Back navigation, absence of visible debug overlays and launcher icon appearance require confirmed on-device smoke-test evidence. DEBUGGABLE being absent does not by itself prove debug UI is absent.
- Manual Low-tier override was not independently confirmed in Week 9 logcat.
- Survey evidence is limited to four respondents against a target of ten, all using Samsung devices; findings are directional rather than representative.
- Final play-through recording remains pending.

See the [release checklist](docs/QA/release-checklist.md), [resilience test plan](docs/QA/test-plan.md), [lifecycle tests](docs/CA3/qa/resume-tests.md) and [survey analysis](docs/QA/survey.md).

No gameplay-blocking crash was observed in the recorded tests. Outstanding UX issues, technical concerns and release verification gaps remain as listed above.
