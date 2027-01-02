# rh2005-named-attribute-argument

| | |
|---|---|
| Date | 2027-01-01 |
| Run | issue #2582 |
| Pull request | #2584 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None.

## Cost

No stops. Three repair rounds, none caused by a validator failure:

- **Round 1** (audit finding, high): a conditional directive inside the field declaration lets another build declare a further field, which the guard did not look for. It added RH2005-008 and ran spec author, test implementer, implementer, cleaner, spec checker, and auditor again.
- **Round 2** (audit finding, medium, test only): no test pinned the lower boundary of RH2005-008. A changed boundary left all 401 RH2005 tests green.
- **Round 3** (CI, `selfhosting`): `AnalyzerReportsNoViolationsOnOwnSourceCode` for RH2010 in `Reihitsu.SelfHosting.Test` reported five new test methods with more than 10 data rows. The cases moved to `[DynamicData]`; all 407 RH2005 tests stayed. No local run covered that row: the default set leaves the project out, and the line-count rows select only RH2008 and RH2111. The test implementer, the cleaner, and the validator ran once more for it, which `Usage` and `Time` below leave out.

Spawned more than once: the spec author twice; the test implementer, cleaner, spec checker, and auditor three times; the implementer twice. The validator was spawned three times: the first two runs were started before the audit verdict and stopped when it held a finding. Their logged builds and test runs took about 15 minutes, and the runs cut off are not in the log.

The run was most expensive in the audits and in the tests. The first audit alone took 0:09:14 and 209,500 tokens of cache writes.

## Usage

Session `a1e31e0b-db97-545d-b56f-c8cc3c8330a2`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 20 | 53 | 103 | 32.850 | 4.294 | 9.923.203 | 211.969 | 0 | 211.969 | 58.568 | 193.461 | 0:08:33 |
| skeptic | 1 | a4476a5c3bc91e93c | Premise check for #2582 | large | high | 1 | 15 | 30 | 38.401 | 18.085 | 1.289.097 | 139.415 | 139.415 | 0 | 14.180 | 125.237 | 0:06:20 |
| spec-author | 1 | a1340cfb2c1576b54 | Clarify RH2005 spec for #2582 | large | medium | 1 | 7 | 14 | 15.832 | 6.016 | 371.523 | 102.242 | 102.242 | 0 | 14.732 | 93.997 | 0:04:43 |
| test-implementer | 1 | a18ea581518abe3f7 | Write tests for RH2005-007 | large | medium | 1 | 13 | 26 | 27.149 | 8.065 | 1.138.584 | 136.249 | 136.249 | 0 | 14.670 | 127.423 | 0:07:45 |
| implementer | 1 | a759c9b5716d4e619 | Implement RH2005-007 | large | medium | 1 | 9 | 18 | 14.422 | 3.826 | 559.501 | 93.430 | 93.430 | 0 | 14.660 | 84.614 | 0:07:32 |
| cleaner | 1 | a49ab828fea6620ae | Format and clean Release build | medium | low | 1 | 6 | 12 | 1.544 | 18 | 114.026 | 27.962 | 27.962 | 0 | 14.533 | 13.431 | 0:01:49 |
| spec-checker | 1 | a037810c75d3d1995 | Check specs against the diff | medium | medium | 1 | 9 | 18 | 10.167 | 6.160 | 378.231 | 74.858 | 74.858 | 0 | 14.142 | 60.718 | 0:04:28 |
| validator | 1 | a2c07178a62a4e02d | Validate the final tree of #2582 | small | low | 1 | 5 | 10 | 2.137 | 341 | 74.940 | 22.663 | 22.663 | 0 | 14.419 | 8.246 | 0:01:13 |
| auditor | 1 | a416202f69478d37c | Full audit of #2582 | large | high | 1 | 14 | 28 | 32.637 | 16.681 | 1.865.660 | 209.500 | 209.500 | 0 | 14.308 | 200.575 | 0:09:14 |
| spec-author | 2 | af9badbed5f31ccd4 | Extend RH2005-007 in repair round | large | medium | 1 | 7 | 14 | 10.010 | 3.503 | 376.434 | 97.803 | 97.803 | 0 | 14.707 | 89.583 | 0:03:33 |
| test-implementer | 2 | a8cb522497a0cbf5c | Write tests for RH2005-008 | large | medium | 1 | 11 | 22 | 18.791 | 5.334 | 857.618 | 116.976 | 116.976 | 0 | 14.677 | 108.788 | 0:08:01 |
| implementer | 2 | aeaa80e8f8ef34a05 | Implement RH2005-008 | large | medium | 1 | 6 | 12 | 5.561 | 772 | 248.281 | 71.268 | 71.268 | 0 | 14.654 | 62.458 | 0:03:49 |
| cleaner | 2 | a01850db177c6c978 | Format and clean repaired tree | medium | low | 1 | 6 | 12 | 1.864 | 180 | 114.135 | 27.362 | 27.362 | 0 | 14.540 | 12.824 | 0:02:07 |
| validator | 2 | a346f7c045d2a5385 | Validate the repaired tree | small | low | 1 | 7 | 14 | 2.537 | 456 | 117.596 | 23.119 | 23.119 | 0 | 14.420 | 8.701 | 0:01:17 |
| spec-checker | 2 | ad761286b9f4c6562 | Check specs after the repair | medium | medium | 1 | 9 | 18 | 7.115 | 2.738 | 379.656 | 70.413 | 70.413 | 0 | 14.204 | 56.211 | 0:04:02 |
| auditor | 2 | a6b835ace81f50a90 | Audit repair round 1 of #2582 | large | high | 1 | 9 | 18 | 14.609 | 4.855 | 613.226 | 116.855 | 116.855 | 0 | 14.363 | 107.875 | 0:06:47 |
| issue-manager | 1 | a25d720f5fc5f1b48 | File the two RH2005 follow-ups | medium | medium | 1 | 8 | 16 | 8.214 | 2.743 | 283.918 | 61.561 | 61.561 | 0 | 14.031 | 47.532 | 0:00:53 |
| test-implementer | 3 | a44f61efe139b571a | Pin RH2005-008 lower boundary | large | medium | 2 | 7 | 14 | 6.992 | 1.667 | 296.004 | 66.824 | 66.824 | 0 | 14.714 | 58.599 | 0:01:04 |
| cleaner | 3 | a03854972f5fed75b | Format and clean round 2 tree | medium | low | 1 | 5 | 10 | 1.512 | 44 | 93.933 | 20.455 | 20.455 | 0 | 14.542 | 12.401 | 0:01:53 |
| validator | 3 | a951b4f3d957f2adc | Validate the final tree | small | low | 2 | 10 | 20 | 5.677 | 657 | 177.284 | 52.772 | 52.772 | 0 | 14.420 | 15.135 | 0:05:20 |
| spec-checker | 3 | a584e0fe206a12db4 | Check specs after round 2 | medium | medium | 2 | 5 | 10 | 3.082 | 699 | 116.408 | 32.965 | 32.965 | 0 | 14.219 | 24.774 | 0:00:13 |
| auditor | 3 | a8309dab46f704d5b | Audit repair round 2 of #2582 | large | high | 1 | 7 | 14 | 7.071 | 1.788 | 372.235 | 105.016 | 105.016 | 0 | 14.311 | 90.707 | 0:02:31 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 158 | 313 | 224.325 | 74.886 | 17.911.366 | 1.467.547 | 1.255.578 | 211.969 |
| medium | 48 | 96 | 33.498 | 12.582 | 1.480.307 | 315.576 | 315.576 | 0 |
| small | 22 | 44 | 10.351 | 1.454 | 369.820 | 98.554 | 98.554 | 0 |
| **Total** | 228 | 453 | 268.174 | 88.922 | 19.761.493 | 1.881.677 | 1.669.708 | 211.969 |

