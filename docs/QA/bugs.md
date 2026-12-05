# Dashline — Severity-Ranked Bug List

## Overview

- Date: 5 December 2026
- Project: Dashline
- Primary test device: Samsung Galaxy S25 FE
- OS: Android 16 (API 36)
- Current game version: 0.10.0

## Severity Definitions

- S1 — Blocker: crash, data loss, inability to
  progress or inability to resume.
- S2 — Major: broken functionality with a
  workaround or significant performance issues.
- S3 — Minor: visual, usability or presentation
  issues that do not prevent gameplay.

## Ranked Bug List

| ID | Severity | Issue | Frequency | Reproduction Steps | Device / versionCode | Status | Resolution |
|---|---|---|---|---|---|---|---|
| BUG-001 | S2 | Upgrade button triggers gravity reversal | 2/4 survey respondents | Enter gameplay, obtain enough coins and press the upgrade button. Observe unintended gravity reversal. | Samsung survey devices; versionCode unverified | In progress — 2026-12-05 | Separate UI input from gameplay input. |
| BUG-002 | S2 provisional | Rendering overhead and inconsistent frame pacing | 264/591 presentation intervals exceeded 16.67 ms | Play the heavy gameplay section and capture frame timing using Unity Profiler and Perfetto. | Galaxy S25 FE; versionCode unverified | In progress — 2026-12-05 | Investigate sprite shader differences and unnecessary rendering overhead. |
| BUG-003 | S3 | Upgrade purpose is unclear | 2/4 survey respondents | Open gameplay and inspect the upgrade button without prior knowledge of its purpose. | Samsung survey devices; versionCode unverified | Open | Add a descriptive upgrade label. Workaround: explain the upgrade during testing. |
| BUG-004 | S3 | Visual feedback could be improved | 1/4 survey respondents | Play the game and observe interaction feedback. Exact interaction requiring improvement was not established. | Samsung survey device; versionCode unverified | Open | Improve feedback where appropriate. Existing gameplay remains usable. |
| BUG-005 | S3 | Potential unnecessary UI overdraw | Observed in one Editor visualisation | Enable Scene View overdraw and inspect overlapping UI elements and backgrounds. | Unity Editor; Android impact unverified | Open | Review overlapping elements. Remove unnecessary layers without changing gameplay. |

No unresolved S1 blockers were identified during
the recorded tests.

BUG-002 is provisionally classified as S2 because
it affects the performance target. Spikes above
the lab's 33 ms S2 threshold have not yet been
established.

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

## Priority Fix 1 — Upgrade Button Input Conflict

### Status

In progress — 5 December 2026.

### Evidence

Two of four survey respondents reported that
pressing the upgrade button also triggered
gravity reversal.

This represents 50% of the recorded respondents.

### Planned Fix

Prevent gameplay input from being processed
when the player interacts with a UI button.

### Before Measurements

| Window | Average frame time | p99 |
|---|---:|---:|
| 0–10 seconds | Pending | Pending |
| 10–20 seconds | Pending | Pending |
| 20–30 seconds | Pending | Pending |

### After Measurements

| Window | Average frame time | p99 |
|---|---:|---:|
| 0–10 seconds | Pending | Pending |
| 10–20 seconds | Pending | Pending |
| 20–30 seconds | Pending | Pending |

### Functional Acceptance Criteria

- Upgrade button purchases the intended upgrade.
- Pressing the upgrade button does not reverse gravity.
- Normal gameplay input continues to work.
- Coin balance and upgrade level remain correct.
- No measurable performance regression.

### Resolution

Pending implementation and re-testing.

### Fixed Build versionCode

Pending.

## Priority Fix 2 — Rendering Overhead

### Status

In progress — 5 December 2026.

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

Rendering and presentation overhead was
identified as the main optimisation target.

GPU timing was unavailable because AGI replay
profiling failed on the Samsung Xclipse 940.

The frame cannot be conclusively classified
as CPU-bound or GPU-bound.

### Planned Fix

- Review Sprite-Lit-Default materials.
- Use Sprite-Unlit-Default where lighting
  is unnecessary.
- Reduce unnecessary shader changes.
- Preserve the existing visual appearance.
- Re-test using identical gameplay conditions.

### Before Measurements

| Window | Average frame time | p99 |
|---|---:|---:|
| 0–10 seconds | Pending | Pending |
| 10–20 seconds | Pending | Pending |
| 20–30 seconds | Pending | Pending |

### After Measurements

| Window | Average frame time | p99 |
|---|---:|---:|
| 0–10 seconds | Pending | Pending |
| 10–20 seconds | Pending | Pending |
| 20–30 seconds | Pending | Pending |

### Acceptance Criteria

- Reduced rendering overhead or improved p99.
- No visual regressions.
- No gameplay regressions.
- Same device and gameplay section used for testing.

If the optimisation produces no measurable
improvement, record the result and revert it.

### Resolution

Pending implementation and re-testing.

### Fixed Build versionCode

Pending.

## Evidence Links

- [Pack 3 survey analysis](survey.md)
- [Raw survey responses](../CA3/survey/responses-2026-11-25.csv)
- [Tagged survey responses](../CA3/survey/responses-tagged-2026-11-25.csv)
- [AGI and Unity analysis](../CA3/perf/agi-2026-11-23.md)
- [Perfetto analysis](../CA3/perf/perfetto-2026-11-23.md)
- [ResumeGuard test results](../CA3/qa/resume-tests.md)

## Known Limitations

- Survey sample contains four respondents.
- Android versionCode requires verification.
- GPU timing was unavailable during AGI replay.
- Editor overdraw does not establish Android GPU cost.
- Presentation intervals are not confirmed dropped frames.
- FrameTimeSampler measurements are pending Part C.

## Conclusion

The upgrade input conflict and rendering overhead
were selected as the two priority fixes.

Previously identified lifecycle and persistence
risks have been addressed through Week 11 Lab A.

Remaining minor issues will be reviewed after
the two priority fixes have been implemented
and re-tested.