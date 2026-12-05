# Dashline — Pack 3 Survey Analysis

## Survey Overview

- Analysis date: 5 December 2026
- Total responses: 4
- Target responses: 10
- Target achieved: 40%
- Consent: 4/4
- Successful installations: 4/4
- Reported crashes or freezes: 0/4
- Total playtime: 22 minutes
- Average playtime: 5.5 minutes
- Builds tested: cb6ecb43 and 64a99eb3

## Raw Evidence

[Original survey CSV](../CA3/survey/responses-2026-11-25.csv)

[Tagged survey CSV](../CA3/survey/responses-tagged-2026-11-25.csv)

The original CSV was retained without modification.
A separate copy was used for comment categorisation.

## Average Ratings

| Category | Average / 5 |
|---|---:|
| Smoothness | 4.50 |
| Heat | 5.00 |
| Battery drain | 5.00 |
| Control responsiveness | 3.75 |
| Understanding the goal | 4.00 |
| Wanted one more go | 3.75 |
| Difficulty felt fair | 4.00 |

## Comment Tags

| Tag | Fix comments | Positive comments |
|---|---:|---:|
| bug | 2 | 0 |
| UX | 2 | 2 |
| difficulty | 0 | 1 |
| performance | 0 | 0 |
| wish | 0 | 0 |

Each substantive comment was assigned one primary
tag. Comments containing multiple issues were also
reviewed for recurring themes.

## Insight 1 — Upgrade Button Input Conflict

### Insight

Pressing the upgrade button can also trigger
the gameplay gravity reversal mechanic.

### Evidence

Two of four respondents (50%) reported this issue.

The issue was reported across both tested builds.

### Change

Prevent gameplay touch input when the player
interacts with a UI button.

### Build

Pending Week 11B implementation and testing.

## Insight 2 — Upgrade Purpose Is Unclear

### Insight

Players do not always understand what purchasing
an upgrade does.

### Evidence

Two of four respondents (50%) reported that
the upgrade function was unclear.

### Change

Add a descriptive upgrade label or explanatory
text showing what the upgrade improves.

### Build

Pending implementation and testing.

## Insight 3 — Visual Feedback and Responsiveness

### Insight

Visual feedback and responsive controls are
important strengths of the gameplay experience,
but feedback could be improved for some players.

### Evidence

One respondent requested better visual feedback.

Two respondents positively mentioned control
responsiveness, landing animations or gravity
reversal feedback.

Average control responsiveness was 3.75/5,
while average smoothness was 4.50/5.

### Change

Preserve existing landing animations and gravity
reversal feedback.

Improve UI input separation to avoid unintended
gravity reversals when interacting with buttons.

### Build

Pending Week 11B implementation and testing.

## Performance Observations

All respondents successfully installed the APK.

No crashes, freezes or not-responding messages
were reported during the recorded play sessions.

Heat and battery drain ratings averaged 5/5.

These results indicate positive reported
performance but do not replace measured
performance profiling.

## Survey Bias and Limitations

The survey received four responses, below the
target of ten.

The small sample limits the reliability and
generalisability of the findings.

All recorded devices were Samsung devices.

Two different builds were tested, which may
introduce differences between player experiences.

Responses were anonymous, so participant
relationships and demographic diversity could
not be established from the CSV.

Two responses were recorded on 5 December 2026,
after the stated 29 November survey deadline.

## Conclusion

The strongest actionable finding was the upgrade
button triggering unintended gameplay input.

Upgrade clarity was also identified as an
important usability improvement.

The survey findings will inform the severity-ranked
bug list and Week 11B fixes.