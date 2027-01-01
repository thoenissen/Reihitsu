# embedded-statement-own-line

| | |
|---|---|
| Date | 2027-01-01 |
| Run | issue #2233 |
| Pull request | #2567 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question, escalation 5 | Which bodies does the new rule RH5120 report | The bodies of `while`, `for`, `foreach`, `lock`, `using`, `fixed`, `do`; not of `if` and `else` | yes |
| 2 | output question | Does its fix add braces | No, it only moves the statement | yes |
| 3 | output question | Is a body that is only `;` reported | No | yes |
| 4 | output question | Widen RH5403 to an empty block on one line, or a new rule | Widen RH5403 | yes |
| 5 | output question, escalation 5 | A new rule RH5121 for `else` only, or also for `catch`, `finally`, `while` | `else` only | yes |
| 6 | output question | RH5120 fix on a statement whose later lines cannot move along | Always a fix, laid out like formatted code without braces | yes |
| 7 | output question | Column of an `else` whose `if` does not start its line | Under its `if` | yes |
| 8 | output question | An `else` behind the brace of an unbraced loop body | Not reported | yes |
| 9 | output question | Do the later lines of a wrapped condition move with the `else` | No | yes |
| 10 | output question | Does the laid-out statement get braces inside it | No braces anywhere | yes |
| 11 | output question | An `else` behind a brace that does not stand under its `if` | Under the brace | yes |
| 12 | output question | Titles, messages, and fix titles of the two rules | The proposed texts | yes |
| 13 | output question | RH5120 fix on a `do` with a body over several lines | Laid out as under a `while` | yes |
| 14 | output question | An argument under the first one that also stands two levels right of the `do` | Laid out | yes |

## Cost

Six stops, all output questions: three before the tests (5, 4, and 2 questions), one before the audit (the texts), one on an audit finding, and one on a spec check finding in the repair of it. Two repair rounds. The first came from the spec checker: three text findings. The second came from the full audit: a `do` with a body over several lines ended one column off, which no example, test, or question had shown, and three low findings. The audit of that repair passed with two text findings. No repair round was caused by the validator.

Spawned more than once: the spec author, nine times (shape questions; full draft; three amendments after answers and the skeptic; the first repair; the `do` requirement; a merge conflict; the sixth answer; an audit text finding — every follow-up went to a fresh agent, because the earlier one was large or its cache cold); the test implementer and the cleaner, three times each; the implementer and the auditor, twice; the spec checker, three times.

The run was expensive in the specification: about 1.3 million tokens of cache writes went to the nine spec author spawns. `main` was merged three times while the run was open, once with a conflict in a table row of `sdd/formatter-architecture.md`.

## Usage

