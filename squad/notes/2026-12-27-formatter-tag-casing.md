# formatter-tag-casing

| | |
|---|---|
| Date | 2026-12-27 |
| Run | issue #1355 |
| Pull request | #2513 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Is an inline tag in another casing, such as `<B>`, laid out like an unknown element? | Yes | yes |
| 2 | output question | Does `<Code>` in another casing keep its sample? | Yes | yes |
| 3 | output question | Is a wrongly cased summary on several lines laid out like every other element? | Yes | yes |
| 4 | output question | Are inline and `<code>` elements in a default XML namespace unknown elements? | Yes | yes |

## Cost

One stop (all four questions in one batch, before the full draft). Lane: behavior change, every role ran. One repair round, for the one finding of the full audit: the new cost test parsed 4,000 nested elements on the test thread, which overflows a stack of 2 MB or less. The production code passed the first audit without a finding. No validator failure.

Spawned more than once: the spec author three times (shape questions, full draft, text corrections after the skeptic), the test implementer three times (tests, direct Core tests of the new shared members, repair), the cleaner, the spec checker, and the auditor twice (repair round).

The most expensive spawns by tokens were the full audit and the first test implementer; the longest was the repair of the cost tests, most of it cost tests run at several stack limits.

## Usage

Session `d19cf77b-b95f-5d23-8595-9a81d46289ca`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 18 | 43 | 83 | 29.838 | 2.733 | 7.479.654 | 184.905 | 0 | 184.905 | 70.685 | 158.741 | 0:07:20 |
| spec-author | 1 | a6e13324505bc90db | Spec for formatter tag casing | large | medium | 1 | 10 | 20 | 18.447 | 6.072 | 994.863 | 184.274 | 184.274 | 0 | 15.590 | 168.686 | 0:03:10 |
| spec-author | 2 | a741db632e5ec6968 | Full spec draft with answers | large | medium | 1 | 14 | 28 | 32.155 | 9.500 | 1.733.471 | 189.891 | 189.891 | 0 | 15.742 | 181.053 | 0:10:45 |
| skeptic | 1 | adea9ce5c265ab670 | Challenge the tag casing spec | large | high | 1 | 12 | 24 | 23.987 | 9.449 | 1.301.792 | 180.975 | 180.975 | 0 | 15.205 | 172.214 | 0:03:47 |
| spec-author | 3 | a1403024eefa976fb | Correct spec text, accept change doc | large | medium | 1 | 5 | 10 | 5.105 | 433 | 165.622 | 51.816 | 51.816 | 0 | 15.616 | 43.104 | 0:03:10 |
| test-implementer | 1 | a6d29f4797591e05d | Tests for formatter tag casing | large | medium | 1 | 18 | 36 | 40.103 | 8.911 | 2.958.678 | 253.623 | 253.623 | 0 | 15.678 | 243.789 | 0:09:08 |
| implementer | 1 | ae4416956e7087ce6 | Implement case-sensitive tag matching | large | medium | 1 | 12 | 24 | 20.249 | 5.245 | 1.047.575 | 131.794 | 131.794 | 0 | 15.692 | 121.946 | 0:08:08 |
| test-implementer | 2 | aa60cbdccf6f6ec8b | Core tests for shared helpers | large | medium | 1 | 7 | 14 | 9.693 | 1.373 | 314.366 | 64.771 | 64.771 | 0 | 15.692 | 55.985 | 0:03:08 |
| cleaner | 1 | aad86b9a8233f7386 | Format and warning-free build | medium | low | 1 | 6 | 12 | 2.446 | 298 | 137.500 | 34.531 | 34.531 | 0 | 15.493 | 19.040 | 0:01:46 |
| spec-checker | 1 | a7f3e9d0b4a7bbccd | Check specs against the diff | medium | medium | 1 | 11 | 22 | 14.277 | 8.645 | 874.902 | 132.181 | 132.181 | 0 | 15.082 | 117.101 | 0:03:49 |
| auditor | 1 | a676bda5c500df83c | Full audit of the finished tree | large | high | 1 | 18 | 36 | 33.807 | 14.786 | 3.367.550 | 276.608 | 276.608 | 0 | 15.236 | 261.374 | 0:09:02 |
| test-implementer | 3 | a676c5e908f8b7f64 | Repair stack use in cost tests | large | medium | 1 | 10 | 20 | 10.873 | 1.478 | 495.311 | 178.477 | 178.477 | 0 | 15.640 | 84.659 | 0:14:23 |
| cleaner | 2 | a10201d462837f9fe | Clean after repair round 1 | medium | low | 1 | 7 | 14 | 2.872 | 634 | 178.519 | 31.196 | 31.196 | 0 | 15.548 | 22.553 | 0:02:42 |
| spec-checker | 2 | a572c255cac07ed06 | Spec check of the repair | medium | medium | 2 | 4 | 8 | 2.415 | 595 | 80.041 | 25.217 | 25.217 | 0 | 15.123 | 16.539 | 0:00:11 |
| auditor | 2 | a57968440bea5b308 | Audit of repair round 1 | large | high | 1 | 7 | 14 | 8.186 | 2.446 | 368.077 | 87.505 | 87.505 | 0 | 15.273 | 78.674 | 0:01:42 |
| validator | 1 | a4e64cdace3ca1720 | Full build and default tests | small | low | 3 | 13 | 26 | 5.724 | 1.199 | 366.636 | 61.658 | 61.658 | 0 | 15.181 | 24.746 | 0:02:20 |
| issue-manager | 1 | abc3e3d84a89d306c | File the follow-up issue | medium | medium | 1 | 7 | 14 | 3.215 | 494 | 195.608 | 42.701 | 42.701 | 0 | 14.968 | 33.116 | 0:00:22 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 156 | 309 | 232.443 | 62.426 | 20.226.959 | 1.784.639 | 1.599.734 | 184.905 |
| medium | 35 | 70 | 25.225 | 10.666 | 1.466.570 | 265.826 | 265.826 | 0 |
| small | 13 | 26 | 5.724 | 1.199 | 366.636 | 61.658 | 61.658 | 0 |
| **Total** | 204 | 405 | 263.392 | 74.291 | 22.060.165 | 2.112.123 | 1.927.218 | 184.905 |

