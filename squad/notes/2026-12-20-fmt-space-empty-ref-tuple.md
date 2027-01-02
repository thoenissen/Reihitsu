# fmt-space-empty-ref-tuple

| | |
|---|---|
| Date | 2026-12-20 |
| Run | issues #1559, #1550 |
| Pull request | #2375 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question (shape) | Does a goto label's colon get the same space in front of an empty statement as a switch label's? | B (every label), plus a new rule: a space behind a goto label's colon in front of any statement on the line | Yes, extended |
| 2 | output question (shape) | Does RH6003 keep reporting the space between a label's colon and an empty statement? | A (not reported) | Yes |
| 3 | output question (confirmation) | Confirm the new rule from answer 1 with concrete inputs (`J:M();` → `J: M();`, `H:⏎M();` not joined) | Yes | — |
| 4 | output question | Where the space goes when a comment stands in the label-colon gap | Neither option: a space on both sides of the comment (new rule) | No |
| 5 | output question (confirmation) | Confirm the comment rule with concrete inputs | Yes | — |

The answers to both issues' main questions were already recorded as maintainer decisions on the issues (1.9.0 question round) and were taken as answers.

## Cost

- Stops: three (shape batch and its confirmation, the comment question and its confirmation). Two of them were confirmations of rules the maintainer stated instead of picking an option.
- Repair rounds: one (audit findings: a registered spacing rule the rewriter bypassed, and stale summaries), plus a comment-only cleanup after the repair audit, proven text-only.
- Roles spawned more than once: spec author four times (first pass, full #1559 draft after the shape answers — fresh because the first agent's context had grown past the cold threshold —, the comment-rule amendment, and a change-doc correction); test implementer three times (matrix, disputed code-fix tests, repair-round policy tests); implementer twice; cleaner three times; spec checker and auditor twice.
- Where it got expensive: the skeptic (23 min, 165k context growth) and the test implementer's first pass (203k growth). The change docs first claimed that RH3202 and RH5417 format the code they keep; the implementer disputed the tests against SHARED-FIX-013 and SHARED-BODY-003, which cost a spec-author and a test-implementer pass. Checking a change doc's code-fix claims against the shared fix specs at spec time would have saved them.
- No validator failure.

## Usage

Session `bf1b0918-8e87-5997-8eb9-1657466a8d76`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 23 | 91 | 183 | 38.545 | 5.369 | 13.820.184 | 172.801 | 0 | 172.801 | 66.203 | 144.572 | 0:11:44 |
| spec-author | 1 | a2f1551171070ac1b | Spec author for #1559 #1550 | large | medium | 1 | 45 | 90 | 37.587 | 16.781 | 4.038.339 | 133.960 | 133.960 | 0 | 15.518 | 125.347 | 0:09:20 |
| spec-author | 2 | af04788b28547fee9 | Spec author full draft #1559 | large | medium | 1 | 52 | 104 | 42.682 | 17.400 | 5.427.948 | 143.959 | 143.959 | 0 | 15.774 | 135.090 | 0:13:26 |
| skeptic | 1 | a86fe04118ecd780c | Skeptic for #1559 #1550 | large | high | 1 | 62 | 124 | 59.461 | 32.884 | 7.152.066 | 286.335 | 286.335 | 0 | 15.204 | 165.459 | 0:23:38 |
| spec-author | 3 | abbf1c1c2b347c699 | Spec amendment for comment rule | large | medium | 1 | 28 | 56 | 21.081 | 7.836 | 1.688.193 | 77.888 | 77.888 | 0 | 16.112 | 67.621 | 0:08:08 |
| test-implementer | 1 | a4e76a1f093226a9a | Test implementer #1559 #1550 | large | medium | 1 | 73 | 146 | 63.320 | 15.492 | 10.559.938 | 212.445 | 212.445 | 0 | 15.862 | 203.490 | 0:12:40 |
| implementer | 1 | ab4d031e755967ead | Implementer #1559 #1550 | large | medium | 1 | 50 | 100 | 30.829 | 9.626 | 5.031.043 | 140.725 | 140.725 | 0 | 15.891 | 131.738 | 0:09:28 |
| spec-author | 4 | a6cab9751b6bf2973 | Change-doc code-fix correction | large | medium | 1 | 17 | 34 | 11.405 | 3.520 | 763.656 | 56.763 | 56.763 | 0 | 16.020 | 47.648 | 0:02:35 |
| test-implementer | 2 | a1f70f19eff6912d8 | Fix disputed code-fix tests | large | medium | 1 | 24 | 48 | 12.331 | 2.018 | 1.002.264 | 58.438 | 58.438 | 0 | 16.081 | 48.202 | 0:04:39 |
| cleaner | 1 | a57605e9c723d6d95 | Cleaner #1559 #1550 | medium | low | 1 | 8 | 16 | 2.555 | 30 | 148.922 | 25.841 | 25.841 | 0 | 15.789 | 10.054 | 0:01:41 |
| spec-checker | 1 | a21efb413f452b2ef | Spec checker #1559 #1550 | medium | medium | 1 | 13 | 26 | 5.623 | 754 | 450.330 | 53.299 | 53.299 | 0 | 15.353 | 37.948 | 0:02:43 |
| auditor | 1 | a0e9535ab5cf37a61 | Full audit #1559 #1550 | large | high | 1 | 41 | 82 | 46.832 | 26.669 | 5.182.846 | 194.077 | 194.077 | 0 | 15.398 | 185.122 | 0:07:43 |
| test-implementer | 3 | ad3e2db8fd2be55bb | Repair 1: policy test | large | medium | 1 | 15 | 30 | 12.016 | 2.626 | 561.923 | 55.749 | 55.749 | 0 | 15.947 | 39.804 | 0:04:02 |
| implementer | 2 | a986b9fc9204b0d2b | Repair 1: implementer | large | medium | 1 | 18 | 36 | 12.555 | 2.129 | 648.568 | 50.164 | 50.164 | 0 | 15.936 | 40.073 | 0:05:04 |
| cleaner | 2 | a7017ab15fd126a74 | Repair 1: cleaner | medium | low | 1 | 6 | 12 | 1.470 | 0 | 93.499 | 20.666 | 20.666 | 0 | 15.786 | 4.882 | 0:01:51 |
| spec-checker | 2 | aecf1f28dffc6c6ce | Repair 1: spec checker | medium | medium | 1 | 8 | 16 | 2.215 | 39 | 174.283 | 35.805 | 35.805 | 0 | 15.408 | 20.399 | 0:02:08 |
| auditor | 2 | a36c6f572bc350152 | Repair 1: audit repair | large | high | 1 | 13 | 26 | 12.469 | 4.962 | 538.676 | 62.799 | 62.799 | 0 | 15.511 | 47.290 | 0:02:04 |
| cleaner | 3 | a4e24bcfec77ca863 | Comment cleanup finding #3 | medium | low | 1 | 6 | 12 | 2.006 | 0 | 107.780 | 17.040 | 17.040 | 0 | 15.871 | 8.075 | 0:00:28 |
| validator | 1 | a6baa10db93aff8a7 | Validator #1559 #1550 | small | low | 1 | 18 | 36 | 6.276 | 1.191 | 491.749 | 112.812 | 112.812 | 0 | 15.294 | 27.434 | 0:24:12 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 529 | 1.059 | 401.113 | 147.312 | 56.415.644 | 1.646.103 | 1.473.302 | 172.801 |
| medium | 41 | 82 | 13.869 | 823 | 974.814 | 152.651 | 152.651 | 0 |
| small | 18 | 36 | 6.276 | 1.191 | 491.749 | 112.812 | 112.812 | 0 |
| **Total** | 588 | 1.177 | 421.258 | 149.326 | 57.882.207 | 1.911.566 | 1.738.765 | 172.801 |

## Time

Spawn durations are in the `Duration` column above. From the timing log:

| Role | Builds | Build seconds | Test runs (full / focused) | Test seconds |
|---|---|---|---|---|
| spec author | 0 | 0 | Architecture 3 / 1 | 375 |
| test implementer | 0 | 0 | Architecture 3 / 0; Formatter 0 / 4; Analyzer 0 / 4 | 500 |
| implementer | 1 | 44 | Architecture 2 / 0; Formatter 0 / 7; Analyzer 0 / 6 | 458 |
| cleaner | 3 | 100 | Formatter 0 / 2; Analyzer 0 / 1 | 59 |
| spec checker | 0 | 0 | Architecture 2 / 0 | 224 |
| lead | 1 | 51 | — | 0 |
| validator | 1 | 50 | Analyzer, Formatter, Core, Cli, Architecture 2 / 0 each; Tooling, Playground 1 / 0; SelfHosting 0 / 1 | 1325 |

The validator's first full run was stopped by its background-task time limit during Tooling and run again, which is why most projects show two full runs.

## Decisions taken

Eleven. Worth the maintainer's eye: decisions 9 and 10 (the code fixes keep the gaps they keep as written — RH5417/RH5403 statements, RH3202's signature — and only code a fix lays out itself gets the new spacing), and decision 11 (the label-colon space count is decided only by the spacing policy's rule, which the rewriter reads).

## Suggestions

- The spec author's role could check every code-fix output a change doc lists against the shared fix requirements (SHARED-FIX-007/013, SHARED-BODY-003) before the change doc is accepted; here the claim survived the skeptic and reached the implementer.
