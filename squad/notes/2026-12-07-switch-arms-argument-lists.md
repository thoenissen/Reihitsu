# switch-arms-argument-lists

| | |
|---|---|
| Date | 2026-12-07 |
| Run | issue #956 |
| Pull request | #2143 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | `)` of an argument list on its own line joins the last argument | A | yes |
| 2 | output question | The same for attribute argument lists | A | yes |
| 3 | output question | One switch-expression arm per line, also behind a multi-line arm value | A | yes |
| 4 | output question | A comma that starts a line between arms moves behind the previous arm | A | yes |
| 5 | output question | A line break removed by the `)` join does not make the surrounding argument list multi-line (as the `(` join) | A | yes |
| 6 | output question | RH5206 rule page says the fix also splits arms | A | yes |
| 7 | output question | RH5206 page wording without mentioning the formatter (6A's sentence broke the rule-page convention) | A | yes |

## Cost

Four stops: the shape batch (1–4) before the full draft, the batch before the test implementer (5–6), and question 7 before the auditor. No repair rounds; the audit passed with three comment findings, fixed by the cleaner and proven text-only. The spec author ran four times: shape question, full draft (fresh, the first agent's cache was cold), amendments after the skeptic (fresh, the second was large), and a one-line change-doc update for 7A. The expensive spawns were the test implementer, the auditor, and the skeptic, each around 200–250 thousand tokens of context growth.

## Usage

Session `e3f16efd-5332-5ba7-ab18-8fb2a19ac471`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 12 | 65 | 159 | 25.496 | 2.989 | 7.339.834 | 264.099 | 0 | 264.099 | 52.235 | 99.487 |
| spec-author | 1 | a3be1052a8cf869cd | Spec author for #956 | large | medium | 1 | 25 | 50 | 17.370 | 6.522 | 1.324.646 | 84.728 | 84.728 | 0 | 13.446 | 71.284 |
| spec-author | 2 | a18ce2445500b24a4 | Spec author full draft #956 | large | medium | 1 | 72 | 144 | 63.476 | 24.287 | 8.580.769 | 174.082 | 174.082 | 0 | 13.485 | 166.997 |
| skeptic | 1 | a0767bb34a43d67f5 | Skeptic for #956 | large | high | 1 | 56 | 112 | 76.248 | 50.809 | 7.313.862 | 208.526 | 208.526 | 0 | 12.981 | 195.547 |
| spec-author | 3 | ab300cbef09c0b498 | Spec author amendments #956 | large | medium | 1 | 34 | 68 | 19.884 | 5.187 | 2.051.264 | 90.799 | 90.799 | 0 | 13.737 | 77.064 |
| test-implementer | 1 | ab13e79ecf609488f | Test implementer for #956 | large | medium | 1 | 98 | 196 | 83.799 | 29.185 | 14.962.412 | 258.142 | 258.142 | 0 | 13.459 | 250.440 |
| implementer | 1 | a29cc24125ee5e627 | Implementer for #956 | large | medium | 1 | 44 | 88 | 21.784 | 8.034 | 3.772.306 | 253.912 | 253.912 | 0 | 13.443 | 118.794 |
| cleaner | 1 | afd22ae1455a900c0 | Cleaner for #956 | medium | low | 1 | 4 | 8 | 1.199 | 0 | 51.953 | 20.201 | 20.201 | 0 | 13.337 | 6.866 |
| spec-checker | 1 | a02927876878c7477 | Spec checker for #956 | medium | medium | 1 | 8 | 16 | 3.935 | 626 | 205.624 | 42.165 | 42.165 | 0 | 12.926 | 29.241 |
| spec-author | 4 | aa94732403a070913 | Record answer 7A in change doc | large | medium | 1 | 7 | 14 | 1.983 | 0 | 128.159 | 25.686 | 25.686 | 0 | 13.476 | 12.212 |
| auditor | 1 | a4bfeba89a9199606 | Auditor for #956 | large | high | 1 | 69 | 138 | 63.715 | 39.344 | 9.910.584 | 235.986 | 235.986 | 0 | 12.989 | 222.999 |
| cleaner | 2 | ae1c85d6640e6775e | Cleaner comment fixes #956 | medium | low | 1 | 5 | 10 | 2.419 | 0 | 77.809 | 23.254 | 23.254 | 0 | 13.601 | 9.655 |
| validator | 1 | ae17a63690b538fde | Validator for #956 | small | low | 1 | 11 | 22 | 4.111 | 405 | 225.712 | 93.934 | 93.934 | 0 | 12.879 | 20.792 |
| issue-manager | 1 | a5fe9aa0c85a95f70 | Issue manager for #956 | medium | medium | 1 | 6 | 12 | 4.174 | 233 | 114.357 | 30.501 | 30.501 | 0 | 13.015 | 17.488 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 470 | 969 | 373.755 | 166.357 | 55.383.836 | 1.595.960 | 1.331.861 | 264.099 |
| medium | 23 | 46 | 11.727 | 859 | 449.743 | 116.121 | 116.121 | 0 |
| small | 11 | 22 | 4.111 | 405 | 225.712 | 93.934 | 93.934 | 0 |
| **Total** | 504 | 1.037 | 389.593 | 167.621 | 56.059.291 | 1.806.015 | 1.541.916 | 264.099 |

## Decisions taken

Eleven. Worth a look: the issue rested on a decision record on #918 that carries the agent footer; the lead did not count it as the maintainer's answer and asked questions 1 and 3 again (both answered as that record said). One reversal: leaving the collection-expression and conditional cells unspecified was reversed after the skeptic showed unchanged requirements already decide them.

## Suggestions

- Answer 6A picked a sentence that a rule-page convention forbids (it mentions the formatter). The skeptic drafted that sentence; a skeptic or spec author proposing rule-page text could run `RuleDocumentationConventionTests` before it becomes an option, which would have saved question 7.
