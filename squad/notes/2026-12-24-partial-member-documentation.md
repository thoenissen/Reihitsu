# partial-member-documentation

| | |
|---|---|
| Date | 2026-12-24 |
| Run | issue #1711 |
| Pull request | #2458 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | RH8101, RH8105, RH8108: whose comment a part of a partial member is judged by | A: its own | yes |
| 2 | output question | RH8020 to RH8025, RH8028, RH8029: the same for the summary | A: its own | yes |
| 3 | output question | RH8203 on a part with comments the compiler ignores, more than one `<inheritdoc>`, or malformed XML | A: the verdict of a declaration in one part | yes |

## Cost

- Stops: two batches of output questions, the second in the middle of repair round 1. The run was also paused once by the usage limit during that round, and it had moved to this session before the spec author, because the first session started without the repository.
- Repair round 1, after the first audit: the per-part expansion joined documentation comments that the compiler separates at an ordinary comment or a directive, so correct reports on implementing parts disappeared. It grew from one finding to nine spawns, because RH8203 shared the expansion and the lead decided its outputs three times (decisions 12 to 14) before asking.
- Repair round 2, after the spec check: the RH8203 answer had no requirement, and new reports on malformed XML were not listed. No code changed.
- No repair round was caused by a validator failure.
- Spec author seven times and test implementer six times: the answers, both rounds, a conflict with `main` in SHARED-DIAG-004, and a split of the new test class, which had passed the RH2111 limit. RH7110 had hidden that limit until the implementer fixed it.
- The lead started one cleaner while the merge of `main` had failed on a conflict, and stopped it before it changed anything.
- After publishing, `main` moved by five commits and conflicted in four spec files, because #2463 changed the same requirements and also took the ID SHARED-DOC-020. The run's requirement became SHARED-DOC-022. This took one spawn each of spec author, test implementer, cleaner, and spec checker, and a second CI run; their usage and time are not in the tables below.
- Most expensive: the lead's own context, the two audits, and the spec author of round 2, for a production change of about 230 changed lines in three files.

## Usage

