# rh5107-fix-through-formatter

| | |
|---|---|
| Date | 2026-12-12 |
| Run | issue #1758 |
| Pull request | #2255 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question (shape) | Does the formatter-delegating RH5107 fix lay out the whole parameter list (inputs a, b, c, d, h change) or keep today's outputs? | Whole list, as the RH5109 fix does | yes |
| 2 | output question | Withhold the fix for a comment or directive anywhere in the parameter list? | Withhold | yes |
| 3 | 10 | Declare a comment, directive, or disabled text in a parameter list an unsupported shape? | Do not declare | yes |

## Cost

- Stops: two — the shape question batch (questions 1 and 2) after the spec author's first pass, and escalation 10 after the skeptic (asked while the spec author amended).
- The issue was filed as a pure refactor ("no known input differs"), but the spec author's first pass showed five diverging inputs, so the run widened from bug fix to behavior change and needed a full spec-author pass plus an amendment after the skeptic.
- One repair round: the validator failed the new single-fix cost test (ratio 20.56, bound 20). The cause was a pre-existing quadratic formatter helper (`CollapseSeparatorsToPreviousElementLine`) that the old hand-written fix never reached; it was taken in as an adjacent fix with three formatter-level cost tests. The first implementer had already found and cached a quadratic guard for Fix All, but its single-fix cost test passed only narrowly, which hid the second quadratic path until the validator's loaded run.
- The issue manager ran twice, because the repair produced a candidate after the first pass.
- Most expensive spawns: the first test implementer (large matrix: 8 flipped tests, spec examples, parents, trivia cells, cost tests), the skeptic, and both audits.
- After publishing, `main` changed the timing assertions of `LongExpressionCostTests` (a test file this PR also extends) and the PR conflicted. The test implementer merged and resolved keeping both sides, the cleaner ran; no second audit and no local validator run on the merged tree — CI decides (decision 18).

## Usage

