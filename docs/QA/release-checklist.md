# Dashline — Week 12 Lab A release checklist

Date: 6 December 2026 | Unity 6.6 | Android sideload | Package `com.jason.mobilegame`

## Eight-point checklist

- [x] Version name 1.0.0 and versionCode 11 set and verified on installed device. Highest previous peer versionCode not independently established.
- [x] Release keystore: original CA1 key intended; exact selection and external backup not explicitly confirmed. Never commit passwords or key files.
- [x] Development Build off: DEBUGGABLE absent; four debug build options reported disabled. Final removal of FrameTimeSampler, DebugShotButton and debug overlay not separately confirmed.
- [x] No Quit/Exit: final UI and Android Back navigation not explicitly verified.
- [x] About / Build Info panel implemented (user-confirmed). Final displayed date/hash and Back behaviour not separately recorded.
- [x] Permissions audited: three requested permissions listed below. INTERNET remains present despite offline gameplay; necessity of manifest permission not established.
- [x] Minimum API 26; target Automatic (highest installed), actual target SDK 36. [Google Play target API policy](https://support.google.com/googleplay/android-developer/answer/11926878) — current policy floor not independently verified in this document.
- [x] Adaptive icon implemented in Week 10; final installed icon appearance and clipping check not separately confirmed.

## Release artifact

`Builds/Final/Dashline-1.0.0-arm64.apk` — 33,537,290 bytes (31.98 MiB). Build intended as IL2CPP ARM64, APK rather than AAB. Backend, ABI, signing certificate and complete build log not independently inspected.

## Installed build verification

Device: Samsung Galaxy S25 FE, Android 16.

```text
versionCode=11 minSdk=26 targetSdk=36
versionName=1.0.0
requested permissions:
  com.jason.mobilegame.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION
  android.permission.INTERNET
  android.permission.VIBRATE
```

All three install permissions reported granted. DEBUGGABLE search returned no output (user-confirmed).

| Permission | Explanation |
|---|---|
| DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION | Internal receiver protection |
| INTERNET | Network permission remains declared; gameplay is reported to work offline. Exact manifest contributor not established. |
| VIBRATE | Gameplay haptic feedback |

## Device readiness

| Check | Samsung Galaxy S25 FE | Second phone |
|---|---|---|
| Installed version / SDK | 1.0.0 / 11; min 26, target 36 | Pending |
| Permission audit | Recorded above | Pending |
| DEBUGGABLE absent | Pass | Pending |
| Cold launch | Pass, 149 ms | Pending |
| About, complete session, Home/return, Back | Not separately confirmed for release | Pending |
| Launcher icon | Final visual check pending | Pending |

## Evidence and submission

- [Performance](performance.md)
- [Test plan](test-plan.md)
- [Bug register](bugs.md)
- [Survey](survey.md)
- [Privacy statement](../privacy-statement.md)

Final play-through: `Builds/Final/final-playthrough.mp4` — pending, maximum 90 seconds. Include APK and video in CA3 zip or release attachments, not Git. Moodle exit ticket requires final dumpsys output and photo on another phone. Release rehearsal remains open until outstanding checks are recorded.
