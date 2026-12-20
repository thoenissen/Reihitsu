# shared-line-scope

| | |
|---|---|
| Date | 2026-12-17 |
| Run | issues #1773, #1443 |
| Pull request | #2317 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None asked. Every output question of the run concerned a rare shape (no corpus hit, no damage) and was decided by the lead (`maintainer.md`, *Rare shapes are the lead's*); the PR lists each under `Review notes`.

## Cost

- Stops: none for the maintainer. One unplanned pause: an auditor spawn ended on the weekly usage limit and was re-spawned fresh after the reset.
- Repair rounds: 1 (a missing requirement tag from the spec checker). Two further audit findings were handled as architecture findings, not repair rounds: the first audit found the brace column wrong where the owner starts behind other code; the lead's refusal (read the owner's line as it stands) made the result depend on the order of single fixes, which the second audit found as a repeat of the class; the third pass replaced it with the existing chain rule (`TryGetMemberColumn`) for the brace's gate and column, which deleted the second column rule.
- Roles spawned more than once: spec author 6 (shape question, full draft, skeptic amendment, SHARED-EMPTY amendment, two architecture passes), test implementer 5, implementer 3, cleaner 4, spec checker 4, auditor 4 (one lost to the usage limit).
- Expensive: the two architecture passes after audits. Following the existing member rule for the brace from the first refusal would have saved one audit cycle.

## Usage

## Usage

