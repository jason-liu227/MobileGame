# Dashline — Severity-Ranked Bug List

## Overview

- Date: 5 December 2026
- Project: Dashline
- Primary test device: Samsung Galaxy S25 FE
- OS: Android 16 (API 36)
- Current game version: 0.10.0
- Android versionCode: Pending verification

## Severity Definitions

- S1 — Blocker: crash, data loss, inability to
  progress or inability to resume.
- S2 — Major: major functionality broken with a
  workaround or frame times exceeding 33 ms
  during normal gameplay.
- S3 — Minor: visual, usability, presentation
  or non-blocking performance issues.

## Ranked Bug List

| ID | Severity | Issue | Frequency | Reproduction Steps | Device / versionCode | Status | Resolution |
|---|---|---|---|---|---|---|---|
| BUG-001 | S2 | Upgrade button triggers gravity reversal | 2/4 survey respondents | Enter gameplay, obtain enough coins and press the upgrade button. Observe unintended gravity reversal. | Samsung survey devices; versionCode unverified | Resolved — 2026-12-05 | Added UI raycast filtering to TapSwipeInput.cs. |
| BUG-002 | S3 | Rendering overhead and inconsistent frame pacing | 264/591 presentation intervals exceeded 16.67 ms | Play the heavy gameplay section and capture frame timing using Unity Profiler and Perfetto. | Galaxy S25 FE; versionCode unverified | Re-tested — retention decision pending | Standardised applicable sprite materials; p99 17.03 to 16.88 ms (provisional comparison). |
| BUG-003 | S3 | Upgrade purpose is unclear | 2/4 survey respondents | Open gameplay and inspect the upgrade button without prior knowledge of its purpose. | Samsung survey devices; versionCode unverified | Open | Add a descriptive upgrade label. |
| BUG-004 | S3 | Visual feedback could be improved | 1/4 survey respondents | Play the game and observe interaction feedback. Exact interaction requiring improvement was not established. | Samsung survey device; versionCode unverified | Open | Improve feedback where appropriate. |
| BUG-005 | S3 | Potential unnecessary UI overdraw | Observed in one Editor visualisation | Enable Scene View overdraw and inspect overlapping UI elements and backgrounds. | Unity Editor; Android impact unverified | Open | Review overlapping elements and unnecessary layers. |
| BUG-011 | S3 | Pause menu remains visible after resuming | Observed during BUG-001 regression testing | Pause gameplay and press Resume. Gameplay resumes but the pause menu remains visible. | Galaxy S25 FE; versionCode unverified | Resolved — 2026-12-05 | Corrected pause menu visibility behaviour. |

No unresolved S1 blockers were identified during
the recorded tests.

BUG-001 and BUG-002 were selected as the two
priority fixes on 5 December 2026.

BUG-002 has been implemented and re-tested as a performance optimisation. Frame times exceeding the lab's
33 ms S2 threshold have not been established.

## Resolved Lifecycle Issues and Risks

The following issues were addressed during
Week 11 Lab A.

These include preventative code improvements
rather than confirmed player-reported failures.

| ID | Severity if triggered | Issue | Frequency | Reproduction Steps | Device / versionCode | Status | Resolution |
|---|---|---|---|---|---|---|---|
| BUG-006 | S1 | Potential loss of wallet progress | Not quantified | Collect coins, purchase an upgrade, force stop and relaunch. | Galaxy S25 FE; versionCode unverified | Resolved — PASS | Added persistent wallet saving and loading. |
| BUG-007 | S1 | Potential blocked scene activation | Identified during code review | Cancel scene loading before activation completes. | Galaxy S25 FE / Unity Editor; versionCode unverified | Fix implemented | Release blocked scene activation. Normal scene-transition tests passed. |
| BUG-008 | S2 | Potential duplicate asynchronous timers | Preventative lifecycle test | Pause before a timer completes, resume and repeat. | Galaxy S25 FE; versionCode unverified | Resolved — PASS | ResumeGuard cancellation and completion flags. |
| BUG-009 | S2 | Pending simulated purchase during pause | Identified during code review | Start a simulated purchase and immediately pause. | Galaxy S25 FE; versionCode unverified | Resolved — PASS | Cancel purchase Awaitable on pause or application exit. |
| BUG-010 | S2 | Conflicting wallet save keys | Identified during code review | Compare Wallet and WalletSave persistence keys. | Galaxy S25 FE; versionCode unverified | Resolved — PASS | Consolidated persistence through Wallet.cs. |

