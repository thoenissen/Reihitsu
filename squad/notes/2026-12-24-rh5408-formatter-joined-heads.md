# rh5408-formatter-joined-heads

| | |
|---|---|
| Date | 2026-12-24 |
| Run | issues #2120, #2124 |
| Pull request | #2465 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1.1 | output question | RH5408, RH5401, RH5419: a line break in front of the name | A, reported and joined | Yes |
| 1.2 | output question | RH5419: a line break between `this` and the `[` | A, reported and joined | Yes |
| 1.3 | output question | A comment at the line break in front of the name | A, reported without a fix | Yes |
| 1.4 | output question | RH5408: wrapped accessors behind a type that stays wrapped | A, the whole declaration is reported | Yes |
| 1.5 | output question | RH5408: wrapped accessors in front of a value on several lines | A, reported, the value stays | Yes |
| 1.6 | output question | Tuple types | A rule of the maintainer's own, confirmed: a tuple type is never wrapped, except where a comment needs it | Changed |
| 2.1 | output question | Line breaks in a function-pointer type and between array brackets | A, joined and reported | Yes |
| 2.2 | output question | RH5408: a comment inside the initializer's value | A, reported, the comment stays | Yes |
| 2.3 | output question | A tuple type a comment keeps on several lines | A, one element per line | Yes |

## Cost

