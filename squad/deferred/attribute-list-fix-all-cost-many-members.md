# Fix All over thousands of attribute lists in one class: the cost grows quadratically

| | |
|---|---|
| Kind | rare shape |
| Component | the joint Fix All of the attribute-list shape rules, measured on RH5518; `StartsBehindAnOpenBraceOnItsLine` |

## Input

One class with N fields, each with one attribute list that RH5518 reports. No corpus file was looked for.

## Output today

One Fix All in document scope for RH5518, Release:

| Reported lists | Time |
|---|---|
| 1,600 | about 0.1 s |
| 6,400 | about 1.3 s |

The output is correct. Two Roslyn calls walk the siblings of each list: `GetPreviousToken`, which `StartsBehindAnOpenBraceOnItsLine` calls per list, and `ReplaceNodes`. Measured with a throwaway program; `main` at `da0ea35c` behaves the same.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-25 | 2290-comments-withhold-fixes | #2487 |
