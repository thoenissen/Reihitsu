# arguments-close-switch-arms

| | |
|---|---|
| Date | 2026-12-30 |
| Run | issues #2145, #2144 |
| Pull request | #2545 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Which arms RH5117 reports | A: only an arm on the line on which another arm ends | yes |
| 2 | output question | Whether RH5117 also reports a one-line switch expression, next to RH5206 | A: both report | yes |
| 3 | output question | Where the RH5117 diagnostic is | A: one per arm, on the arm | yes |
| 4 | output question | What the RH5117 fix writes | A: the whole switch expression, the code of the arms kept | yes |
| 5 | output question | Whether RH5118 covers attribute argument lists | A: yes | yes |
| 6 | output question | Whether RH5118 reports an empty list and a last argument over several lines | A: both | yes |
| 7 | output question | What the RH5118 fix writes | A: the whole list, the code of the arguments kept | yes |
| 8 | output question | Whether RH5106 says "parameter" | A: yes | yes |
| 9 | output question | Texts and severity of the new rules | A: as RH5114 and RH5106 | yes |
| 10 | output question | Whether the RH5118 fix is offered when an argument holds a comment | A: yes, unless the comment stands between the arguments | yes |
| 11 | output question | An arm or argument that would land left of its statement | A: its code is formatted | yes |
| 12 | escalation 10 | Declaring a comment in front of the closing parenthesis unsupported | B: not declared | yes |
| 13 | output question | Whether RH5118 reports in a file with a syntax error | A: no | yes |

## Cost

Three stops: the shape questions, the questions before the tests, and one question the audit found. No repair round: the audit's only finding was the undecided output of question 13, whose answer kept the code. The validator passed; its first run hit the time limit of its background command and was started again, so its 36 minutes hold one complete run and a part of another.

Spawned more than once: the spec author, four times (shape questions; full draft, fresh because the first agent had grown past the limit; amendments; the last answer), and the cleaner, four times (after the implementer, after each of two merges of `origin/main`, and for one comment after the audit).

The most expensive spawns were the auditor, the skeptic, the second spec author, and the test implementer, with a context growth of about 323, 312, 265, and 234 thousand tokens. The issue manager did not run: no candidate became an issue.

## Usage