## Performance Re-test Methodology

- Device: Samsung Galaxy S25 FE
- OS: Android 16 (API 36)
- Target frame rate: 60 FPS
- Build type: Android Development Build
- Sampling tool: FrameTimeSampler.cs
- Sampling interval: 10 seconds
- Capture duration: 30 seconds
- Number of sampling windows: 3
- Performance target: highest window p99 <= 17.10 ms

FrameTimeSampler was updated from a fixed
600-frame sampling window to the fixed
10-second sampling window provided in the
Week 11 Lab B handout.

The sampler records average frame time and
99th percentile frame time using
Time.unscaledDeltaTime.

The highest recorded window p99 is used for
the performance comparison. This is not a
combined percentile calculated across all
30 seconds.

## Priority Fix 1 — Upgrade Button Input Conflict

### Status

- Started: 5 December 2026
- Resolved: 5 December 2026
- Functional status: PASS
- Final combined-build performance capture: PASS (see BUG-002); isolated capture unavailable

### Evidence

Two of four survey respondents reported that
pressing the upgrade button also triggered
gravity reversal.

This represents 50% of the recorded respondents.

The original TapSwipeInput.cs processed short
touches as gameplay taps without checking
whether the player was interacting with UI.

### Before Measurements

Capture date: 2026-12-05

| Window | Average frame time | p99 |
|---|---:|---:|
| 0–10 seconds | 16.87 ms | 16.88 ms |
| 10–20 seconds | 16.68 ms | 16.88 ms |
| 20–30 seconds | 16.67 ms | 16.85 ms |

- Mean of window averages: 16.74 ms
- Highest window p99: 16.88 ms
- Performance target: PASS
- Device: Samsung Galaxy S25 FE
- versionCode: Pending verification

### Implementation

Modified TapSwipeInput.cs to filter touches over
interactive UI elements using EventSystem raycasts.

The implementation checks whether the touch
start or end position overlaps a standard
Unity UI Selectable component.

Touches over interactive UI elements are
excluded from gameplay input processing.

Reused the raycast results list and PointerEventData
to reduce unnecessary allocations.

Moved the lifecycle pause check before keyboard
and touch input processing.

Added a player null check before processing input.

PlayerGravity.cs, gravity physics, landing
animations and existing swipe detection remain
unchanged.

### After Measurements

Capture date: 2026-12-05

| Window | Average frame time | p99 |
|---|---:|---:|
| 0–10 seconds | 16.89 ms | 17.03 ms |
| 10–20 seconds | 16.67 ms | 16.83 ms |
| 20–30 seconds | 16.67 ms | 16.86 ms |

- Mean of window averages: 16.74 ms
- Highest window p99: 17.03 ms
- Performance target: PASS
- Device: Samsung Galaxy S25 FE
- versionCode: Pending verification

These measurements were captured after the
input fix but before the subsequent pause
menu visibility correction.

### Performance Comparison

| Metric | Before | After input fix | Change |
|---|---:|---:|---:|
| Mean frame time | 16.74 ms | 16.74 ms | 0.00 ms |
| Highest window p99 | 16.88 ms | 17.03 ms | +0.15 ms |
| Performance target | PASS | PASS | No change |

The mean frame time remained unchanged to
two decimal places.

