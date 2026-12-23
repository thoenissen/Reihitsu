# rh5108-parameter-list-kinds

| | |
|---|---|
| Date | 2026-12-23 |
| Run | issues #1158, #1843 |
| Pull request | #2466 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | RH5108 reports the primary constructor of a class or a struct | A, reported and fixed | Yes |
| 2 | output question | RH5108 reports parenthesized lambdas and anonymous methods | A, both | Yes |
| 3 | output question | RH5108 reports extension blocks | A, reported and fixed | Yes |
| 4 | output question | RH5108 reports an interface's parameter list, which does not compile | A, reported and fixed | Yes |
| 5 | output question | The wording of the rule page | A, new opening sentences and the longer list of kinds | Yes |

## Cost

- Stops: one question batch, before the test implementer.
- Repair rounds: none. The spec checker and the auditor had no findings, and the validator had no failure.
- Skipped: the issue manager, because no candidate was marked as an issue.
- Spawned more than once: the spec author, for the answers; the test implementer and the implementer, for one disputed test and one adjacent fix.
- The disputed test: a formatter test expected text the formatter does not write, outside the parameter list. Before the change it stopped at the missing diagnostics, so its text was never compared until the implementer ran it.
- The adjacent fix: RH5108 reported a diagnostic without a location for an empty first parameter. The implementer met it with a temporary test; the skeptic's enumeration did not name it.
- Most expensive: the auditor, the skeptic, and the first spec author.
- The run took two sessions. The first one claimed the issues and did the intake check, but could not spawn a role, because it was started without the repository and so had no role definitions.

## Usage

Session `7e407e8e-b5de-5b0d-abd9-e52808de3185`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 13 | 39 | 74 | 28.634 | 2.542 | 6.172.403 | 171.512 | 0 | 171.512 | 70.961 | 146.398 | 0:06:29 |
| spec-author | 1 | aab89ee62e962f291 | Spec author for RH5108 run | large | medium | 1 | 12 | 24 | 24.816 | 7.493 | 1.148.086 | 154.117 | 154.117 | 0 | 15.869 | 145.152 | 0:07:12 |
| skeptic | 1 | a00e6ebcfba1a3cad | Skeptic for RH5108 run | large | high | 1 | 12 | 24 | 30.620 | 13.855 | 1.199.626 | 159.140 | 159.140 | 0 | 15.459 | 150.125 | 0:08:34 |
| spec-author | 2 | a772e00a07c56ead8 | Finalize RH5108 change doc | large | medium | 1 | 6 | 12 | 5.208 | 766 | 260.209 | 69.292 | 69.292 | 0 | 16.061 | 60.135 | 0:04:00 |
| test-implementer | 1 | adff784be56344fd2 | Tests for RH5108 run | large | medium | 1 | 11 | 22 | 27.765 | 6.227 | 1.018.045 | 139.618 | 139.618 | 0 | 15.862 | 130.662 | 0:06:31 |
| implementer | 1 | a6afca0fb8344df90 | Implement RH5108 change | large | medium | 1 | 10 | 20 | 10.472 | 1.697 | 619.300 | 92.330 | 92.330 | 0 | 15.840 | 83.393 | 0:05:51 |
| test-implementer | 2 | ab60c60c82dc2a481 | Correct and extend RH5108 tests | large | medium | 1 | 10 | 20 | 16.930 | 4.115 | 773.313 | 114.524 | 114.524 | 0 | 16.111 | 105.319 | 0:04:56 |
| implementer | 2 | a1753e66ec8635e4f | RH5108 empty first parameter | large | medium | 1 | 5 | 10 | 4.159 | 451 | 172.060 | 50.755 | 50.755 | 0 | 15.895 | 41.763 | 0:02:34 |
| cleaner | 1 | a900d7c8ccdea65f5 | Clean RH5108 change | medium | low | 1 | 6 | 12 | 2.082 | 95 | 136.491 | 26.340 | 26.340 | 0 | 15.740 | 17.505 | 0:01:00 |
| spec-checker | 1 | a0dadeece1d03016e | Spec check RH5108 run | medium | medium | 1 | 8 | 16 | 8.469 | 4.455 | 455.159 | 111.491 | 111.491 | 0 | 15.305 | 102.631 | 0:02:15 |
| auditor | 1 | a43aeb86367299fc2 | Audit RH5108 run | large | high | 1 | 14 | 28 | 20.944 | 7.259 | 1.679.132 | 182.306 | 182.306 | 0 | 15.410 | 173.338 | 0:04:14 |
| validator | 1 | a87f06d663c0175ab | Validate RH5108 run | small | low | 1 | 16 | 32 | 6.223 | 914 | 428.636 | 54.470 | 54.470 | 0 | 15.343 | 22.801 | 0:16:20 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 119 | 234 | 169.548 | 44.405 | 13.042.174 | 1.133.594 | 962.082 | 171.512 |
| medium | 14 | 28 | 10.551 | 4.550 | 591.650 | 137.831 | 137.831 | 0 |
| small | 16 | 32 | 6.223 | 914 | 428.636 | 54.470 | 54.470 | 0 |
| **Total** | 149 | 294 | 186.322 | 49.869 | 14.062.460 | 1.325.895 | 1.154.383 | 171.512 |

## Time

Durations per spawn, from the table above: lead (main session) 0:06:29; spec-author 0:07:12 + 0:04:00; skeptic 0:08:34; test-implementer 0:06:31 + 0:04:56; implementer 0:05:51 + 0:02:34; cleaner 0:01:00; spec-checker 0:02:15; auditor 0:04:14; validator 0:16:20. The first session's time is not in it.

From the timing log:

| Role | Builds (s) | Full runs | Focused runs | Test time (s) |
|---|---|---|---|---|
| cleaner | 1 (37) | – | Analyzer 1 | 9 |
| implementer | – | Architecture 2 | Analyzer 7 | 380 |
| lead | 1 (37) | – | – | – |
| spec author | – | Architecture 2 | – | 217 |
| spec checker | – | Architecture 1 | – | 77 |
| test implementer | – | Architecture 2 | Analyzer 5 | 292 |
| validator | 1 (38) | Analyzer, Architecture, Cli, Core, Formatter, Playground, Tooling 1 each | SelfHosting 1 | 913 |

The skeptic and the auditor ran neither script.

## Decisions taken

Six. Worth the maintainer's look: a parameter list whose first parameter is empty is no longer reported, also for the kinds RH5108 checked before.

## Suggestions

- A test that fails for missing diagnostics does not show that its expected text is right. For a formatter test, the test implementer could run `scripts/format.sh` on the input and compare the result with the expected text itself, instead of formatting both and comparing the two results.
- The failure-class catalog could name an element without any token, such as an empty parameter in incomplete code, as an input of every rule that reports the first token of an element.