Session `133c9ec7-0da7-51ef-a5e5-bfcc258c8215`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 30 | 81 | 160 | 57.547 | 7.078 | 17.649.764 | 663.427 | 0 | 663.427 | 71.894 | 255.358 | 0:16:15 |
| spec-author | 1 | a29e237519eb0966b | Spec author for issue 1711 | large | medium | 1 | 16 | 32 | 32.265 | 8.013 | 1.527.793 | 313.754 | 313.754 | 0 | 15.918 | 149.421 | 0:18:40 |
| skeptic | 1 | ae1baabda4623a3aa | Skeptic for issue 1711 | large | high | 1 | 16 | 32 | 32.349 | 12.430 | 1.603.588 | 151.347 | 151.347 | 0 | 15.512 | 142.279 | 0:06:22 |
| spec-author | 2 | a40a2e2484a26d59b | Spec amendment for issue 1711 | large | medium | 1 | 12 | 24 | 30.193 | 7.711 | 1.100.178 | 156.128 | 156.128 | 0 | 15.957 | 147.075 | 0:06:56 |
| test-implementer | 1 | a1ad60ff385768222 | Tests for issue 1711 | large | medium | 1 | 13 | 26 | 28.419 | 8.711 | 1.298.462 | 163.108 | 163.108 | 0 | 15.682 | 154.332 | 0:07:18 |
| implementer | 1 | a05324af58b0dd1f6 | Implement issue 1711 | large | medium | 1 | 8 | 16 | 13.466 | 4.705 | 539.050 | 110.054 | 110.054 | 0 | 15.670 | 101.287 | 0:05:56 |
| cleaner | 1 | ae463ae449576217d | Clean up issue 1711 | medium | low | 1 | 8 | 16 | 3.349 | 378 | 242.943 | 38.094 | 38.094 | 0 | 15.539 | 29.460 | 0:02:09 |
| spec-checker | 1 | ab0850e5eae5c2b53 | Spec check for issue 1711 | medium | medium | 1 | 11 | 22 | 11.954 | 7.356 | 780.459 | 113.492 | 113.492 | 0 | 15.185 | 104.752 | 0:03:49 |
| auditor | 1 | ab4e4e37b557d2a2e | Audit for issue 1711 | large | high | 1 | 16 | 32 | 34.000 | 13.028 | 2.097.186 | 197.417 | 197.417 | 0 | 15.262 | 188.597 | 0:09:51 |
| test-implementer | 2 | af93981c4c7146bef | Test repair for issue 1711 | large | medium | 2 | 12 | 26 | 22.459 | 6.322 | 822.230 | 109.410 | 109.410 | 0 | 15.778 | 100.538 | 0:07:30 |
| spec-author | 3 | aca0acc44d59b167d | Spec repair for issue 1711 | large | medium | 1 | 14 | 28 | 27.427 | 9.814 | 1.216.947 | 127.311 | 127.311 | 0 | 15.808 | 118.407 | 0:07:55 |
| implementer | 2 | a0a44d7ab10a8cd3f | Code repair for issue 1711 | large | medium | 2 | 9 | 18 | 12.188 | 3.471 | 390.420 | 149.791 | 149.791 | 0 | 15.707 | 69.566 | 0:02:48 |
| spec-author | 4 | a9d9652c02d2e2989 | Change doc for decision 14 | large | medium | 1 | 12 | 24 | 15.271 | 3.998 | 782.129 | 98.405 | 98.405 | 0 | 15.786 | 88.463 | 0:04:30 |
| test-implementer | 3 | af03044580196cdf2 | Tests for decision 14 | large | medium | 2 | 13 | 26 | 14.377 | 3.715 | 1.041.987 | 119.082 | 119.082 | 0 | 15.964 | 110.024 | 0:04:16 |
| spec-author | 5 | a10ef2e8184230133 | Record RH8203 answer in change doc | large | medium | 1 | 5 | 10 | 3.217 | 504 | 132.891 | 39.338 | 39.338 | 0 | 15.839 | 30.403 | 0:00:25 |
| test-implementer | 4 | ae9dcf670916f73be | Remaining RH8203 tests | large | medium | 3 | 9 | 18 | 11.061 | 3.145 | 553.846 | 99.205 | 99.205 | 0 | 16.057 | 90.054 | 0:04:34 |
| implementer | 3 | ac6816072cb68a134 | RH8203 repair for issue 1711 | large | medium | 1 | 7 | 14 | 6.762 | 1.086 | 302.150 | 78.405 | 78.405 | 0 | 15.915 | 69.393 | 0:03:44 |
| test-implementer | 5 | a71ce3221df49281b | Split oversized test class | large | medium | 1 | 9 | 18 | 8.832 | 1.424 | 430.162 | 63.164 | 63.164 | 0 | 16.006 | 54.064 | 0:03:46 |
| cleaner | 2 | a97fd2a9e4f4bf090 | Clean up repair round 1 | medium | low | 1 | 1 | 2 | 233 | 0 | 6.903 | 8.936 | 8.936 | 0 | 15.841 | 0 | 0:00:00 |
| spec-author | 6 | acf4cc88234325f06 | Resolve spec merge conflict | large | medium | 1 | 10 | 20 | 10.397 | 2.630 | 748.206 | 111.383 | 111.383 | 0 | 16.160 | 102.127 | 0:05:51 |
| cleaner | 3 | a5367c9f2b9850f35 | Clean up repair round 1 | medium | low | 1 | 6 | 12 | 1.683 | 72 | 129.962 | 23.184 | 23.184 | 0 | 15.836 | 14.253 | 0:01:46 |
| spec-checker | 2 | a654d3a46ee009eda | Spec check after repair round 1 | medium | medium | 1 | 9 | 18 | 15.222 | 8.844 | 698.144 | 136.647 | 136.647 | 0 | 15.430 | 127.662 | 0:04:43 |
| spec-author | 7 | a3d96f252db1ca154 | Spec repair round 2 | large | medium | 1 | 20 | 40 | 43.264 | 12.706 | 2.748.734 | 201.707 | 201.707 | 0 | 16.095 | 191.456 | 0:21:34 |
| test-implementer | 6 | acab8cb4487767e88 | Tags and tests, round 2 | large | medium | 1 | 11 | 22 | 20.639 | 4.588 | 937.539 | 150.579 | 150.579 | 0 | 15.968 | 141.517 | 0:06:42 |
| cleaner | 4 | a75908df6d110bd6d | Clean up repair round 2 | medium | low | 1 | 5 | 10 | 1.588 | 157 | 92.364 | 17.504 | 17.504 | 0 | 15.833 | 8.576 | 0:01:19 |
| spec-checker | 3 | a321b35289b287308 | Spec check after repair round 2 | medium | medium | 1 | 14 | 28 | 16.974 | 10.146 | 1.026.413 | 105.269 | 105.269 | 0 | 15.468 | 96.246 | 0:04:13 |
| auditor | 2 | a9681e5905fea4935 | Audit the repairs | large | high | 1 | 13 | 26 | 27.781 | 10.149 | 1.765.464 | 225.191 | 225.191 | 0 | 15.653 | 215.980 | 0:08:45 |
| validator | 1 | ac15f4a94ce9b9d69 | Full validation for issue 1711 | small | low | 1 | 9 | 18 | 3.828 | 231 | 142.118 | 67.591 | 67.591 | 0 | 15.383 | 12.182 | 0:21:38 |
| issue-manager | 1 | ab377b4f0280290f2 | File the follow-up issue | medium | medium | 1 | 7 | 14 | 3.132 | 477 | 189.594 | 46.697 | 46.697 | 0 | 15.119 | 31.580 | 0:00:26 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 306 | 612 | 451.914 | 125.228 | 37.688.726 | 3.328.206 | 2.664.779 | 663.427 |
| medium | 61 | 122 | 54.135 | 27.430 | 3.166.782 | 489.823 | 489.823 | 0 |
| small | 9 | 18 | 3.828 | 231 | 142.118 | 67.591 | 67.591 | 0 |
| **Total** | 376 | 752 | 509.877 | 152.889 | 40.997.626 | 3.885.620 | 3.222.193 | 663.427 |

