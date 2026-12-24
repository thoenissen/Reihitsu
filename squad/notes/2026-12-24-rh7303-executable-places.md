# rh7303-executable-places

| | |
|---|---|
| Date | 2026-12-24 |
| Run | issue #1265 |
| Pull request | #2462 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Which places inside a member or a type's header does RH7303 report? | Every one, not only the listed ones | yes |
| 2 | output question | What about a region that starts inside a member and ends directly behind it? | Both directives, with the fix | yes |
| 3 | output question | Which regions of a file with top-level statements are reported? | Those that hold a statement or stand between two | yes |
| 4 | output question | What about a region around a type's body, from its header? | Both directives, with the fix | yes |
| 5 | output question | What about a region that holds only a part of a top-level statement? | Both directives, with the fix | yes |
| 6 | output question | Is a region inside a using or extern alias directive reported? | Yes | yes |
| 7 | output question | Do the rules that read a type's regions leave out a crossing pair or each directive? | The pair | yes |
| 8 | output question | What does the fix leave at the start and the end of a file? | No blank line, no line break | yes |
| 9 | output question | Does that also hold behind a directive that then ends the file? | Yes | yes |

## Cost

Three stops: a batch of three shape questions before the full draft, a batch of five before the tests, and one question before the audit. The last one arose because a merge of `main` changed the formatter at the end of a file, which contradicted a sentence of question 8. A usage limit interrupted one test implementer, which was continued after the limit reset. The run took over a claim of a session that had spawned no role.

Three repair rounds, none caused by the validator:

1. Spec checker: the change doc listed not every visible change and gave no reason for three.
2. First audit: quadratic paths in the new shared helper, a missing cost test, and two stale names.
3. Second audit: the repair of round 2 cached a file's regions per syntax tree, and the cost verifier analyzed one tree in every run, so the tests no longer measured the reading of the file.

