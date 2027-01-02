# constraint-clause-colon-spacing

| | |
|---|---|
| Date | 2027-01-02 |
| Run | issue #1638 |
| Pull request | #2590 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Which gaps next to the colon are reported, and does the fix change only the spaces | every side without exactly one space; only the spaces | yes |
| 2 | output question | A comment or directive next to the colon | each side is judged on its own | yes |
| 3 | output question | The texts of the rule and its page | as drafted | yes |
| 4 | output question | A colon that is not written yet | not reported | yes |
| 5 | output question | The file ends directly behind the colon, for RH6028 and RH6021 | the side behind the colon does not count | yes, with the remark that code with syntax errors is of no interest |

## Cost

Two stops for output questions (questions 1 to 4 before the tests, question 5 after the first audit). The coordinator sent the rule ID within a minute. One repair round, for the audit's one finding: at the end of a file the RH6028 and RH5602 fixes undid each other, a behavior RH6021 already had on `main`. No validator failure.

Spawned more than once: the spec author three times (draft, answers, repair), and the test implementer, implementer, cleaner, spec checker, and auditor twice each, the second time for the repair.

The run was expensive at two points: the repair round for code that does not compile, which took six spawns for one line of production code, and the validator, whose eight runs one after another took most of its 0:22:23.

## Usage

Session `26c27205-298c-5008-9fc6-9d61d66b9d1d`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 19 | 52 | 105 | 33.540 | 3.656 | 8.384.699 | 185.814 | 0 | 185.814 | 58.572 | 171.235 | 0:07:54 |
| spec-author | 1 | a6a5e1489f2edf091 | Spec author for #1638 | large | medium | 1 | 10 | 20 | 20.501 | 5.257 | 672.816 | 127.583 | 127.583 | 0 | 14.727 | 112.858 | 0:08:07 |
| skeptic | 1 | aceb6340b7495cab9 | Skeptic for #1638 | large | high | 1 | 16 | 32 | 25.783 | 7.517 | 1.712.733 | 169.568 | 169.568 | 0 | 14.260 | 160.691 | 0:08:05 |
| spec-author | 2 | a23635051fe42fe0d | Amend spec for #1638 | large | medium | 2 | 11 | 22 | 11.582 | 1.988 | 833.810 | 116.649 | 116.649 | 0 | 15.088 | 107.405 | 0:05:29 |
| test-implementer | 1 | af07003eadfcaaad8 | Tests for #1638 | large | medium | 1 | 11 | 22 | 27.978 | 6.910 | 1.164.635 | 181.163 | 181.163 | 0 | 14.939 | 172.068 | 0:09:05 |
| implementer | 1 | aed73fbefc28906f5 | Implement RH6028 for #1638 | large | medium | 1 | 9 | 18 | 10.348 | 805 | 588.950 | 108.169 | 108.169 | 0 | 14.943 | 99.070 | 0:04:59 |
| cleaner | 1 | a755b0f35e256dff3 | Cleaner for #1638 | medium | low | 1 | 6 | 12 | 1.876 | 116 | 137.354 | 34.212 | 34.212 | 0 | 14.845 | 19.369 | 0:01:35 |
| spec-checker | 1 | a070f080f8202670d | Spec check for #1638 | medium | medium | 1 | 9 | 18 | 12.387 | 7.897 | 546.995 | 115.870 | 115.870 | 0 | 14.395 | 101.477 | 0:03:59 |
| auditor | 1 | a41293e7a7904b8ee | Full audit for #1638 | large | high | 1 | 14 | 28 | 23.122 | 9.164 | 1.678.925 | 183.381 | 183.381 | 0 | 14.546 | 174.218 | 0:06:06 |
| spec-author | 3 | a28f360a804fa9700 | Spec repair for #1638 | large | medium | 1 | 6 | 12 | 6.991 | 1.715 | 274.278 | 73.671 | 73.671 | 0 | 15.183 | 64.975 | 0:04:26 |
| test-implementer | 2 | acebb805a10511a6e | Repair tests for #1638 | large | medium | 1 | 6 | 12 | 4.920 | 455 | 213.814 | 56.307 | 56.307 | 0 | 15.177 | 47.619 | 0:03:26 |
| implementer | 2 | a2d9085717dd5f2c3 | Repair code for #1638 | large | medium | 1 | 6 | 12 | 5.407 | 656 | 249.045 | 76.128 | 76.128 | 0 | 15.129 | 66.843 | 0:04:14 |
| cleaner | 2 | aa186a45b1c9bbe9b | Cleaner after repair, #1638 | medium | low | 1 | 6 | 12 | 1.817 | 37 | 120.050 | 29.337 | 29.337 | 0 | 15.036 | 14.303 | 0:01:44 |
| spec-checker | 2 | a9d05270f4885899b | Spec check of repair, #1638 | medium | medium | 1 | 6 | 12 | 6.694 | 3.339 | 224.646 | 75.131 | 75.131 | 0 | 14.626 | 60.507 | 0:03:27 |
| auditor | 2 | a612c745a934e4839 | Audit of repair, #1638 | large | high | 1 | 6 | 12 | 7.539 | 2.201 | 236.706 | 80.440 | 80.440 | 0 | 14.740 | 65.702 | 0:01:14 |
| validator | 1 | aa5324cb2dc2e78f7 | Validate final tree, #1638 | small | low | 1 | 14 | 28 | 5.267 | 1.199 | 315.448 | 90.177 | 90.177 | 0 | 14.649 | 21.660 | 0:22:23 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 147 | 295 | 177.711 | 40.324 | 16.010.411 | 1.358.873 | 1.173.059 | 185.814 |
| medium | 27 | 54 | 22.774 | 11.389 | 1.029.045 | 254.550 | 254.550 | 0 |
| small | 14 | 28 | 5.267 | 1.199 | 315.448 | 90.177 | 90.177 | 0 |
| **Total** | 188 | 377 | 205.752 | 52.912 | 17.354.904 | 1.703.600 | 1.517.786 | 185.814 |

