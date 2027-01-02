# rh3201-comment-kinds

| | |
|---|---|
| Date | 2026-12-23 |
| Run | issue #1280 |
| Pull request | #2443 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Do `/* */` comments count like `//` around an empty line, and as the empty line? | Yes, alike | yes |
| 2 | output question | Does a neighbouring comment that spans several lines count? | Yes | yes |
| 3 | output question | Does a `///` that documents nothing count? | Yes | yes |
| 4 | output question | Is an empty `//` behind code or another comment reported between two `//` lines? | Yes | yes |
| 5 | output question | Is an empty line below a comment that starts behind code reported? | Yes, as today | yes |
| 6 | output question | Two empty comments on one line between comment lines | Not reported | yes |
| 7 | output question | The sentence of the rule page | With the exception for documentation comments | yes |
| 8 | output question | An empty comment behind an empty multi-line comment | Not reported; the maintainer delegated this and every further question of the run to the recommendation | yes |

## Cost

Three stops, all output questions: the shape questions, the batch before the tests, and one after the first audit. Two repair rounds of three. Every role of the lane ran; the issue manager did not, because no candidate became an issue.

- The spec author ran four times: shape questions, full draft, amendment (continued once), and repair round 1. Each was fresh because the agent before it was large and its cache cold.
- Repair round 1: Fix All and the single fixes disagreed for one member of the class, and the shared documentation check had become quadratic for some inputs of other rules. Repair round 2: a comment below a misplaced directive counted as standing behind code. No repair round was caused by a validator failure.
- The second audit was the longest spawn (31 minutes) and found one defect in code that does not compile, which the first audit had missed.
- The SDK installer's host was not reachable from the session; the SDK came from Microsoft's package feed instead.

## Usage

Session `e5b65e9c-53d3-5e76-985f-01d15af63449`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 26 | 69 | 133 | 48.203 | 5.351 | 14.926.924 | 639.949 | 0 | 639.949 | 70.824 | 228.811 | 0:12:57 |
| spec-author | 1 | a98c2d4d7fe4ae942 | RH3201 shape questions | large | medium | 1 | 10 | 20 | 16.005 | 5.162 | 581.086 | 94.024 | 94.024 | 0 | 15.871 | 85.057 | 0:03:43 |
| spec-author | 2 | aecb98e2c2dc8a8ba | RH3201 full spec draft | large | medium | 1 | 9 | 18 | 29.749 | 13.790 | 628.303 | 121.399 | 121.399 | 0 | 15.829 | 112.474 | 0:09:02 |
| skeptic | 1 | a1e7ae488569fc8b4 | Challenge RH3201 premise and spec | large | high | 1 | 12 | 24 | 33.680 | 18.411 | 1.215.972 | 166.699 | 166.699 | 0 | 15.401 | 157.742 | 0:06:14 |
| spec-author | 3 | a17b862bc0dd968f5 | Amend RH3201 spec and change doc | large | medium | 2 | 14 | 30 | 32.725 | 15.567 | 1.224.523 | 119.472 | 119.472 | 0 | 16.084 | 110.292 | 0:10:56 |
| test-implementer | 1 | a5a33fd74ec168eb5 | Write RH3201 tests | large | medium | 1 | 14 | 28 | 36.983 | 12.281 | 1.600.242 | 181.715 | 181.715 | 0 | 15.940 | 172.681 | 0:08:14 |
| implementer | 1 | af3387bb50c97da2a | Implement RH3201 change | large | medium | 1 | 11 | 22 | 20.094 | 7.618 | 772.407 | 112.649 | 112.649 | 0 | 15.967 | 103.585 | 0:05:19 |
| cleaner | 1 | ab8e17018088da480 | Format and clean Release build | medium | low | 1 | 5 | 10 | 1.624 | 144 | 98.685 | 20.216 | 20.216 | 0 | 15.809 | 11.312 | 0:01:50 |
| spec-checker | 1 | a69917e41a2a32fb8 | Check RH3201 specs and docs | medium | medium | 1 | 9 | 18 | 15.314 | 11.076 | 528.730 | 118.482 | 118.482 | 0 | 15.400 | 103.084 | 0:03:15 |
| auditor | 1 | afb05032081afb9eb | Full audit of RH3201 change | large | high | 1 | 16 | 32 | 37.044 | 16.043 | 2.167.085 | 211.103 | 211.103 | 0 | 15.521 | 200.965 | 0:07:55 |
| spec-author | 4 | ad3127f58ca1a74ee | Repair 1: spec for finding 1 | large | medium | 1 | 11 | 22 | 22.811 | 10.322 | 906.187 | 121.178 | 121.178 | 0 | 16.216 | 110.806 | 0:08:43 |
| test-implementer | 2 | a4672c7a979110d08 | Repair 1: tests for findings | large | medium | 1 | 14 | 28 | 28.789 | 7.755 | 1.181.614 | 259.577 | 259.577 | 0 | 16.187 | 130.892 | 0:20:29 |
| implementer | 2 | a7d4ae79c39060697 | Repair 1: implement findings | large | medium | 1 | 7 | 14 | 12.054 | 5.610 | 336.598 | 72.694 | 72.694 | 0 | 16.114 | 62.424 | 0:03:52 |
| cleaner | 2 | ab4f6b2fb6e4e1eb0 | Repair 1: format and build | medium | low | 1 | 6 | 12 | 2.115 | 162 | 127.893 | 29.804 | 29.804 | 0 | 15.991 | 13.815 | 0:02:16 |
| spec-checker | 2 | ac0a32c4911ac173b | Repair 1: spec check | medium | medium | 1 | 9 | 18 | 12.838 | 9.051 | 480.235 | 96.871 | 96.871 | 0 | 15.568 | 81.305 | 0:03:01 |
| auditor | 2 | ac36b92929403c8a9 | Audit of repair round 1 | large | high | 1 | 16 | 32 | 33.264 | 11.858 | 1.678.545 | 317.565 | 317.565 | 0 | 15.762 | 157.118 | 0:31:05 |
| test-implementer | 3 | a8ca9d56786f76126 | Repair 2: test for finding 3 | large | medium | 1 | 9 | 18 | 9.751 | 2.538 | 396.510 | 70.130 | 70.130 | 0 | 16.112 | 54.020 | 0:03:48 |
| implementer | 3 | a86341e8a8e4923e5 | Repair 2: fix finding 3 | large | medium | 1 | 8 | 16 | 4.473 | 538 | 297.987 | 48.183 | 48.183 | 0 | 16.046 | 37.981 | 0:03:02 |
| cleaner | 3 | af77994f47887c635 | Repair 2: format and build | medium | low | 1 | 6 | 12 | 2.239 | 182 | 141.676 | 35.613 | 35.613 | 0 | 15.975 | 19.640 | 0:02:10 |
| spec-checker | 3 | ae9cee318cd8b44d8 | Repair 2: spec check | medium | medium | 1 | 7 | 14 | 4.232 | 1.307 | 281.419 | 61.485 | 61.485 | 0 | 15.560 | 45.927 | 0:02:05 |
| auditor | 3 | a3ae1a684f27ef1be | Audit of repair round 2 | large | high | 1 | 12 | 24 | 20.404 | 5.775 | 885.673 | 109.585 | 109.585 | 0 | 15.756 | 100.271 | 0:04:10 |
| validator | 1 | a6b74a4e7308273e3 | Full build and test run | small | low | 1 | 12 | 24 | 4.280 | 415 | 266.231 | 60.123 | 60.123 | 0 | 15.541 | 16.455 | 0:13:22 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 232 | 461 | 386.029 | 138.619 | 28.799.656 | 2.645.922 | 2.005.973 | 639.949 |
| medium | 42 | 84 | 38.362 | 21.922 | 1.658.638 | 362.471 | 362.471 | 0 |
| small | 12 | 24 | 4.280 | 415 | 266.231 | 60.123 | 60.123 | 0 |
| **Total** | 286 | 569 | 428.671 | 160.956 | 30.724.525 | 3.068.516 | 2.428.567 | 639.949 |