- Stops: three messages with output questions (batch 1, the confirmation of the maintainer's own rule, batch 2).
- Repair rounds: two. Round 1 corrected two records of the change doc after the spec checker. Round 2 came from a validator failure: `Reihitsu.Tooling.Test`, `TriviaFreeCommandAcceptedGapTests.ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit`, six cases, whose input was a wrapped tuple type. The focused runs of the test implementer and the implementer covered the Formatter, Analyzer, and Core projects and could not catch it.
- After each audit a comment cleanup without a repair round. The second repeated the first: five summaries stated one rule, and the first audit named two of them. Now one states it, and the others point to it.
- Roles spawned more than once: the spec author for the answers, a repair, and the CLI README; the test implementer, the cleaner, the spec checker, and the auditor for the repairs; the validator three times, one of them stopped after about two minutes because the audit's comment finding required a new run anyway.
- Most expensive: the first audit (1:33:12), then the spec author's three spawns before the implementation (1:06:24).

## Usage

Session `89c99e1f-1332-55ce-b0a6-980628582f5b`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 25 | 72 | 140 | 59.682 | 6.533 | 11.610.695 | 485.537 | 0 | 485.537 | 71.794 | 132.133 | 0:15:41 |
| spec-author | 1 | a1a3af214881cf595 | Spec author for #2120 #2124 | large | medium | 1 | 10 | 20 | 17.521 | 5.900 | 805.630 | 141.649 | 141.649 | 0 | 15.898 | 132.655 | 0:06:41 |
| spec-author | 2 | a5e2fc0c22cddd553 | Full spec draft for #2120 #2124 | large | medium | 1 | 29 | 58 | 65.680 | 23.180 | 5.655.766 | 512.557 | 512.557 | 0 | 15.898 | 286.637 | 0:24:40 |
| skeptic | 1 | abff3f086d503da91 | Skeptic for #2120 #2124 | large | high | 1 | 23 | 46 | 47.057 | 19.743 | 3.912.411 | 269.087 | 269.087 | 0 | 15.266 | 260.265 | 0:16:02 |
| spec-author | 3 | a84ad08f74fb4d2a6 | Amend spec with batch 2 answers | large | medium | 2 | 34 | 70 | 72.269 | 21.157 | 8.081.487 | 658.944 | 658.944 | 0 | 16.193 | 348.443 | 0:35:03 |
| test-implementer | 1 | a0f6186c63cc087d1 | Tests for #2120 #2124 | large | medium | 1 | 37 | 74 | 81.419 | 21.145 | 7.992.336 | 450.991 | 450.991 | 0 | 15.906 | 84.209 | 0:16:11 |
| implementer | 1 | a0c35755f0ca8e823 | Implement #2120 #2124 | large | medium | 1 | 16 | 32 | 30.722 | 8.118 | 2.519.642 | 225.079 | 225.079 | 0 | 15.946 | 216.036 | 0:15:18 |
| cleaner | 1 | adb78d38a62524606 | Clean #2120 #2124 | medium | low | 1 | 7 | 14 | 3.259 | 494 | 220.432 | 38.968 | 38.968 | 0 | 15.915 | 29.958 | 0:03:26 |
| spec-checker | 1 | a749ed28edff17e9a | Spec check #2120 #2124 | medium | medium | 1 | 23 | 46 | 20.578 | 9.876 | 3.423.514 | 232.854 | 232.854 | 0 | 15.394 | 223.905 | 0:07:01 |
| spec-author | 4 | aac0b1f686467bca3 | Repair change-doc records | large | medium | 1 | 7 | 14 | 4.850 | 617 | 224.658 | 40.918 | 40.918 | 0 | 15.888 | 31.934 | 0:02:43 |
| spec-checker | 2 | af78a0057f32ab201 | Spec check of the repair | medium | medium | 1 | 7 | 14 | 4.956 | 1.841 | 197.669 | 41.965 | 41.965 | 0 | 15.510 | 32.900 | 0:00:34 |
| auditor | 1 | a36addcbcd1fc0e97 | Audit #2120 #2124 | large | high | 2 | 34 | 68 | 49.260 | 17.488 | 5.645.375 | 2.504.464 | 2.504.464 | 0 | 15.538 | 325.381 | 1:33:12 |
| cleaner | 2 | a184dd49a622ed770 | Clean two XML summaries | medium | low | 1 | 9 | 18 | 5.883 | 1.479 | 334.658 | 58.827 | 58.827 | 0 | 15.632 | 43.197 | 0:03:51 |
| validator | 1 | a58bbf849ada3eac2 | Run the final validation | small | low | 1 | 14 | 28 | 6.713 | 551 | 331.896 | 100.808 | 100.808 | 0 | 14.970 | 27.188 | 0:19:56 |
| test-implementer | 2 | a9b4e5d6a2e098892 | Repair the failing tooling test | large | medium | 1 | 9 | 18 | 8.045 | 1.404 | 375.535 | 162.643 | 162.643 | 0 | 15.790 | 73.763 | 0:10:16 |
| cleaner | 3 | a31c2d9b0ae6086ae | Clean the test repair | medium | low | 1 | 5 | 10 | 1.757 | 33 | 85.426 | 26.431 | 26.431 | 0 | 15.531 | 10.902 | 0:01:19 |
| spec-author | 5 | a1a9f7f70a48bf76e | Correct the CLI README | large | medium | 2 | 7 | 14 | 5.039 | 830 | 282.824 | 55.938 | 55.938 | 0 | 15.665 | 46.117 | 0:00:29 |
| validator | 2 | a4e8eabafe26a7d07 | Validate the repaired tree | small | low | 2 | 7 | 14 | 1.588 | 115 | 148.962 | 30.152 | 30.152 | 0 | 15.029 | 15.125 | 0:00:09 |
| spec-checker | 3 | a2151df09d6db1f24 | Spec check of repair 2 | medium | medium | 1 | 7 | 14 | 4.573 | 1.850 | 202.984 | 50.473 | 50.473 | 0 | 15.111 | 35.364 | 0:00:29 |
| auditor | 2 | af7571174375efe2e | Audit repair round 2 | large | high | 2 | 8 | 16 | 13.046 | 3.658 | 468.340 | 120.428 | 120.428 | 0 | 15.176 | 105.254 | 0:01:29 |
| cleaner | 4 | af632642c2b2d1476 | Remove repeated rule from comments | medium | low | 1 | 7 | 14 | 5.317 | 1.110 | 238.782 | 61.388 | 61.388 | 0 | 15.752 | 45.638 | 0:01:34 |
| validator | 3 | aab466e5902df66f6 | Validate the final tree | small | low | 1 | 15 | 30 | 5.060 | 601 | 395.228 | 61.474 | 61.474 | 0 | 14.987 | 22.882 | 0:19:25 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 286 | 570 | 454.590 | 129.773 | 47.574.699 | 5.628.235 | 5.142.698 | 485.537 |
| medium | 65 | 130 | 46.323 | 16.683 | 4.703.465 | 510.906 | 510.906 | 0 |
| small | 36 | 72 | 13.361 | 1.267 | 876.086 | 192.434 | 192.434 | 0 |
| **Total** | 387 | 772 | 514.274 | 147.723 | 53.154.250 | 6.331.575 | 5.846.038 | 485.537 |

## Time

Durations per spawn, from the table above: lead (main session) 0:15:41; spec-author 0:06:41 + 0:24:40 + 0:35:03 + 0:02:43 + 0:00:29; skeptic 0:16:02; test-implementer 0:16:11 + 0:10:16; implementer 0:15:18; cleaner 0:03:26 + 0:03:51 + 0:01:19 + 0:01:34; spec-checker 0:07:01 + 0:00:34 + 0:00:29; auditor 1:33:12 + 0:01:29; validator 0:19:56 + 0:00:09 (stopped) + 0:19:25. The table gives shorter times than the harness reported for spawns with two prompts: 0:03:44 for the last spec-author spawn and 0:02:55 for the second auditor.

From the timing log. It covers only runs through the scripts with the prefix; the test run of the stopped validator is missing:

| Role | Builds (s) | Full runs | Focused runs | Test time (s) |
|---|---|---|---|---|
| auditor | 1 (58) | – | Tooling 1 | 47 |
| cleaner | 5 (304) | Architecture 1 | Analyzer 1, Core 1, Formatter 1, Tooling 1 | 176 |
| implementer | 2 (84) | Architecture 1 | Analyzer 3, Core 1, Formatter 3 | 203 |
| lead | 1 (54) | – | – | 0 |
| skeptic | – | Formatter 1 | Analyzer 1 | 382 |
| spec-author | – | Architecture 6 | – | 765 |
| spec-checker | – | Architecture 1 | – | 107 |
| test-implementer | – | Architecture 2, Tooling 1 | Analyzer 2, Core 1, Formatter 2 | 696 |
| validator | 3 (215) | Analyzer 2, Architecture 2, Cli 2, Core 2, Formatter 2, Playground 2, Tooling 2 | SelfHosting 2 | 2151 |

## Decisions taken

28 decisions. Worth the maintainer's eye: 3 to 6, 9, 14 to 17, and 22 (cases an answer covers without naming them, all shown in the pull request), and 13 (a function-pointer type inside an expression keeps the list that holds a comment as written).

## Suggestions

- When a run makes the formatter join a construct it used to keep, the test implementer should also search the Tooling and Cli test projects for inputs that rely on the kept line break, or run both projects once. Here the validator found it after the full audit, which cost a repair round of all roles.
- When the auditor reports a comment that misstates a rule, it should list every place that states the rule in the same finding. The first audit named two of five, and the second audit found the other three.
- The lead should start the validator only after the audit's verdict when a comment finding is still possible. Started at the same time, it had to be stopped.
