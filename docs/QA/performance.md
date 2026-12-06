## Week 5 Lab A — Object Pooling Performance

**Device:** Samsung Galaxy S25 FE  
**Build:** Android Development Build with Profiler
**Date** 11 November 2026

| Metric | Result |
|---|---|
| Selected frame | 688 |
| CPU frame time | 17.26 ms |
| Total GC Alloc per frame | 99 B |
| PlayerLoop GC Alloc | 99 B |
| FinishFrameRendering GC Alloc | 48 B |
| NewInputUpdate GC Alloc | 17 B per occurrence |
| Total Used Memory | 200.4 MB |
| ObstacleSpawner GC Alloc | 0B |
| CoinPool GC Alloc | 0B |
| Runtime Instantiate calls | 0 |
| Average frame time during spawning | 16.68 ms |
| 99th percentile frame time | 16.95 ms |

**Optimisation:** Implemented object pooling for obstacles and coins, allowing objects to be reused instead of repeatedly instantiated and destroyed.

**Observation:** The selected spawning frame showed 0 B GC Alloc. This suggests the pooling system is avoiding managed allocations during the measured frame.

## Week 5 Lab B — Android Loading Performance

**Device:** Samsung Galaxy S25 FE  
**Build:** Android Development Build  
**Date:** 12 November 2026

| Metric | Result |
|---|---|
| Cold start — Run 1 | 588 ms |
| Cold start — Run 2 | 477 ms |
| Cold start — Run 3 | 484 ms |
| Median cold start | 484 ms |
| Cold-start budget | Under 5,000 ms — Met |
| Time to interactive — Run 1 | 2.33 s |
| Time to interactive — Run 2 | 2.34 s |
| Time to interactive — Run 3 | 2.32 s |
| Median time to interactive | 2.33 s |
| MenuScene load time | 170 ms, 170 ms, 151 ms |
| GameScene load time | 137 ms, 116 ms |
| ResultScene load time | 76 ms |
| APK size | 57.44 MiB (60,229,720 bytes) |

**Implementation:** Implemented a persistent `SceneLoader` using Unity `Awaitable`, with a loading screen and progress bar tracking `AsyncOperation.progress`. Added `MenuReady.cs` to measure time to interactive and a `Stopwatch` to record scene-loading times.

**Testing:** Performed three Android cold starts using ADB, force-stopping the application before each launch. All three launches reported `LaunchState: COLD`.

**Observation:** The median Android cold-start time was 484 ms, below the 5,000 ms budget. The median time to interactive was 2.33 seconds. Scene loading completed successfully, with `MenuScene` loading in 151–170 ms, `GameScene` in 116–137 ms, and `ResultScene` in 76 ms.

## Week 7 Lab B - Thermals

**Test:** 0, 5, 10-minute thermal soak on Android  
**Performance mode:** Balanced (60 FPS target, URP render scale 1.0)  

| Field | Value |
| :--- | :--- |
| Build ID and mode | v0.7.1 (95147e6), Balanced |
| Start temperature (°C) | **25.9°C** |
| End temperature (°C) and 10-minute delta | **23.4°C**, delta **−2.5°C** |
| Overlay level at minute 0 / 5 / 10 | 0.38 / 0.36 / 0.35 (all NoWarning) |
| First `ThrottlingImminent` (minute, logcat time) | Not observed |
| `Throttling` observed (yes/no, minute) | No throttling observed |
| Frame time before: mean / 99th (ms) | **16.67 ms / 16.90 ms** |
| Frame time after: mean / 99th (ms) | **16.67 ms / 17.08 ms** (17:59:13 logcat interval) |
| Conditions | Unplugged, brightness ~50%, case off, ambient temperature about 22 C |

### Findings

During the thermal soak, Dashline maintained an average frame time of approximately **16.67 ms**, consistent with the Balanced-mode 60 FPS target.

The selected near-end 99th-percentile frame time was **17.08 ms**, compared with **16.90 ms** before the soak, an increase of **0.18 ms**.

The supplied Adaptive Performance thermal events reported `NoWarning`, with normalized thermal levels between **0.35 and 0.38**. No thermal throttling was observed in those entries.

The battery temperature decreased from **25.9°C to 23.4°C**. This unexpected decrease is recorded as measured and should not be interpreted as proof that the device cooled under sustained load.

**Measurement note:** Frame-time values were obtained from the game's `[Baseline]` logcat output. The selected after value is a near-end interval measurement, not a separately calculated percentile across the entire 60-second after-Profiler capture.

### Evidence

- [Before Profiler capture](thermal-soak/before.data)
- [After Profiler capture](thermal-soak/after.data)
- [Thermal soak logcat](thermal-soak/logcat-soak.txt)
- [Minute 0 screenshot](thermal-soak/minute-00.png)
- [Minute 5 screenshot](thermal-soak/minute-05.png)
- [Minute 10 screenshot](thermal-soak/minute-10.png)


