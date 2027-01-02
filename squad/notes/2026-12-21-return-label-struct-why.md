# return-label-struct-why

| | |
|---|---|
| Date | 2026-12-21 |
| Run | issues #1659, #1538 |
| Pull request | #2384 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None asked. #1659's output was decided by unchanged FMT-SWITCH-004/006; the lane split (escalation 8, #1659 tests and #1538 docs) was not asked, because the prompt and the issue comment on #1659 planned the combined run.

## Cost

No stops, no repair rounds. The spec author ran three times: once for #1538, once continued for the adjacent FMT-SWITCH-010 `Why:` fix, and once fresh after the skeptic found that the adjacent text described the `if`/`else` carry instead of the switch carry, and that FMT-STRUCT-003 should say only leading trivia is dropped. The lead's intake search for #1659 missed three existing whole-pipeline tests that already pin a `return`-only section under a multi-line label (in `RecursivePatternAlignmentTests` and `JoinedDeclarationInsideWrappedConstructTests`, which carry no FMT-SWITCH tag); the skeptic found them and the test matrix shrank to the unpinned `throw` case. The validator's full run (about 16 minutes) dominated wall-clock time for a one-test, two-paragraph change.

## Usage

Session `9acd5486-d814-5c6d-bd9e-8c18235e3f54`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 9 | 38 | 74 | 19.397 | 3.641 | 4.527.086 | 121.609 | 0 | 121.609 | 66.199 | 92.060 | 0:06:13 |
| spec-author | 1 | a51ae57c2898e1f56 | Spec author for #1659 #1538 | large | medium | 2 | 20 | 42 | 10.991 | 2.779 | 1.022.022 | 67.269 | 67.269 | 0 | 15.437 | 58.737 | 0:05:34 |
| skeptic | 1 | a157cf0d77ff06fd8 | Skeptic for #1659 #1538 | large | high | 1 | 29 | 58 | 27.435 | 13.445 | 2.013.630 | 103.298 | 103.298 | 0 | 15.016 | 88.284 | 0:04:35 |
| spec-author | 2 | a01124c5b91408201 | Spec author amendment after skeptic | large | medium | 1 | 10 | 20 | 7.410 | 1.576 | 344.728 | 45.333 | 45.333 | 0 | 15.697 | 36.541 | 0:02:56 |
| test-implementer | 1 | a120d3cbb7d9f0107 | Test implementer for #1659 | large | medium | 1 | 17 | 34 | 6.810 | 691 | 770.015 | 63.878 | 63.878 | 0 | 15.440 | 54.283 | 0:02:56 |
| cleaner | 1 | a426225410c03f3a6 | Cleaner for #1659 #1538 | medium | low | 1 | 4 | 8 | 1.268 | 0 | 60.375 | 23.219 | 23.219 | 0 | 15.423 | 7.798 | 0:01:21 |
| spec-checker | 1 | aef4296554e1975f2 | Spec checker for #1659 #1538 | medium | medium | 1 | 6 | 12 | 2.634 | 169 | 145.840 | 31.721 | 31.721 | 0 | 14.983 | 22.122 | 0:02:23 |
| validator | 1 | a876cc9b7e8b52f98 | Validator for #1659 #1538 | small | low | 1 | 9 | 18 | 3.756 | 348 | 186.321 | 51.077 | 51.077 | 0 | 14.964 | 16.478 | 0:16:36 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 114 | 228 | 72.043 | 22.132 | 8.677.481 | 401.387 | 279.778 | 121.609 |
| medium | 10 | 20 | 3.902 | 169 | 206.215 | 54.940 | 54.940 | 0 |
| small | 9 | 18 | 3.756 | 348 | 186.321 | 51.077 | 51.077 | 0 |
| **Total** | 133 | 266 | 79.701 | 22.649 | 9.070.017 | 507.404 | 385.795 | 121.609 |

## Time

Spawn durations: from the `Duration` column above (validator 0:16:36, spec author 0:05:34 + 0:02:56, skeptic 0:04:35, test implementer 0:02:56, spec checker 0:02:23, cleaner 0:01:21; lead 0:06:10).

From the timing log:
- spec-author: 3 full ArchitectureTests runs, 296 s.
- test-implementer: 1 focused Formatter.Test run (19 s), 1 full ArchitectureTests run (93 s).
- cleaner: 1 build (57 s), 1 focused Formatter.Test run (6 s).
- spec-checker: 1 full ArchitectureTests run (117 s).
- validator: 1 build (53 s); full runs of Analyzer.Test (410 s), Formatter.Test (105 s), Core.Test (13 s), Cli.Test (74 s), ArchitectureTests (98 s), Tooling.Test (138 s), Playground.Test (8 s); 1 focused SelfHosting.Test run (75 s); 921 s of tests.
- ArchitectureTests ran six times in full across five roles on an unchanged code tree.

## Decisions taken

Six. Worth the maintainer's look: not asking escalation 8 for the two issues' different own lanes (row 1), and treating #1659's answer as decided by the unchanged spec although the issue comment that records answer B carries the agent footer (row 2).

## Suggestions

- The coverage-first search keys on requirement IDs; tests that pin a shape without the matching tag escape it. An intake search by construct (here `}:` followed by a `return`-only section) would have found the three tests.
- Text-only roles (spec author, spec checker, test implementer) each ran the full ArchitectureTests project (about 100 s per run) on the same code; one run per text change would do.
