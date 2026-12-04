# rh0001-lone-surrogate

| | |
|---|---|
| Date | 2026-12-04 |
| Run | issue #2048 |
| Pull request | #2079 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | RH0001: report a lone surrogate escape as invalid JSON syntax at the escape (A), or at the setting that holds it (B)? | A | yes |
| 2 | output question | Under 1A: anywhere in the file (A), or only in text RH0001 decodes (B)? | A | yes |
| 3 | output question | A file with both an unpaired escape and a syntax error: report the syntax error (A, today) or whichever comes first (B)? | A | yes |

## Cost

Two stops: a shape-question batch (1, 2) before the full spec draft, and one batch (3) before the test implementer. No escalations, no repair rounds. The spec author ran twice. The second spawn was a fresh agent that amended the examples after the skeptic found every paired-escape example written as the decoded character rather than as the escape, plus one wrong column. It was continued once with answer 3 and the acceptance. The test implementer (about 158k context growth, 31 tagged tests across six classes) and the auditor were the largest spawns.

## Usage

Session `91027b91-63f4-55ed-b803-f3639f26618a`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 13 | 48 | 119 | 18.936 | 1.842 | 4.823.703 | 97.496 | 0 | 97.496 | 52.602 | 77.790 |
| spec-author | 1 | ab7ce8ccf82401bef | Spec author for #2048 | large | medium | 2 | 28 | 58 | 28.895 | 10.557 | 1.690.097 | 96.316 | 96.316 | 0 | 13.534 | 82.784 |
| skeptic | 1 | aa3d7f9920a202e0e | Skeptic for #2048 | large | high | 1 | 31 | 62 | 32.971 | 15.134 | 2.164.368 | 104.866 | 104.866 | 0 | 13.007 | 97.799 |
| spec-author | 2 | abccd50ea908bd7af | Spec amendment for #2048 | large | medium | 3 | 21 | 44 | 17.442 | 3.299 | 966.106 | 61.416 | 61.416 | 0 | 13.689 | 54.127 |
| test-implementer | 1 | a5f831238a33b0290 | Test implementer for #2048 | large | medium | 1 | 43 | 86 | 41.521 | 11.168 | 4.352.017 | 166.282 | 166.282 | 0 | 13.556 | 158.483 |
| implementer | 1 | a007f307d60a39cd0 | Implementer for #2048 | large | medium | 1 | 24 | 48 | 14.694 | 3.913 | 1.092.715 | 59.086 | 59.086 | 0 | 13.556 | 51.287 |
| cleaner | 1 | a29e88aa31f015a27 | Cleaner for #2048 | medium | low | 1 | 4 | 8 | 1.300 | 0 | 64.118 | 26.323 | 26.323 | 0 | 13.398 | 12.927 |
| spec-checker | 1 | a0983dc51eb2e568b | Spec checker for #2048 | medium | medium | 1 | 8 | 16 | 2.911 | 393 | 187.636 | 37.021 | 37.021 | 0 | 12.970 | 24.053 |
| auditor | 1 | aa8a0663fcc6b0ea6 | Auditor for #2048 | large | high | 1 | 32 | 64 | 26.078 | 14.194 | 2.564.285 | 132.650 | 132.650 | 0 | 13.087 | 119.565 |
| validator | 1 | a63a70ae5a659bc90 | Validator for #2048 | small | low | 1 | 8 | 16 | 2.603 | 234 | 119.630 | 37.460 | 37.460 | 0 | 12.934 | 9.707 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 227 | 481 | 180.537 | 60.107 | 17.653.291 | 718.112 | 620.616 | 97.496 |
| medium | 12 | 24 | 4.211 | 393 | 251.754 | 63.344 | 63.344 | 0 |
| small | 8 | 16 | 2.603 | 234 | 119.630 | 37.460 | 37.460 | 0 |
| **Total** | 247 | 521 | 187.351 | 60.734 | 18.024.675 | 818.916 | 721.420 | 97.496 |

## Decisions taken

Four. The issue named four crashing analyzers, but six crash. The skeptic's example amendments were taken in full. Batch 1 was not re-asked over its raw-character boundary example. The implementer's new internal scanner type was kept as the issue's own fix, not as escalation 9.

## Suggestions

The batch-1 boundary example reached the maintainer as a raw character instead of the escaped pair it meant to show. A check in the lead's step "Reachable after outputs" that escape-bearing examples in a question are byte-exact (as the README already requires for fixtures) would have caught it before the question was sent.