Session `e24ac426-03ab-51d5-ab81-272cf5353dc0`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 25 | 92 | 232 | 38.065 | 5.646 | 12.065.461 | 149.440 | 0 | 149.440 | 53.136 | 132.726 |
| spec-author | 1 | a4adddb060138bd97 | Spec author for #1758 | large | medium | 1 | 23 | 46 | 14.696 | 5.388 | 1.099.602 | 66.147 | 66.147 | 0 | 13.496 | 59.109 |
| spec-author | 2 | acdb140c01a4d2d46 | Spec author full draft #1758 | large | medium | 1 | 45 | 90 | 40.001 | 16.014 | 3.715.252 | 116.765 | 116.765 | 0 | 13.671 | 109.552 |
| skeptic | 1 | a8a2abddfba8a79e3 | Skeptic for #1758 | large | high | 1 | 48 | 96 | 50.873 | 29.118 | 5.153.868 | 160.559 | 160.559 | 0 | 13.101 | 152.812 |
| spec-author | 3 | a953450c4513ae29f | Spec author amendment #1758 | large | medium | 3 | 20 | 42 | 14.202 | 3.330 | 965.162 | 62.507 | 62.507 | 0 | 13.618 | 55.347 |
| test-implementer | 1 | a99a30be366718fa5 | Test implementer for #1758 | large | medium | 1 | 59 | 120 | 85.299 | 32.243 | 9.806.585 | 253.932 | 253.932 | 0 | 13.555 | 246.837 |
| implementer | 1 | ac92c89e4612d652f | Implementer for #1758 | large | medium | 1 | 26 | 52 | 14.013 | 2.902 | 1.254.531 | 176.329 | 176.329 | 0 | 13.547 | 61.901 |
| cleaner | 1 | a8762632219214c6d | Cleaner for #1758 | medium | low | 1 | 5 | 10 | 1.292 | 0 | 78.685 | 22.582 | 22.582 | 0 | 13.450 | 9.134 |
| spec-checker | 1 | a0f9627706a665b2f | Spec checker for #1758 | medium | medium | 1 | 9 | 18 | 4.624 | 860 | 254.673 | 40.353 | 40.353 | 0 | 12.996 | 33.356 |
| auditor | 1 | ae8ea2050a8d84fdd | Auditor for #1758 | large | high | 1 | 43 | 86 | 38.289 | 21.471 | 5.376.665 | 193.976 | 193.976 | 0 | 13.027 | 186.945 |
| cleaner | 2 | a7dfee33c356c2c82 | Cleaner comment fix #1758 | medium | low | 1 | 5 | 10 | 2.064 | 0 | 89.181 | 18.274 | 18.274 | 0 | 13.582 | 11.151 |
| spec-author | 4 | aedc35894cb89628e | Spec author rule page fix #1758 | large | medium | 2 | 8 | 16 | 3.028 | 255 | 195.735 | 28.205 | 28.205 | 0 | 13.531 | 20.489 |
| validator | 1 | a2b0f084928997141 | Validator for #1758 | small | low | 2 | 15 | 30 | 6.220 | 1.367 | 377.445 | 55.322 | 55.322 | 0 | 13.004 | 24.636 |
| issue-manager | 1 | a397435462c0a2d6d | Issue manager for #1758 | medium | medium | 1 | 10 | 20 | 7.829 | 884 | 304.814 | 40.792 | 40.792 | 0 | 13.126 | 33.642 |
| implementer | 2 | af64ad229d7f8867f | Implementer repair for #1758 | large | medium | 2 | 53 | 108 | 24.463 | 6.432 | 3.922.305 | 232.698 | 232.698 | 0 | 13.644 | 105.077 |
| issue-manager | 2 | a68b94504ed60e5b0 | Issue manager second candidate | medium | medium | 1 | 7 | 14 | 3.592 | 191 | 143.340 | 25.333 | 25.333 | 0 | 13.079 | 18.230 |
| test-implementer | 2 | a59066bc0940bb69f | Test implementer formatter cost test | large | medium | 2 | 26 | 52 | 15.235 | 4.215 | 1.479.649 | 78.549 | 78.549 | 0 | 13.642 | 70.722 |
| cleaner | 3 | a6b5765eb6e9a0400 | Cleaner repair round 1 | medium | low | 1 | 4 | 8 | 1.036 | 0 | 47.150 | 18.416 | 18.416 | 0 | 13.460 | 4.958 |
| spec-checker | 2 | ad29f535d3d2fdbf7 | Spec checker repair round 1 | medium | medium | 1 | 5 | 10 | 2.059 | 183 | 95.868 | 29.139 | 29.139 | 0 | 13.148 | 15.993 |
| auditor | 2 | a2eb771c9b612b99f | Auditor repair round 1 | large | high | 1 | 41 | 82 | 36.761 | 19.097 | 3.275.983 | 222.875 | 222.875 | 0 | 13.129 | 110.841 |
| validator | 2 | aa4b55cceda2463d8 | Validator final for #1758 | small | low | 1 | 10 | 20 | 3.394 | 328 | 169.859 | 82.615 | 82.615 | 0 | 13.032 | 16.818 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 484 | 1.022 | 374.925 | 146.111 | 48.310.798 | 1.741.982 | 1.592.542 | 149.440 |
| medium | 45 | 90 | 22.496 | 2.118 | 1.013.711 | 194.889 | 194.889 | 0 |
| small | 25 | 50 | 9.614 | 1.695 | 547.304 | 137.937 | 137.937 | 0 |
| **Total** | 554 | 1.162 | 407.035 | 149.924 | 49.871.813 | 2.074.808 | 1.925.368 | 149.440 |

## Decisions taken

18. The ones worth the maintainer's eye: treating change-doc items 6–13 as covered by answers 1 and 2 (they include reversing spec examples T and V to "no fix"); taking the formatter helper's cost fix into the run as an adjacent fix; leaving the code-fix title "Move comma" unchanged and filing the title question as #2268.

## Suggestions

- A cost test whose bound sits close to the measured ratio on an idle machine (13–18 against 20) passed for the implementer and failed for the validator. Asking the implementer to report the ratio's headroom, not only pass or fail, would have surfaced the second quadratic path one stage earlier.
