# rh2005-required-field

| | |
|---|---|
| Date | 2027-01-01 |
| Run | issue #2577 |
| Pull request | #2581 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None.

## Cost

No stops and no repair rounds. The audit passed with one wording finding in the spec.

Spawned more than once: the spec author, three times (the clarification with one amendment, a second amendment of the condition with one correction, and the wording finding); the test implementer, twice (the tests, and the correction of one disputed test).

The run was most expensive in the specification. The condition for a `required` in another build was decided four times (decisions 2, 5, 6, and 7). Each narrower condition left a shape whose fix does not compile, and the spec author found it only after the draft was written. The two spec authors took about 21 of the run's minutes for a fix of 47 production lines.

The disputed test used `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine`, whose raw-text loop applies the fix of the first diagnostic in the document and cannot pass a withheld one in front of a fixable one. The test implementer could not see that before the implementation existed, because the test failed for the expected reason until then.

## Usage

Session `0d4255a6-87dd-5227-8baf-ec69cc408822`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 15 | 43 | 85 | 31.443 | 5.539 | 6.687.064 | 179.927 | 0 | 179.927 | 58.570 | 162.717 | 0:06:11 |
| skeptic | 1 | aa74c7015f07dca6c | Premise check for #2577 | large | high | 1 | 11 | 22 | 25.269 | 10.149 | 812.354 | 124.525 | 124.525 | 0 | 14.226 | 116.326 | 0:05:27 |
| spec-author | 1 | a455e970949619f7d | Clarify RH2005 spec for #2577 | large | medium | 2 | 11 | 24 | 26.963 | 10.345 | 889.684 | 123.097 | 123.097 | 0 | 14.670 | 114.914 | 0:12:34 |
| spec-author | 2 | a3d093a29bea2651b | Amend RH2005-006 per decision 6 | large | medium | 2 | 12 | 26 | 29.288 | 9.715 | 1.001.088 | 127.084 | 127.084 | 0 | 14.870 | 118.701 | 0:08:57 |
| test-implementer | 1 | ad9104f21ee2dd407 | Write tests for RH2005-006 | large | medium | 1 | 9 | 18 | 15.549 | 3.141 | 713.771 | 125.117 | 125.117 | 0 | 14.677 | 116.929 | 0:04:48 |
| implementer | 1 | a5095baa1ab740f51 | Implement RH2005-006 | large | medium | 1 | 11 | 22 | 10.876 | 3.070 | 744.571 | 100.611 | 100.611 | 0 | 14.658 | 91.797 | 0:04:29 |
| test-implementer | 2 | a399e20159c2b2db3 | Correct disputed RH2005 Fix All test | large | medium | 1 | 9 | 18 | 8.809 | 1.276 | 531.637 | 95.162 | 95.162 | 0 | 14.892 | 86.759 | 0:04:07 |
| cleaner | 1 | ade80316c09294d8e | Format and clean Release build | medium | low | 1 | 5 | 10 | 1.363 | 65 | 91.735 | 29.444 | 29.444 | 0 | 14.571 | 14.875 | 0:01:28 |
| spec-checker | 1 | a2d204c4056a77b70 | Check specs against the diff | medium | medium | 1 | 6 | 12 | 9.420 | 5.637 | 229.457 | 74.074 | 74.074 | 0 | 14.181 | 65.921 | 0:02:53 |
| auditor | 1 | a0028aacbef0dc294 | Full audit of #2577 | large | high | 1 | 8 | 16 | 18.450 | 9.127 | 608.525 | 153.531 | 153.531 | 0 | 14.288 | 145.268 | 0:03:05 |
| issue-manager | 1 | af7ec79d7fa8d85a7 | File the CS0617 follow-up | medium | medium | 2 | 8 | 16 | 4.780 | 935 | 274.031 | 53.676 | 53.676 | 0 | 14.071 | 44.988 | 0:00:43 |
| spec-author | 3 | a5ce073658bbd8b17 | Fix one spec sentence | large | medium | 1 | 6 | 12 | 2.385 | 213 | 132.824 | 25.036 | 25.036 | 0 | 14.618 | 16.905 | 0:00:35 |
| validator | 1 | aaacc1c671b17ede9 | Validate the final tree of #2577 | small | low | 2 | 10 | 20 | 6.223 | 1.375 | 245.000 | 55.111 | 55.111 | 0 | 14.391 | 22.252 | 0:12:04 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 120 | 243 | 169.032 | 52.575 | 12.121.518 | 1.054.090 | 874.163 | 179.927 |
| medium | 19 | 38 | 15.563 | 6.637 | 595.223 | 157.194 | 157.194 | 0 |
| small | 10 | 20 | 6.223 | 1.375 | 245.000 | 55.111 | 55.111 | 0 |
| **Total** | 149 | 301 | 190.818 | 60.587 | 12.961.741 | 1.266.395 | 1.086.468 | 179.927 |

## Time

Durations per spawn are in the `Duration` column above; the longest were the spec author (0:12:34 and 0:08:57) and the validator (0:12:04).

| Role | Runs | Seconds |
|---|---|---|
| spec-author | 5 full `Reihitsu.ArchitectureTests` | 595 |
| test-implementer | 4 focused `Reihitsu.Analyzer.Test`, 2 full `Reihitsu.ArchitectureTests` | 489 |
| implementer | 2 focused `Reihitsu.Analyzer.Test`, 1 full `Reihitsu.ArchitectureTests` | 224 |
| cleaner | 1 focused `Reihitsu.Analyzer.Test` | 11 |
| spec-checker | 1 full `Reihitsu.ArchitectureTests` | 115 |
| validator | 1 full run of each of the 7 default projects, 1 focused `Reihitsu.SelfHosting.Test` | 1371 |

Builds through `scripts/build.sh`: cleaner 1 (59 seconds), validator 1 (62 seconds).

The validator ran the default set in two lanes at the same time: `Reihitsu.Analyzer.Test` and the line-count rows took 683 seconds, the other six projects 688 seconds.

## Decisions taken

Ten. The ones the maintainer may want to see: the fix is withheld for a whole file that holds a conditional directive and the word `required`, which also refuses some harmless fields (the pull request shows one); the run has no change doc, because SHARED-FIX-003 already demands the withheld fix; and the default test set ran in two lanes, against `squad/roles/validator.md`, which says never to split it.

## Suggestions

- **Refuse by the widest cheap check first.** When a guard depends on what another build compiles, start from the check on the whole file and narrow it only when that refuses code people commonly write. This run started narrow and widened three times.
- **Let the validator split the default run.** Two lanes by project over one Release build took about half of the summed test time, and no test failed. The cost tests, which need an idle machine, are not in the default set.
- **A raw-text helper that skips withheld diagnostics.** `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` cannot check a withheld diagnostic in front of a fixable one; its documentation does not say so.