The highest window p99 increased by 0.15 ms,
approximately 0.89%.

No substantial performance regression was
observed during the recorded 30-second test.

The measured p99 remained within the
17.10 ms performance target.

### Regression Identified During Testing

During functional testing, a pause menu
visibility issue was identified.

Pressing Resume successfully resumed gameplay,
but the pause menu remained visible.

The issue was not a complete resume failure
because gameplay continued.

The pause menu visibility issue was subsequently
corrected and recorded separately as BUG-011.

### Functional Test Results

| Test | Result |
|---|---|
| Upgrade button does not reverse gravity | PASS |
| Gameplay resumes after pausing | PASS |
| Pause menu disappears after resuming | PASS |
| Upgrade purchase and coin balance validation | Not separately recorded |
| Normal gameplay tap regression test | PASS on combined build |
| Initial post-fix performance target | PASS |
| Final combined-build performance | PASS — highest window p99 16.88 ms |

### Resolution

The upgrade button no longer triggers
unintended gravity reversal.

UI interactions are separated from gameplay
touch input through EventSystem raycast filtering.

The pause menu visibility regression identified
during testing was also corrected.

The input fix was retained because it resolved
the reported functional issue while maintaining
the measured performance target.

A functional bug fix does not need to improve
frame time to justify being retained.

### Fixed Build

- Current game version: 0.10.0
- Android versionCode: Pending verification
- Resolution date: 2026-12-05
- Functional status: Resolved

## Priority Fix 2 — Rendering Overhead

### Status

Started 5 December 2026. Implementation and initial re-test complete; retention decision pending.

### Evidence from Week 11 Lab A

| Metric | Result |
|---|---:|
| Selected CPU frame time | 20.39 ms |
| FinishFrameRendering | 15.91 ms |
| Gfx.WaitForPresentOnGfxThread | 8.53 ms |
| SetPass calls | 7 |
| Estimated draw calls | 13 |
| Perfetto average presentation interval | 16.675 ms |
| Perfetto p99 presentation interval | 19.145 ms |
| Worst presentation interval | 20.574 ms |
| Presentation intervals over budget | 264/591 |

The Frame Debugger identified an SRP batch
break caused by different sprite shaders.

The captured frame contained two sprite
SRP batches:

- Sprite-Unlit-Default: 3 draws
- Sprite-Lit-Default: 5 draws

Rendering and presentation overhead was
identified as the main optimisation target.

GPU timing was unavailable because AGI replay
profiling failed on the Samsung Xclipse 940.

The frame cannot be conclusively classified
as CPU-bound or GPU-bound.

The shader difference is a potential
optimisation opportunity rather than a
confirmed cause of the presentation overhead.

### Implementation

Applicable Sprite-Lit-Default materials were replaced with
Sprite-Unlit-Default where lighting was unnecessary.
Visual and gameplay regression checks passed.
Post-change SetPass counts have not been measured.

### Before Measurements

The latest BUG-001 performance measurements
are retained as a provisional BUG-002 baseline.

| Window | Average frame time | p99 |
|---|---:|---:|
| 0–10 seconds | 16.89 ms | 17.03 ms |
| 10–20 seconds | 16.67 ms | 16.83 ms |
| 20–30 seconds | 16.67 ms | 16.86 ms |

- Mean of window averages: 16.74 ms
- Highest window p99: 17.03 ms
- Performance target: PASS
- Capture date: 2026-12-05
- Device: Samsung Galaxy S25 FE
- versionCode: Pending verification

No isolated baseline was captured after the pause menu correction.
The comparison therefore includes that correction as a confounding change.

### After Measurements

| Window | Average frame time | p99 |
|---|---:|---:|
| 0–10 seconds | 16.87 ms | 16.88 ms |
| 10–20 seconds | 16.67 ms | 16.86 ms |
| 20–30 seconds | 16.67 ms | 16.85 ms |

