# rh7004-multiline-literal-fix

| | |
|---|---|
| Date | 2026-12-11 |
| Run | issue #1689 |
| Pull request | #2223 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | RH7004: which strings and comments spanning lines stop withholding the fix (raw only / raw moves + others keep columns / comments move / none) | B: raw strings move, later lines of verbatim, interpolated strings and comments keep their columns | yes |
| 2 | output question | RH3004 block body: same rule as question 1, raw only, or no change | A: same rule | yes |
| 3 | output question | A raw string opened on a line that keeps its column: its lines move with the statements, follow the opening line, or no fix | B: follow the opening line | yes |
| 4 | 10 | Declare "code behind the `*/` of a multi-line comment" unsupported | B: no | yes |
| 5 | 10 | Declare "a spanning string or comment in a parameter list" unsupported | B: no | yes |
| 6 | 10 | Declare "a raw string over several lines opened on a block's opening-brace line" unsupported | B: no | yes |
| 7 | 10 | Declare "statements over several lines inside an interpolation hole" unsupported | B: no | yes |

## Cost

- Stops: four — the shape batch (questions 1–2), the pre-test batch (3–5), one escalation 10 before the first audit (6), one before publishing (7).
- Repair rounds: three, the maximum. Round 1 (spec checker): a tab clause missing from RH7004-007. Round 2 (first audit): two high findings — moved code inside an interpolation hole kept its column, and the first content line of `$"""` was written empty. Round 3 (second audit): the round-2 refusal also withheld an RH3004 shift-0 case `main` fixed. The final audit passed with one comment re-wrap, proved text-only.
- Spawned more than once: spec author 6× (shape question, full draft, batch-2 amendment plus one continuation, brace-line refusal, each repair round); test implementer 5× (main pass, a guard test for the RH5102 must-stay cell, disputed tests, two repairs); implementer 3×; cleaner 4×; spec checker 4×; auditor 3×.
- Expensive: the first test implementer (~320k context growth), the skeptic, the first implementer and the first auditor. The two shared line helpers serving five other callers made every stage check reach as well as behavior.

## Usage

## Usage

