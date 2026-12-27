# expression-body-semicolon-comment

| | |
|---|---|
| Date | 2026-12-23 |
| Run | issue #2107 |
| Pull request | #2455 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Does a comment behind the `;` of an expression body that becomes a block stand behind the created closing brace, or on the statement's line? | Behind the closing brace, as today | yes |

## Cost

One stop, the output question. No repair round.

- Lane: claimed as behavior change because the issue names an output question; narrowed to tests after the answer kept today's output. The implementer and the auditor did not run, because no production path changed. The issue manager did not run, because there was no follow-up candidate.
- The spec author ran three times: the shape question, the full draft, and the three rewordings the skeptic asked for. Each was fresh because the agent before it was large and its cache cold.
- The first spec author was the longest and most expensive spawn (27 minutes): it built a prototype of option B outside the repository and ran the full formatter and analyzer tests on it, to state what the option would cost.

## Usage

Session `0457e380-09b9-5492-915e-01e50e7cbad5`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 10 | 26 | 49 | 16.155 | 1.798 | 3.897.021 | 142.591 | 0 | 142.591 | 70.753 | 114.948 | 0:05:47 |
| spec-author | 1 | aec98bac090f06627 | Spec author for #2107 | large | medium | 1 | 17 | 34 | 23.238 | 6.082 | 1.868.269 | 522.822 | 522.822 | 0 | 15.759 | 189.712 | 0:27:24 |
| spec-author | 2 | a9fa0debda4a57da1 | Spec author: full draft | large | medium | 1 | 9 | 18 | 11.690 | 2.913 | 622.519 | 123.895 | 123.895 | 0 | 15.668 | 115.131 | 0:04:24 |
| skeptic | 1 | a6e646250ef3d569a | Skeptic: spec against the code | large | high | 1 | 13 | 26 | 21.953 | 8.067 | 1.291.655 | 155.361 | 155.361 | 0 | 15.154 | 146.651 | 0:05:03 |
| spec-author | 3 | af7b8b47c372040b9 | Spec author: three rewordings | large | medium | 1 | 7 | 14 | 10.435 | 3.507 | 407.290 | 99.304 | 99.304 | 0 | 15.677 | 90.531 | 0:03:33 |
| test-implementer | 1 | ae12574a8ca97905e | Test implementer for #2107 | large | medium | 1 | 13 | 26 | 19.245 | 3.516 | 1.168.540 | 137.156 | 137.156 | 0 | 15.678 | 128.384 | 0:05:15 |
| cleaner | 1 | ae8082e3878607f3b | Cleaner for #2107 | medium | low | 1 | 5 | 10 | 1.485 | 70 | 98.057 | 21.150 | 21.150 | 0 | 15.506 | 12.549 | 0:01:13 |
| spec-checker | 1 | ab75452131fe7f13a | Spec checker for #2107 | medium | medium | 1 | 8 | 16 | 8.196 | 5.009 | 370.188 | 72.946 | 72.946 | 0 | 15.073 | 64.318 | 0:02:52 |
| validator | 1 | afda90dcf2e6b52e2 | Validator for #2107 | small | low | 1 | 9 | 18 | 4.697 | 611 | 154.337 | 59.277 | 59.277 | 0 | 15.312 | 13.091 | 0:17:09 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 85 | 167 | 102.716 | 25.883 | 9.255.294 | 1.181.129 | 1.038.538 | 142.591 |
| medium | 13 | 26 | 9.681 | 5.079 | 468.245 | 94.096 | 94.096 | 0 |
| small | 9 | 18 | 4.697 | 611 | 154.337 | 59.277 | 59.277 | 0 |
| **Total** | 107 | 211 | 117.094 | 31.573 | 9.877.876 | 1.334.502 | 1.191.911 | 142.591 |

## Time

Spawn durations are in the `Duration` column above. From the timing log:

| Role | Full runs | Focused runs | Builds | Test runs |
|---|---|---|---|---|
| spec-author | analyzer 2, formatter 2, architecture 2 | – | – | 1189 s |
| test-implementer | architecture 1 | formatter 2, analyzer 2 | – | 283 s |
| cleaner | – | formatter 1, analyzer 1 | 1, 51 s | 11 s |
| spec-checker | architecture 1 | – | – | 109 s |
| validator | analyzer, formatter, core, cli, playground, architecture, tooling 1 each | self-hosting line-count rows 1 | 1, 53 s | 1206 s |

The spec author's analyzer and formatter runs are those of the prototype; the first pair failed after seconds without a test result. Runs of one role overlapped, so the sums are more than the wall-clock time.

## Decisions taken

Four: the lane after the answer, the skeptic's three rewordings, a narrower wording of one of them, and the validator's default set run per project instead of as one command. In the last one, the analyzer project ran next to formatter, core, CLI, and playground, and architecture and tooling ran alone behind them; every project of the default set ran in full.

## Suggestions

- The shape-question stage has no limit on how far an option is explored. Here the full test runs on a prototype of the option that was not recommended took about 12 minutes; naming the affected specs and tests would have been enough for the question.
- The two streams of the validator took about 14 minutes of wall-clock time for about 19 minutes of test runs. If that split proves reliable, `scripts/test.sh` could offer it, so no role has to arrange it by hand.
