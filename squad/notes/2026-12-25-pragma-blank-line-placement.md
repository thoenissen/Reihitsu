# pragma-blank-line-placement

| | |
|---|---|
| Date | 2026-12-25 |
| Run | issue #2363 |
| Pull request | #2495 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Where the blank line goes next to a directive directly above a member | B (in front of a switching directive, behind a restoring one) | yes |
| 2 | output question | Which directives restore; `#nullable enable` behind a `disable` | A (a complete list of three) | yes |
| 3 | output question | `#warning` and `#error` go with the code below or above | A (below) | yes |
| 4 | output question | A comment between a `disable` and the member | A (blank line on both sides) | yes |
| 5 | output question | A `restore` behind an `#endif` | A (stays with the code above) | yes |
| 6 | output question | A documentation comment above a `restore` | A (only above the comment) | yes |
| 7 | output question | A comment above several directives | A (stay together) | yes |
| 8 | output question | A directive next to a whole `#if` group behind the usings or the namespace head | A (stays with the group) | yes |
| 9 | output question | Behind the namespace head, a directive between two comments | A (as in the other gaps) | yes |

## Cost

- Stops: two batches of output questions (1 to 6 as the shape question, 7 to 9 after the skeptic). No other escalation.
- One repair round, from the audit: the blank-line phase was quadratic in a gap of alternating directives, a cost two roles had reported as not measured. No repair round came from the validator.
- Spec author four times: shape question, full draft, amendment for 7 to 9, wording repair; the first three grew above the cold-cache number, so each follow-up went to a fresh agent. Test implementer three times: the tests, two rows that pinned the old output and were missed by a source search, and the repair.
- Most expensive: the test implementer's first spawn (309k context growth, 26 responses) and the first audit (24:34).

## Usage