The roles spawned more than once: the spec author seven times (shape questions, draft, the skeptic's findings, acceptance, one missing report, round 1, question 9), the test implementer seven times, the implementer three times, the auditor three times. The first test pass produced three wrong tests that only the implementation showed.

The most expensive spawns by cache read were the skeptic, the first implementer, and the first audit. The longest span was the test implementer of round 3, whose proof that every cost test fails on a quadratic path needed many slow runs.

## Usage

Session `418b137e-a851-54f0-b5c4-ebb8e44c1d1c`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 34 | 84 | 170 | 60.442 | 6.932 | 18.255.187 | 412.949 | 0 | 412.949 | 71.796 | 241.632 | 0:12:28 |
| spec-author | 1 | af7b5ff328e8354e5 | Spec author for #1265 | large | medium | 1 | 11 | 22 | 18.154 | 7.652 | 976.512 | 150.883 | 150.883 | 0 | 15.992 | 141.795 | 0:05:09 |
| spec-author | 2 | a88dd0ead67ce468b | Spec author full draft #1265 | large | medium | 1 | 17 | 34 | 54.664 | 23.668 | 2.436.302 | 223.233 | 223.233 | 0 | 15.751 | 214.386 | 0:17:04 |
| skeptic | 1 | ac078dd04651598cb | Skeptic for #1265 | large | high | 1 | 26 | 52 | 53.876 | 26.197 | 4.726.449 | 266.856 | 266.856 | 0 | 15.145 | 258.155 | 0:15:32 |
| spec-author | 3 | aaa249738baf80d3c | Spec amendment for #1265 | large | medium | 1 | 20 | 40 | 50.213 | 17.508 | 3.513.935 | 239.666 | 239.666 | 0 | 15.854 | 230.716 | 0:14:57 |
| test-implementer | 1 | ab4f814dfae5852bd | Tests for #1265 | large | medium | 1 | 19 | 38 | 65.800 | 19.979 | 3.467.391 | 289.996 | 289.996 | 0 | 15.757 | 281.145 | 0:14:41 |
| spec-author | 4 | a5172909031c46c49 | Accept change doc, amend RH7303-006 | large | medium | 1 | 11 | 22 | 16.342 | 7.180 | 584.342 | 75.571 | 75.571 | 0 | 15.834 | 66.641 | 0:04:36 |
| test-implementer | 2 | a1cde029dc9332de2 | Pin RH7303-006 amendments | large | medium | 2 | 14 | 28 | 21.517 | 6.290 | 932.475 | 203.872 | 203.872 | 0 | 15.739 | 104.689 | 0:05:11 |
| implementer | 1 | a8bfaf2a1df9aeaf6 | Implement #1265 | large | medium | 1 | 23 | 46 | 59.400 | 25.184 | 4.306.701 | 279.461 | 279.461 | 0 | 15.842 | 270.522 | 0:19:55 |
| test-implementer | 3 | af240a4c49f267d34 | Correct disputed tests | large | medium | 2 | 16 | 34 | 16.738 | 2.489 | 888.273 | 268.918 | 268.918 | 0 | 15.977 | 83.819 | 0:20:14 |
| spec-author | 5 | a912c62d1735eb810 | List the lone #endregion report | large | medium | 1 | 9 | 18 | 11.193 | 2.507 | 394.671 | 65.781 | 65.781 | 0 | 15.877 | 56.808 | 0:02:54 |
| cleaner | 1 | a919ffded3c239535 | Clean #1265 tree | medium | low | 1 | 13 | 26 | 6.121 | 826 | 452.017 | 47.174 | 47.174 | 0 | 15.732 | 38.347 | 0:03:31 |
| spec-checker | 1 | a6a813010aa867c8f | Spec check for #1265 | medium | medium | 1 | 16 | 32 | 20.228 | 12.793 | 1.684.803 | 192.469 | 192.469 | 0 | 15.364 | 177.107 | 0:04:18 |
| spec-author | 6 | af779371a05ec756a | Repair change doc findings | large | medium | 1 | 13 | 26 | 18.559 | 6.483 | 1.325.028 | 155.558 | 155.558 | 0 | 15.930 | 146.532 | 0:07:43 |
| test-implementer | 4 | a299fb6fed68cd831 | Pin Fix All blank lines | large | medium | 1 | 12 | 24 | 12.729 | 2.719 | 552.663 | 70.620 | 70.620 | 0 | 15.886 | 61.640 | 0:06:39 |
| spec-checker | 2 | a262cadddcd590a9d | Re-check round 1 repair | medium | medium | 1 | 8 | 16 | 6.644 | 3.692 | 343.201 | 76.721 | 76.721 | 0 | 15.343 | 61.380 | 0:03:03 |
| spec-author | 7 | a83498e2b1382dfbc | Spec for batch 3 answer | large | medium | 1 | 11 | 22 | 11.740 | 2.920 | 615.342 | 92.548 | 92.548 | 0 | 16.070 | 83.382 | 0:04:48 |
| test-implementer | 5 | aed9c9c454e8dbfce | Tests for batch 3 answer | large | medium | 1 | 8 | 16 | 8.602 | 1.224 | 317.325 | 62.264 | 62.264 | 0 | 15.924 | 53.246 | 0:02:11 |
| implementer | 2 | a97719d5a8fbf14f3 | Implement batch 3 answer | large | medium | 1 | 7 | 14 | 4.111 | 389 | 233.107 | 51.600 | 51.600 | 0 | 15.995 | 42.508 | 0:03:51 |
| spec-checker | 3 | a087d4f608e3dc366 | Spec check batch 3 | medium | medium | 1 | 8 | 16 | 6.162 | 3.069 | 270.490 | 59.563 | 59.563 | 0 | 15.439 | 44.126 | 0:02:40 |
| auditor | 1 | a0a716462adabf62b | Full audit of #1265 | large | high | 1 | 21 | 42 | 40.804 | 20.616 | 3.807.771 | 309.260 | 309.260 | 0 | 15.665 | 293.597 | 0:12:29 |
| test-implementer | 6 | a50a47c46e2320c8f | Cost tests, repair round 2 | large | medium | 1 | 17 | 34 | 31.816 | 12.212 | 1.632.275 | 145.325 | 145.325 | 0 | 16.042 | 136.189 | 0:19:27 |
| implementer | 3 | a3413047868f0e3a0 | Repair cost, round 2 | large | medium | 1 | 11 | 22 | 26.162 | 12.080 | 869.938 | 112.435 | 112.435 | 0 | 16.125 | 103.213 | 0:10:37 |
| spec-checker | 4 | ac51bf4eb5de5e708 | Spec check round 2 | medium | medium | 1 | 8 | 16 | 6.924 | 3.247 | 339.423 | 78.791 | 78.791 | 0 | 15.464 | 63.329 | 0:02:34 |
| cleaner | 2 | a7724b1b8f7cd42e8 | Rename one test | medium | low | 1 | 4 | 8 | 1.759 | 81 | 68.502 | 28.124 | 28.124 | 0 | 15.964 | 12.162 | 0:01:14 |
| auditor | 2 | a6d7303a0989f627f | Audit repair round 2 | large | high | 1 | 14 | 28 | 22.759 | 11.101 | 1.283.499 | 134.951 | 134.951 | 0 | 15.599 | 125.794 | 0:15:48 |
| test-implementer | 7 | af04b05998d654d27 | Cost tests, round 3 | large | medium | 1 | 17 | 34 | 18.533 | 5.023 | 1.116.572 | 274.351 | 274.351 | 0 | 16.023 | 97.855 | 0:34:01 |
| auditor | 3 | a4aedcd1e7af2a4e9 | Audit repair round 3 | large | high | 1 | 9 | 18 | 11.015 | 3.593 | 503.262 | 91.028 | 91.028 | 0 | 15.579 | 81.891 | 0:05:34 |
| cleaner | 3 | afc823dacc4b96fc8 | Correct one stale comment | medium | low | 1 | 5 | 10 | 2.586 | 470 | 108.576 | 27.373 | 27.373 | 0 | 15.826 | 18.452 | 0:00:27 |
| validator | 1 | a80832a6d4ebe747f | Validate final tree | small | low | 1 | 19 | 38 | 5.532 | 595 | 587.374 | 33.467 | 33.467 | 0 | 15.415 | 24.516 | 0:17:06 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 390 | 784 | 635.169 | 223.946 | 52.739.020 | 3.977.126 | 3.564.177 | 412.949 |
| medium | 62 | 124 | 50.424 | 24.178 | 3.267.012 | 510.215 | 510.215 | 0 |
| small | 19 | 38 | 5.532 | 595 | 587.374 | 33.467 | 33.467 | 0 |
| **Total** | 471 | 946 | 691.125 | 248.719 | 56.593.406 | 4.520.808 | 4.107.859 | 412.949 |

## Time

Durations per spawn, from the table above: lead (main session) 0:12:28; spec-author 0:05:09 + 0:17:04 + 0:14:57 + 0:04:36 + 0:02:54 + 0:07:43 + 0:04:48; skeptic 0:15:32; test-implementer 0:14:41 + 0:05:11 + 0:20:14 + 0:06:39 + 0:02:11 + 0:19:27 + 0:34:01; implementer 0:19:55 + 0:03:51 + 0:10:37; cleaner 0:03:31 + 0:01:14 + 0:00:27; spec-checker 0:04:18 + 0:03:03 + 0:02:40 + 0:02:34; auditor 0:12:29 + 0:15:48 + 0:05:34; validator 0:17:06.

From the timing log, which starts with the session that took the run over:

| Role | Builds (s) | Full runs | Focused runs | Test time (s) |
|---|---|---|---|---|
| auditor | 1 (60) | – | Analyzer 11, Formatter 11 | 750 |
| cleaner | 5 (135) | – | Analyzer 2, Formatter 1 | 35 |
| implementer | 2 (97) | Architecture 3, Core 3 | Analyzer 14, Core 1, Formatter 9 | 1053 |
| lead | 2 (115) | – | – | 0 |
| spec-author | – | Architecture 5 | Analyzer 2 | 629 |
| spec-checker | 1 (3) | Architecture 4 | Analyzer 1 | 494 |
| test-implementer | 3 (148) | Architecture 5 | Analyzer 33, Architecture 2, Core 2, Formatter 20 | 2608 |
| validator | 1 (55) | Analyzer 1, Architecture 1, Cli 1, Core 1, Formatter 1, Playground 1, Tooling 1 | SelfHosting 1 | 944 |

Some focused runs are deliberate failures: a test before the change, or a counterexample in a throwaway worktree.

## Decisions taken

32 decisions. Three the maintainer may want to see: an `#endregion` that no `#region` opens is now reported, because RH7303-001 already demanded it; the text of the RH7303 rule page follows the answers and was shown, not asked; and the slow search of the RH7310 analyzer, which `main` has too, was repaired in this run.

## Suggestions

- The skeptic named FC-046 (cost along depth and list length) as reaching the change, but its candidate inputs became cost tests only for the list lengths. A line in the test implementer's role file that asks for one cost test per axis of a new file-wide helper would have saved a repair round.
- A repair that adds a cache can blind the tests that measure the cached work. The matrix of FC-046 could name this.
- Merging `main` late brought a decision that contradicted an answer of the same run. Merging before each batch of output questions, not only before the audit, would show such a decision when the question is written.
