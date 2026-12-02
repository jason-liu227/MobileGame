# CA2 Reflective Development Journal — Dashline

**Module:** Mobile Game Development  
**Project:** Dashline — Gravity-Reversal Endless Runner  
**Engine:** Unity 6.6  
**Platform:** Android  
**Test device:** Samsung Galaxy S25 FE, Android 16  
**Submission date:** 15 November 2026

## 1. Weekly Development Summary

### Week 5 — Gameplay, Pooling and Loading

- Implemented object pooling for obstacles and coins to avoid repeatedly creating and destroying objects during gameplay.
- Completed a playable gravity-reversal lane with a 120-second survival objective, collision-based failure, a result screen and retry functionality.
- Implemented asynchronous scene loading using Unity `Awaitable` and a loading progress bar.
- Recorded an average gameplay frame time of 16.68 ms and a 99th-percentile frame time of 16.95 ms during spawning tests.
- Measured a median Android cold start of 484 ms and a median time to interactive of 2.33 seconds.
- Identified playtest confusion about the gravity-reversal controls and the survival objective.

### Week 6 — Economy and Telemetry

- Implemented and balanced the coin collection, spending and upgrade loop.
- Reduced coin rewards from 10 to 5 per pickup after testing showed that upgrades were becoming available too quickly.
- Implemented five local telemetry events covering sessions, attempts, completion, failure and purchases.
- Verified local persistence of coins and upgrades across application relaunches.
- Documented the telemetry events and considered ethical monetisation risks without adding real-money purchasing.

### Week 7 — Performance Modes and Thermals

- Integrated Unity Adaptive Performance and its Android provider.
- Added Balanced and High FPS modes with different frame-rate targets and render scales.
- Recorded Android performance measurements and Adaptive Performance events.
- Completed a ten-minute thermal soak, recording temperatures, warning levels and frame times.
- Observed no thermal throttling in the recorded events and maintained approximately 16.67 ms average frame time.

### Week 8 — Release Preparation and Android Resilience

- Prepared and tested Android build version 0.8.0.
- Measured a cold-start sample of 374 ms, a HOT return of 45 ms and Android Total PSS of 337.7 MiB.
- Tested six Android resilience scenarios, including backgrounding, Airplane Mode, orientation, Battery Saver and low-memory handling.
- Completed ten Home-and-return cycles without an observed freeze or black screen.
- Reviewed Android logcat for selected crash and error signatures, with no matching crashes or ANRs found during the recorded tests.

### Week 9 — Quality Tiers and Memory Budgets

- Configured Low, Mid and High rendering-quality tiers with separate URP settings.
- Implemented automatic tier selection using device memory and processor-core information.
- Added a settings dropdown allowing Auto, Low, Mid and High selections.
- Applied a minimalist geometric colour palette to the existing gameplay lane.
- Measured texture, audio, managed memory and Android PSS usage.
- Recorded a mean frame time of 16.68 ms on the automatically selected Mid tier.

## 2. Structured Reflection

### Description — What Changed and Why?

Dashline began as an endless runner concept based on avoiding obstacles. During development, the design became a more focused gravity-reversal game in which the player taps to move between the floor and ceiling. This gave the project one central mechanic that could be tested and improved rather than several competing movement systems.

I prioritised completing a playable vertical slice with a clear beginning, gameplay objective and result. The Week 5 implementation included a 120-second survival condition, collision-based failure and retry functionality. This was a practical scope decision: a complete, repeatable experience was more valuable for CA2 than adding features that could not be tested properly.

The design also changed after playtesting. A tester did not immediately understand that tapping reversed gravity and was uncertain whether collecting coins or surviving was the main objective. These observations showed that implementing a mechanic does not automatically make it understandable. I identified clearer control instructions and a visible survival objective as improvements to prioritise.

The economy required similar adjustment. Initially, collecting 10 coins per pickup allowed upgrades to become available too quickly. I reduced the reward to 5 coins because upgrades increase obstacle movement speed and could otherwise make the game difficult before the player had learned the controls.

### Evaluation — What Worked and What Did Not?

The strongest technical improvement was the move towards more predictable runtime behaviour. Object pooling reduced the need to instantiate obstacles and coins repeatedly. In the Week 5 selected spawning frame, the obstacle spawner and coin pool recorded 0 B of GC allocation, with no runtime Instantiate calls observed. The average spawning frame time was 16.68 ms, close to the 60 FPS target.

Asynchronous scene loading also worked as intended during the recorded tests. The median Android cold-start measurement was 484 ms, while time to interactive was 2.33 seconds. This distinction matters because launching an Android activity is not the same as having a usable menu. Measuring both gave me a better understanding of the player's waiting time.

Android resilience testing was another positive result. The Week 8 test plan recorded six passing scenarios and ten successful background-and-return cycles. This increased my confidence that the game could survive normal mobile interruptions without losing progress.

