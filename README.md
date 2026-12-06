# MobileGame — Dashline

**Game:** Dashline — 2D Gravity-Reversal Endless Runner  
**Engine:** Unity 6.6 (6000.6.0f1)  
**Platform:** Android  
**CA3 release:** 1.0.0 (versionCode 11)  
**Package:** `com.jason.mobilegame`

## Game overview

Dashline is a 2D runner in which the player reverses gravity between the floor and ceiling to avoid obstacles. The objective is to survive for 120 seconds while collecting coins and earning points. Coins can be spent on upgrades that increase movement speed and score rewards. The game uses a geometric visual style and includes main menu, gameplay, results, pause/resume, local progress saving and selectable performance settings.

## Controls

| Action | Control |
|---|---|
| Reverse gravity | Tap the gameplay area |
| Pause / resume | On-screen Pause / Resume controls |
| Restart | Retry on the result screen |
| Purchase upgrade | Upgrade button, using collected coins |
| Quality and haptics | Settings menu |
| Build information | About panel from the main menu |

## Device targets and release verification

| Setting | Value |
|---|---|
| Primary device | Samsung Galaxy S25 FE (SM-S731B) |
| OS | Android 16 (API 36) |
| CPU / GPU | Exynos 2400 / Xclipse 940 |
| Graphics API | Vulkan (recorded on primary device) |
| Architecture | ARM64 release build configuration |
| Minimum SDK | 26 (Android 8.0), verified by ADB |
| Target SDK | 36, verified by ADB |
| Default performance target | 60 FPS |
| Release APK | `Builds/Final/Dashline-1.0.0-arm64.apk` |

The installed release on the primary phone reported versionName 1.0.0, versionCode 11, minSdk 26 and targetSdk 36. The DEBUGGABLE flag was absent. The APK is 33,537,290 bytes (31.98 MiB). A single cold launch returned `Status: ok`, `LaunchState: COLD` and `TotalTime: 149` ms. Second-device verification and the complete final-release smoke test are not yet documented. Minimum SDK is a configuration value, not proof of compatibility with every supported Android version.

## Build and installation

### Development profile

Use the Android development configuration for Unity Profiler, logcat and diagnostic measurements. Historical development measurements are not final-release benchmarks.

### Release profile

1. Clone the repository and open it in Unity Hub using Unity 6.6 (6000.6.0f1). Install Android Build Support, SDK, NDK and OpenJDK through Unity Hub if needed.
2. Open **File → Build Profiles**, select Android and verify the required menu, gameplay and result scenes are enabled.
3. In **Project Settings → Player → Android**, use the settings below.

| Setting | CA3 release value |
|---|---|
| Product name | Dashline |
| Package | `com.jason.mobilegame` |
| Version | 1.0.0 |
| Bundle Version Code | 11 |
| Scripting Backend | IL2CPP |
| Target architecture | ARM64 |
| Minimum API | Android 8.0 (API 26) |
| Target API | Automatic (highest installed; final APK resolved to 36) |
| Development Build / Autoconnect Profiler | Off |
| Deep Profiling / Script Debugging | Off |
| Build App Bundle | Off |

4. Under Publishing Settings, enable Custom Keystore and select the original CA1 release keystore and its existing alias. Enter credentials locally. Keep the keystore, passwords and backup outside Git. The signing certificate identity and full build log have not been independently audited here.
5. Check the adaptive icon, About panel and BuildInfo asset. The build date, Git hash and versionCode should match the build being produced. Remove developer-only FPS/thermal overlays, FrameTimeSampler and DebugShotButton from the release configuration; retain the underlying performance system and coursework source scripts. Verify no Quit/Exit UI remains.
6. Build the APK to `Builds/Final/Dashline-1.0.0-arm64.apk`. For subsequent changed builds, increase versionCode and update BuildInfo accordingly. Keep APKs and videos out of Git.

### Install and verify

From PowerShell in Android SDK platform-tools, with USB debugging enabled and one phone connected:

```powershell
.\adb.exe devices -l
.\adb.exe install -r "C:\MobileGame\Builds\Final\Dashline-1.0.0-arm64.apk"
.\adb.exe shell dumpsys package com.jason.mobilegame | Select-String "versionCode|versionName|minSdk|targetSdk"
.\adb.exe shell dumpsys package com.jason.mobilegame | Select-String "requested permissions:" -Context 0,8
.\adb.exe shell dumpsys package com.jason.mobilegame | Select-String "DEBUGGABLE"
.\adb.exe shell am force-stop com.jason.mobilegame
.\adb.exe shell am start -W com.jason.mobilegame/com.unity3d.player.UnityPlayerGameActivity
```

The path assumes the repository is cloned to `C:\MobileGame`. The DEBUGGABLE search should return no output. For manual sideloading, transfer the APK to the phone and allow installation from the relevant source if Android requests it. A signing-key mismatch may require uninstalling an older build, which deletes its local progress.

On each test phone, check the launcher icon, About information, complete gameplay session, Home/return, Back navigation, pause/resume, progress persistence and absence of developer overlays. Record results in the release checklist rather than assuming a pass.

## Performance and quality settings