## Time

Spawn durations are in the `Duration` column above. The lead's value leaves out the waits for the maintainer. The auditor ran its tests in copies outside the repository, so the log has no line of it.

Timing log:

| Role | Builds | Focused test runs | Full test runs |
|---|---|---|---|
| spec author | – | 1 Analyzer; 14 s | 4 Architecture; 490 s |
| test implementer | – | 6 Analyzer, 3 Formatter, 1 Architecture; 440 s | 4 Architecture; 205 s |
| implementer | – | 10 Analyzer, 5 Formatter, 1 Architecture; 306 s | 2 Architecture; 103 s |
| cleaner | 3, 117 s | 6 Analyzer, 3 Formatter; 77 s | 3 Architecture; 131 s |
| spec checker | – | 1 Analyzer; 13 s | 3 Architecture; 263 s |
| lead | 3, 119 s | – | – |
| validator | 1, 37 s | 1 SelfHosting; 58 s | 1 Analyzer, 1 Formatter, 1 Core, 1 Cli, 1 Architecture, 1 Tooling, 1 Playground; 686 s |

## Decisions taken

15. One was withdrawn: the lead had kept the difference between Fix All and the single fixes as decided by an earlier answer, and the auditor showed that it contradicted SHARED-FIX-002 and belonged to the maintainer. One, on an empty comment on both sides of an empty multi-line one, was taken under the maintainer's delegation and is listed in the pull request. One rare shape went to the deferred register.

## Suggestions

- The issue listed today's wrong outputs under "expected", because they were copied from the "real output" of the question issue it came from. A follow-up that is filed from a decided question should be checked against the decision before it is filed.
- The test implementer saw the difference between Fix All and the single fixes before the code existed, and it was still only settled after the audit. A role's observation that two ways of fixing give different results should go to the next batch of output questions by rule.
- A change to a shared analysis helper should name the cost tests of its other consumers at the test stage; here the first audit found the slowdown by measuring them.