Session `e5a0ba19-5449-5476-9342-abdd8e3f6603`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 35 | 124 | 324 | 61.461 | 10.009 | 21.221.023 | 217.134 | 0 | 217.134 | 55.192 | 204.390 |
| spec-author | 1 | aa4bedbd72eb697e0 | Spec author for #1689 | large | medium | 1 | 39 | 78 | 29.938 | 16.129 | 3.288.981 | 122.330 | 122.330 | 0 | 13.455 | 115.275 |
| spec-author | 2 | af0669c7841f221f4 | Spec author full draft #1689 | large | medium | 1 | 55 | 110 | 65.271 | 32.118 | 6.250.133 | 170.312 | 170.312 | 0 | 13.553 | 156.761 |
| skeptic | 1 | a5bbf64c8b204c7c3 | Skeptic for #1689 | large | high | 1 | 72 | 144 | 78.187 | 50.777 | 10.964.213 | 479.886 | 479.886 | 0 | 12.983 | 232.325 |
| spec-author | 3 | aa9a5f1528b3b7eb8 | Spec author amendment #1689 | large | medium | 2 | 39 | 80 | 33.442 | 11.973 | 3.073.609 | 111.508 | 111.508 | 0 | 13.610 | 104.298 |
| test-implementer | 1 | a227ee26eee3f26d4 | Test implementer for #1689 | large | medium | 1 | 82 | 164 | 118.179 | 36.851 | 16.928.774 | 329.654 | 329.654 | 0 | 13.506 | 322.550 |
| test-implementer | 2 | afd8d17417ca492ff | Test implementer RH5102 guard | large | medium | 1 | 14 | 28 | 7.482 | 1.060 | 497.391 | 43.660 | 43.660 | 0 | 13.563 | 36.499 |
| implementer | 1 | a4f1ffc34f64d4cce | Implementer for #1689 | large | medium | 1 | 77 | 154 | 78.258 | 37.921 | 10.975.400 | 642.415 | 642.415 | 0 | 13.539 | 235.306 |
| spec-author | 4 | ac5380d2076e7279c | Spec author: brace-line raw string | large | medium | 1 | 19 | 38 | 15.864 | 5.441 | 890.929 | 60.133 | 60.133 | 0 | 13.539 | 52.994 |
| test-implementer | 3 | a5c79cd0de04e0daf | Test implementer repairs #1689 | large | medium | 1 | 25 | 50 | 17.866 | 4.815 | 1.298.814 | 69.833 | 69.833 | 0 | 13.693 | 62.542 |
| implementer | 2 | aa7b7a754a2a23b56 | Implementer brace-line guard | large | medium | 1 | 21 | 42 | 10.587 | 1.715 | 843.133 | 101.570 | 101.570 | 0 | 13.526 | 45.353 |
| cleaner | 1 | af7139540ea29490c | Cleaner for #1689 | medium | low | 1 | 14 | 28 | 6.040 | 961 | 310.223 | 23.642 | 23.642 | 0 | 13.393 | 16.650 |
| spec-checker | 1 | ab08fb4034df0d8e2 | Spec checker for #1689 | medium | medium | 1 | 13 | 26 | 7.425 | 1.392 | 512.002 | 56.282 | 56.282 | 0 | 12.932 | 49.291 |
| spec-author | 5 | aecd35c876679959b | Spec author repair round 1 | large | medium | 1 | 21 | 42 | 14.662 | 4.855 | 951.953 | 59.185 | 59.185 | 0 | 13.523 | 52.062 |
| test-implementer | 4 | ab0280486638d2f11 | Test implementer repair round 1 | large | medium | 1 | 18 | 36 | 11.180 | 2.536 | 762.433 | 54.747 | 54.747 | 0 | 13.624 | 46.880 |
| spec-checker | 2 | a8b56be4012417070 | Spec checker repair round 1 | medium | medium | 1 | 7 | 14 | 2.348 | 59 | 158.185 | 31.940 | 31.940 | 0 | 12.981 | 18.961 |
| auditor | 1 | a531f4681f9c737c3 | Auditor for #1689 | large | high | 1 | 48 | 96 | 55.530 | 35.240 | 6.114.530 | 208.493 | 208.493 | 0 | 13.025 | 195.470 |
| spec-author | 6 | ade84ad80dad54c06 | Spec author repair round 2 | large | medium | 1 | 47 | 94 | 33.224 | 13.613 | 3.486.569 | 105.868 | 105.868 | 0 | 13.677 | 97.948 |
| test-implementer | 5 | a2d34c2ee6fadc16e | Test implementer repair round 2 | large | medium | 1 | 38 | 76 | 31.238 | 7.912 | 2.433.056 | 110.450 | 110.450 | 0 | 13.599 | 102.608 |
| implementer | 3 | a04ad5efb669e16bb | Implementer repair round 2 | large | medium | 1 | 23 | 46 | 12.280 | 2.611 | 1.168.436 | 145.764 | 145.764 | 0 | 13.501 | 64.182 |
| cleaner | 2 | a55b7a697b788c89b | Cleaner repair round 2 | medium | low | 1 | 7 | 14 | 2.651 | 0 | 149.018 | 30.232 | 30.232 | 0 | 13.442 | 16.792 |
| spec-checker | 3 | a90fac3f217ff79ab | Spec checker repair round 2 | medium | medium | 1 | 9 | 18 | 3.559 | 397 | 284.611 | 49.354 | 49.354 | 0 | 13.023 | 36.333 |
| auditor | 2 | aafc15807247957ba | Auditor repair round 2 | large | high | 1 | 35 | 70 | 38.016 | 22.738 | 2.721.410 | 131.444 | 131.444 | 0 | 13.063 | 118.383 |
| spec-author | 7 | a478202d304076481 | Spec author repair round 3 | large | medium | 1 | 22 | 44 | 8.603 | 1.062 | 794.474 | 52.378 | 52.378 | 0 | 13.603 | 38.777 |
| test-implementer | 6 | a71d61e523b6c0ec7 | Test implementer repair round 3 | large | medium | 1 | 18 | 36 | 9.138 | 1.365 | 702.036 | 48.951 | 48.951 | 0 | 13.517 | 41.191 |
| cleaner | 3 | a78196a0bc0ff1c58 | Cleaner repair round 3 | medium | low | 1 | 5 | 10 | 2.022 | 0 | 77.576 | 24.569 | 24.569 | 0 | 13.498 | 11.073 |
| spec-checker | 4 | ae57d568205de187e | Spec checker repair round 3 | medium | medium | 1 | 5 | 10 | 1.897 | 0 | 94.317 | 29.547 | 29.547 | 0 | 13.014 | 16.535 |
| auditor | 3 | ace845940e1d766a3 | Auditor repair round 3 | large | high | 1 | 17 | 36 | 15.277 | 6.205 | 889.617 | 86.025 | 86.025 | 0 | 13.078 | 72.949 |
| cleaner | 4 | acc65579dcf35ccda | Cleaner comment wrap after audit | medium | low | 1 | 3 | 6 | 1.461 | 0 | 30.380 | 17.834 | 17.834 | 0 | 13.621 | 4.215 |
| validator | 1 | a8344dd1afce589ef | Validator for #1689 | small | low | 1 | 17 | 34 | 5.091 | 753 | 421.172 | 67.791 | 67.791 | 0 | 12.928 | 22.559 |
| issue-manager | 1 | a7cfa12e2ee3df1ed | Issue manager for #1689 | medium | medium | 1 | 10 | 20 | 7.040 | 511 | 307.916 | 47.176 | 47.176 | 0 | 12.934 | 34.244 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 854 | 1.788 | 745.683 | 306.946 | 96.256.914 | 3.351.740 | 3.134.606 | 217.134 |
| medium | 73 | 146 | 34.443 | 3.320 | 1.924.228 | 310.576 | 310.576 | 0 |
| small | 17 | 34 | 5.091 | 753 | 421.172 | 67.791 | 67.791 | 0 |
| **Total** | 944 | 1.968 | 785.217 | 311.019 | 98.602.314 | 3.730.107 | 3.512.973 | 217.134 |

## Decisions taken

24 decisions. Ones the maintainer may want to see: decision 1 (ordering fixes kept out of the run and filed as #2240); decision 13 (RH3004 withholds for a raw string opened on the block's brace line); decisions 17/21/23 (both fixes withhold when moved code would shift inside an interpolation hole, including an RH3004 shift-0 case `main` fixed — refusal preferred over a shift-dependent exception); decision 14 (no escalation 9 for ~+300 production lines, duplicated walk filed as #2243).

## Suggestions

- The first audit found an enclosing-node walk that ran past the moved code; the skeptic's breaking-input list enumerated strings inside the moved code but not around it. A failure-class axis "the moved code itself sits inside a string or hole" for move-shift fixes would have caught it before the implementer.
- The lead wrote a guessed head SHA into one auditor prompt; prompts should always take the SHA from `git rev-parse HEAD` in the same step.
- One implementer used `git stash` for its baseline despite the rule; nothing else ran in parallel, so no harm, but the role file could repeat the rule where it asks for a "before" run.