Session `b40c4d47-0fbe-56ae-aed1-57e9ce397722`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 29 | 115 | 253 | 50.963 | 5.700 | 19.587.112 | 455.789 | 0 | 455.789 | 53.815 | 200.481 |
| spec-author | 1 | a8c92c45bbbf5522f | Spec author for shared-line-scope | large | medium | 1 | 31 | 62 | 30.005 | 16.307 | 2.644.807 | 134.185 | 134.185 | 0 | 13.583 | 120.604 |
| spec-author | 2 | afa5e8771462e8671 | Spec author full draft | large | medium | 1 | 59 | 118 | 55.749 | 28.358 | 7.261.183 | 180.349 | 180.349 | 0 | 13.694 | 173.146 |
| skeptic | 1 | afe1d58f1e9b1a756 | Skeptic for shared-line-scope | large | high | 1 | 49 | 98 | 69.629 | 43.628 | 5.933.335 | 212.801 | 212.801 | 0 | 13.140 | 199.663 |
| spec-author | 3 | adbf97db724f98816 | Spec author amendment | large | medium | 1 | 39 | 78 | 25.136 | 5.175 | 2.531.996 | 92.821 | 92.821 | 0 | 13.661 | 79.162 |
| test-implementer | 1 | a1c262c82ef7e1574 | Test implementer shared-line-scope | large | medium | 1 | 65 | 130 | 63.146 | 19.568 | 9.257.331 | 224.164 | 224.164 | 0 | 13.663 | 216.349 |
| implementer | 1 | ab5ccaf92ad56d589 | Implementer shared-line-scope | large | medium | 1 | 28 | 56 | 20.350 | 6.833 | 1.774.671 | 163.055 | 163.055 | 0 | 13.632 | 84.403 |
| test-implementer | 2 | a445a17250063a8e4 | Test implementer disputed test | large | medium | 2 | 34 | 68 | 14.458 | 3.235 | 1.610.669 | 202.306 | 202.306 | 0 | 13.794 | 59.105 |
| spec-author | 4 | a29e9450a64eef8ce | Spec author SHARED-EMPTY amendment | large | medium | 1 | 16 | 32 | 11.366 | 2.800 | 776.708 | 64.751 | 64.751 | 0 | 13.703 | 56.896 |
| cleaner | 1 | a8226e60470cab706 | Cleaner shared-line-scope | medium | low | 1 | 5 | 10 | 1.170 | 0 | 65.940 | 19.130 | 19.130 | 0 | 13.590 | 5.542 |
| spec-checker | 1 | a087111a419de27bf | Spec checker shared-line-scope | medium | medium | 1 | 9 | 18 | 4.246 | 542 | 215.972 | 37.548 | 37.548 | 0 | 13.144 | 24.406 |
| test-implementer | 3 | a3ff2471f3a9c505d | Repair: add requirement tag | large | medium | 1 | 10 | 20 | 4.648 | 270 | 293.976 | 45.372 | 45.372 | 0 | 13.576 | 31.798 |
| cleaner | 2 | ac8a7812787347038 | Cleaner repair round 1 | medium | low | 1 | 4 | 8 | 1.244 | 0 | 56.975 | 22.353 | 22.353 | 0 | 13.611 | 8.744 |
| spec-checker | 2 | a47bc1cf969dd38f6 | Spec checker repair round 1 | medium | medium | 1 | 5 | 10 | 1.834 | 50 | 92.799 | 20.870 | 20.870 | 0 | 13.186 | 13.716 |
| auditor | 1 | af319076955297dce | Auditor shared-line-scope | large | high | 1 | 57 | 114 | 60.276 | 39.529 | 8.161.693 | 236.466 | 236.466 | 0 | 13.181 | 223.287 |
| spec-author | 5 | a29104f8cc915c979 | Spec author audit refusal | large | medium | 1 | 26 | 52 | 18.301 | 5.657 | 1.406.838 | 75.816 | 75.816 | 0 | 13.747 | 62.071 |
| test-implementer | 4 | a184988890911e2bf | Tests for audit refusal | large | medium | 2 | 38 | 78 | 24.062 | 8.261 | 2.912.813 | 216.332 | 216.332 | 0 | 13.705 | 99.590 |
| implementer | 2 | a3928aad2f1e252d1 | Implementer audit refusal | large | medium | 1 | 16 | 32 | 9.415 | 1.314 | 525.582 | 95.945 | 95.945 | 0 | 13.680 | 40.873 |
| cleaner | 3 | a29484e27f6c2d09b | Cleaner after refusal | medium | low | 1 | 5 | 10 | 1.356 | 0 | 90.221 | 26.307 | 26.307 | 0 | 13.631 | 12.678 |
| spec-checker | 3 | ad05dbe0469b5f521 | Spec checker after refusal | medium | medium | 1 | 6 | 12 | 2.808 | 262 | 136.534 | 37.535 | 37.535 | 0 | 13.217 | 24.320 |
| auditor | 2 | ab385309c5005ec0c | Re-audit refusal | large | high | 1 | 8 | 16 | 1.144 | 13 | 203.884 | 55.870 | 55.870 | 0 | 13.254 | 42.618 |
| auditor | 3 | a56738ebd0c43d726 | Re-audit refusal (fresh) | large | high | 1 | 35 | 70 | 42.335 | 27.202 | 2.903.094 | 136.718 | 136.718 | 0 | 13.358 | 123.362 |
| test-implementer | 5 | a843f466a2bb456f7 | Tests for row 13 | large | medium | 1 | 27 | 54 | 19.279 | 4.861 | 1.470.664 | 88.449 | 88.449 | 0 | 13.945 | 74.506 |
| spec-author | 6 | a421c969c37043781 | Spec author row 13 | large | medium | 2 | 37 | 74 | 25.687 | 8.451 | 2.794.889 | 108.019 | 108.019 | 0 | 13.945 | 94.076 |
| implementer | 3 | a6eec79a904a5ef6a | Implementer row 13 | large | medium | 1 | 15 | 30 | 8.498 | 848 | 478.273 | 150.840 | 150.840 | 0 | 13.831 | 41.765 |
| cleaner | 4 | ad20d5ab42d6c8515 | Cleaner after row 13 | medium | low | 1 | 5 | 10 | 1.170 | 0 | 69.366 | 19.285 | 19.285 | 0 | 13.734 | 5.553 |
| spec-checker | 4 | a089bc2719ba277a1 | Spec checker after row 13 | medium | medium | 1 | 13 | 26 | 4.398 | 609 | 400.097 | 48.829 | 48.829 | 0 | 13.326 | 35.505 |
| auditor | 4 | a6d5ae5d1cbcca0a3 | Audit row 13 change | large | high | 1 | 33 | 66 | 31.320 | 17.599 | 3.401.696 | 173.432 | 173.432 | 0 | 13.380 | 160.054 |
| validator | 1 | a6a8d7bcf8b49529e | Validator shared-line-scope | small | low | 1 | 9 | 18 | 3.467 | 362 | 148.307 | 86.266 | 86.266 | 0 | 13.204 | 17.284 |
| issue-manager | 1 | ace813f124cc89800 | Issue manager shared-line-scope | medium | medium | 1 | 7 | 14 | 2.189 | 87 | 137.892 | 27.164 | 27.164 | 0 | 13.214 | 13.952 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 738 | 1.501 | 585.767 | 245.609 | 75.931.214 | 3.113.480 | 2.657.691 | 455.789 |
| medium | 59 | 118 | 20.415 | 1.550 | 1.265.796 | 259.021 | 259.021 | 0 |
| small | 9 | 18 | 3.467 | 362 | 148.307 | 86.266 | 86.266 | 0 |
| **Total** | 806 | 1.637 | 609.649 | 247.521 | 77.345.317 | 3.458.767 | 3.002.978 | 455.789 |

## Decisions taken

13 rows. Rows 1-3, 6-8, 10, and 13 are rare-shape output decisions the maintainer may want to see; all are in the PR's `Review notes` with Before/After. Row 12 (refuse `} class D`) was reversed by row 13.

## Suggestions

- When a refusal is needed for a shape that an existing rule of the same requirement already decides for a neighbouring construct (here: the member rule's chain for the closing brace), take that rule as the refusal's check first; a new "as it stands" check on a line other fixes rewrite can make single fixes order dependent. Evidence: audits 14 and 20 of this run.
