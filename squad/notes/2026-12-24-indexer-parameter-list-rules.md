# indexer-parameter-list-rules

| | |
|---|---|
| Date | 2026-12-24 |
| Run | issue #1650 |
| Pull request | #2474 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Which rules check the parameter list of an indexer with accessors | A: RH5105 to RH5109, as for a method | yes |
| 2 | output question | Whether they also report an indexer with an expression body, which RH5419 reports | A: no | yes |
| 3 | output question | Whether a list the formatter keeps on several lines is reported | A: yes, as for a method; no fix where it holds a comment | yes |
| 4 | output question | Whether the RH5105 and RH5106 texts name the bracket | A: yes | yes |

## Cost

- Stops: one batch of four output questions, asked before the full draft; no escalation.
- Repair rounds: one. The spec checker found that the change doc's *Decisions* left out one half of the first answer. The round also carried a merge of `main` with one conflict in a spec's `Uses` row.
- Spawned more than once: the spec author (3: the draft, continued once with the answers; the skeptic's two wording corrections; the repair with the merge), the cleaner and the spec checker (2 each, the second for the repair and the merge).
- Most expensive: the spec author's draft, the skeptic, and the auditor, each with a context growth of about 200 thousand tokens. No test and no production code was repaired.

## Usage

Session `6177d3e1-8d22-5bfe-af67-c5d80b0486bc`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 15 | 46 | 89 | 28.992 | 2.006 | 8.425.470 | 242.795 | 0 | 242.795 | 69.861 | 177.548 | 0:08:52 |
| spec-author | 1 | ac7895fe8addba4d5 | Spec author for #1650 | large | medium | 2 | 22 | 46 | 41.373 | 10.757 | 2.738.554 | 329.964 | 329.964 | 0 | 15.721 | 208.375 | 0:28:46 |
| skeptic | 1 | adab58253fcc79656 | Skeptic on the #1650 spec | large | high | 1 | 15 | 30 | 31.748 | 11.870 | 2.197.997 | 209.112 | 209.112 | 0 | 15.268 | 200.288 | 0:10:18 |
| spec-author | 2 | a49d895d6997fc532 | Amend #1650 texts, accept change doc | large | medium | 1 | 8 | 16 | 6.748 | 1.260 | 308.525 | 53.480 | 53.480 | 0 | 15.866 | 43.458 | 0:05:05 |
| test-implementer | 1 | a4823907c23bea256 | Tests for #1650 | large | medium | 1 | 16 | 32 | 47.926 | 16.632 | 1.978.317 | 185.381 | 185.381 | 0 | 15.686 | 176.601 | 0:12:06 |
| implementer | 1 | aaf99ac329ca4f40c | Implement #1650 | large | medium | 1 | 13 | 26 | 16.454 | 3.122 | 1.084.999 | 133.339 | 133.339 | 0 | 15.784 | 124.458 | 0:07:15 |
| cleaner | 1 | a6687399ee17e4c72 | Clean #1650 diff | medium | low | 1 | 6 | 12 | 1.978 | 129 | 140.244 | 34.098 | 34.098 | 0 | 15.593 | 18.507 | 0:02:20 |
| spec-checker | 1 | a94cf106a548f6676 | Spec check #1650 | medium | medium | 1 | 10 | 20 | 12.286 | 6.549 | 780.473 | 159.961 | 159.961 | 0 | 15.203 | 144.760 | 0:04:15 |
| spec-author | 3 | afeeb9aabac08496d | Repair doc, merge main for #1650 | large | medium | 1 | 14 | 28 | 13.370 | 2.286 | 882.526 | 296.147 | 296.147 | 0 | 15.955 | 100.872 | 0:19:02 |
| cleaner | 2 | abc63953a5a74973c | Clean merged #1650 tree | medium | low | 1 | 8 | 16 | 3.405 | 649 | 232.097 | 38.841 | 38.841 | 0 | 15.687 | 30.059 | 0:02:23 |
| spec-checker | 2 | aac5e07cfd18d3faa | Spec check repair round 1 | medium | medium | 1 | 6 | 12 | 3.423 | 971 | 157.284 | 43.350 | 43.350 | 0 | 15.221 | 28.131 | 0:02:48 |
| auditor | 1 | a8add105658f8354c | Audit #1650 | large | high | 1 | 16 | 32 | 21.704 | 7.526 | 2.407.208 | 239.736 | 239.736 | 0 | 15.247 | 229.872 | 0:09:23 |
| validator | 1 | ae687a7244f308bcc | Validate #1650 | small | low | 1 | 14 | 28 | 5.774 | 844 | 320.066 | 92.948 | 92.948 | 0 | 15.223 | 20.113 | 0:23:16 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 150 | 299 | 208.315 | 55.459 | 20.023.596 | 1.689.954 | 1.447.159 | 242.795 |
| medium | 30 | 60 | 21.092 | 8.298 | 1.310.098 | 276.250 | 276.250 | 0 |
| small | 14 | 28 | 5.774 | 844 | 320.066 | 92.948 | 92.948 | 0 |
| **Total** | 194 | 387 | 235.181 | 64.601 | 21.653.760 | 2.059.152 | 1.816.357 | 242.795 |

## Time

Each spawn's duration is in the `Duration` column above; the spec author's draft (0:28:46) and the validation (0:23:16) took longest. From the timing log; "full" is a whole test project:

| Role | Builds | Test runs | Test time |
|---|---|---|---|
| lead | 1 (0:01:06) | – | 0:00:00 |
| spec-author | 1 (0:01:04) | 4 full ArchitectureTests, 3 focused Analyzer.Test | 0:10:16 |
| skeptic | 0 (0:00:00) | 1 full ArchitectureTests | 0:02:12 |
| test-implementer | 0 (0:00:00) | 6 focused Analyzer.Test, 1 full ArchitectureTests | 0:05:46 |
| implementer | 2 (0:01:40) | 4 focused Analyzer.Test, 1 focused Core.Test, 1 focused Formatter.Test, 1 full ArchitectureTests | 0:06:20 |
| cleaner | 2 (0:02:07) | 2 focused Analyzer.Test, 2 focused Formatter.Test, 2 focused Core.Test | 0:01:56 |
| spec-checker | 0 (0:00:00) | 2 full ArchitectureTests | 0:04:40 |
| validator | 1 (0:00:58) | 1 full Analyzer.Test, 1 full Formatter.Test, 1 full Core.Test, 1 full Cli.Test, 1 full ArchitectureTests, 1 full Tooling.Test, 1 full Playground.Test, 1 focused SelfHosting.Test | 0:21:54 |

Runs of one role that overlapped are summed, so their wall-clock time is shorter. The auditor's and the skeptic's fixture runs write no log line. The failed focused runs are new tests before the change, two of them compile errors in those tests; the failed architecture runs miss the tests of the two new requirements.

## Decisions taken

10. The ones a maintainer may want to see are in the pull request: the issue's own example stays unreported by RH5106 and RH5107 (row 5), the cleanup of the parameter-list parent policy (row 7), the two helpers moved to `Reihitsu.Core` (row 8), and the moved base that was left to CI (row 10).

## Suggestions

- The change doc's `Decisions` could be checked against `Maintainer answers` by the spec author before the handover, half by half: an answer that decides both a report and a fix result was recorded for the report only, and the missing sentence cost a repair round.
- The architecture project ran in full 10 times. For a change of only text, a filter on the spec and document tests would give the spec author the same answer sooner.