## Time

Durations per spawn are in the `Duration` column above.

| Role | Runs | Seconds |
|---|---|---|
| spec-author | 2 full `Reihitsu.ArchitectureTests` | 277 |
| skeptic | 1 focused `Reihitsu.Analyzer.Test` | 53 |
| test-implementer | 1 focused `Reihitsu.Analyzer.Test`, 1 full `Reihitsu.ArchitectureTests` | 159 |
| implementer | 5 focused `Reihitsu.Analyzer.Test`, 1 focused `Reihitsu.Core.Test`, 1 focused `Reihitsu.SelfHosting.Test`, 2 full `Reihitsu.ArchitectureTests` | 417 |
| cleaner | 2 focused `Reihitsu.Analyzer.Test`, 1 focused `Reihitsu.Core.Test`, 2 focused `Reihitsu.SelfHosting.Test` | 46 |
| spec-checker | 2 focused `Reihitsu.Analyzer.Test`, 2 full `Reihitsu.ArchitectureTests` | 314 |
| auditor | 3 focused `Reihitsu.Analyzer.Test` | 123 |
| validator | 1 full `Reihitsu.Analyzer.Test`, 1 full `Reihitsu.Formatter.Test`, 1 full `Reihitsu.Core.Test`, 1 full `Reihitsu.Cli.Test`, 1 full `Reihitsu.ArchitectureTests`, 1 full `Reihitsu.Tooling.Test`, 1 full `Reihitsu.Playground.Test`, 1 focused `Reihitsu.SelfHosting.Test` | 1248 |

Builds through `scripts/build.sh`: cleaner 2 (126 seconds), lead 1 (62 seconds), validator 1 (63 seconds).

Runs in throwaway clones are not in the log: those of the first spec author's prototype and the first test implementer's stand-ins.

## Decisions taken

Five. The ones the maintainer may want to see: the fix writes the gaps itself instead of formatting the clause, as the issue proposed; and an RH6002 find, whose fix moves code where a comma is missing (`M(a 2)`), was neither filed nor registered, because its input has a syntax error.

## Suggestions

- **State in `sdd/policy.md` what code with syntax errors is worth.** With answer 5 the maintainer said that it is of no interest. No rule says so, and the follow-up filter would have filed the RH6002 find as damage to user code. Questions 4 and 5, the repair round, and that find all came from such code. Where a host can still show a diagnostic there, the cheapest general answer may be that no rule reports in a file with a syntax error, as the maintainer decided for RH5126 and RH5127.
