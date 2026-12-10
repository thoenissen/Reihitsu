# rh3002-analysis-time

| | |
|---|---|
| Date | 2026-12-10 |
| Run | issues #2077, #2092, #2093 |
| Pull request | #2190 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | failure on `main` (row 15, not an escalation) | Restore failed with NU1903 for System.Text.Json 11.0.0 on `main` too; the run waited for the Dependabot bump to merge | The maintainer merged the bump and asked to continue | yes |

No output questions: no change of the run puts a diagnostic or a fix output in question.

## Cost

- Stops: one, waiting for the System.Text.Json advisory fix to reach `main` (a newly published advisory turned the restore red on `main` mid-run).
- Repair rounds: two. Round 1 for the first audit's findings (cast pre-pass quadratic for nested pairs followed by `[`, thin cost-test margin, long comment lines) plus a flaky deep-nesting cost test (parser stack on thread-pool threads). Round 2 for the second audit: its main finding repeated round 1's class and was refused as an architecture finding (follow-up), leaving a dead fallback and a thin margin to repair.
- Roles spawned more than once: test implementer five times (initial matrix; removal of the narrowed-out parse-check cells; repair 1 cells, blocked by the restore failure and continued for sizing; flaky-test fix; repair 2 margin), implementer four times, auditor three times, cleaner and spec checker three times each.
- Where it got expensive: the cost tests. Wall-clock ratio tests need sizing passes on head and `main`, each taking 20–40 minutes, and two of them had to be re-sized after an audit. The parse-check mechanism (#2077's main one) turned out not to be fixable without changing diagnostics, which the implementer found only after the tests for it were written.

## Usage

Session `2c75f419-095e-5724-9732-0a90710e3577`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 27 | 103 | 241 | 53.899 | 9.051 | 15.662.894 | 315.429 | 0 | 315.429 | 52.612 | 172.301 |
| spec-author | 1 | af0db923d0d11f915 | Spec author for RH3002 run | large | medium | 2 | 29 | 60 | 27.645 | 16.112 | 1.885.877 | 201.516 | 201.516 | 0 | 13.592 | 95.208 |
| skeptic | 1 | ada7414f5a89a0497 | Skeptic for RH3002 run | large | high | 1 | 52 | 104 | 73.915 | 45.784 | 6.509.681 | 201.124 | 201.124 | 0 | 13.052 | 188.074 |
| test-implementer | 1 | ae07213dbea4daea7 | Test implementer for RH3002 run | large | medium | 1 | 59 | 118 | 65.401 | 20.225 | 6.880.924 | 168.934 | 168.934 | 0 | 13.544 | 161.792 |
| implementer | 1 | aa2bdd653a61e2785 | Implementer for RH3002 run | large | medium | 1 | 59 | 118 | 89.412 | 59.145 | 8.402.147 | 427.672 | 427.672 | 0 | 13.659 | 210.203 |
| test-implementer | 2 | a6eb3c06fb2e3047b | Test repair for RH3002 run | large | medium | 1 | 24 | 48 | 15.782 | 5.025 | 1.170.798 | 71.529 | 71.529 | 0 | 13.796 | 63.490 |
| implementer | 2 | a873212de50682073 | Implementer follow-up for #2093 | large | medium | 1 | 9 | 18 | 4.412 | 728 | 183.812 | 59.551 | 59.551 | 0 | 13.617 | 20.694 |
| cleaner | 1 | ab83aa0e6baa8bef2 | Cleaner for RH3002 run | medium | low | 1 | 6 | 12 | 1.432 | 0 | 95.659 | 21.635 | 21.635 | 0 | 13.458 | 8.179 |
| spec-checker | 1 | adf65cf72519cfb5f | Spec checker for RH3002 run | medium | medium | 1 | 5 | 10 | 2.781 | 153 | 110.500 | 43.850 | 43.850 | 0 | 12.978 | 30.874 |
| auditor | 1 | af3198940a22abca0 | Auditor for RH3002 run | large | high | 2 | 40 | 80 | 47.328 | 30.920 | 4.901.051 | 587.103 | 587.103 | 0 | 13.047 | 196.119 |
| test-implementer | 3 | ab3cb0a38e3c2fa49 | Repair round 1 tests | large | medium | 2 | 37 | 76 | 20.369 | 4.779 | 1.929.158 | 189.734 | 189.734 | 0 | 13.606 | 61.401 |
| implementer | 3 | a90bc5f41aebee409 | Repair round 1 implementer | large | medium | 1 | 32 | 64 | 28.059 | 10.136 | 1.759.266 | 146.448 | 146.448 | 0 | 13.603 | 70.108 |
| test-implementer | 4 | a91aa1aba6b570a45 | Fix flaky nested-if cost test | large | medium | 1 | 39 | 78 | 20.002 | 6.895 | 1.612.481 | 157.769 | 157.769 | 0 | 13.675 | 52.421 |
| cleaner | 2 | a47a997a3a7d8b3af | Cleaner repair round 1 | medium | low | 1 | 8 | 16 | 3.332 | 131 | 203.533 | 35.759 | 35.759 | 0 | 13.535 | 22.226 |
| spec-checker | 2 | a12e017e0811ac691 | Spec checker repair round 1 | medium | medium | 1 | 6 | 12 | 2.303 | 90 | 113.092 | 27.772 | 27.772 | 0 | 13.007 | 14.767 |
| auditor | 2 | aed0a2bbfbb58886e | Auditor repair round 1 | large | high | 1 | 31 | 62 | 40.381 | 23.676 | 2.653.309 | 137.965 | 137.965 | 0 | 13.145 | 124.822 |
| implementer | 4 | aa0f74c9c17fcf5e8 | Repair round 2 implementer | large | medium | 1 | 17 | 34 | 8.054 | 1.839 | 579.036 | 97.336 | 97.336 | 0 | 13.642 | 42.714 |
| test-implementer | 5 | af94698c132bd7a9e | Repair round 2 test margin | large | medium | 1 | 50 | 100 | 37.646 | 17.455 | 3.406.369 | 179.883 | 179.883 | 0 | 13.701 | 96.535 |
| cleaner | 3 | a4fc5cc7fc2707de4 | Cleaner repair round 2 | medium | low | 1 | 4 | 8 | 1.302 | 0 | 64.712 | 16.820 | 16.820 | 0 | 13.482 | 9.739 |
| spec-checker | 3 | a6426dd8cb6837461 | Spec checker repair round 2 | medium | medium | 1 | 5 | 10 | 1.822 | 100 | 108.630 | 28.501 | 28.501 | 0 | 12.996 | 21.446 |
| auditor | 3 | ada6adc0caeb7722a | Auditor repair round 2 | large | high | 1 | 19 | 38 | 14.866 | 5.973 | 1.012.903 | 74.692 | 74.692 | 0 | 13.141 | 67.489 |
| validator | 1 | a0e893ca7e41096ce | Validator for RH3002 run | small | low | 1 | 11 | 22 | 3.925 | 564 | 238.342 | 44.391 | 44.391 | 0 | 13.000 | 16.866 |
| issue-manager | 1 | ace6c5aad337fc4b5 | Issue manager for RH3002 run | medium | medium | 1 | 7 | 14 | 5.769 | 327 | 200.776 | 45.950 | 45.950 | 0 | 13.267 | 32.685 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 600 | 1.239 | 547.171 | 257.743 | 58.549.706 | 3.016.685 | 2.701.256 | 315.429 |
| medium | 41 | 82 | 18.741 | 801 | 896.902 | 220.287 | 220.287 | 0 |
| small | 11 | 22 | 3.925 | 564 | 238.342 | 44.391 | 44.391 | 0 |
| **Total** | 652 | 1.343 | 569.837 | 259.108 | 59.684.950 | 3.281.363 | 2.965.934 | 315.429 |

## Decisions taken

19 rows. The ones the maintainer may want to see:

- Row 12: #2077's parse-check mechanism was narrowed out of the run instead of asked as an output question, because both fixes that make it linear change reported diagnostics, and one of them could report a pair whose own removal misparses. #2077 is linked with `Refs`; the choice is carried by #2209.
- Rows 11 and 18: two further causes of #2077 were first planned as follow-ups and then taken in because the run's own cost cells needed them; the rest of that class (the `IsTypeShaped` rescan) was refused after it repeated an audit finding's class, and is #2210.
- Row 14: #2093's code part became a merge of two duplicated backward scans; narrowing `WouldJoinTypeArgumentListAcrossArguments` itself deleted nothing.

## Suggestions

- An implementer used `git stash` in the shared tree to compare timings, against `squad/README.md`. It did no harm here, but the cost tests make before/after comparisons tempting; role files for cost work could name the worktree route explicitly at the point where a comparison is asked for.
- Cost tests that parse deep inputs need a thread with a large stack; the first version of the class parsed on thread-pool threads (1.5 MB on Linux) and flaked. A note in FC-046 would save the next run the diagnosis.
- The skeptic's matrix for a cost issue could check, before tests are written, whether each mechanism can be made linear without changing output; here the main mechanism could not, and its five cost cells were written and then removed.
