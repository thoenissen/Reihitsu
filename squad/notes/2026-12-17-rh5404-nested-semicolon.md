# rh5404-nested-semicolon

| | |
|---|---|
| Date | 2026-12-17 |
| Run | issue #2274 |
| Pull request | #2322 |

## Questions to the maintainer

None. The issue's open question (A: keep the nested type's semicolon, as RH5404-003's text said; B: remove it, as the code does) was a rare shape — no corpus hit in `src/` or Scruffy, no damage to user code — so the lead decided it (B, the issue's recommendation) and lists it in the PR's Review notes.

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

## Cost

No stops, no repair rounds. Lane behavior-change with the implementer skipped (every new test passed on unchanged code). The spec author ran three times: the first draft, an amendment after the skeptic found two false restatements of FMT-PIPE-035 and FMT-STRUCT-031 in it, and two text-only fixes after the audit (proven text-only, no second audit). The skeptic and the auditor were the expensive spawns (probing many fixtures with `apply-fix.sh`), as was the test implementer (28 tests, 1162 lines).

## Usage

## Usage

Session `6d755c91-efa7-5c21-988e-8653999b47f9`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 10 | 56 | 106 | 23.156 | 4.776 | 7.414.906 | 128.701 | 0 | 128.701 | 67.841 | 100.351 |
| spec-author | 1 | aac223f19b574c86a | Spec author for #2274 | large | medium | 1 | 24 | 48 | 19.913 | 8.530 | 1.595.490 | 97.726 | 97.726 | 0 | 14.466 | 89.105 |
| skeptic | 1 | a48de710456c00eb5 | Skeptic for #2274 | large | high | 1 | 41 | 82 | 31.597 | 13.584 | 3.098.702 | 123.007 | 123.007 | 0 | 14.026 | 108.983 |
| spec-author | 2 | a93ba159876f8a6cb | Spec author amendment #2274 | large | medium | 1 | 11 | 22 | 9.504 | 1.215 | 423.059 | 49.821 | 49.821 | 0 | 14.624 | 42.102 |
| test-implementer | 1 | aa334f7a393cea399 | Test implementer #2274 | large | medium | 1 | 26 | 52 | 35.398 | 9.883 | 2.017.589 | 126.697 | 126.697 | 0 | 14.486 | 118.056 |
| cleaner | 1 | a80d8eb654be65d87 | Cleaner #2274 | medium | low | 1 | 4 | 8 | 1.222 | 0 | 70.335 | 18.376 | 18.376 | 0 | 14.429 | 10.853 |
| spec-checker | 1 | aa4c6a01681b4effb | Spec checker #2274 | medium | medium | 1 | 7 | 14 | 3.723 | 778 | 172.276 | 33.612 | 33.612 | 0 | 13.986 | 26.072 |
| auditor | 1 | ab562a64c54dcf5af | Auditor #2274 | large | high | 1 | 37 | 74 | 28.108 | 14.830 | 3.660.925 | 140.772 | 140.772 | 0 | 14.086 | 133.129 |
| spec-author | 3 | a3c6562764dd56dbc | Spec author doc fixes #2274 | large | medium | 1 | 6 | 12 | 3.854 | 597 | 140.856 | 28.077 | 28.077 | 0 | 14.506 | 19.416 |
| validator | 1 | a6e4da398b2dbc2f4 | Validator #2274 | small | low | 1 | 10 | 20 | 3.031 | 108 | 150.567 | 73.191 | 73.191 | 0 | 13.966 | 12.126 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 201 | 396 | 151.530 | 53.415 | 18.351.527 | 694.801 | 566.100 | 128.701 |
| medium | 11 | 22 | 4.945 | 778 | 242.611 | 51.988 | 51.988 | 0 |
| small | 10 | 20 | 3.031 | 108 | 150.567 | 73.191 | 73.191 | 0 |
| **Total** | 222 | 438 | 159.506 | 54.301 | 18.744.705 | 819.980 | 691.279 | 128.701 |

## Decisions taken

Eight rows. After publishing, `main` moved (9e8e845, accessor-list gap declared unsupported); no file overlaps this PR, so the lead merged it and relied on CI without a second audit or a local validator run. The one the maintainer may want to see is row 1: removing the semicolon of a nested type the fix lays out (rare shape), refined after the spec author and the skeptic found the real boundary (FMT-PIPE-035's two triggers, FMT-STRUCT-031's another-build exception). Others: change doc kept rather than treating the edit as a clarification; the skeptic's architecture finding (RH5404-003 restated two formatter requirements) fixed narrowly by referring instead of restating; the RH5107/RH5109 restatement sent to the deferred register as a cleanup; implementer skipped.

## Suggestions

- The lead's intake decision on an open question was worded from three probes and turned out broader than the code (row 1 needed two refinements). When the lead decides a rare-shape question at intake, it could word the decision as "the code's output stays" and let the spec author state the boundary, instead of naming the boundary itself.
- A spec sentence that restates another requirement's fallback drifted twice in this rule. Referring by requirement and section, as RH3005 does, prevented a third drift; a check that flags restatements of FMT-PIPE-035 in analyzer specs might be worth considering.
