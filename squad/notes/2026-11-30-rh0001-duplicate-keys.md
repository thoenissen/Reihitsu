# rh0001-duplicate-keys

| | |
|---|---|
| Date | 2026-11-30 |
| Run | issue #1867 |
| Pull request | #2042 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Report a name written twice in any object, settings only, or nothing? | A — every object (root sections and settings) | yes |
| 2 | output question | Which occurrence takes effect when a repeat is reported? | A — the first; the repeat is ignored as a whole | yes |
| 3 | output question | Reserved `copyright.fileName` written twice | A — reserved diagnostic at each occurrence, no repeat diagnostic | yes |
| 4 | output question | Name repeated inside a value RH0001 does not read | A — not reported | yes |
| 5 | output question | Inside a section written a second time | A — ignored as a whole | yes |
| 6 | output question | First occurrence invalid, later valid | A — the first still counts | yes |

## Cost

Two stops: the shape question (questions 1–2) before the full draft, and the batch before the test implementer (questions 3–6). The second batch existed because the first answer was given on valid-first, setting-only inputs; the spec author's full draft and the skeptic's change-doc gaps surfaced the section and invalid-first neighbours. Showing those neighbours in the first batch would have saved one stop and one spec-author spawn. The spec author was spawned four times (shape question, full draft, skeptic amendment, recording the answers), each fresh because the previous agent was large with a cold cache. No repair rounds. The validator's full default run took about 43 minutes including two attempts it cut short with its own timeouts.

## Usage

```
## Usage

Session `cec95fd7-d271-597e-8042-baba1753d535`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 14 | 67 | 167 | 24.970 | 2.086 | 7.577.272 | 121.257 | 0 | 121.257 | 52.893 | 98.123 |
| spec-author | 1 | ae8d9c8d6a3ea29d6 | Spec author for #1867 | large | medium | 1 | 29 | 58 | 19.999 | 7.483 | 1.664.665 | 78.373 | 78.373 | 0 | 13.792 | 70.980 |
| spec-author | 2 | a1ac3fee0e5e10088 | Spec author full draft #1867 | large | medium | 1 | 35 | 70 | 29.253 | 10.902 | 2.335.303 | 87.474 | 87.474 | 0 | 13.851 | 80.022 |
| skeptic | 1 | a9619db41ccf2a3e8 | Skeptic for #1867 spec diff | large | high | 1 | 33 | 66 | 33.229 | 15.489 | 2.611.779 | 116.258 | 116.258 | 0 | 13.271 | 108.926 |
| spec-author | 3 | a5fa4f3c60f33e149 | Spec author amendment #1867 | large | medium | 1 | 20 | 40 | 19.503 | 6.094 | 927.880 | 62.744 | 62.744 | 0 | 14.022 | 55.121 |
| spec-author | 4 | a7067393b99b42523 | Spec author records answers #1867 | large | medium | 1 | 12 | 24 | 9.554 | 1.041 | 447.949 | 47.920 | 47.920 | 0 | 13.847 | 40.472 |
| test-implementer | 1 | a08e55702d75d1ce1 | Test implementer #1867 | large | medium | 1 | 40 | 80 | 45.825 | 11.709 | 4.231.534 | 148.459 | 148.459 | 0 | 13.801 | 141.059 |
| implementer | 1 | a5ca078fc4de4138e | Implementer #1867 | large | medium | 1 | 17 | 34 | 13.114 | 3.618 | 810.459 | 143.911 | 143.911 | 0 | 13.703 | 66.160 |
| cleaner | 1 | a12c9c2d4b245e24a | Cleaner #1867 | medium | low | 1 | 7 | 14 | 3.959 | 316 | 134.086 | 27.730 | 27.730 | 0 | 13.649 | 14.083 |
| spec-checker | 1 | a3707ed477e4ebc70 | Spec checker #1867 | medium | medium | 1 | 8 | 16 | 3.667 | 684 | 189.614 | 46.518 | 46.518 | 0 | 13.224 | 33.296 |
| auditor | 1 | afff28196967cef58 | Auditor #1867 | large | high | 1 | 27 | 54 | 22.469 | 10.568 | 2.224.513 | 136.190 | 136.190 | 0 | 13.292 | 128.835 |
| issue-manager | 1 | a595377936a4fab19 | Issue manager #1867 | medium | medium | 1 | 7 | 14 | 3.358 | 226 | 146.416 | 24.733 | 24.733 | 0 | 13.245 | 17.399 |
| validator | 1 | a628f78b69a17b8d5 | Validator #1867 | small | low | 2 | 14 | 28 | 6.081 | 1.179 | 233.302 | 139.532 | 139.532 | 0 | 13.245 | 19.589 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 280 | 593 | 217.916 | 68.990 | 22.831.354 | 942.586 | 821.329 | 121.257 |
| medium | 22 | 44 | 10.984 | 1.226 | 470.116 | 98.981 | 98.981 | 0 |
| small | 14 | 28 | 6.081 | 1.179 | 233.302 | 139.532 | 139.532 | 0 |
| **Total** | 316 | 665 | 234.981 | 71.395 | 23.534.772 | 1.181.099 | 1.059.842 | 121.257 |
```

## Decisions taken

Five: drop the issue's separate "before" characterization test; name RH0001-009 as the exception to RH0001-002; complete the change doc's visible output changes before the batch; file the lone-surrogate crash as a follow-up (thoenissen/Reihitsu#2048) rather than an adjacent fix; accept the change doc.

## Suggestions

- A shape question about "which occurrence takes effect" should show, in the first batch, the invalid-first input and the repeated-section input next to the valid-first one; the first batch here showed only valid-first settings, so a second batch was needed (see Cost).
- The validator should run the default test set with the full background limit from the start; two self-imposed timeouts cost two partial runs.