## Time

Durations per spawn, from the table above: lead (main session) 0:07:20; spec-author 0:03:10 + 0:10:45 + 0:03:10; skeptic 0:03:47; test-implementer 0:09:08 + 0:03:08 + 0:14:23; implementer 0:08:08; cleaner 0:01:46 + 0:02:42; spec-checker 0:03:49 + 0:00:11; auditor 0:09:02 + 0:01:42; validator 0:02:20; issue-manager 0:00:22. The second spec checker and the validator waited for test runs in the background, which their durations leave out: they returned after about 3:36 and 13:20.

From the timing log:

| Role | Builds | Build time | Full runs | Focused runs | Test time |
|---|---|---|---|---|---|
| spec-author | – | – | Architecture 3 | – | 4:56 |
| test-implementer | – | – | Architecture 4 | Core 2, Formatter 19, Analyzer 11 | 22:11 |
| implementer | – | – | Architecture 2 | Core 2, Formatter 4, Analyzer 3 | 7:52 |
| cleaner | 2 | 1:44 | – | Core 1, Analyzer 2, Formatter 3 | 2:11 |
| spec-checker | – | – | Architecture 2 | – | 5:10 |
| auditor | – | – | – | Formatter 9, Analyzer 2 | 2:41 |
| validator | 1 | 0:52 | Analyzer 1, Formatter 1, Core 1, Cli 1, Architecture 1, Tooling 1, Playground 1 | SelfHosting 1 | 25:46 |

Test times are sums; runs at the same time count each. The validator ran the seven projects of the default run at most three at a time behind one Release build.

## Decisions taken

14, two of them cases that follow an answer, which the pull request shows. The spec checker and the auditor of the repair ran at the same time, and the validator and the issue manager started before that spec checker returned.

## Suggestions

- **Stack size of deep-nesting tests.** `roles/test-implementer.md` could say that a test that parses deeply nested source uses `DeepSourceParser`. The audit found the overflow only by running with a smaller stack, and CI, which runs on Linux alone, would not have.
