# test-data-row-limit

| | |
|---|---|
| Date | 2026-12-30 |
| Run | issue #2446 |
| Pull request | #2555 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | The default limit: 10, 15, or 20 | A: 10, after seeing a real test of each size | no at first (20); yes after the maintainer named readability as the measure |
| 2 | output question | The setting's name | A: `maximumTestMethodDataRows` | yes |
| 3 | output question | The data source the message names | A: the one of the method's own framework | yes |
| 4 | output question | What counts as a data row, and on which methods (seven cases) | A for every case | yes |
| 5 | escalation 6 | This repository's own tests over the limit: fix them in the run, or exempt the rule with a follow-up | B: exempt with a follow-up | yes |
| 6 | output question | Which row is first in a partial method with rows of two frameworks on its two parts | A: the first one of the part without a body | yes |
| 7 | output question | The rule's basics: title, Warning, enabled, no code fix, one report per method on its name | A | yes |

## Cost

Two stops: before the tests (questions 1 to 5, with one more turn for question 1), and before the auditor (6 and 7). One repair round, caused by the first spec check: a requirement whose wording left the case of question 6 open, a CLI change missing from the change doc, and the missing answer of question 7. The full audit passed with one finding on two sentences of `scripts/README.md`, fixed with a passing text-only proof and no second audit. The one validation passed; it caused no repair.

Spawned more than once: the spec author, four times (draft; answers and the skeptic's findings; the repair round; the audit's text finding); the test implementer, four times (the tests; a message literal that `ResourceTextLiteralTests` forbids; the self-hosting test that requires a row per analyzer; the partial method of question 6); and the spec checker, twice. No second cleaner ran after the last test changes: the test implementer formatted its files and the lead ran the Release build.

The most expensive spawns were the test implementer, the auditor, and the skeptic, with a context growth of about 211, 195, and 174 thousand tokens. The first test implementer took 22 minutes and the validator 29.

## Usage

Session `26bd3c9e-86ad-59ba-b780-4ca764281c15`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 20 | 47 | 91 | 30.809 | 3.201 | 7.878.320 | 182.026 | 0 | 182.026 | 71.647 | 151.597 | 0:07:14 |
| spec-author | 1 | af62110b09f3304ef | Spec author for issue 2446 | large | medium | 1 | 14 | 28 | 29.979 | 6.299 | 1.301.519 | 139.670 | 139.670 | 0 | 16.184 | 129.330 | 0:07:51 |
| skeptic | 1 | a94be953b2bbcebf6 | Skeptic for issue 2446 | large | high | 1 | 16 | 32 | 28.911 | 11.173 | 1.724.585 | 189.855 | 189.855 | 0 | 15.739 | 174.118 | 0:04:23 |
| spec-author | 2 | ae47b06de7bd63fbe | Spec amendment for issue 2446 | large | medium | 1 | 11 | 22 | 18.252 | 4.292 | 803.297 | 113.484 | 113.484 | 0 | 16.621 | 103.767 | 0:05:31 |
| test-implementer | 1 | ac7e4b9e404e19aa5 | Tests for issue 2446 | large | medium | 1 | 22 | 44 | 46.951 | 8.659 | 3.201.962 | 415.914 | 415.914 | 0 | 16.451 | 210.897 | 0:22:31 |
| implementer | 1 | aa43e3658f46de68b | Implement RH2010 for issue 2446 | large | medium | 1 | 11 | 22 | 15.119 | 3.141 | 863.885 | 129.365 | 129.365 | 0 | 16.435 | 118.774 | 0:05:59 |
| test-implementer | 2 | a73b88c9fdf249ace | Correct disputed RH2010 test | large | medium | 1 | 6 | 12 | 3.853 | 468 | 202.628 | 55.334 | 55.334 | 0 | 16.484 | 44.694 | 0:02:45 |
| cleaner | 1 | ac358c24b757d01b9 | Clean the RH2010 change | medium | low | 1 | 9 | 18 | 3.894 | 790 | 200.321 | 74.206 | 74.206 | 0 | 16.350 | 24.931 | 0:07:45 |
| test-implementer | 3 | abf4a9ac78c288b5b | Correct self-hosting row test | large | medium | 1 | 6 | 12 | 6.098 | 549 | 140.098 | 98.581 | 98.581 | 0 | 16.557 | 37.653 | 0:07:34 |
| spec-checker | 1 | acbc0eac1787d1ead | Spec check for issue 2446 | medium | medium | 1 | 8 | 16 | 12.861 | 7.358 | 565.911 | 138.965 | 138.965 | 0 | 15.956 | 123.011 | 0:03:29 |
| spec-author | 3 | a4bee3c9701daa63b | Repair spec findings for 2446 | large | medium | 1 | 8 | 16 | 9.367 | 1.563 | 391.714 | 73.379 | 73.379 | 0 | 16.555 | 62.668 | 0:04:02 |
| test-implementer | 4 | ad9bb7ecca38a20db | Test partial mixed-framework case | large | medium | 1 | 10 | 20 | 7.857 | 734 | 478.851 | 70.415 | 70.415 | 0 | 16.615 | 59.644 | 0:05:37 |
| spec-checker | 2 | a359c1a3304aee0df | Second spec check for 2446 | medium | medium | 1 | 7 | 14 | 6.518 | 2.703 | 356.932 | 103.458 | 103.458 | 0 | 16.118 | 87.342 | 0:01:38 |
| auditor | 1 | af90295e6762e2942 | Audit issue 2446 | large | high | 1 | 13 | 26 | 21.623 | 8.481 | 1.600.754 | 211.439 | 211.439 | 0 | 16.063 | 195.378 | 0:03:21 |
| issue-manager | 1 | abfdb7162a6965966 | File follow-up issue for 2446 | medium | medium | 2 | 7 | 14 | 4.887 | 1.297 | 252.347 | 55.433 | 55.433 | 0 | 15.972 | 44.844 | 0:00:35 |
| spec-author | 4 | aaff8ff2c2d13548a | Fix two script README statements | large | medium | 1 | 5 | 10 | 1.900 | 85 | 118.716 | 29.265 | 29.265 | 0 | 16.512 | 18.597 | 0:00:17 |
| validator | 1 | a7f36ba68df15512a | Validate the final tree | small | low | 2 | 22 | 44 | 7.195 | 1.314 | 637.396 | 150.551 | 150.551 | 0 | 16.048 | 29.348 | 0:29:24 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 169 | 335 | 220.719 | 48.645 | 18.706.329 | 1.708.727 | 1.526.701 | 182.026 |
| medium | 31 | 62 | 28.160 | 12.148 | 1.375.511 | 372.062 | 372.062 | 0 |
| small | 22 | 44 | 7.195 | 1.314 | 637.396 | 150.551 | 150.551 | 0 |
| **Total** | 222 | 441 | 256.074 | 62.107 | 20.719.236 | 2.231.340 | 2.049.314 | 182.026 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together:

- spec-author: test runs ArchitectureTests 3 full (380 s).
- test-implementer: builds 1 (66 s); test runs Analyzer.Test 13 focused, Formatter.Test 2 focused, SelfHosting.Test 1 full and 4 focused, ArchitectureTests 6 full (1413 s).
- implementer: test runs Analyzer.Test 4 focused, Formatter.Test 1 focused, ArchitectureTests 1 full (224 s).
- cleaner: builds 1 (56 s); test runs Analyzer.Test 2 focused, Formatter.Test 1 focused, ArchitectureTests 1 full, SelfHosting.Test 1 full (375 s).
- spec-checker: test runs ArchitectureTests 2 full (173 s).
- lead: builds 1 (53 s).
- validator: builds 1 (56 s); test runs Analyzer.Test 2 full, Formatter.Test 2 full, Core.Test 2 full, Cli.Test 1 full, ArchitectureTests 1 full, Tooling.Test 1 full, Playground.Test 1 full, SelfHosting.Test 1 focused (1679 s).

The validator's first default run was stopped by a background time limit after three projects and repeated from the start, which cost about nine minutes. The skeptic, the auditor, and the spec author also used throwaway programs and a direct build, which the log does not record.

## Decisions taken

6. None the maintainer has to see: three on wording of the spec and the change doc, two on routing test corrections, and one on skipping a second cleaner. The issue's figures (3,300 methods with data rows, 140 above 10) were too low; the run counted 5,348 and 287 with a parser.

## Suggestions

- The spec author and the lead treated the exemption of a new rule in the self-hosting scan as settled by the answer, but a test outside the scan's own class requires a row for every analyzer, and only the cleaner's unfiltered self-hosting run found that. A new rule that this repository's code violates could name that run as a duty of the implementer.
- The first test implementer reported no architecture failure while its message literal broke `ResourceTextLiteralTests`. The run it relied on may have been made before the resource text existed, since that test compares against the resources; this was not checked.
- The rule's basics (title, severity, enabled, no code fix) were asked only after the first spec check. For a new rule they could belong to the first batch.