The table covers the second session only. The first one made the claim and the intake check; its usage is not available here.

## Time

Durations per spawn, from the table above, in spawn order: lead (main session) 0:16:15; spec-author 0:18:40, 0:06:56, 0:07:55, 0:04:30, 0:00:25, 0:05:51, 0:21:34; skeptic 0:06:22; test-implementer 0:07:18, 0:07:30, 0:04:16, 0:04:34, 0:03:46, 0:06:42; implementer 0:05:56, 0:02:48, 0:03:44; cleaner 0:02:09, 0:00:00 (stopped), 0:01:46, 0:01:19; spec-checker 0:03:49, 0:04:43, 0:04:13; auditor 0:09:51, 0:08:45; validator 0:21:38; issue-manager 0:00:26.

From the timing log, which holds only the second session's lines:

| Role | Builds | Full test runs | Focused test runs |
|---|---|---|---|
| lead | 2 (125 s) | - | 1 Analyzer (91 s) |
| spec-author | 1 (54 s) | 6 ArchitectureTests (655 s) | - |
| test-implementer | 1 (55 s) | 7 ArchitectureTests (572 s) | 11 Analyzer (500 s) |
| implementer | 1 (54 s) | 3 ArchitectureTests (246 s) | 5 Analyzer (307 s) |
| cleaner | 4 (191 s) | - | 3 Analyzer (44 s) |
| spec-checker | - | 3 ArchitectureTests (381 s) | - |
| validator | 1 (49 s) | 1 each of Analyzer, Formatter, Core, Cli, ArchitectureTests, Tooling, Playground (1006 s) | 1 SelfHosting (89 s) |

## Decisions taken

19, of which decisions 12 to 14 were replaced by the maintainer's third answer. The maintainer should see the outputs decided as an answered pattern: a summary rule next to `<inheritdoc/>` (8), comments the compiler separates (11), malformed XML (16), elements written in another form (18), and RH8203 on a partial constructor (19). The pull request lists them.

## Suggestions

- When a repair changes the output of a rule the run's issues do not name, ask about that rule at once instead of reading an earlier answer as a pattern. Here three decisions on RH8203 cost five spawns before the question was asked, and one answer settled all of them.
- When a change replaces how documentation, or another input, is read, the first audit's method — every part against the same declaration in one part, over generated shapes — belongs to the skeptic or the test implementer. It found in one run what the skeptic's enumeration, the tests, and the spec had missed.
- The lead checks that a merge succeeded before it starts a role in the same turn.