The DeviceTier system selects a quality tier using memory and CPU core count. Players can choose Auto, Low, Mid or High. Auto selected Mid on the primary phone in historical testing. The following are the previously documented tier settings; they have not been independently remeasured on the final APK.

| Setting | Low | Mid | High |
|---|---|---|---|
| Render scale | 0.75 | 0.9 | 1.0 |
| MSAA | Off | 2× | 4× |
| Shadows | Off | 20 m / 1024 | 40 m / 2048 |
| Target FPS | 30 | 60 | 60 |

## Performance evidence

| Measurement | Result | Context |
|---|---|---|
| Cold start | 484 ms | Week 5 median, development build |
| Cold start | 374 ms | Week 8 single launch |
| Cold start | 149 ms | Final release, single launch |
| APK size | 57.44 → 31.98 MiB | Week 5 vs final release |
| Mean frame time | 16.74 ms | Latest Week 11 development sampling |
| Highest window p99 | 16.88 ms | Latest Week 11 development sampling |
| Near-end thermal p99 | 17.08 ms | Week 7 ten-minute soak, historical build |
| Total PSS | 388.6 MiB | Week 9 retest, profiler disconnected |

The final APK is approximately 44.3% smaller than the Week 5 APK; the single final cold launch is approximately 69.2% shorter than the Week 5 median. Different build configurations and sample counts prevent causal attribution. The Week 11 input fix prevented Upgrade taps from reversing gravity; functional regression tests were reported as passed. The highest window p99 was 16.88 ms before that fix and 17.03 ms in the subsequent capture. After the pause-menu correction and shader changes it was 16.88 ms. These are individual-window percentiles, not pooled percentiles. The shader effect was not isolated or reproduced in a controlled repeat.

AGI frame capture succeeded but replay failed on the Xclipse 940; Unity Profiler and Perfetto supplied fallback evidence. A selected CPU frame measured 20.39 ms, including 8.53 ms presentation wait. GPU execution time was unavailable, so no definitive CPU/GPU bottleneck classification is claimed. Selected-frame GC allocation increased from 99 B in Week 5 to 455 B in Week 11; different captures do not establish the cause. Removing debug UI is a release action, not proof of a measured GC improvement. Final-release GC and sustained thermal performance remain unmeasured.

## Data storage and telemetry

Gameplay progress and settings are stored locally using PlayerPrefs. Telemetry events such as `session_start`, `level_start`, `level_complete`, `level_fail` and `upgrade_purchased` are recorded in Unity logs and local `telemetry.log`. Development telemetry may be manually exported for analysis; no automatic remote analytics upload is documented. Gameplay does not require internet access, although the installed APK retains the INTERNET permission. VIBRATE supports haptics; the internal dynamic receiver permission protects Android broadcast receivers. See the [privacy statement](docs/privacy-statement.md) for details.

## Known issues and limitations

- Onboarding and upgrade purpose remain UX concerns; survey feedback identified upgrade clarity and visual feedback issues. Resolution is not confirmed.
- Previous feedback identified undersized touch targets and Upgrade placement over the play lane. The input conflict was fixed, but target dimensions and placement have not been independently verified as corrected.
- Pause-menu visibility was reported fixed; final-release regression evidence remains to be recorded.
- Rendering optimisation benefit is provisional; GPU timing, GC root cause and final-release sustained performance remain unverified.
- Survey participation was four responses against a target of ten, limiting generalisability.
- Second-phone compatibility and final-release smoke-test results are pending documentation.

See the [bug register](docs/QA/bugs.md) for severity, reproduction, status and evidence. Historical resilience tests passed; this is not a claim that the release is defect-free.

## CA3 evidence and submission

| Document | Purpose |
|---|---|
| [Release checklist](docs/QA/release-checklist.md) | Build settings, permissions and installed release verification |
| [Performance](docs/QA/performance.md) | Historical baselines, fixes and release measurements |
| [Test plan](docs/QA/test-plan.md) | Resilience and regression testing |
| [Bug register](docs/QA/bugs.md) | Known issues and fixes |
| [Survey analysis](docs/QA/survey.md) | Playtest findings and limitations |
| [Privacy statement](docs/privacy-statement.md) | Local storage, telemetry and permissions |
| [Resume tests](docs/CA3/qa/resume-tests.md) | Lifecycle evidence |
| [Perfetto analysis](docs/CA3/perf/perfetto-2026-11-23.md) | Frame pacing evidence |
| [AGI analysis](docs/CA3/perf/agi-2026-11-23.md) | Rendering investigation and fallback |

The CA3 release package is intended to contain the signed APK and `Builds/Final/final-playthrough.mp4` (90 seconds or less), with the QA dossier and reflective journal retained in the repository/submission. The video, second-device evidence and final release tag `v1.0-CA3` are not confirmed complete at the time of this update. Keep generated builds, videos and large raw profiler captures outside Git where practical; retain concise evidence summaries and provide required raw evidence through the submission or release attachments. Existing tracked large files require a separate repository audit; adding ignore rules alone does not remove tracked files.

## AI assistance

ChatGPT assisted with Unity troubleshooting, interpretation of performance measurements and drafting technical documentation. Reported test results and limitations are distinguished from recommendations and unverified settings. Final responsibility for implementation, verification and submitted work remains with the developer.
