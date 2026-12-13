# blank-line-after-directives

| | |
|---|---|
| Date | 2026-12-08 |
| Run | issue #1447 |
| Pull request | #2165 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | RH5002 behind a conditional group following the previous statement: blank line behind `#endif` (A) or above `#if` (B) | A | yes |
| 2 | output question | RH5002 behind an `#endif` that closes the previous statement's branch: behind `#endif` (A) or inside the `#else` branch (B) | A | yes |
| 3 | output question | RH5002 inside the branch an `#if` opens: directly behind `#if` (A) or above it (B) | A | yes |
| 4 | output question | RH5008 behind a conditional group: as question 1 (A) or unchanged (B) | A | yes |
| 5 | output question | Gap opened by an own-line comment that holds a directive later: behind the last directive (A, the first draft) or unchanged, above the comment (B) | B | yes |

## Cost

One stop (output-question batch 1, all five answered "as recommended"). No repair rounds. The spec author ran twice: the draft, then a fresh agent for the answers and the skeptic's corrections (the first agent's context was large). The cleaner ran twice: the regular pass, then a comment-only fix of a pre-existing documentation comment the auditor hinted at, proven by `verify-text-only.sh` against the audited SHA instead of a second audit. The expensive spawns were the skeptic, the test implementer, and the auditor (each about 150 thousand tokens of context growth); the production change itself was 10 lines.

## Usage

Session `d97e3849-2ac3-5b5e-88cc-5d65ff418e66`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 13 | 49 | 121 | 22.823 | 1.967 | 5.350.598 | 112.962 | 0 | 112.962 | 52.575 | 94.957 |
| spec-author | 1 | a310f7454badaf27b | Spec author for #1447 | large | medium | 1 | 43 | 86 | 30.480 | 12.171 | 3.258.904 | 104.590 | 104.590 | 0 | 13.445 | 97.545 |
| skeptic | 1 | aae0d87479fdbcc91 | Skeptic for #1447 | large | high | 1 | 47 | 94 | 48.670 | 27.587 | 4.363.658 | 153.800 | 153.800 | 0 | 13.011 | 146.729 |
| spec-author | 2 | ac586f5cbdf9807ee | Spec author amendment #1447 | large | medium | 1 | 19 | 38 | 16.422 | 4.265 | 796.218 | 57.326 | 57.326 | 0 | 13.671 | 50.055 |
| test-implementer | 1 | afdf8fae170899851 | Test implementer #1447 | large | medium | 1 | 39 | 78 | 38.448 | 12.810 | 3.833.024 | 166.668 | 166.668 | 0 | 13.527 | 159.543 |
| implementer | 1 | a24a4de0cc0f12732 | Implementer #1447 | large | medium | 1 | 17 | 34 | 7.368 | 516 | 712.583 | 109.370 | 109.370 | 0 | 13.488 | 49.273 |
| cleaner | 1 | aa91b69c8d3320822 | Cleaner #1447 | medium | low | 1 | 5 | 10 | 1.323 | 0 | 63.177 | 17.856 | 17.856 | 0 | 13.400 | 4.458 |
| spec-checker | 1 | ab4da95b75ba13aae | Spec checker #1447 | medium | medium | 1 | 8 | 16 | 2.975 | 220 | 193.951 | 39.500 | 39.500 | 0 | 12.951 | 26.551 |
| auditor | 1 | a55f1486f5ad5cfe7 | Auditor #1447 | large | high | 1 | 45 | 90 | 37.909 | 20.949 | 4.665.493 | 163.002 | 163.002 | 0 | 13.030 | 155.910 |
| cleaner | 2 | a1efaa1facfe60184 | Cleaner comment fix #1447 | medium | low | 1 | 5 | 10 | 2.183 | 147 | 105.500 | 23.291 | 23.291 | 0 | 13.545 | 16.147 |
| validator | 1 | ab3458cc21fa8b087 | Validator #1447 | small | low | 1 | 9 | 18 | 3.198 | 301 | 173.215 | 56.075 | 56.075 | 0 | 12.922 | 16.813 |
| issue-manager | 1 | a2f2b187522f43435 | Issue manager #1447 | medium | medium | 1 | 8 | 16 | 4.148 | 261 | 200.285 | 39.376 | 39.376 | 0 | 12.939 | 26.439 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 259 | 541 | 202.120 | 80.265 | 22.980.478 | 867.718 | 754.756 | 112.962 |
| medium | 26 | 52 | 10.629 | 628 | 562.913 | 120.023 | 120.023 | 0 |
| small | 9 | 18 | 3.198 | 301 | 173.215 | 56.075 | 56.075 | 0 |
| **Total** | 294 | 611 | 215.947 | 81.194 | 23.716.606 | 1.043.816 | 930.854 | 112.962 |

## Decisions taken

Four: SHARED-STMT-006 as a new requirement rather than a bullet; accepting the change doc with the trailing-comment variant (shown to the maintainer as the other side of question 5's boundary) and the case renumbering; leaving the `behindLeadingDirectives` flag to the implementer, who kept it; taking the auditor's pre-existing documentation-comment hint in as a comment-only adjacent fix. None needed the maintainer.

## Suggestions

The draft change doc took reading A for the boundary case and argued it from a formatter requirement that does not apply there; the skeptic caught it by running `format.sh` on the shape. A spec author who runs `format.sh` on every boundary case before writing a `Why:` that claims fix/formatter agreement would have offered B as the draft.