However, not every measurement was conclusive. In Week 3, the worst selected frame took 17.05 ms on the main thread, but 11.44 ms was attributed to `WaitForTargetFPS`. This represents frame pacing rather than proof of expensive gameplay processing. Comparing render scales of 1.0 and 0.5 did not establish a clear CPU or GPU bottleneck.

The Week 9 memory results also required care. The initial Android PSS reading was approximately 469.9 MiB, above the provisional 400 MiB budget. A later measurement with the Unity Profiler disconnected was 388.6 MiB. Although the retest met the budget, the difference cannot automatically be attributed to profiling overhead or interpreted as evidence of a memory leak.

### Analysis — Problem, Approach and Outcome

A recurring challenge was deciding which optimisations were justified by evidence. The Week 3 profiling investigation demonstrated that a frame slightly exceeding 16.67 ms does not necessarily identify a CPU bottleneck. Frame pacing, graphics waiting and profiling conditions must be considered before changing code or rendering settings.

I therefore focused on changes with clear practical benefits. Object pooling addressed repeated allocation and object-creation work during spawning. The selected Week 5 frame showed 0 B GC allocation in the pooled spawners. This supports the conclusion that those components avoided managed allocations in that frame, although it does not prove that the entire game was allocation-free.

The economy balancing problem was different because it concerned player experience rather than processor usage. Reducing coin rewards from 10 to 5 delayed upgrades and made difficulty progression more gradual. The Week 6 pacing notes recorded a first upgrade after approximately 20–30 seconds following the adjustment. This gave the player more time to learn the core mechanic before speed increases became significant.

For device performance, Week 7 introduced selectable frame-rate modes and Adaptive Performance monitoring. The ten-minute thermal test recorded an average frame time of approximately 16.67 ms both before and near the end of testing. The selected p99 values changed from 16.90 ms to 17.08 ms, a small increase of 0.18 ms. No throttling was observed in the recorded thermal events. These results suggest stable performance under the tested conditions, not guaranteed stability on every Android device.

Week 9 extended this work through automatic Low, Mid and High quality tiers. On the Samsung Galaxy S25 FE, Android logcat confirmed automatic Mid-tier selection. The Week 9 mean frame time was 16.68 ms, similar to earlier 60 FPS measurements. The Memory Profiler recorded approximately 5.1 MB of filtered Texture2D allocations, 34.5 KB of AudioClip allocations and 3.2 MB of managed memory. All were below the provisional category budgets.

One important limitation remains: I have not established a fully equivalent before-and-after CPU/GPU comparison proving that a particular rendering bottleneck was fixed. The pooling measurements demonstrate a targeted allocation improvement, but I should not present that as a proven overall frame-time reduction.

### Action — What I Would Do Next for CA3

For CA3, my first priority would be improving onboarding. The Week 5 playtest identified confusion about both the tap-to-reverse control and the survival objective. I would add a short instruction before the first run and make the remaining survival time more prominent. I would then repeat the playtest to check whether new players understand the mechanic without verbal assistance.

My second priority would be completing a more controlled performance comparison. I would capture equivalent gameplay windows with consistent obstacle loads, render settings and profiling conditions. I would record CPU and GPU timings, draw calls, GC allocations and memory so that any claimed optimisation could be supported by before-and-after measurements.

I would also investigate the relatively small Android memory headroom. The Week 9 non-profiled PSS measurement was 388.6 MiB against a provisional 400 MiB budget. Repeating the measurement across longer sessions and different gameplay states would help determine whether the result is stable.

Finally, I would test quality-tier overrides and gameplay behaviour on additional Android devices. The Samsung results provide a useful baseline, but one device cannot demonstrate compatibility across different hardware, refresh rates and memory capacities.

## 3. Conclusion

Developing Dashline taught me that a successful mobile vertical slice requires more than a working gameplay mechanic. The game must explain itself clearly, remain responsive, preserve progress and behave predictably under mobile constraints.

The most useful change in my development process was relying more on measured results. Profiling helped identify where conclusions were justified and where further investigation was needed. Playtesting showed that technical correctness does not guarantee a clear player experience.

For CA3, I would continue using this evidence-led approach, prioritising onboarding, controlled performance comparisons and broader Android testing rather than adding features without a demonstrated need.

## 4. References

Unity Technologies (2026) *Unity 6.6 Manual and Scripting API*. Available at: https://docs.unity3d.com/ (Accessed: 15 November 2026).

Unity Technologies (2026) *Unity Profiler and Memory Profiler documentation*. Available at: https://docs.unity3d.com/ (Accessed: 15 November 2026).

OpenAI (2026) *ChatGPT*. AI assistance used for troubleshooting, interpretation of recorded measurements. Available at: https://chatgpt.com/ (Accessed: 15 November 2026).
