# issues-1827-1739-argument-list-layout-rules

| | |
|---|---|
| Date | 2027-01-01 |
| Run | issues #1827, #1739 |
| Pull request | #2579 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | RH5124: which parentheses are reported | every argument list, an attribute's included | yes |
| 2 | output question | RH5124: a comment or a directive in front of the parenthesis | reported without a fix, an attribute's included | no; the first draft left out the attribute, and the recommendation changed after the maintainer's question |
| 3 | output question | RH5124: what the fix writes | lays out the list, in a chain the chain | yes |
| 4 | output question | RH5125: which commas are reported | argument lists and attribute argument lists | yes |
| 5 | output question | RH5125: a comment in front of the comma | reported without a fix | yes |
| 6 | output question | RH5125: what the fix writes; comments in the list | lays out the list; only a comment between arguments withholds it | yes |
| 7 | output question | both rules in a file with a syntax error | silent | yes |
| 8 | output question | RH5124: an object creation in front of a wrapped chain | lays out the chain | yes |
| 10 | 10 | declare a comment in front of an attribute's parenthesis unsupported | declared, in this run | yes |

## Cost

Two batches of output questions, with two follow-up turns on question 2, and one wait for the coordinator's numbers. Two repair rounds, neither of them about behavior: three text gaps the spec checker found, and two low audit findings in test code (four display names, one helper added twice). No validator failure.

Spawned more than once: the spec author four times (shape questions, draft, amendments, text gaps), the spec checker three times, and the test implementer, the cleaner, and the auditor twice, each second time for a repair round.

The specification was the most expensive stage: three spec-author spawns and the skeptic before the first test, about 41 minutes. The largest single spawn was the test implementer (0:25:17). The first cleaner took 0:21:46 and ran the full self-hosting project twice, 645 seconds.

## Usage

Session `3430a754-9847-54e8-b01c-a5bcda1cca87`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 21 | 56 | 116 | 44.513 | 5.274 | 9.181.779 | 294.084 | 0 | 294.084 | 58.582 | 183.324 | 0:11:21 |
| spec-author | 1 | a91659705ba01c599 | Spec author: argument list rules | large | medium | 1 | 14 | 28 | 21.498 | 6.183 | 1.634.735 | 188.560 | 188.560 | 0 | 14.790 | 173.772 | 0:04:54 |
| spec-author | 2 | a3dbe022473f0bf1f | Spec author: full draft | large | medium | 1 | 17 | 34 | 50.033 | 17.489 | 2.560.528 | 233.376 | 233.376 | 0 | 15.440 | 217.938 | 0:10:54 |
| skeptic | 1 | a0799ef5c5ab22e9b | Skeptic: argument list rules | large | high | 1 | 20 | 40 | 46.342 | 21.017 | 3.313.569 | 236.468 | 236.468 | 0 | 14.806 | 227.045 | 0:13:47 |
| spec-author | 3 | ae82508ebc25ec95c | Spec author: amend the draft | large | medium | 1 | 19 | 38 | 45.936 | 12.445 | 3.048.515 | 238.491 | 238.491 | 0 | 15.703 | 222.790 | 0:11:56 |
| test-implementer | 1 | ab25010f493a2fc57 | Test implementer: RH5124, RH5125, FMT-UNSUP-014 | large | medium | 1 | 28 | 56 | 83.650 | 15.979 | 6.679.103 | 362.349 | 362.349 | 0 | 15.127 | 353.066 | 0:25:17 |
| implementer | 1 | a1cadfe6016db6d4d | Implementer: RH5124, RH5125, FMT-UNSUP-014 | large | medium | 1 | 16 | 32 | 29.828 | 6.764 | 2.276.122 | 211.893 | 211.893 | 0 | 15.032 | 202.705 | 0:12:12 |
| cleaner | 1 | a8770f16f634aeeb7 | Cleaner: format and Release build | medium | low | 1 | 19 | 38 | 10.656 | 1.920 | 837.860 | 195.998 | 195.998 | 0 | 14.897 | 59.595 | 0:21:46 |
| spec-checker | 1 | a1542143c07f7a56d | Spec checker: argument list rules | medium | medium | 1 | 21 | 42 | 24.764 | 14.751 | 2.973.385 | 230.152 | 230.152 | 0 | 14.445 | 215.709 | 0:05:35 |
| spec-author | 4 | a0a7f3a575eaa9c32 | Spec author: three text findings | large | medium | 1 | 10 | 20 | 10.701 | 3.179 | 614.558 | 109.721 | 109.721 | 0 | 14.996 | 94.727 | 0:03:56 |
| spec-checker | 2 | a07e6a08c51cd3565 | Spec checker: the text repair | medium | medium | 1 | 7 | 14 | 4.155 | 1.279 | 208.118 | 55.655 | 55.655 | 0 | 14.488 | 41.169 | 0:01:38 |
| auditor | 1 | ad9b168ee95e3d76d | Auditor: full audit | large | high | 1 | 24 | 48 | 40.984 | 17.173 | 6.808.907 | 434.013 | 434.013 | 0 | 14.547 | 419.468 | 0:09:33 |
| test-implementer | 2 | a49cca0dc3f3fc51b | Test implementer: two audit findings | large | medium | 1 | 7 | 14 | 5.431 | 805 | 299.956 | 76.124 | 76.124 | 0 | 14.963 | 61.163 | 0:03:20 |
| cleaner | 2 | a18c230d69db7d5b4 | Cleaner: repair round | medium | low | 1 | 6 | 12 | 2.865 | 439 | 126.052 | 32.008 | 32.008 | 0 | 14.973 | 17.037 | 0:01:58 |
| spec-checker | 3 | aee5514e227a73044 | Spec checker: test repair | medium | medium | 2 | 6 | 12 | 3.641 | 991 | 140.469 | 43.847 | 43.847 | 0 | 14.493 | 29.356 | 0:02:15 |
| auditor | 2 | aee7ced7bf4586cdf | Auditor: the repair | large | high | 1 | 6 | 12 | 6.842 | 1.173 | 259.706 | 91.909 | 91.909 | 0 | 14.596 | 77.315 | 0:02:14 |
| validator | 1 | ad3bbe321f4d7a3f0 | Validator: full test run | small | low | 1 | 14 | 28 | 5.055 | 486 | 322.041 | 62.895 | 62.895 | 0 | 14.664 | 18.487 | 0:17:05 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 217 | 438 | 385.758 | 107.481 | 36.677.478 | 2.476.988 | 2.182.904 | 294.084 |
| medium | 59 | 118 | 46.081 | 19.380 | 4.285.884 | 557.660 | 557.660 | 0 |
| small | 14 | 28 | 5.055 | 486 | 322.041 | 62.895 | 62.895 | 0 |
| **Total** | 290 | 584 | 436.894 | 127.347 | 41.285.403 | 3.097.543 | 2.803.459 | 294.084 |

