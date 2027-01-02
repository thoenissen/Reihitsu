# rh8309-delimited-custom

| | |
|---|---|
| Date | 2026-12-23 |
| Run | issue #1352 |
| Pull request | #2457 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Is the order in `/** */` comments reported, and is a fix offered? | Reported, and the fix sorts them | yes |
| 2 | output question | Where does the fix put a custom element? | It moves with the element before it | yes |
| 3 | output question | Where does a custom element go that opens the comment? | It stays at the front | yes |
| 4 | output question | What happens to a blank line next to a custom element? | One inside the block moves with it, any other stays | yes |
| 5 | output question | Does the rule page name the two cases? | No, it stays unchanged | yes |
| 6 | output question | Is a comment that documents nothing reported? | No, in neither comment form | yes |
| 7 | output question | How are tag names in another case or namespace compared in `/** */`? | As in a `///` comment | yes |

## Cost

One stop, for the batch above. No repair round. The spec author ran twice in this session: once to check and complete the draft an earlier session had left, and once, fresh, to carry out the answers, because the first agent was large and its cache cold. The earlier session ended before its spec author handed over; its usage is not in the table below.

The validator's full test run took the longest single span, the test implementer the longest of the writing roles.

## Usage

Session `7b490727-ce15-58a5-a44b-744ea542817b`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 12 | 28 | 54 | 17.874 | 1.446 | 4.142.548 | 140.454 | 0 | 140.454 | 72.304 | 113.911 | 0:03:44 |
| spec-author | 1 | a5b162bbd9b3e9127 | Spec author for #1352 | large | medium | 1 | 11 | 22 | 23.869 | 8.626 | 833.605 | 116.821 | 116.821 | 0 | 16.297 | 107.428 | 0:06:18 |
| skeptic | 1 | abc5ff141baac47c7 | Skeptic for #1352 | large | high | 1 | 12 | 24 | 30.393 | 13.521 | 1.078.920 | 156.018 | 156.018 | 0 | 15.632 | 146.830 | 0:05:25 |
| spec-author | 2 | a8c1f403c4290c8d5 | Spec author: carry out answers | large | medium | 1 | 13 | 26 | 29.005 | 9.152 | 1.432.086 | 165.167 | 165.167 | 0 | 15.949 | 156.122 | 0:08:43 |
| test-implementer | 1 | a6cd8f5c6d132a97a | Test implementer for #1352 | large | medium | 1 | 18 | 36 | 37.116 | 8.402 | 2.172.804 | 180.767 | 180.767 | 0 | 15.525 | 172.148 | 0:12:52 |
| implementer | 1 | abd1492edf7200b63 | Implementer for #1352 | large | medium | 1 | 8 | 16 | 9.787 | 1.824 | 428.470 | 98.471 | 98.471 | 0 | 15.450 | 89.924 | 0:03:35 |
| cleaner | 1 | af48aa23f87323f5b | Cleaner for #1352 | medium | low | 1 | 6 | 12 | 1.807 | 85 | 143.554 | 25.815 | 25.815 | 0 | 15.461 | 17.259 | 0:02:18 |
| spec-checker | 1 | a5757b0f689af9af4 | Spec checker for #1352 | medium | medium | 1 | 10 | 20 | 10.708 | 5.774 | 685.420 | 122.798 | 122.798 | 0 | 15.054 | 114.189 | 0:02:38 |
| auditor | 1 | a26aaacf4d4bcec45 | Full audit for #1352 | large | high | 1 | 11 | 22 | 20.699 | 9.902 | 1.166.310 | 173.897 | 173.897 | 0 | 15.085 | 165.254 | 0:03:16 |
| validator | 1 | a26819396bb30cb6d | Validator for #1352 | small | low | 2 | 11 | 22 | 4.144 | 473 | 267.086 | 49.194 | 49.194 | 0 | 15.032 | 18.600 | 0:15:36 |
| issue-manager | 1 | a90017d394c26f75e | Issue manager for #1352 | medium | medium | 1 | 7 | 14 | 3.186 | 851 | 213.664 | 47.561 | 47.561 | 0 | 15.006 | 37.938 | 0:00:22 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 101 | 200 | 168.743 | 52.873 | 11.254.743 | 1.031.595 | 891.141 | 140.454 |
| medium | 23 | 46 | 15.701 | 6.710 | 1.042.638 | 196.174 | 196.174 | 0 |
| small | 11 | 22 | 4.144 | 473 | 267.086 | 49.194 | 49.194 | 0 |
| **Total** | 135 | 268 | 188.588 | 60.056 | 12.564.467 | 1.276.963 | 1.136.509 | 140.454 |

## Time

Durations per spawn, from the table above: lead (main session) 0:03:44; spec-author 0:06:18 + 0:08:43; skeptic 0:05:25; test-implementer 0:12:52; implementer 0:03:35; cleaner 0:02:18; spec-checker 0:02:38; auditor 0:03:16; validator 0:15:36; issue-manager 0:00:22.

From the timing log, which holds only the runs since this session continued the run:

| Role | Builds (s) | Full runs | Focused runs | Test time (s) |
|---|---|---|---|---|
| cleaner | 1 (50) | Architecture 1 | Analyzer 2, Formatter 1 | 70 |
| implementer | – | Architecture 1 | Analyzer 3, Formatter 1 | 139 |
| lead | 1 (36) | – | – | 0 |
| spec-author | – | Architecture 2 | – | 177 |
| spec-checker | – | Architecture 1 | – | 90 |
| test-implementer | – | Architecture 1 | Analyzer 2, Formatter 1 | 132 |
| validator | 1 (37) | Analyzer 1, Architecture 1, Cli 1, Core 1, Formatter 1, Playground 1, Tooling 1 | SelfHosting 1 | 823 |

The focused runs of the formatter tests come from `--project cost`, which also starts that project, with no test matching the filter.

## Decisions taken

Four decisions: how an earlier session spawned the roles; the existing owner decides which comment documents nothing; which tag names the requirement on custom elements covers; and renumbering requirement IDs that only the unmerged branch had introduced. None needs the maintainer's attention.

## Suggestions

- The issue gave a decision with a reason that did not hold for this code fix ("no canonical `/** */` rewrite exists"). The skeptic found it by running the unchanged fix on the new input. For a goal that rules a fix out, that trial run is worth a line in the skeptic's role file.
- `sdd/README.md` says that a requirement ID is never reused, but not whether this holds for an ID that only an unmerged branch introduced. One sentence there would settle it.
