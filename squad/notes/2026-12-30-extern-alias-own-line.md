# extern-alias-own-line

| | |
|---|---|
| Date | 2026-12-30 |
| Run | issue #2541 |
| Pull request | #2551 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Whether RH5119 reports a directive behind a namespace's opening brace | A: no, as RH5114 | yes |
| 2 | output question | A comment between two directives | A: reported without a fix; not reported when the comment spans the line break | yes |
| 3 | output question | Whether a type behind the directive makes it reported | A: no | yes |
| 4 | output question | Indentation of the moved line when the lines are indented differently | A: that of the first directive's line, as RH5114 | yes |
| 5 | output question | Texts and severity | A: as RH5114 | yes |
| 6 | output question | A directive behind one without its semicolon | A: not reported | yes |
| 7 | output question | An `extern` without `alias` | B: not reported | yes |

## Cost

Three stops, each a batch of output questions: the shape questions, the questions before the tests, and the two the audit raised. No repair round. The first audit passed; the third batch's answer changed the code, so test implementer, implementer, cleaner, spec checker, and auditor ran a second time for it. No validator failure.

The spec author ran five times: shape questions, full draft, amendment for batch 2, amendment for batch 3, and two wording findings of the second audit. Each was a fresh agent, because the previous one was past the size for a cold cache or the follow-up was another area.

