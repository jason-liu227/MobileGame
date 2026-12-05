# Week 11 Lab A — ResumeGuard Tests

## Test Environment

- Game: Dashline
- Test date: 5 December 2026
- Device: Samsung Galaxy S25 FE (SM-S731B)
- OS: Android 16 (API 36)
- Build: Android Development Build
- Testing tools: ADB Logcat and Unity

## Objective

Prevent asynchronous timers from continuing while
the game is paused or firing more than once after
the application resumes.

Ensure player progress is saved on pause and
validated before asynchronous timers restart.

## 1. ResumeGuard Implementation

ResumeGuard.cs was created and attached to an
empty GameObject in GameScene.

The initial implementation used OnApplicationPause
to cancel and restart a five-second test timer.

Following successful testing, the implementation
was updated to subscribe to LifecycleGuard.PausedChanged.

This supports cancellation when the player presses
Home, presses Back, opens the notification shade
or loses application focus.

The implementation includes:

- CancellationTokenSource for pending operations.
- A paused flag to ignore repeated pause events.
- A completion flag to prevent duplicate execution.
- Cancellation of unfinished timers on pause.
- Restarting unfinished timers on Resume.
- Event unsubscription when the object is destroyed.
- Handling of OperationCanceledException.
- Linked Application.exitCancellationToken.

## 2. ResumeGuard Test Results

| Test | Expected Result | Result |
|---|---|---|
| Press Home after 3 seconds | Pending timer cancelled | PASS |
| Return at second 10 | Timer remains stopped | PASS |
| Tap Resume | Five-second timer restarts | PASS |
| Wait 5 seconds | Boss spawned logged once | PASS |
| Press Home after completion | Completed timer remains finished | PASS |
| Resume a second time | No duplicate spawn | PASS |
| Back button pause | Pending timer cancelled | PASS |
| Notification shade | Pending timer cancelled | PASS |
| Repeated pause events | No duplicate timers | PASS |

All nine ResumeGuard lifecycle checks passed.

The test timer produced exactly one Boss spawned
message and did not fire again after subsequent
pause and resume events.

## 3. Save and Resume Validation

Wallet.cs was updated to persist the player's
coin balance and upgrade level using PlayerPrefs.

LifecycleGuard.cs was updated to save progress
on pause and reload validated progress before
raising PausedChanged(false).

WalletSave.cs was updated to delegate saving
and loading to Wallet.cs, ensuring consistent
PlayerPrefs keys and avoiding conflicting
persistence implementations.

Saved progress is restored before asynchronous
timers restart.

| Test | Expected Result | Result |
|---|---|---|
| Collect coins | Updated balance saved | PASS |
| Purchase upgrade | Balance and level saved | PASS |
| Press Home | Progress saved | PASS |
| Return and resume | Progress restored | PASS |
| Back button pause | Progress saved | PASS |
| Notification shade | Progress saved | PASS |
| Force stop and relaunch | Coins and upgrades retained | PASS |

All save and resume validation tests passed.

Offline progression is not applicable because
Dashline does not implement offline rewards.

## 4. Existing Awaitable Review

### ResumeGuard.cs

- Cancels pending timers on pause.
- Restarts unfinished timers on Resume.
- Prevents completed timers from firing again.
- Links cancellation to application exit.
- Ignores repeated pause events.

Status: Implemented and tested successfully.

### FakePurchaseProvider.cs

Cancellation protection was added to the
simulated purchase operation.

Pending purchases are cancelled when the game
is paused or the application exits.

Cancelled purchases do not automatically restart
on resume. The player must initiate a new purchase.

| Test | Expected Result | Result |
|---|---|---|
| Normal purchase | Purchase completes | PASS |
| Pause during purchase | Purchase cancelled | PASS |
| Resume after cancellation | No duplicate reward | PASS |
| Initiate another purchase | Purchase completes normally | PASS |

Status: Implemented and tested successfully.

### StoreShot.cs

The screenshot utility already includes:

- Destruction cancellation token.
- Duplicate capture prevention.
- Cancellation exception handling.
- Screenshot texture cleanup.
- HUD restoration through a finally block.

No additional gameplay timer changes were required.

Status: Reviewed and accepted.

### SceneLoader.cs

The scene loader already supported cancellation
during asynchronous loading.

The cancellation handler was improved to release
blocked scene activation and prevent unfinished
loading operations from becoming stuck.

Unity does not directly support cancelling an
already-started scene-loading operation. The
updated implementation allows the operation to
finish safely instead of remaining blocked.

Scene-loading operations are not automatically
restarted on resume.

| Test | Result |
|---|---|
| Main Menu to Gameplay | PASS |
| Gameplay to Results | PASS |
| Results to Retry | PASS |
| Results to Main Menu | PASS |
| Loading screen cleanup | PASS |

Status: Updated and tested successfully.

### WalletSave.cs

The existing save utility was updated to use
the same persistence implementation as Wallet.cs.

This prevents inconsistent coin balances and
upgrade levels caused by different save keys.

Status: Updated and tested successfully.

### LifecycleGuard.cs

The lifecycle system was updated to:

- Ignore repeated pause-state changes.
- Save player progress when paused.
- Reload and validate progress on Resume.
- Restore time scale and audio state.
- Notify subscribed asynchronous operations.

Status: Updated and tested successfully.

## 5. Acceptance Criteria

| Requirement | Result |
|---|---|
| Cancel pending timer on pause | PASS |
| Restart unfinished timer on Resume | PASS |
| Prevent duplicate timer execution | PASS |
| Handle Home button | PASS |
| Handle Back button | PASS |
| Handle notification shade | PASS |
| Ignore repeated pause events | PASS |
| Save player progress on pause | PASS |
| Validate progress before timer restart | PASS |
| Preserve coins and upgrades | PASS |
| Link ResumeGuard cancellation to application exit | Complete |
| Review existing Awaitables | Complete |
| Simulated purchase cancellation | PASS |
| Prevent duplicate purchase rewards | PASS |
| Scene-loading regression tests | PASS |
| Offline progression | Not applicable |

## 6. Final Result

Overall result: PASS

All recorded lifecycle, persistence, purchase
and scene-transition tests passed.

The reviewed gameplay timers do not continue
during pause or execute twice after resuming.

Completed one-shot timers are not restarted.

Player progress is saved on pause and validated
before asynchronous timers restart.

Existing asynchronous operations were reviewed
and cancellation safety improvements were
implemented where appropriate.

## Conclusion

The ResumeGuard pattern was successfully integrated
into Dashline's existing lifecycle system.

Testing on the Samsung Galaxy S25 FE confirmed
that the test timer behaves correctly across
backgrounding, manual pauses, notification shade
interruptions and repeated resume events.

Wallet persistence, simulated purchase cancellation
and scene transitions were also tested successfully.

Week 11 Lab A — Part C is complete.