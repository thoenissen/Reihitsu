# exclusive-extension-blocks

| | |
|---|---|
| Date | 2027-01-01 |
| Run | issue #2026 |
| Pull request | #2575 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question, 5 | Which members next to an extension block are reported? | A rule of the maintainer's own: the class's public interface consists only of extensions; private members are fine, public and internal ones are not | no |
| 2 | output question | Is a nested type reported when another rule reports it already? | No; what another rule reports is not reported twice | no |
| 3 | output question | Where does the diagnostic stand? | A: on each member's name (answered in the second batch) | yes |
| 4 | output question | Is a partial class judged over all its parts? | A: yes (answered in the second batch) | yes |
| 5 | output question | Title and message | Replaced by question 9, because the answer to question 1 made both options wrong | – |
| 6 | output question | Confirm the rule stated in answer 1, with a table of member kinds | Confirmed, but a public field that RH2005 reports is reported too | mostly |
| 7 | output question | Is a classic extension method next to a block reported? | A: no | yes |
| 8 | output question | Is a nested `static` class that is not private reported? | A: yes | yes |
| 9 | output question | Title and message for the confirmed rule | A: `Types with extension blocks should only expose extensions.` | yes |

## Cost

Two stops, both before the spec draft: five shape questions, then the confirmation of the rule the maintainer stated instead of picking options. No repair round, no validator failure.

Spawned more than once: the spec author, three times (the shape questions; the full draft; the corrections after the skeptic). Each was a fresh agent, because its predecessor was large and its cache cold.

The test implementer was the longest spawn, and the validator the second longest.

## Usage

Session `cdb93dc7-5e37-5963-99eb-8103dd6197db`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 14 | 38 | 79 | 28.476 | 3.289 | 5.713.731 | 162.903 | 0 | 162.903 | 58.568 | 149.653 | 0:07:26 |
| spec-author | 1 | a46ef1397d81a5f07 | Spec author for issue 2026 | large | medium | 1 | 11 | 22 | 15.286 | 3.488 | 623.554 | 89.381 | 89.381 | 0 | 14.724 | 81.144 | 0:11:08 |
| spec-author | 2 | a4318ce54a2766445 | Full spec draft for issue 2026 | large | medium | 1 | 10 | 20 | 22.056 | 6.760 | 755.654 | 136.601 | 136.601 | 0 | 15.214 | 127.874 | 0:07:15 |
| skeptic | 1 | ad79d7a3c16d8a6e7 | Skeptic for issue 2026 | large | high | 1 | 8 | 16 | 21.014 | 9.451 | 607.102 | 146.862 | 146.862 | 0 | 14.609 | 137.636 | 0:04:01 |
| spec-author | 3 | af65d04cc0c5ef957 | Spec corrections for RH2112 | large | medium | 1 | 9 | 18 | 13.199 | 2.752 | 532.632 | 95.153 | 95.153 | 0 | 15.025 | 86.615 | 0:04:29 |
| test-implementer | 1 | a0ac4742dc325c0a6 | Tests for RH2112 | large | medium | 1 | 19 | 38 | 29.616 | 5.163 | 2.040.239 | 149.805 | 149.805 | 0 | 14.826 | 141.468 | 0:27:18 |
| implementer | 1 | a7293995bf82e6172 | Implement RH2112 | large | medium | 1 | 11 | 22 | 12.301 | 3.195 | 633.490 | 92.564 | 92.564 | 0 | 14.823 | 83.585 | 0:06:21 |
| cleaner | 1 | a3ccd4f0aac5619d2 | Clean up the RH2112 change | medium | low | 1 | 6 | 12 | 1.689 | 108 | 136.248 | 24.996 | 24.996 | 0 | 14.816 | 16.668 | 0:03:02 |
| spec-checker | 1 | a1a002d7654c4481b | Spec check for RH2112 | medium | medium | 1 | 8 | 16 | 9.518 | 5.799 | 452.891 | 102.495 | 102.495 | 0 | 14.387 | 94.136 | 0:03:24 |
| auditor | 1 | a95e8d37fa8102383 | Full audit of RH2112 | large | high | 1 | 10 | 20 | 19.803 | 10.252 | 764.419 | 143.286 | 143.286 | 0 | 14.466 | 134.845 | 0:03:10 |
| validator | 1 | afee99c65b60133e2 | Full validation run | small | low | 1 | 10 | 20 | 4.242 | 163 | 156.390 | 68.530 | 68.530 | 0 | 14.336 | 12.760 | 0:20:05 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 116 | 235 | 161.751 | 44.350 | 11.670.821 | 1.016.555 | 853.652 | 162.903 |
| medium | 14 | 28 | 11.207 | 5.907 | 589.139 | 127.491 | 127.491 | 0 |
| small | 10 | 20 | 4.242 | 163 | 156.390 | 68.530 | 68.530 | 0 |
| **Total** | 140 | 283 | 177.200 | 50.420 | 12.416.350 | 1.212.576 | 1.049.673 | 162.903 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together; runs in which a project did not compile are counted:

- spec-author: test runs ArchitectureTests 2 full, Analyzer.Test 2 focused, SelfHosting.Test 1 focused (268 s).
- test-implementer: test runs Analyzer.Test 14 focused, Formatter.Test 9 focused, ArchitectureTests 3 full (1391 s).
- implementer: test runs Analyzer.Test 5 focused, Formatter.Test 1 focused, ArchitectureTests 1 full (273 s).
- cleaner: builds 1 (64 s); test runs Analyzer.Test 2 focused, Formatter.Test 1 focused, ArchitectureTests 1 full (104 s).
- spec-checker: test runs ArchitectureTests 1 full (136 s).
- validator: builds 1 (63 s); test runs Analyzer.Test 1 full, Formatter.Test 1 full, Core.Test 1 full, Cli.Test 1 full, ArchitectureTests 1 full, Tooling.Test 1 full, Playground.Test 1 full, SelfHosting.Test 1 focused (1109 s).

## Decisions taken

4. One the maintainer may want to see, and it is in the pull request: of a nested `static` class's `protected` forms, only `protected internal` is reported, following the answer to question 1. The others: three outputs recorded answers already decide, the acceptance of the change doc, and no change for the auditor's two hints.

## Suggestions

- The first batch offered options about member kinds, while the maintainer decided by purpose. The issue's text held no purpose, and the batch did not ask for one. For a new rule whose issue states no reason, the first question could ask what the rule is meant to ensure; here that would probably have saved the second stop.
