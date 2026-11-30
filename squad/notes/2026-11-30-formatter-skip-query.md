# formatter-skip-query

| | |
|---|---|
| Date | 2026-11-30 |
| Run | issues #1816, #1723 |
| Pull request | #2044 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Playground: generated input that also holds a hiding carrier — no message (A) or the hidden-code message (B)? | A | Yes |
| 2 | output question | CLI: generated header plus syntax error — `Skipped (syntax errors)`, counted (A), or `Skipped (generated)`, uncounted (B)? | A | Yes |

## Cost

- Two stops, one question each: Q1 after the first skeptic, Q2 after the second skeptic. Q2 came from a CLI-007/CLI-008 contradiction that the first skeptic's premise check did not look at; asking both in one batch would have saved a stop.
- The lane widened bug-fix → behavior-change after Q1 (PLAY-009 changed), which added a spec author, a second skeptic on the spec diff, and a spec-author amendment after Q2.
- One repair round: the auditor found that three callers' switches defaulted an unknown future skip reason to "format", which defeated #1816's purpose. Fixed by explicit cases plus throwing defaults and a test pinning the enum members. A text cleanup (BOM, summary period) followed, proven text-only.
- Test implementer spawned three times: the main tests, an architecture allow-list widening the implementer disputed, and the repair's enum pin test.
- Most expensive spawns: test implementer 1, auditor 1, first skeptic (each about 135–150k context growth).

## Usage

Session `4d0bf4ca-98a9-57d1-aa97-4e45049698d8`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 17 | 65 | 169 | 26.334 | 2.434 | 7.530.605 | 129.769 | 0 | 129.769 | 52.912 | 106.616 |
| skeptic | 1 | af52b1d9e8b4c0442 | Skeptic premise check | large | high | 1 | 41 | 82 | 43.746 | 20.964 | 3.596.244 | 149.189 | 149.189 | 0 | 13.319 | 135.872 |
| spec-author | 1 | a6582724c5d1c903e | Spec author change doc | large | medium | 1 | 14 | 28 | 13.926 | 4.174 | 743.303 | 76.646 | 76.646 | 0 | 13.852 | 69.193 |
| skeptic | 2 | a002424d45715196d | Skeptic on spec diff | large | high | 1 | 22 | 44 | 22.244 | 12.022 | 1.376.446 | 96.016 | 96.016 | 0 | 13.373 | 88.582 |
| spec-author | 2 | a0e677408857f8e2c | Spec author amendment | large | medium | 1 | 16 | 32 | 9.861 | 1.536 | 558.523 | 41.323 | 41.323 | 0 | 13.892 | 33.830 |
| test-implementer | 1 | a7fb435f578b53792 | Test implementer tests | large | medium | 1 | 50 | 100 | 37.280 | 10.695 | 5.309.324 | 151.782 | 151.782 | 0 | 13.847 | 143.691 |
| implementer | 1 | a389d8a69ebc8d554 | Implementer production change | large | medium | 1 | 34 | 68 | 29.091 | 7.042 | 2.300.751 | 97.047 | 97.047 | 0 | 13.875 | 88.928 |
| test-implementer | 2 | ab5958529ee07e9f2 | Widen public-surface test | large | medium | 1 | 8 | 16 | 3.689 | 396 | 177.463 | 24.455 | 24.455 | 0 | 13.864 | 16.992 |
| cleaner | 1 | a0615eccf3b169f4c | Cleaner format and warnings | medium | low | 1 | 5 | 10 | 1.181 | 0 | 78.951 | 13.912 | 13.912 | 0 | 13.715 | 6.597 |
| spec-checker | 1 | aaa30bb3675b44b5a | Spec checker verification | medium | medium | 1 | 8 | 16 | 2.807 | 356 | 183.809 | 34.203 | 34.203 | 0 | 13.317 | 26.826 |
| auditor | 1 | a08dbfbcc96093e52 | Auditor final check | large | high | 1 | 31 | 62 | 30.534 | 15.958 | 2.889.653 | 157.155 | 157.155 | 0 | 13.374 | 149.718 |
| implementer | 2 | ad5df88117ec0eb08 | Implementer repair round 1 | large | medium | 1 | 19 | 38 | 9.496 | 806 | 670.085 | 45.115 | 45.115 | 0 | 13.777 | 37.736 |
| test-implementer | 3 | aec33d09deb6a897f | Repair 1 enum pin test | large | medium | 1 | 12 | 24 | 5.926 | 390 | 375.544 | 37.989 | 37.989 | 0 | 13.816 | 29.929 |
| cleaner | 2 | aa22181e92a3d115d | Cleaner repair round 1 | medium | low | 1 | 4 | 8 | 1.402 | 0 | 65.055 | 16.806 | 16.806 | 0 | 13.764 | 9.442 |
| spec-checker | 2 | aa3e6242b04f2e85c | Spec checker repair round | medium | medium | 1 | 5 | 10 | 1.951 | 59 | 101.721 | 28.055 | 28.055 | 0 | 13.327 | 20.668 |
| auditor | 2 | aa112e998832e255e | Auditor repair round 1 | large | high | 1 | 21 | 42 | 14.108 | 5.133 | 985.304 | 74.683 | 74.683 | 0 | 13.378 | 67.242 |
| cleaner | 3 | a37d692c5a84477a5 | Cleaner text cleanup | medium | low | 1 | 5 | 10 | 1.591 | 29 | 75.844 | 21.915 | 21.915 | 0 | 13.787 | 8.130 |
| validator | 1 | a58391886cdd27afe | Validator final run | small | low | 1 | 12 | 24 | 4.625 | 799 | 276.400 | 47.164 | 47.164 | 0 | 13.238 | 18.629 |
| issue-manager | 1 | ada5845712cbc3f63 | Issue manager follow-ups | medium | medium | 1 | 4 | 8 | 1.335 | 67 | 57.924 | 15.473 | 15.473 | 0 | 13.297 | 7.471 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 333 | 705 | 246.235 | 81.550 | 26.513.245 | 1.081.169 | 951.400 | 129.769 |
| medium | 31 | 62 | 10.267 | 511 | 563.304 | 130.364 | 130.364 | 0 |
| small | 12 | 24 | 4.625 | 799 | 276.400 | 47.164 | 47.164 | 0 |
| **Total** | 376 | 791 | 261.127 | 82.860 | 27.352.949 | 1.258.697 | 1.128.928 | 129.769 |

## Decisions taken

13. Among them: the new public `DocumentSkipReason` and the widened public-surface architecture test (decision 10), and keeping the change doc under `2026-12` (decision 12).

## Suggestions

- The skeptic's premise check on a "one owner for an ordered decision" issue could enumerate every pair of reasons against each caller's spec, not only against the code; that would have surfaced Q2 together with Q1.
- An issue that makes several callers ask one enum-valued query should name exhaustive handling of the enum in its "Done when"; the audit found its absence.