Session `5397cbb6-ce50-581d-a782-51228a6ea8b0`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 18 | 47 | 93 | 40.104 | 3.079 | 8.576.593 | 207.771 | 0 | 207.771 | 70.702 | 178.287 | 0:07:40 |
| spec-author | 1 | a663704b4b0732c24 | Spec author: two layout rules | large | medium | 1 | 12 | 24 | 21.429 | 7.233 | 1.108.486 | 173.208 | 173.208 | 0 | 15.742 | 157.468 | 0:06:23 |
| spec-author | 2 | a7e5dc5664095bc24 | Spec author: full draft of both rules | large | medium | 1 | 22 | 44 | 46.908 | 12.585 | 4.199.490 | 273.676 | 273.676 | 0 | 15.819 | 264.761 | 0:12:55 |
| skeptic | 1 | a0ab33ac9cadd4870 | Skeptic: two layout rules | large | high | 1 | 25 | 50 | 55.956 | 23.452 | 5.153.325 | 541.224 | 541.224 | 0 | 15.240 | 311.536 | 0:30:47 |
| spec-author | 3 | a1410a36cc03a4f8c | Spec author: amendments and acceptance | large | medium | 1 | 13 | 26 | 21.996 | 3.744 | 1.346.532 | 158.809 | 158.809 | 0 | 16.015 | 148.638 | 0:10:12 |
| test-implementer | 1 | a113a6c0fbcf9e535 | Test implementer: RH5117, RH5118 | large | medium | 1 | 20 | 40 | 58.736 | 15.253 | 3.130.151 | 242.860 | 242.860 | 0 | 15.859 | 233.907 | 0:17:28 |
| implementer | 1 | aaeba363e5e1adbf2 | Implementer: RH5117, RH5118 | large | medium | 1 | 11 | 22 | 21.050 | 4.077 | 1.133.467 | 169.524 | 169.524 | 0 | 15.970 | 159.398 | 0:06:52 |
| cleaner | 1 | a22f8cb292fa9613e | Cleaner: format and Release build | medium | low | 1 | 7 | 14 | 2.998 | 592 | 178.304 | 36.715 | 36.715 | 0 | 15.737 | 20.980 | 0:02:43 |
| cleaner | 2 | a0fe3cd7a1cccf5c1 | Cleaner: after merge of main | medium | low | 1 | 5 | 10 | 2.331 | 243 | 104.817 | 23.956 | 23.956 | 0 | 15.783 | 15.078 | 0:02:27 |
| spec-checker | 1 | ad84b5daf1b57dfea | Spec checker: RH5117, RH5118 | medium | medium | 1 | 9 | 18 | 17.319 | 11.245 | 700.497 | 142.799 | 142.799 | 0 | 15.340 | 127.461 | 0:04:19 |
| auditor | 1 | a478d08b99e2e8450 | Auditor: full audit | large | high | 1 | 16 | 32 | 30.256 | 12.995 | 2.937.813 | 338.554 | 338.554 | 0 | 15.373 | 323.183 | 0:05:41 |
| spec-author | 4 | a3ddc83a112ae700a | Spec author: record answer 13A | large | medium | 1 | 6 | 12 | 3.637 | 368 | 209.931 | 46.592 | 46.592 | 0 | 16.052 | 37.444 | 0:03:51 |
| cleaner | 3 | ad2b1a12c59f8a2f3 | Cleaner: comment fix | medium | low | 1 | 6 | 12 | 1.739 | 60 | 128.986 | 30.452 | 30.452 | 0 | 15.930 | 14.524 | 0:01:21 |
| validator | 1 | a4cd3e39db80d404f | Validator: full run | small | low | 1 | 19 | 38 | 6.416 | 1.205 | 438.156 | 123.135 | 123.135 | 0 | 15.388 | 22.750 | 0:36:49 |
| cleaner | 4 | afa7a82e4401e2fd5 | Cleaner: after second merge | medium | low | 1 | 5 | 10 | 2.112 | 111 | 93.411 | 28.215 | 28.215 | 0 | 15.897 | 12.320 | 0:03:58 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 172 | 343 | 300.072 | 82.786 | 27.795.788 | 2.152.218 | 1.944.447 | 207.771 |
| medium | 32 | 64 | 26.499 | 12.251 | 1.206.015 | 262.137 | 262.137 | 0 |
| small | 19 | 38 | 6.416 | 1.205 | 438.156 | 123.135 | 123.135 | 0 |
| **Total** | 223 | 445 | 332.987 | 96.242 | 29.439.959 | 2.537.490 | 2.329.719 | 207.771 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together:

- spec-author: test runs ArchitectureTests 4 full (472 s).
- test-implementer: builds 1 (1 s).
- implementer: test runs Analyzer.Test 4 focused, ArchitectureTests 1 full, Formatter.Test 1 focused (246 s).
- cleaner: builds 4 (193 s); test runs Analyzer.Test 6 focused, Formatter.Test 3 focused, ArchitectureTests 1 focused, ArchitectureTests 2 full (328 s).
- lead: builds 1 (57 s).
- spec-checker: test runs ArchitectureTests 1 full, Analyzer.Test 1 focused (147 s).
- validator: builds 1 (56 s); test runs Analyzer.Test 2 full, Formatter.Test 2 full, Core.Test 2 full, Cli.Test 1 full, ArchitectureTests 1 full, Tooling.Test 1 full, Playground.Test 1 full, SelfHosting.Test 1 focused (1840 s).

The test implementer worked in a throwaway clone with stand-in rules, so its test runs are not in the log. The prototype runs of the spec author and the skeptic used `scripts/apply-fix.sh`, which the log does not record.

## Decisions taken

7, one of them withdrawn for RH5118. The withdrawn one, no report in a file with a syntax error, was a visible output the lead decided by analogy with RH5106; the auditor found it, and it became question 13.

## Suggestions

- The spec author listed the behavior in a file with a syntax error under `Internal choices`, the skeptic agreed there, and the lead recorded it as a decision. The skeptic going through every internal choice with the question "is a diagnostic or an offered fix different under the alternative?" would have put it into the second batch and saved the third stop.
- The first batch described a comment inside an argument as a rare input, and the second had to correct it. For a new rule on a list, a comment inside an element, such as in a lambda body, and one between the elements are two questions from the start.
