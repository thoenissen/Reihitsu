# fmt-struct-031-conditional

| | |
|---|---|
| Date | 2026-12-12 |
| Run | issue #2239 |
| Pull request | #2262 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Column of a semicolon kept behind a closing brace: the brace's column, or one level deeper | Brace's column | Yes |
| 2 | output question | RH5110/RH5404 fixes on an empty type followed by another build's semicolon: keep the braces, or withhold the fix | Keep the braces | Yes |
| 3 | 10 | Declare a directive between a type's `}` and its `;` unsupported | Not declared | Yes |

## Cost

Two stops (batch 1 after the spec author's shape question; batch 2 after the skeptic). One repair round, from the first audit: the keep condition read only the gap between `}` and `;`, and a conditional group ending inside the declaration still let another build need the semicolon; refused by its cause (any conditional directive after the declaration's first token). Spec author spawned five times: shape question, full draft, batch-2 answers, the `FormatNode` reach dispute the implementer raised, the merge conflict with `main`, and the repair. The test implementer ran three times for the same reasons. Most expensive: the first test implementer (large matrix across formatter and six code fixes) and the two audits.

## Usage

## Usage

Session `a3931219-3b63-57db-b7fd-5fadc8e5cd3c`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 21 | 90 | 223 | 35.891 | 6.077 | 11.769.466 | 152.235 | 0 | 152.235 | 52.622 | 134.425 |
| spec-author | 1 | a4826ae60ab5d831c | Spec author: FMT-STRUCT-031 clarification | large | medium | 1 | 20 | 40 | 26.323 | 18.555 | 935.347 | 80.275 | 80.275 | 0 | 13.552 | 72.538 |
| spec-author | 2 | a133d8387632c2760 | Spec author: full draft after 1A | large | medium | 1 | 68 | 136 | 75.823 | 38.219 | 8.699.465 | 187.400 | 187.400 | 0 | 13.659 | 179.556 |
| skeptic | 1 | aa79f75c823220391 | Skeptic: premise and spec diff | large | high | 1 | 39 | 78 | 56.423 | 35.841 | 4.075.223 | 172.843 | 172.843 | 0 | 13.001 | 165.196 |
| spec-author | 3 | aa4eaf2594136d1fa | Spec author: carry out batch 2 | large | medium | 1 | 24 | 48 | 15.776 | 4.911 | 1.324.689 | 80.722 | 80.722 | 0 | 13.719 | 67.005 |
| test-implementer | 1 | a0ca1268a7bc7741a | Test implementer: tests for #2239 | large | medium | 1 | 87 | 174 | 71.736 | 22.489 | 14.167.454 | 247.188 | 247.188 | 0 | 13.479 | 240.169 |
| implementer | 1 | a22b078101d70fb00 | Implementer: make tests pass | large | medium | 1 | 53 | 106 | 50.190 | 21.795 | 6.579.963 | 361.491 | 361.491 | 0 | 13.479 | 174.333 |
| spec-author | 4 | aca48b4abd8e5c77a | Spec author: FormatNode reach fix | large | medium | 1 | 21 | 42 | 10.960 | 2.235 | 911.674 | 56.240 | 56.240 | 0 | 13.614 | 48.441 |
| test-implementer | 2 | ab8594c660bcf6ba1 | Test implementer: FormatNode leg | large | medium | 1 | 13 | 26 | 8.481 | 1.909 | 465.890 | 59.197 | 59.197 | 0 | 13.642 | 51.370 |
| cleaner | 1 | a56f4a66628d8e52a | Cleaner: format and Release build | medium | low | 1 | 5 | 10 | 1.156 | 0 | 63.918 | 18.182 | 18.182 | 0 | 13.424 | 4.760 |
| spec-checker | 1 | aaf29daf40ae244aa | Spec checker for #2239 | medium | medium | 1 | 10 | 20 | 4.054 | 485 | 290.390 | 52.144 | 52.144 | 0 | 13.004 | 39.142 |
| spec-author | 5 | a05d524175d28d6b1 | Spec author: resolve merge conflict | large | medium | 1 | 11 | 22 | 3.354 | 178 | 243.761 | 22.879 | 22.879 | 0 | 13.610 | 15.084 |
| cleaner | 2 | adba98dec0729a697 | Cleaner after merging main | medium | low | 1 | 5 | 10 | 1.099 | 0 | 70.011 | 11.466 | 11.466 | 0 | 13.470 | 4.455 |
| auditor | 1 | aef4bbf9f5c210d77 | Auditor for #2239 | large | high | 1 | 55 | 110 | 57.314 | 36.447 | 8.450.193 | 239.547 | 239.547 | 0 | 13.069 | 226.480 |
| spec-author | 6 | ad1a778fdb9921729 | Spec author: repair round 1 | large | medium | 1 | 58 | 116 | 48.584 | 22.628 | 5.320.498 | 134.106 | 134.106 | 0 | 13.616 | 120.492 |
| test-implementer | 3 | aff31dfaacc118246 | Test implementer: repair round 1 | large | medium | 1 | 41 | 82 | 41.408 | 15.805 | 4.094.918 | 155.326 | 155.326 | 0 | 13.611 | 147.530 |
| implementer | 2 | a1c095dde07628527 | Implementer: repair round 1 | large | medium | 1 | 28 | 56 | 13.947 | 2.558 | 1.535.322 | 154.249 | 154.249 | 0 | 13.569 | 71.822 |
| spec-checker | 2 | a93370d55d1fd02a3 | Spec checker: repair round 1 | medium | medium | 1 | 12 | 24 | 5.956 | 1.325 | 467.455 | 66.351 | 66.351 | 0 | 13.038 | 53.315 |
| cleaner | 3 | abe237dc11d376316 | Cleaner: repair round 1 | medium | low | 1 | 5 | 10 | 1.228 | 0 | 67.595 | 20.027 | 20.027 | 0 | 13.431 | 6.598 |
| auditor | 2 | a7fd3a69275886517 | Auditor: repair round 1 | large | high | 1 | 47 | 94 | 37.337 | 20.687 | 4.718.854 | 164.498 | 164.498 | 0 | 13.121 | 151.379 |
| validator | 1 | a5314bef30aad41ff | Validator for #2239 | small | low | 2 | 10 | 20 | 3.396 | 438 | 180.617 | 51.386 | 51.386 | 0 | 13.011 | 14.116 |
| issue-manager | 1 | a7a2285ef2d7b9da5 | Issue manager: follow-ups | medium | medium | 1 | 10 | 20 | 4.907 | 708 | 291.371 | 42.746 | 42.746 | 0 | 13.007 | 29.741 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 655 | 1.353 | 553.547 | 250.334 | 73.292.717 | 2.268.196 | 2.115.961 | 152.235 |
| medium | 47 | 94 | 18.400 | 2.518 | 1.250.740 | 210.916 | 210.916 | 0 |
| small | 10 | 20 | 3.396 | 438 | 180.617 | 51.386 | 51.386 | 0 |
| **Total** | 712 | 1.467 | 575.343 | 253.290 | 74.724.074 | 2.530.498 | 2.378.263 | 152.235 |

## Decisions taken

17. Worth the maintainer's eye: decision 15 (refuse by cause — a type whose body holds any conditional directive keeps a stray `};`), and decision 12 (`FormatNode` keeps its contract and still converts an empty type followed by disabled text; no repository caller passes such a node).

## Suggestions

- The skeptic's premise check enumerated the gap's shapes but not the declaration's interior; the audit found that axis. A failure-class matrix row for "a conditional boundary anywhere between the declaration's first token and the removed token" would have put it in the first test matrix.
- Spawning the cleaner and the spec checker in one turn ran them concurrently; the spec checker then saw no cleaner handover. Spawn them in separate turns.