`origin/main` moved after the validator (#2546, no file in common with this run). It was merged, the Release build and the RH5119 tests ran on the merged tree, and the full test set there was left to CI.

## Usage

Session `84d55559-57e4-5cf5-9999-2f63b5a2e49a`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 21 | 52 | 104 | 28.419 | 3.101 | 8.518.542 | 220.640 | 0 | 220.640 | 69.002 | 151.642 | 0:07:15 |
| spec-author | 1 | ab881b1c857b51e38 | Spec author: extern alias rule | large | medium | 1 | 8 | 16 | 10.810 | 2.495 | 482.183 | 100.691 | 100.691 | 0 | 16.197 | 90.338 | 0:03:23 |
| spec-author | 2 | a161b70bac6f506bb | Spec author: full draft | large | medium | 1 | 12 | 24 | 23.565 | 6.373 | 1.072.062 | 146.340 | 146.340 | 0 | 16.209 | 137.035 | 0:06:19 |
| skeptic | 1 | a2d46cc8f58b373e7 | Skeptic: RH5119 spec | large | high | 1 | 13 | 26 | 24.584 | 10.144 | 1.250.667 | 163.430 | 163.430 | 0 | 15.717 | 153.096 | 0:04:17 |
| spec-author | 3 | a094cc39e0188106d | Spec author: amendment and acceptance | large | medium | 1 | 7 | 14 | 10.568 | 2.619 | 408.896 | 99.281 | 99.281 | 0 | 16.412 | 89.773 | 0:04:51 |
| test-implementer | 1 | ac04128f3bf590902 | Test implementer: RH5119 | large | medium | 1 | 21 | 42 | 45.746 | 9.109 | 3.536.641 | 241.988 | 241.988 | 0 | 16.297 | 231.535 | 0:19:04 |
| implementer | 1 | a2ea281110542c898 | Implementer: RH5119 | large | medium | 1 | 11 | 22 | 15.147 | 2.740 | 671.733 | 100.047 | 100.047 | 0 | 16.261 | 89.630 | 0:05:48 |
| cleaner | 1 | a728278e44fc134ef | Cleaner: format and Release build | medium | low | 1 | 7 | 14 | 2.273 | 182 | 163.530 | 37.029 | 37.029 | 0 | 16.254 | 20.777 | 0:01:30 |
| spec-checker | 1 | a9763beb09c21d250 | Spec checker: RH5119 | medium | medium | 1 | 9 | 18 | 7.629 | 3.425 | 510.710 | 95.965 | 95.965 | 0 | 15.830 | 85.518 | 0:02:46 |
| auditor | 1 | adfdfe50f98c99942 | Auditor: full audit RH5119 | large | high | 1 | 14 | 28 | 27.115 | 11.380 | 1.771.332 | 194.764 | 194.764 | 0 | 15.855 | 184.292 | 0:04:27 |
| spec-author | 4 | a3c83810db6e2001d | Spec author: incomplete directives | large | medium | 1 | 7 | 14 | 15.294 | 4.366 | 354.231 | 89.737 | 89.737 | 0 | 16.608 | 80.033 | 0:03:54 |
| test-implementer | 2 | a45aebd4d9ee9c2d2 | Test implementer: RH5119-005 | large | medium | 1 | 11 | 22 | 15.957 | 4.616 | 731.180 | 93.535 | 93.535 | 0 | 16.466 | 83.975 | 0:06:04 |
| implementer | 2 | ac710391107e6dda1 | Implementer: RH5119-005 | large | medium | 1 | 7 | 14 | 6.479 | 541 | 321.533 | 77.055 | 77.055 | 0 | 16.482 | 66.417 | 0:05:04 |
| cleaner | 2 | a94ee1aa7a550d9ad | Cleaner: after RH5119-005 | medium | low | 1 | 7 | 14 | 2.228 | 136 | 174.703 | 40.256 | 40.256 | 0 | 16.376 | 23.882 | 0:02:16 |
| spec-checker | 2 | ae47c03d3d246f00c | Spec checker: RH5119-005 | medium | medium | 1 | 6 | 12 | 7.861 | 3.996 | 229.758 | 81.466 | 81.466 | 0 | 16.045 | 65.423 | 0:03:01 |
| auditor | 2 | a3631e0375ff7c4e1 | Auditor: the RH5119-005 change | large | high | 1 | 8 | 16 | 21.712 | 9.519 | 558.094 | 129.356 | 129.356 | 0 | 16.050 | 113.308 | 0:06:32 |
| spec-author | 5 | a88ac0fe9a3c38f90 | Spec author: two wording findings | large | medium | 1 | 8 | 16 | 8.293 | 2.298 | 392.162 | 74.546 | 74.546 | 0 | 16.485 | 63.905 | 0:03:24 |
| validator | 1 | ab0025892d90f697d | Validator: full run | small | low | 1 | 12 | 24 | 3.776 | 279 | 243.524 | 48.096 | 48.096 | 0 | 15.913 | 13.517 | 0:17:35 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 179 | 358 | 253.689 | 69.301 | 20.069.256 | 1.731.410 | 1.510.770 | 220.640 |
| medium | 29 | 58 | 19.991 | 7.739 | 1.078.701 | 254.716 | 254.716 | 0 |
| small | 12 | 24 | 3.776 | 279 | 243.524 | 48.096 | 48.096 | 0 |
| **Total** | 220 | 440 | 277.456 | 77.319 | 21.391.481 | 2.034.222 | 1.813.582 | 220.640 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together:

- spec-author: test runs ArchitectureTests 4 full (466 s).
- test-implementer: test runs Analyzer.Test 10 focused, Formatter.Test 4 focused, ArchitectureTests 1 full (251 s).
- implementer: builds 2 (86 s); test runs Analyzer.Test 10 focused, Formatter.Test 3 focused, Core.Test 1 focused, ArchitectureTests 3 full (388 s).
- cleaner: builds 2 (95 s); test runs Analyzer.Test 4 focused, Formatter.Test 2 focused, Core.Test 1 focused, ArchitectureTests 1 focused, ArchitectureTests 1 full (93 s).
- spec-checker: test runs ArchitectureTests 2 full, Analyzer.Test 2 focused (242 s).
- lead: builds 2 (116 s); test runs Analyzer.Test 1 focused (5 s).
- validator: builds 1 (65 s); test runs Analyzer.Test 1 full, Formatter.Test 1 full, Core.Test 1 full, Cli.Test 1 full, ArchitectureTests 1 full, Tooling.Test 1 full, Playground.Test 1 full, SelfHosting.Test 1 focused (957 s).

## Decisions taken

9, one of them (three cases the third batch did not show) listed in the pull request as an answered pattern.

## Suggestions

- The third stop came from inputs with a syntax error, as in the run for RH5117 and RH5118 on the same day. The skeptic parsed them only at file level and called a missing semicolon not reachable, while inside a namespace the parser keeps the node. For a new rule on a header element, asking the skeptic to parse incomplete elements in every parent would move the question into the second batch.
- The spec author's draft cited words of an option that the posted question did not contain. The answer covers the question as it was posted, so the lead's posted text, not the handover, is what a later role should quote.
