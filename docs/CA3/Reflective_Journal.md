# Dashline - CA3 Reflective Development Journal

**Module:** Mobile Game Development  
**Final release:** 1.0.0 (versionCode 11)  
**Date:** 6 December 2026

## 1. Project direction and timeline of decisions

I narrowed Dashline’s endless-runner controls to a single tap reversing gravity between floor and ceiling. This reduced touchscreen complexity and kept the vertical slice manageable. I prioritised survival, coin collection, upgrades, failure and retry over additional abilities. However, a technically functioning mechanic is not necessarily a well-communicated mechanic.

During Weeks 3–5, I established a 60 FPS target, introduced frame-time sampling and pooled obstacles and coins. I also implemented asynchronous scene transitions and a 120-second survival objective. The Week 5 playtest exposed two weaknesses: the tester did not immediately understand the tap control or whether survival mattered more than collecting coins. I identified an introductory instruction and visible timer as possible solutions, but did not establish that these changes were delivered and validated. In retrospect, I prioritised technical completion over resolving observed usability problems.

In Week 6, I reduced the coin reward from ten to five per pickup. The original economy allowed an upgrade within approximately 15 seconds; after tuning, the first upgrade typically became affordable after 20–30 seconds in my observations. Since upgrades increase movement speed as well as score rewards, excessive purchasing accelerated difficulty before players could become comfortable with gravity reversal. This was a useful scope-preserving change: adjusting an existing system offered more value than adding another mechanic. The timings were informal observations rather than a controlled economy study.

Weeks 7–9 shifted my attention towards sustained performance and Android resilience. I introduced Balanced and High FPS modes, configurable quality tiers and lifecycle testing. Weeks 10–12 focused on store presentation, feedback, rendering investigation and release preparation. My CA2 feedback made clear that these technical achievements were undermined by visible diagnostics, small touch targets, unresolved onboarding and inconsistent documentation. I therefore treated CA3 as an opportunity to improve reliability and evidence quality rather than expand the feature list. The geometric art remained a scope constraint; promotional assets improved presentation but did not resolve the limited variety of the underlying game.

## 2. Technical deep-dive: asynchronous operations and save integrity

Android applications can lose foreground access or be stopped as users switch tasks (Android Developers, n.d.-a). Beyond pausing and saving, Week 11 exposed a broader risk: delayed operations could continue independently of the visible game state.

I used Unity Awaitables for asynchronous scene loading and delayed actions. Awaitables integrate asynchronous work with Unity's execution model (Unity Technologies, n.d.-a). In my SceneLoader, a loading guard prevents overlapping requests, while a progress display reflects the asynchronous operation. Cancellation required particular care. Cancelling the wait does not cancel an already-started Unity scene load. Leaving scene activation disabled could therefore strand the operation. I revised the cancellation path to permit activation and complete cleanup, including resetting the loading guard and hiding the progress interface. This is a deliberate compromise: it protects the loader from becoming stuck, but does not guarantee that a cancelled navigation request leaves the original scene unchanged. Normal transitions passed; cancellation-specific behaviour still deserves targeted verification.

For delayed gameplay actions, I introduced ResumeGuard and connected it to the shared lifecycle pause event. Cancellation tokens prevent an outstanding delay from completing after an interruption, and a completion flag prevents a one-off action from spawning twice. I also applied cancellation to the simulated purchase provider so an interrupted purchase would return failure rather than automatically award a reward. These changes manage operation lifetimes explicitly, although simulated purchases do not establish production billing reliability.

Save integrity required reviewing existing code rather than adding another independent saving mechanism. I found that wallet persistence used inconsistent PlayerPrefs keys across scripts. I consolidated saving and loading through Wallet and made WalletSave delegate to it. PlayerPrefs provides local preference storage, not encrypted or transactional storage (Unity Technologies, n.d.-b). It was proportionate for this prototype, but the absence of migration for older keys and the potential cost of frequent synchronous saves are limitations. I would test upgrades from older installed versions and profile saving before extending the economy.

Week 8 resilience testing passed six scenarios, including backgrounding, offline operation and low-memory handling. Week 9 repeated these scenarios three times on my own phone, producing 18 successful scenario executions, not 18 independently measured crash-free sessions. Week 11 regression testing also covered persistence and normal scene transitions. Without equivalent second-device evidence, compatibility claims remain limited.

## 3. Technical deep-dive: frame pacing and rendering

I initially relied too heavily on average FPS. At 60 FPS, the 16.67 ms average can conceal inconsistent presentation intervals, so I added p99 measurements and investigated expensive frames. Pooling was an early preventative measure: reusing obstacles and coins avoids repeated creation and destruction of those objects, consistent with Unity's pooling guidance (Unity Technologies, n.d.-c). The selected Week 5 capture showed zero allocations in the obstacle spawner and coin pool, although the complete frame still allocated 99 B.

The Week 7 thermal soak provided a more meaningful sustained baseline. Balanced mode averaged 16.67 ms before and after the ten-minute test, with selected p99 values of 16.90 and 17.08 ms. No thermal warnings were observed at the recorded checkpoints. Battery temperature decreased from 25.9°C to 23.4°C; I cannot attribute that change to optimisation because environmental and device conditions were not independently controlled. I used the near-end p99 to establish a CA3 target of 17.10 ms at minute ten.

