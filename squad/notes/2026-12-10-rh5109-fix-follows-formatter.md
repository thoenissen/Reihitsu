# rh5109-fix-follows-formatter

| | |
|---|---|
| Date | 2026-12-10 |
| Run | issue #2150 |
| Pull request | #2197 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | RH5109 fix result for a parameter that spans lines: follow the formatter (A), only the four joins the issue names (B), or no change (C) | A | yes |
| 2 | output question | RH5109 rule page, *How to fix it*: corrected condition for the one-line result (A) or keep `main`'s text (B) | A | yes |

## Cost

Two stops: the shape question before the full spec draft, and one output question raised by the first audit (the rule-page sentence stated the wrong condition). One repair round, text only; the cleaner was skipped for it after a passing text-only proof. The spec author ran three times (shape question, amendment for the skeptic's missing visible changes, repair). The expensive spawns were the skeptic, the test implementer, and the first audit, each about 170–210 thousand context growth.

## Usage

Session `2c53be15-4cf2-5f5e-822f-c61188ab9402`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 17 | 77 | 185 | 28.698 | 4.561 | 9.905.380 | 138.115 | 0 | 138.115 | 52.686 | 119.819 |
| spec-author | 1 | a75c4390f0d3533d0 | Spec author for #2150 | large | medium | 2 | 47 | 96 | 38.319 | 13.081 | 3.425.508 | 170.173 | 170.173 | 0 | 13.510 | 108.416 |
| skeptic | 1 | a4d1b18d1f153a5dc | Skeptic for #2150 | large | high | 1 | 63 | 126 | 71.994 | 45.763 | 7.819.905 | 197.812 | 197.812 | 0 | 13.038 | 190.714 |
| spec-author | 2 | a246f9f9e74d39f15 | Spec author amendment #2150 | large | medium | 1 | 29 | 58 | 19.449 | 3.992 | 1.530.789 | 68.470 | 68.470 | 0 | 13.683 | 61.187 |
| test-implementer | 1 | a4a65fc6d677678c3 | Test implementer #2150 | large | medium | 1 | 63 | 126 | 66.685 | 27.416 | 8.597.172 | 212.150 | 212.150 | 0 | 13.510 | 205.042 |
| implementer | 1 | aad5f6a4b7d9a7b6b | Implementer #2150 | large | medium | 1 | 14 | 28 | 7.067 | 438 | 487.853 | 100.455 | 100.455 | 0 | 13.469 | 45.456 |
| cleaner | 1 | a4ef26d46ec02e610 | Cleaner #2150 | medium | low | 1 | 6 | 12 | 1.339 | 0 | 84.642 | 10.900 | 10.900 | 0 | 13.386 | 3.915 |
| spec-checker | 1 | aac62e17c0fe3899a | Spec checker #2150 | medium | medium | 1 | 6 | 12 | 2.902 | 539 | 151.837 | 38.336 | 38.336 | 0 | 12.919 | 31.358 |
| auditor | 1 | ae81ff284d2bbfdc4 | Auditor #2150 | large | high | 1 | 48 | 96 | 39.955 | 21.918 | 5.441.822 | 172.621 | 172.621 | 0 | 12.931 | 165.628 |
| spec-author | 3 | ab1f3f0609d0a3825 | Spec author repair #2150 | large | medium | 1 | 7 | 14 | 4.159 | 368 | 187.109 | 35.980 | 35.980 | 0 | 13.554 | 28.826 |
| spec-checker | 2 | a323e009532c10dd5 | Spec checker repair #2150 | medium | medium | 1 | 5 | 10 | 1.896 | 137 | 106.764 | 25.542 | 25.542 | 0 | 12.955 | 18.528 |
| validator | 1 | a53a5ea61f72cde97 | Validator #2150 | small | low | 3 | 16 | 36 | 4.381 | 391 | 420.070 | 52.800 | 52.800 | 0 | 12.974 | 21.970 |
| auditor | 2 | a9d13b7bcf46ed196 | Auditor repair #2150 | large | high | 1 | 9 | 18 | 6.519 | 3.085 | 242.818 | 34.141 | 34.141 | 0 | 13.031 | 27.048 |
| issue-manager | 1 | a83866891de29883f | Issue manager #2150 | medium | medium | 1 | 8 | 16 | 4.566 | 365 | 192.833 | 29.106 | 29.106 | 0 | 12.971 | 21.431 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 357 | 747 | 282.845 | 120.622 | 37.638.356 | 1.129.917 | 991.802 | 138.115 |
| medium | 25 | 50 | 10.703 | 1.041 | 536.076 | 103.884 | 103.884 | 0 |
| small | 16 | 36 | 4.381 | 391 | 420.070 | 52.800 | 52.800 | 0 |
| **Total** | 398 | 833 | 297.929 | 122.054 | 38.594.502 | 1.286.601 | 1.148.486 | 138.115 |

## Decisions taken

Seven. The ones the maintainer may want to see: the column of `O`'s moved line in question 1 was shown wrong and was corrected under the answered pattern; the further joins inside a parameter, the kept blank line behind a comma, and `[A]⏎[B]` giving `[A] [B]` were taken as covered by answer 1A; the fix's withholding in a document with a syntax error follows SHARED-FIX-011; the Fix All provider was switched to the document-order provider as an adjacent fix after a test confirmed the defect on `main`. The rule-page sentence was first taken as covered by 1A (decision 6) and turned out to be an undecided output, which the audit caught.

## Suggestions

- A rule-page sentence that restates a requirement's condition in plain words is new visible text, not something an answered pattern covers; the lead should put it into the batch before the test implementer instead of deciding it. Evidence: decision 6 here, audit finding #1.
- The spec author's first shape question showed a predicted "after" with a wrong column. A predicted output in an output question could be checked against the rule it claims to follow by a second role before it is sent.