## Week 8 Lab B — Android Startup and Memory

**Date:** 15 November 2026  
**Game:** Dashline  
**Package:** `com.jason.mobilegame`  
**Version:** 0.8.0  
**Build ID:** cb6ecb43

| Metric | Result | Method |
|---|---|---|
| Cold-start time | 374 ms | `adb shell am force-stop`, then `am start -W` |
| Home-and-return time (HOT) | 45 ms | Home for 10 seconds, then `am start -W` |
| Total PSS memory | 345,835 KB (337.7 MiB) | `adb shell dumpsys meminfo` during gameplay |
| Total RSS memory | 407,392 KB (397.8 MiB) | `adb shell dumpsys meminfo` |

**Observations:** Android reported a successful cold launch and a HOT resume. Total PSS was approximately 337.7 MiB during the memory test. No conclusion about memory leaks can be drawn from this single measurement.

## Week 9 Lab A — Asset Memory Measurements

**Project:** Endless Runner — Dashline  
**Device:** Samsung Galaxy S25 FE  
**Platform:** Android

| Category | Budget | Measured | Inside budget? | Notes |
|---|---:|---:|---|---|
| Textures (Texture2D) | 32 MB | 5.1 MB | Yes | Filtered **Allocated Memory in Table** from the `texture2d` search; includes graphics-estimated, native, and small managed entries. Not a deduplicated texture footprint. |
| Audio (AudioClip) | 8 MB | 34.5 KB (approximately 0.0345 MB) | Yes | Filtered `audioclip` result from the Memory Profiler snapshot. |
| Managed memory | 32 MB | 3.2 MB | Yes | Managed memory reported from the snapshot. |
| Total PSS | 400 MiB | 388.6 MiB | Yes | Week 9 Android retest with the Unity Profiler disconnected. Approximately 11.4 MiB of headroom. |

**Memory budget definition:** These are provisional project-defined Week 9 budgets because no explicit peak-memory budget was identified in the available Week 3 documentation.

**Total PSS verification:**

- Week 8 baseline: 337.7 MiB.
- Week 9 initial measurement: 469.9 MiB (`TOTAL PSS: 481197 KB`).
- Week 9 retest with Profiler disconnected: 388.6 MiB (`TOTAL PSS: 397908 KB`).
- The non-profiled retest is within the 400 MiB budget.
- The difference between measurements may reflect profiling overhead or differences in runtime conditions; it does not establish a memory leak.

### Additional Week 9 measurements

| Metric | Result |
|---|---|
| Mean frame time | 16.68 ms |
| Highest reported window p99 | 16.88 ms |
| Measurement duration | Approximately 3 minutes 30 seconds |
| Reporting windows | 22 |
| Batches | 365–387 |
| SetPass calls | 6 |
| Draw calls | Not independently confirmed |
| Week 3 SetPass calls | 5 |
| Week 7 mean frame time | 16.67 ms |
| Week 7 p99 frame time | 16.90 ms before thermal soak; 17.08 ms near end |

**Observation:** Week 9 frame times remained close to the 60 FPS target. SetPass calls increased from 5 in the Week 3 selected capture to 6 in Week 9. The captures may differ in scene content and profiling conditions, so this does not establish a rendering regression.

The Week 9 p99 value is the highest reported percentile from individual logging windows, not a percentile recalculated across the entire recording.

### Device-tier verification

- **Auto selection:** `tier=Mid` appeared in Android logcat on two launches (15 November 2026, 16:23:07 and 16:23:44).
- **Manual Low override on Android:** Not independently confirmed in the provided logcat output.

### Art pass

- **Style:** Minimalist geometric 2D greybox art pass.
- **Palette:** Player `#21C7C7`; obstacles `#FF5C5C`; floor/ceiling `#455A75`;.
- **Sprite atlases:** Not yet required for the existing greybox shapes; revisit when imported sprites are added.

### Week 9 Lab A — Android Frame-Time Results

- **Device:** Samsung Galaxy S25 FE
- **Automatically selected tier:** Mid
- **Target frame rate:** 60 FPS
- **Measurement:** Unity Baseline logger
- **Duration:** Approximately 3 minutes 30 seconds
- **Reporting windows:** 22
- **Mean of reported average frame times:** 16.68 ms
- **Highest reported window p99:** 16.88 ms
- **Frame-time stability:** Close to 60 FPS target
## Week 11 Lab A — Rendering and frame pacing

Device: Samsung Galaxy S25 FE, Android 16, Vulkan. Development capture; numeric versionCode not supplied.

| Metric | Result |
|---|---:|
| Selected CPU frame | 20.39 ms |
| FinishFrameRendering | 15.91 ms |
| Gfx.WaitForPresentOnGfxThread | 8.53 ms |
| Selected frame GC allocation | 455 B |
| SetPass calls | 7 |
| Estimated draw calls | 13 |
| Perfetto mean presentation interval | 16.675 ms |
| Perfetto p99 presentation interval | 19.145 ms |
| Worst presentation interval | 20.574 ms |
| Intervals exceeding 16.67 ms | 264/591 |