In Week 11, Perfetto provided a different perspective through system tracing (Perfetto, n.d.). Across 591 intervals between Vulkan presentation events, the mean was 16.675 ms and p99 was 19.145 ms. These intervals are not confirmed displayed-frame durations, and their percentile is not directly interchangeable with Unity's frame sampler. Nevertheless, they challenged my assumption that a stable average meant consistently smooth presentation.

AGI captured a Vulkan frame but failed to replay it on the Xclipse 940 GPU. I used the Unity Profiler and Frame Debugger as fallback evidence. A selected CPU frame took 20.39 ms, including 15.91 ms in FinishFrameRendering and 8.53 ms waiting for presentation. The Frame Debugger identified separate lit and unlit sprite batches. I considered shader consistency a plausible optimisation, but presentation waiting alone cannot establish GPU saturation. Without GPU timing, I could not provide the CPU/GPU split requested in my earlier feedback.

The same selected frame allocated 455 B, compared with 99 B in Week 5. This increase deserved investigation rather than being hidden behind the average FPS. Diagnostic overlays generated strings repeatedly, making them a plausible allocation source. Removing them from the release was an appropriate design decision, but I did not capture a matched allocation profile afterwards. Consequently, I cannot claim that overlay removal eliminated the increase or achieved the zero-allocation target. My next investigation would compare allocation call stacks with diagnostics enabled and disabled under identical gameplay conditions.

## 4. Performance story and feedback-driven iteration

Four survey responses were available against the target of ten. Two respondents reported that pressing Upgrade also reversed gravity, and two found the upgrade purpose unclear. The first problem was actionable because a UI interaction could directly cause a gameplay failure. I added UI raycast filtering to the touch handler, checking the start and end positions of a tap against selectable UI elements. I also corrected a separate issue where the pause menu remained visible after resuming. Subsequent checks confirmed that upgrade interaction, gravity reversal, pause/resume and the relevant visual behaviour worked in development testing.

The frame sampler produced three ten-second windows per capture. Before the input fix, the mean of window averages was 16.74 ms and the highest window p99 was 16.88 ms. After the input fix, the corresponding values were 16.74 and 17.03 ms. Following the pause correction and a change from applicable lit sprite materials to unlit materials, they were 16.74 and 16.88 ms. The final p99 was 0.15 ms lower than the intermediate measurement, but the intervening pause fix and absence of controlled repeats prevent attributing the difference to shaders alone. These results support functional improvement without a substantial observed frame-time penalty, not a proven rendering optimisation. They also do not demonstrate the minute-ten thermal target on the final release.

Release preparation produced clearer measurable outcomes. The Week 5 APK occupied 57.44 MiB; the final APK occupies 31.98 MiB, a reduction of 44.3%. The earlier median cold launch was 484 ms, whereas the final release produced a single 149 ms cold launch, 69.2% lower. Android Debug Bridge provided the installed version, SDK levels and launch timing (Android Developers, n.d.-b). These are historical comparisons across different build configurations, not isolated experiments. The launch timing is also distinct from time to interactive.

The final package reports version 1.0.0, versionCode 11, minimum API 26 and target API 36. The DEBUGGABLE flag was absent. This is stronger evidence than relying on editor settings alone, but it does not prove signing-key continuity or that every debug UI object was removed. Second-phone verification and the final recording remain outstanding in the available evidence.

## 5. AI-Assisted Development Statement

I used ChatGPT to assist with troubleshooting Unity and C# issues, understanding error messages and preparing documentation templates. Its suggestions helped me identify potential solutions and organise technical evidence.

Not all suggestions were suitable for my project. For example, an input-handling suggestion caused a compiler error and required correction before testing. I reviewed and adapted the suggestions to suit Dashline's implementation.

I remained responsible for implementation, testing, performance measurements and the accuracy of the final documentation.

## 6. Critical reflection and next priorities

My strongest progress was in lifecycle reliability, release preparation and identifying input conflicts. My weakest area remained player-centred iteration. The survey was small and device-biased, and fixing accidental gravity reversal did not resolve upgrade placement, undersized touch targets or unclear onboarding. A technically stable runner can still frustrate new players. I would prioritise measuring touch targets, moving interactive controls away from the play lane and testing a concise tutorial with unfamiliar players before adding more content.

I would also design matched performance experiments before implementing changes, capture final-release thermal and allocation evidence, and test a second Android device. I would review tracked APKs and profiler captures, verify links and commit this journal alongside its evidence. My CA2 experience showed that documentation is part of engineering accountability: a consistent version, explicit known issues and reproducible measurements are more valuable than an unsupported claim of completion.

## References

Android Developers (n.d.-a) *The activity lifecycle*. Available at: https://developer.android.com/guide/components/activities/activity-lifecycle

Android Developers (n.d.-b) *Android Debug Bridge (adb)*. Available at: https://developer.android.com/tools/adb

Perfetto (n.d.) *Perfetto documentation*. Available at: https://perfetto.dev/docs/

Unity Technologies (n.d.-a) *Awaitable*. Unity 6 Scripting API. Available at: https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Awaitable.html

Unity Technologies (n.d.-b) *PlayerPrefs*. Unity 6 Scripting API. Available at: https://docs.unity3d.com/6000.0/Documentation/ScriptReference/PlayerPrefs.html

Unity Technologies (n.d.-c) *ObjectPool<T>*. Unity 6 Scripting API. Available at: https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Pool.ObjectPool_1.html