Session `9ce97662-c595-59e9-83d7-b51dc60b5bdb`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 20 | 53 | 101 | 37.290 | 2.643 | 9.486.436 | 230.287 | 0 | 230.287 | 68.107 | 169.132 | 0:06:55 |
| spec-author | 1 | a6c66217808d010be | Spec author for issue 2363 | large | medium | 1 | 11 | 22 | 22.220 | 8.938 | 838.865 | 133.887 | 133.887 | 0 | 15.802 | 118.087 | 0:03:48 |
| spec-author | 2 | a38c4700796a17a3d | Full spec draft for 2363 | large | medium | 1 | 19 | 38 | 58.415 | 26.864 | 2.956.356 | 236.453 | 236.453 | 0 | 15.827 | 227.530 | 0:14:44 |
| skeptic | 1 | a25e5f0a97cfd9384 | Skeptic for issue 2363 | large | high | 1 | 13 | 26 | 39.173 | 21.400 | 1.509.572 | 193.066 | 193.066 | 0 | 15.217 | 184.293 | 0:07:13 |
| spec-author | 3 | a869a28f1dc064c40 | Amend spec for 7A 8A 9A | large | medium | 1 | 10 | 20 | 28.044 | 10.073 | 903.117 | 144.605 | 144.605 | 0 | 15.978 | 135.531 | 0:06:53 |
| test-implementer | 1 | a4895bfa2042bb643 | Tests for issue 2363 | large | medium | 1 | 26 | 52 | 54.859 | 15.075 | 5.000.344 | 318.961 | 318.961 | 0 | 15.882 | 308.923 | 0:12:35 |
| implementer | 1 | a61ed16bb70d1d2c5 | Implement issue 2363 | large | medium | 1 | 9 | 18 | 18.132 | 3.551 | 737.549 | 137.953 | 137.953 | 0 | 15.833 | 127.964 | 0:06:48 |
| test-implementer | 2 | aec2d2bd776d89d6c | Update two disputed test rows | large | medium | 1 | 10 | 20 | 9.395 | 1.835 | 684.112 | 110.483 | 110.483 | 0 | 15.858 | 100.469 | 0:06:52 |
| cleaner | 1 | a0780087317d610b2 | Clean up issue 2363 | medium | low | 1 | 6 | 12 | 2.409 | 215 | 167.297 | 46.345 | 46.345 | 0 | 15.734 | 30.613 | 0:01:33 |
| spec-checker | 1 | a7936dbab4c7ee427 | Spec check issue 2363 | medium | medium | 1 | 21 | 42 | 19.758 | 9.327 | 2.243.276 | 143.052 | 143.052 | 0 | 15.313 | 134.184 | 0:04:33 |
| auditor | 1 | a3b3e55c4ce659253 | Full audit issue 2363 | large | high | 1 | 19 | 38 | 30.795 | 10.037 | 2.279.389 | 542.211 | 542.211 | 0 | 15.436 | 198.479 | 0:24:34 |
| test-implementer | 3 | a31b567715c33976b | Repair 1: cost test, names | large | medium | 2 | 13 | 28 | 15.854 | 2.714 | 732.819 | 92.323 | 92.323 | 0 | 15.908 | 76.417 | 0:07:53 |
| spec-author | 4 | afbec70726aed04a3 | Repair 1: spec wording gap | large | medium | 1 | 7 | 14 | 7.265 | 1.585 | 252.948 | 69.444 | 69.444 | 0 | 15.871 | 53.575 | 0:03:50 |
| implementer | 2 | a804966301ddea8b4 | Repair 1: linear insertion cost | large | medium | 1 | 9 | 18 | 5.783 | 769 | 368.239 | 56.856 | 56.856 | 0 | 15.812 | 46.888 | 0:03:41 |
| cleaner | 2 | aa8a9a4809b9aa464 | Clean up repair round 1 | medium | low | 1 | 5 | 10 | 1.728 | 70 | 85.657 | 25.076 | 25.076 | 0 | 15.759 | 9.319 | 0:01:32 |
| spec-checker | 2 | afb5a136d962f0d72 | Spec check repair round 1 | medium | medium | 1 | 8 | 16 | 7.801 | 3.373 | 325.915 | 72.015 | 72.015 | 0 | 15.307 | 56.710 | 0:04:12 |
| auditor | 2 | af5a394ea2b189a62 | Audit repair round 1 | large | high | 1 | 10 | 20 | 14.745 | 3.557 | 703.390 | 118.258 | 118.258 | 0 | 15.432 | 102.828 | 0:05:05 |
| validator | 1 | a3ec88d82f04527f3 | Full validation issue 2363 | small | low | 1 | 13 | 26 | 5.264 | 806 | 322.477 | 74.030 | 74.030 | 0 | 15.319 | 23.857 | 0:19:44 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 209 | 415 | 341.970 | 109.041 | 26.453.136 | 2.384.787 | 2.154.500 | 230.287 |
| medium | 40 | 80 | 31.696 | 12.985 | 2.822.145 | 286.488 | 286.488 | 0 |
| small | 13 | 26 | 5.264 | 806 | 322.477 | 74.030 | 74.030 | 0 |
| **Total** | 262 | 521 | 378.930 | 122.832 | 29.597.758 | 2.745.305 | 2.515.018 | 230.287 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, runs per role and project:

| Role | Project | Scope | Runs |
|---|---|---|---|
| cleaner | Release build | - | 2 |
| cleaner | Analyzer.Test / Formatter.Test | focused | 1 / 3 |
| implementer | Analyzer.Test / Formatter.Test | focused | 3 / 6 |
| implementer | ArchitectureTests | full | 2 |
| spec-author | ArchitectureTests | full | 3 |
| spec-checker | Release build | - | 1 |
| spec-checker | ArchitectureTests | full | 2 |
| test-implementer | Analyzer.Test / Formatter.Test / SelfHosting.Test | focused | 2 / 8 / 2 |
| test-implementer | ArchitectureTests | full | 3 |
| validator | Release build | - | 1 |
| validator | the seven projects of the default run | full | 1 each |
| validator | SelfHosting.Test (line-count rows) | focused | 1 |

Summed durations: cleaner build 1:55, tests 0:34; implementer tests 10:57; spec author tests 6:44; spec checker build 2:08, tests 5:06; test implementer tests 16:04; validator build 1:02, tests 20:17.

## Decisions taken

Nine. The one the maintainer may want to see is the reading of answer 8 for a directive on the outer side of a group, which the pull request shows with its output; the others are wording, two wrong test rows, and the repair.

## Suggestions

- A role that reports a cost as "not measured" in code the run changes left the finding to the audit, 25 minutes and one repair round later. When the test implementer already writes a cost test for a gap, it could cover the shape with the most insertions as well as the one with none.
- The neighbour "a comment above the directive" (question 6) was missing from the shape question and was added by the lead; its combinations then became questions 7 and 9. Asking the combinations of the answered axes in the first batch would have saved the second stop.