## Time

Durations per spawn are in the `Duration` column above; the longest were the first audit (0:09:14), the test implementer (0:08:01 and 0:07:45), and the implementer (0:07:32). The validator's third run took about 15 minutes of wall-clock time; the column shows less, because the wait for its background lanes is not counted.

| Role | Runs | Seconds |
|---|---|---|
| spec-author | 2 full `Reihitsu.ArchitectureTests` | 272 |
| test-implementer | 10 focused `Reihitsu.Analyzer.Test`, 4 full `Reihitsu.ArchitectureTests` | 1195 |
| implementer | 6 focused `Reihitsu.Analyzer.Test`, 3 full `Reihitsu.ArchitectureTests` | 679 |
| cleaner | 3 focused `Reihitsu.Analyzer.Test` | 98 |
| spec-checker | 3 full `Reihitsu.ArchitectureTests` | 492 |
| auditor | 3 focused `Reihitsu.Analyzer.Test` | 369 |
| validator | 1 full run each of `Reihitsu.Analyzer.Test`, `Reihitsu.Tooling.Test`, and `Reihitsu.Playground.Test`; 3 each of `Reihitsu.Formatter.Test`, `Reihitsu.Core.Test`, `Reihitsu.Cli.Test`, and `Reihitsu.ArchitectureTests`; 1 focused `Reihitsu.SelfHosting.Test` | 2336 |

Builds through `scripts/build.sh`: cleaner 3 (198 seconds), validator 3 (194 seconds). Runs that were stopped before they ended are not in the log.

## Decisions taken

Fourteen. The ones the maintainer may want to see: the fix is also withheld for harmless fields that cannot be told apart cheaply (an excluded assignment, another attribute's argument of the same name in a file with a conditional directive, a conditional initializer); the run has no change doc, because SHARED-FIX-003 already demands the withheld fix; the skeptic ran before the spec author; and the default test set ran in two lanes next to the audit, against `squad/roles/validator.md`, which says never to split it.

## Suggestions

- **Add RH2010 to the line-count rows.** It limits test methods as RH2008 and RH2111 limit size, and a filtered run already pays for the whole analyzer pass, so the row costs nothing more. It would have saved round 3.
- **Ask which names another build declares.** When a guard looks for a declaration's names, the skeptic should also vary the declaration itself across builds, not only the uses. The first audit found that axis, and it cost a full repair round.
- **Mutate each boundary of a new guard.** The test implementer should run a new guard's tests against a moved boundary once the guard exists. The second audit's finding would not have reached it.
- **Let the validator split the default run.** Two lanes over one Release build finished in about 13 minutes, where the runs sum to about 26.
