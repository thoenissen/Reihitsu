# core-member-callers

| | |
|---|---|
| Date | 2026-12-22 |
| Run | issue #2397 |
| Pull request | #2434 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None: the change adds an architecture test and removes unused internal members, so no visible output was in question.

## Cost

No stops, one repair round. Lane bug fix, not the issue's proposed tests lane, because the dead members were removed instead of excluded. The spec author ran after the test implementer, once the set of removed types was known. The repair round came from the first audit: a private copy of a shared test helper, and an incomplete comment in the new scan; test implementer, cleaner, spec checker, and auditor each ran a second time for it. The run was most expensive in the first test implementer (15:44, nineteen test runs, most of them to prove that each rule of the scan is covered) and the validator (21:45, one full default run). No role was skipped except the issue manager, which had no candidate.

## Usage

Session `eee8357f-b700-5ce9-ad30-981b2e089246`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 13 | 33 | 66 | 17.773 | 1.794 | 4.924.694 | 143.674 | 0 | 143.674 | 70.293 | 111.088 | 0:04:10 |
| skeptic | 1 | a3fe59022a38fba44 | Skeptic for issue 2397 | large | high | 1 | 18 | 36 | 42.863 | 9.105 | 1.945.601 | 190.887 | 190.887 | 0 | 15.431 | 175.458 | 0:09:06 |
| test-implementer | 1 | adf5926e684a29b09 | Test implementer for 2397 | large | medium | 1 | 13 | 26 | 29.573 | 7.643 | 1.045.745 | 275.280 | 275.280 | 0 | 15.909 | 135.940 | 0:15:44 |
| spec-author | 1 | a55124c17146de03f | Spec author for 2397 | large | medium | 1 | 7 | 14 | 4.454 | 646 | 305.442 | 76.295 | 76.295 | 0 | 15.742 | 67.457 | 0:02:36 |
| implementer | 1 | ae99034c17707ad90 | Implementer for 2397 | large | medium | 1 | 10 | 20 | 10.782 | 2.536 | 483.223 | 78.761 | 78.761 | 0 | 15.712 | 68.893 | 0:07:52 |
| cleaner | 1 | a1af8a4434affe3c2 | Cleaner for 2397 | medium | low | 1 | 6 | 12 | 1.901 | 275 | 130.787 | 32.898 | 32.898 | 0 | 15.611 | 17.289 | 0:02:16 |
| spec-checker | 1 | ab510a6ba7662c187 | Spec checker for 2397 | medium | medium | 1 | 6 | 12 | 4.013 | 1.407 | 197.959 | 81.229 | 81.229 | 0 | 15.165 | 66.066 | 0:02:43 |
| auditor | 1 | aac4115c7062da2c4 | Auditor for 2397 | large | high | 1 | 12 | 24 | 18.114 | 6.747 | 1.334.685 | 171.434 | 171.434 | 0 | 15.241 | 161.576 | 0:05:03 |
| test-implementer | 2 | ab0fcf498fdaee622 | Test repair for 2397 | large | medium | 1 | 7 | 14 | 5.744 | 733 | 284.034 | 64.211 | 64.211 | 0 | 15.676 | 54.379 | 0:03:28 |
| cleaner | 2 | ad7f72ecfab99a9b5 | Cleaner for 2397 repair | medium | low | 1 | 4 | 8 | 1.176 | 61 | 72.535 | 19.243 | 19.243 | 0 | 15.625 | 10.523 | 0:02:12 |
| spec-checker | 2 | aff481698561d2554 | Spec check of 2397 repair | medium | medium | 1 | 6 | 12 | 2.755 | 643 | 166.135 | 42.856 | 42.856 | 0 | 15.233 | 34.068 | 0:02:47 |
| auditor | 2 | ae84c5b929296f043 | Audit of 2397 repair | large | high | 1 | 7 | 14 | 7.538 | 2.247 | 358.865 | 80.553 | 80.553 | 0 | 15.321 | 71.674 | 0:02:39 |
| validator | 1 | acc225559dda6da16 | Validator for 2397 | small | low | 1 | 12 | 24 | 4.379 | 619 | 239.209 | 71.037 | 71.037 | 0 | 15.216 | 15.744 | 0:21:45 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 107 | 214 | 136.841 | 31.451 | 10.682.289 | 1.081.095 | 937.421 | 143.674 |
| medium | 22 | 44 | 9.845 | 2.386 | 567.416 | 176.226 | 176.226 | 0 |
| small | 12 | 24 | 4.379 | 619 | 239.209 | 71.037 | 71.037 | 0 |
| **Total** | 141 | 282 | 151.065 | 34.456 | 11.488.914 | 1.328.358 | 1.184.684 | 143.674 |

## Time

Spawn durations (from `Duration` above): lead 4:10, skeptic 9:06, test implementer 15:44 and 3:28, spec author 2:36, implementer 7:52, cleaner 2:16 and 2:12, spec checker 2:43 and 2:47, auditor 5:03 and 2:39, validator 21:45.

From the timing log, both spawns of a role together:

- skeptic: 1 build (130 s).
- test-implementer: test runs ArchitectureTests 16 focused, Core.Test 1 full, ArchitectureTests 4 full, Core.Test 1 focused (848 s).
- spec-author: test runs ArchitectureTests 1 full (118 s).
- implementer: test runs ArchitectureTests 1 focused, ArchitectureTests 1 full, Core.Test 1 focused, Formatter.Test 1 focused, Analyzer.Test 2 focused, Cli.Test 1 focused (381 s).
- cleaner: 2 builds (101 s); test runs ArchitectureTests 2 full, Core.Test 1 focused (137 s).
- spec-checker: test runs ArchitectureTests 2 full (260 s).
- lead: 1 build (51 s).
- auditor: test runs ArchitectureTests 6 focused (240 s).
- validator: 1 build (49 s); test runs Analyzer.Test 1 full, Formatter.Test 1 full, Core.Test 1 full, Cli.Test 1 full, ArchitectureTests 1 full, Tooling.Test 1 full, Playground.Test 1 full, SelfHosting.Test 1 focused (1180 s).

## Decisions taken

Nine. The ones worth the maintainer's eye: the check covers internal members as well as public ones; constants and enum members are excluded, because they leave no reference in the compiled code; `Reihitsu.Tooling` and `Reihitsu.Playground` do not count as callers; every dead member found was removed, so the check has no exclusion by name.

## Suggestions

- The test implementer could search the test helpers for an existing one before writing setup code, as the skeptic does for `Reihitsu.Core` helpers. Evidence: the only medium audit finding was a fourth private copy of a reference set that a shared helper already builds, and it cost a repair round of four spawns (about 11 minutes).