## Time

Durations per spawn are in the `Duration` column above.

| Role | Runs | Seconds |
|---|---|---|
| spec-author | 4 full `Reihitsu.ArchitectureTests` | 448 |
| test-implementer | 10 focused `Reihitsu.Analyzer.Test`, 6 focused `Reihitsu.Formatter.Test`, 1 focused `Reihitsu.Cli.Test`, 2 focused `Reihitsu.ArchitectureTests`, 1 full `Reihitsu.ArchitectureTests` | 921 |
| implementer | 4 focused `Reihitsu.Formatter.Test`, 3 focused `Reihitsu.Analyzer.Test`, 1 full `Reihitsu.ArchitectureTests`, 1 focused `Reihitsu.Cli.Test`, 1 focused `Reihitsu.Core.Test` | 463 |
| cleaner | 5 focused `Reihitsu.Analyzer.Test`, 5 focused `Reihitsu.Formatter.Test`, 1 focused `Reihitsu.Cli.Test`, 2 full `Reihitsu.ArchitectureTests`, 2 full `Reihitsu.SelfHosting.Test`, 1 focused `Reihitsu.SelfHosting.Test` | 1129 |
| spec-checker | 3 full `Reihitsu.ArchitectureTests`, 1 focused `Reihitsu.Analyzer.Test` | 356 |
| validator | 1 full `Reihitsu.Formatter.Test`, 1 full `Reihitsu.Core.Test`, 1 full `Reihitsu.Cli.Test`, 1 full `Reihitsu.ArchitectureTests`, 1 full `Reihitsu.Analyzer.Test`, 1 focused `Reihitsu.SelfHosting.Test`, 1 full `Reihitsu.Tooling.Test`, 1 full `Reihitsu.Playground.Test` | 1393 |

Builds through `scripts/build.sh`: test-implementer 2 (71 seconds), cleaner 4 (177 seconds), lead 1 (64 seconds), validator 1 (58 seconds).

The validator ran the default set in two lanes at the same time over one Release build: the analyzer project and the line-count rows took 672 seconds, the other six projects 721 seconds.

## Decisions taken

Eleven. The ones the maintainer may want to see: a parenthesis or a comma behind a comment that spans lines is not reported when the comment starts on the code's line, because SHARED-COMMENT-012 demands it (shown to the maintainer with the second batch); RH5107-003's wrong sentence "never a single line" was corrected as an adjacent fix; the spec check and the audit of the second repair ran at the same time; and the default test set ran in two lanes, on an instruction given in the session to run slow commands in parallel, against `squad/roles/validator.md`, which says never to split it.

## Suggestions

- **Show the whole list of constructs in every row of a question.** Question 2 showed the exception for attributes without saying what constructors do. The maintainer had to ask; a table of constructs against options answered it at once.
- **The skeptic's unsupported-shape option came after the answer it would have changed.** Question 2 was asked before anybody named declaring the attribute's shape unsupported (question 10), which removes the exception the answer created. The spec author could name that option with the shape questions.
- **Let text-only or test-only repairs run the spec checker and the auditor at once.** Neither check of the second repair round needed the other.