- Mean of window averages: 16.74 ms
- Highest window p99: 16.88 ms
- Performance target: PASS
- Device: Samsung Galaxy S25 FE
- versionCode: Pending verification

### Performance Comparison

| Metric | Provisional Before | After | Change |
|---|---:|---:|---:|
| Mean frame time | 16.74 ms | 16.74 ms | 0.00 ms |
| Highest window p99 | 17.03 ms | 16.88 ms | -0.15 ms (-0.88%) |
| SetPass calls | 7 (Lab A) | Not measured | Unknown |
| Performance target | PASS | PASS | No change |

The observed improvement is small and may reflect normal run-to-run
variation or the pause menu correction. It cannot be attributed solely
to the shader changes.

### Functional Regression Tests

| Test | Result |
|---|---|
| Sprite colours and brightness | PASS |
| Gravity reversal and landing animations | PASS |
| Obstacles and coins appear correctly | PASS |
| Upgrade button works without reversing gravity | PASS |
| Pause and resume | PASS |

All five checks were confirmed by the developer.

### Resolution

Implementation and initial performance re-test complete.
The combined build meets the 17.10 ms target. Retention remains
pending a controlled repeat comparison; if no measurable improvement
is established, revert the shader changes as required by the lab.

### Fixed Build

- Current game version: 0.10.0
- Android versionCode: Pending
- Final retention decision: Pending

## Evidence Links

- [Pack 3 survey analysis](survey.md)
- [Raw survey responses](../CA3/survey/responses-2026-11-25.csv)
- [Tagged survey responses](../CA3/survey/responses-tagged-2026-11-25.csv)
- [AGI and Unity analysis](../CA3/perf/agi-2026-11-23.md)
- [Perfetto analysis](../CA3/perf/perfetto-2026-11-23.md)
- [ResumeGuard test results](../CA3/qa/resume-tests.md)

## Known Limitations

- Survey sample contains four respondents.
- Survey target of ten responses was not met.
- Android versionCode requires verification.
- GPU timing was unavailable during AGI replay.
- Editor overdraw does not establish Android GPU cost.
- Presentation intervals are not confirmed dropped frames.
- FrameTimeSampler captures cover short
  30-second gameplay sessions.
- The highest window p99 is not a combined
  30-second percentile.
- No isolated performance capture followed the pause menu correction before shader changes.
- BUG-002 initial re-test is complete; controlled repeat comparison and retention decision remain pending.

## Fix Progress Summary

| Task | Status |
|---|---|
| Severity-ranked bug list | Complete |
| FrameTimeSampler implementation | Complete |
| BUG-001 baseline capture | Complete |
| BUG-001 implementation | Complete |
| BUG-001 initial performance re-test | Complete |
| Pause menu regression correction | Complete |
| Final combined-build performance capture | Complete; isolated capture unavailable |
| BUG-002 provisional baseline | Recorded |
| BUG-002 implementation | Complete |
| BUG-002 performance re-test | Complete — initial capture |
| BUG-002 functional regression checks | 5/5 PASS |
| BUG-002 controlled repeat / retention decision | Pending |
| Disable sampler before release | Pending |

## Conclusion

The upgrade input conflict and rendering overhead
were selected as the two priority fixes.

BUG-001 was functionally resolved through UI
raycast filtering in TapSwipeInput.cs.

The initial post-fix performance test recorded
a mean frame time of 16.74 ms and a highest
window p99 of 17.03 ms, satisfying the
17.10 ms performance target.

A pause menu visibility regression was
identified during testing and subsequently
corrected.

BUG-002 was implemented and re-tested. The highest window p99
decreased from 17.03 ms to 16.88 ms in the provisional comparison.
All five functional regression checks passed. A controlled repeat
comparison is needed before attributing the improvement to the shaders.

Previously identified lifecycle and persistence
risks have been addressed through Week 11 Lab A.

Remaining minor issues will be reviewed after the final optimisation decision.