AGI capture succeeded but replay failed on Samsung Xclipse 940. Unity Profiler, Frame Debugger and Perfetto were used as fallback evidence. GPU timing was unavailable; CPU/GPU bottleneck classification is not established. Presentation intervals are not confirmed dropped frames. Frame Debugger identified separate lit and unlit sprite batches (5 and 3 draws respectively).

## Week 11 Lab B — Before and after fixes

Date: 5 December 2026. Game version: 0.10.0. Android Development Build, same device, 60 FPS target. FrameTimeSampler records three 10-second windows using unscaled delta time.

| Capture | Window 1 avg / p99 (ms) | Window 2 avg / p99 (ms) | Window 3 avg / p99 (ms) | Mean of averages (ms) | Highest window p99 (ms) |
|---|---|---|---|---:|---:|
| BUG-001 before | 16.87 / 16.88 | 16.68 / 16.88 | 16.67 / 16.85 | 16.74 | 16.88 |
| BUG-001 after / provisional BUG-002 before | 16.89 / 17.03 | 16.67 / 16.83 | 16.67 / 16.86 | 16.74 | 17.03 |
| BUG-002 after | 16.87 / 16.88 | 16.67 / 16.86 | 16.67 / 16.85 | 16.74 | 16.88 |

BUG-001: UI raycast filtering resolved unintended gravity reversal when pressing Upgrade. Highest window p99 increased 0.15 ms; mean remained stable. Functional fix retained. Pause menu visibility was subsequently corrected (BUG-011).

BUG-002: applicable lit sprite materials were changed to unlit where lighting was unnecessary. Highest window p99 decreased 0.15 ms (0.88%) relative to the provisional baseline. All five functional regression checks passed. The baseline predates the pause menu correction, so the change cannot be attributed solely to shaders. Repeat controlled comparison and final retention decision were not recorded. Post-change SetPass, memory, GC and thermal measurements were not supplied.

## Budget and acceptance summary

| Metric | Evidence | Assessment |
|---|---|---|
| Cold start under 5 s | Week 5 median 484 ms; Week 8 374 ms | Met on historical builds |
| PSS <= 400 MiB (provisional) | Week 9 retest 388.6 MiB | Met on historical retest |
| Balanced p99 <= 17.10 ms at minute 10 | Week 7 near-end 17.08 ms | Historical near-end interval within target |
| Latest short gameplay p99 | 16.88 ms | Within numeric threshold; not a new 10-minute soak |
| Latest functional regression checks | 5/5 PASS | User-confirmed |

All p99 comparisons use the highest reported window percentile where specified, not a pooled percentile. Different capture methods and build versions are not directly interchangeable. The numeric Android versionCode for the historical development captures remains unverified. Final release versionCode 11 is verified below. Sampler removal was not independently inspected.

## CA3 evidence links

- [Perfetto analysis](../CA3/perf/perfetto-2026-11-23.md)
- [Perfetto trace](../CA3/perf/pace.pftrace)
- [AGI and Unity analysis](../CA3/perf/agi-2026-11-23.md)
- [Bug register](bugs.md)
- [Test plan](test-plan.md)

Historical thermal evidence links above are preserved from the original baseline; their relative locations should be interpreted from the original baseline directory. No new thermal or memory captures are claimed.


## Week 12 Lab A — Final release rehearsal (6 December 2026)

| Field | Result |
|---|---|
| APK | `Builds/Final/Dashline-1.0.0-arm64.apk` |
| Size | 33,537,290 bytes (31.98 MiB) |
| Version name / code | 1.0.0 / 11 |
| Minimum / target SDK | 26 / 36 |
| DEBUGGABLE | Absent (user-confirmed empty ADB search) |

| Device | Android | versionCode | Cold start TotalTime | Session note |
|---|---|---|---|---|
| Samsung Galaxy S25 FE | 16 | 11 | 149 ms | Successful cold launch; complete release smoke-test results not separately supplied |
| Second phone | Pending | Pending | Pending | Installation and session verification outstanding |

ADB reported `Status: ok`, `LaunchState: COLD`, `TotalTime: 149`, `WaitTime: 150`, and `Complete` after force-stop. Activity: `com.jason.mobilegame/com.unity3d.player.UnityPlayerGameActivity`.

The 149 ms single cold launch is below the 5,000 ms budget and 69.2% below the Week 5 median of 484 ms (60.2% below the Week 8 single result of 374 ms). APK size decreased approximately 44.3% from 57.44 MiB. Build configurations and sample counts differ; these are descriptive comparisons, not controlled causal measurements. No new release GC, memory, thermal or p99 measurements are claimed.

See [release checklist](release-checklist.md). Second-device results and final recording remain outstanding.