Session `9278d249-cba4-5f93-9402-5eb496b8884c`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 32 | 82 | 169 | 63.136 | 9.072 | 17.084.249 | 438.515 | 0 | 438.515 | 58.564 | 253.793 | 0:16:24 |
| spec-author | 1 | afbead14f173d294b | Spec author for #2233 | large | medium | 1 | 12 | 24 | 21.797 | 6.874 | 953.224 | 126.949 | 126.949 | 0 | 14.878 | 118.558 | 0:05:18 |
| spec-author | 2 | aa4b8bf4cca7abb46 | Full spec draft for #2233 | large | medium | 1 | 22 | 44 | 71.167 | 26.841 | 5.210.068 | 372.464 | 372.464 | 0 | 15.043 | 363.908 | 0:18:56 |
| skeptic | 1 | ad3d064e91fe0776b | Skeptic for #2233 | large | high | 1 | 22 | 44 | 54.249 | 25.374 | 3.820.446 | 258.374 | 258.374 | 0 | 14.415 | 249.986 | 0:27:03 |
| spec-author | 3 | ae2d4763082f308ec | Amend spec draft for #2233 | large | medium | 1 | 20 | 40 | 60.503 | 20.273 | 3.727.724 | 277.420 | 277.420 | 0 | 15.267 | 268.640 | 0:21:02 |
| spec-author | 4 | aa9feea79522cfc42 | Accept change doc for #2233 | large | medium | 2 | 18 | 36 | 36.500 | 13.065 | 2.132.702 | 183.552 | 183.552 | 0 | 15.230 | 174.166 | 0:08:44 |
| test-implementer | 1 | ab7f1c872e4a77889 | Write tests for #2233 | large | medium | 1 | 33 | 66 | 91.644 | 22.053 | 8.832.545 | 390.694 | 390.694 | 0 | 14.987 | 381.551 | 0:27:33 |
| implementer | 1 | a9f71a5153c3b48c4 | Implement #2233 | large | medium | 1 | 17 | 34 | 38.584 | 9.301 | 2.879.342 | 258.850 | 258.850 | 0 | 15.026 | 250.310 | 0:11:37 |
| cleaner | 1 | a97ec143a62d2f34e | Clean up #2233 | medium | low | 1 | 8 | 16 | 3.384 | 695 | 280.677 | 46.128 | 46.128 | 0 | 14.845 | 37.771 | 0:03:02 |
| spec-checker | 1 | a716cb8a3b1250e82 | Spec check for #2233 | medium | medium | 1 | 14 | 28 | 19.486 | 10.893 | 1.285.309 | 182.099 | 182.099 | 0 | 14.516 | 173.611 | 0:03:58 |
| spec-author | 5 | a6dd8dbfbfc43ff07 | Spec repairs for #2233 | large | medium | 1 | 9 | 18 | 9.317 | 2.213 | 582.691 | 119.742 | 119.742 | 0 | 15.029 | 104.715 | 0:05:15 |
| spec-checker | 2 | ad53936836a986021 | Re-check spec repairs #2233 | medium | medium | 1 | 8 | 16 | 5.498 | 2.420 | 248.052 | 51.957 | 51.957 | 0 | 14.506 | 37.453 | 0:02:56 |
| auditor | 1 | a32e5c490401b0a30 | Full audit of #2233 | large | high | 1 | 22 | 44 | 42.205 | 17.929 | 3.855.770 | 306.405 | 306.405 | 0 | 14.671 | 297.117 | 0:08:00 |
| spec-author | 6 | aca3d4dae38c96ba0 | Spec the do body repair | large | medium | 1 | 20 | 40 | 52.010 | 25.795 | 2.598.283 | 196.138 | 196.138 | 0 | 15.485 | 180.655 | 0:16:22 |
| test-implementer | 2 | ac9eb9da5858544fc | Tests for RH5120-009 | large | medium | 1 | 10 | 20 | 26.453 | 8.352 | 927.832 | 154.135 | 154.135 | 0 | 15.328 | 144.651 | 0:07:38 |
| implementer | 2 | a9d3765ffac92d306 | Implement repair round 2 | large | medium | 1 | 11 | 22 | 21.112 | 6.675 | 1.133.351 | 161.902 | 161.902 | 0 | 15.275 | 152.471 | 0:08:26 |
| cleaner | 2 | a91afd1fae7bb3e3f | Clean up repair round 2 | medium | low | 1 | 7 | 14 | 2.584 | 359 | 153.368 | 31.098 | 31.098 | 0 | 15.097 | 16.003 | 0:03:57 |
| spec-author | 7 | a629763d6062d0fe8 | Resolve doc merge conflict | large | medium | 1 | 8 | 16 | 8.300 | 1.789 | 367.032 | 75.142 | 75.142 | 0 | 15.277 | 65.709 | 0:03:31 |
| spec-checker | 3 | a47b66cf128128a19 | Spec check repair round 2 | medium | medium | 1 | 14 | 28 | 12.348 | 6.092 | 1.112.947 | 128.288 | 128.288 | 0 | 14.695 | 113.595 | 0:02:46 |
| spec-author | 8 | af1d36620ca0c3b33 | Record batch 6 in specs | large | medium | 1 | 7 | 14 | 5.716 | 707 | 231.003 | 62.756 | 62.756 | 0 | 15.311 | 47.447 | 0:04:23 |
| test-implementer | 3 | a2c155d84590f5e93 | Test for batch 6 example | large | medium | 1 | 5 | 10 | 3.650 | 322 | 113.164 | 28.541 | 28.541 | 0 | 15.285 | 19.100 | 0:03:37 |
| auditor | 2 | abb4d1756711a5661 | Audit repair round 2 | large | high | 1 | 19 | 38 | 35.396 | 15.649 | 2.609.063 | 224.282 | 224.282 | 0 | 15.039 | 214.626 | 0:11:54 |
| cleaner | 3 | a2987b3549d5b2ab3 | Fix audit text finding 6 | medium | low | 1 | 5 | 10 | 1.777 | 188 | 92.026 | 28.914 | 28.914 | 0 | 15.129 | 13.787 | 0:01:06 |
| spec-author | 9 | a10bcde8f9b1134f4 | Fix audit text finding 5 | large | medium | 2 | 5 | 10 | 4.383 | 1.137 | 128.105 | 40.253 | 40.253 | 0 | 15.113 | 30.984 | 0:01:12 |
| validator | 1 | a47bf453b6eceea27 | Validate the final tree | small | low | 1 | 19 | 38 | 4.169 | 251 | 487.595 | 32.022 | 32.022 | 0 | 14.734 | 17.290 | 0:23:43 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 342 | 689 | 646.122 | 213.421 | 57.186.594 | 3.676.114 | 3.237.599 | 438.515 |
| medium | 56 | 112 | 45.077 | 20.647 | 3.172.379 | 468.484 | 468.484 | 0 |
| small | 19 | 38 | 4.169 | 251 | 487.595 | 32.022 | 32.022 | 0 |
| **Total** | 417 | 839 | 695.368 | 234.319 | 60.846.568 | 4.176.620 | 3.738.105 | 438.515 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together:

- spec-author: test runs ArchitectureTests 10 full (869 s).
- test-implementer: test runs Analyzer.Test 4 focused, Formatter.Test 2 focused, ArchitectureTests 2 full (374 s).
- implementer: builds 4 (164 s); test runs Analyzer.Test 6 focused, Formatter.Test 5 focused, ArchitectureTests 4 full (588 s).
- cleaner: builds 2 (106 s); test runs Analyzer.Test 4 focused, Formatter.Test 4 focused, ArchitectureTests 2 full (561 s).
- spec-checker: test runs Analyzer.Test 2 focused, ArchitectureTests 3 full (291 s).
- auditor: builds 1 (3 s); test runs Analyzer.Test 1 focused, Formatter.Test 1 focused, ArchitectureTests 1 full (218 s).
- validator: builds 1 (62 s); test runs Analyzer.Test, Formatter.Test, Core.Test, Cli.Test, ArchitectureTests, Tooling.Test, and Playground.Test 1 full each, SelfHosting.Test 1 focused (1134 s).
- lead: builds 4 (254 s); test runs ArchitectureTests 1 full (71 s).

## Decisions taken

13. Worth the maintainer's eye: RH5120-009 also lays out two bodies under `for` and `while` that the question about the `do` did not show, by that answer's reason; an expression-bodied local function in a laid-out statement keeps its `=>`; and both new fixes are withheld inside one-line code that RH5403, RH5405, or RH5417 reports. The first two are in the pull request with their inputs and outputs.

## Suggestions

- The `do` was named in the first question, but every example with a body over several lines stood behind a `while` or a `using`. A question whose option lists several constructs could show the multi-line form for the one whose header width differs; that would have saved the second repair round.
- Four batches asked about cases next to an earlier answer. Once an answer introduces a second layout ("laid out like formatted code"), the spec author could enumerate what else that layout changes before the batch closes.
- The texts of a new rule were asked in a batch of their own, after the implementation. The spec author could hand over titles and fix titles with the first questions.
