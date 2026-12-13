# kept-part-leading-comments

| | |
|---|---|
| Date | 2026-12-12 |
| Run | issue #2181 |
| Pull request | #2277 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question (shape) | Comment lines above a part: keep text and column and move with the part (A), keep text but indent to the part (B), or as today (C) | A | yes |
| 2 | output question (shape) | Directive lines above a member follow the same rule (A) or as today (B) | A | yes |
| 3 | output question | RH5303/RH5304: comment lines above an element laid out as today (A) or text kept at the element's column (B) | A | yes |
| 4 | output question | A line above a part that would land left of the construct's line: only those lines as today (A) or the whole part falls back (B) | A | yes |

## Cost

- Stops: two output-question batches (a shape batch before the full spec draft, one batch before the test implementer). No escalation.
- Repair rounds: one (audit 1: one high finding on multi-line `///` comments whose markers do not line up, plus two duplication findings). The test implementer found a further member of the class in the same round, and the refusal was widened to its cause.
- `origin/main` moved four commits before audit 2; the merge conflicted in four files (specs, Core utility, RH5404 tests), resolved by three owners in sequence. The merge exposed a clash with main's new RH3005 fix, which uncovered a PR-introduced tab-guard regression (RH3005, RH5308) and an architecture finding (the lines-above rule stated twice); both were repaired in the run. This merge tail was the most expensive part after the first audit.
- Spec author spawned six times (shape, full draft, amendments + status, repair, widening, merge, RH3005), test implementer six times, implementer five times; most follow-ups went to fresh agents because of context size.

## Usage

## Usage

Session `2bfd1ffb-3f9f-5fda-ab1c-384a7317c431`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 34 | 110 | 283 | 52.813 | 8.098 | 16.738.899 | 198.097 | 0 | 198.097 | 52.606 | 180.116 |
| spec-author | 1 | a3e534610887b2e14 | Spec author for #2181 | large | medium | 1 | 26 | 52 | 27.321 | 14.779 | 1.926.608 | 108.867 | 108.867 | 0 | 13.474 | 101.851 |
| spec-author | 2 | a2a32572e67fb03a5 | Spec author full draft #2181 | large | medium | 1 | 66 | 132 | 70.239 | 37.585 | 7.441.446 | 174.975 | 174.975 | 0 | 13.536 | 167.897 |
| skeptic | 1 | a709d66b58bdf5c91 | Skeptic for #2181 spec diff | large | high | 1 | 43 | 86 | 54.299 | 35.421 | 4.611.526 | 175.023 | 175.023 | 0 | 12.972 | 168.049 |
| spec-author | 3 | abe4d739337b2b431 | Spec author amendments #2181 | large | medium | 2 | 29 | 60 | 17.460 | 5.162 | 1.399.385 | 134.440 | 134.440 | 0 | 13.556 | 61.945 |
| test-implementer | 1 | a47d746bbff4acec6 | Test implementer for #2181 | large | medium | 1 | 84 | 168 | 76.135 | 28.093 | 13.480.019 | 257.498 | 257.498 | 0 | 13.492 | 250.466 |
| implementer | 1 | aa95932ae3d6a8101 | Implementer for #2181 | large | medium | 1 | 77 | 154 | 78.617 | 34.051 | 10.990.956 | 663.008 | 663.008 | 0 | 13.478 | 217.557 |
| cleaner | 1 | aa544c5a7e20d93ee | Cleaner for #2181 | medium | low | 1 | 6 | 12 | 1.459 | 53 | 92.881 | 13.627 | 13.627 | 0 | 13.414 | 6.672 |
| spec-checker | 1 | a115c3c2ea83362c7 | Spec checker for #2181 | medium | medium | 1 | 8 | 16 | 3.065 | 343 | 179.039 | 38.656 | 38.656 | 0 | 13.026 | 25.632 |
| auditor | 1 | ae090f39109ebbedc | Auditor for #2181 | large | high | 1 | 75 | 150 | 63.098 | 39.013 | 11.131.545 | 232.907 | 232.907 | 0 | 13.135 | 219.774 |
| spec-author | 4 | a3ca466b045e69145 | Spec author repair round 1 | large | medium | 1 | 27 | 54 | 18.791 | 7.366 | 1.298.571 | 75.573 | 75.573 | 0 | 13.514 | 67.874 |
| test-implementer | 2 | ac9fe620e291ff174 | Test implementer repair round 1 | large | medium | 1 | 34 | 68 | 31.228 | 9.277 | 2.344.452 | 104.592 | 104.592 | 0 | 13.519 | 97.533 |
| spec-author | 5 | ab0d7fd8d3b72b3d0 | Spec author row 16 widening | large | medium | 1 | 16 | 32 | 11.278 | 3.085 | 614.727 | 47.978 | 47.978 | 0 | 13.512 | 40.281 |
| test-implementer | 3 | a0690c461bb9e68c1 | Test implementer row 16 update | large | medium | 1 | 25 | 50 | 16.251 | 3.326 | 1.309.694 | 68.874 | 68.874 | 0 | 13.528 | 61.806 |
| implementer | 2 | af175b0ad7a4881b8 | Implementer repair round 1 | large | medium | 1 | 44 | 88 | 27.190 | 6.362 | 3.300.146 | 199.851 | 199.851 | 0 | 13.546 | 95.525 |
| cleaner | 2 | a594611f62c823a3a | Cleaner repair round 1 | medium | low | 1 | 5 | 10 | 1.144 | 55 | 69.761 | 19.420 | 19.420 | 0 | 13.421 | 6.001 |
| spec-checker | 2 | a86d95b3adef3f043 | Spec checker repair round 1 | medium | medium | 1 | 9 | 18 | 3.097 | 220 | 236.851 | 43.326 | 43.326 | 0 | 13.086 | 30.242 |
| spec-author | 6 | a5ade294eebd4cf3e | Spec author merge conflicts | large | medium | 1 | 11 | 22 | 6.138 | 1.334 | 320.194 | 36.707 | 36.707 | 0 | 13.635 | 28.887 |
| test-implementer | 4 | a1aae4e77d0256874 | Test implementer merge conflict | large | medium | 1 | 15 | 30 | 7.912 | 1.646 | 484.747 | 45.020 | 45.020 | 0 | 13.716 | 37.119 |
| implementer | 3 | a5865ec3cdab6151f | Implementer merge conflict + commit | large | medium | 2 | 30 | 62 | 12.885 | 2.335 | 1.412.216 | 119.844 | 119.844 | 0 | 13.738 | 53.784 |
| spec-author | 7 | aeab2fbb65e7da949 | Spec author RH3005 exception | large | medium | 1 | 33 | 66 | 20.878 | 7.737 | 1.740.230 | 76.044 | 76.044 | 0 | 13.599 | 68.260 |
| test-implementer | 5 | a4b0b5b7571f4e4fe | Test implementer tab guard tests | large | medium | 1 | 36 | 72 | 26.189 | 8.119 | 2.680.089 | 109.070 | 109.070 | 0 | 13.546 | 101.339 |
| implementer | 4 | ada1804ea20d893fd | Implementer tab guard repair | large | medium | 2 | 52 | 106 | 28.672 | 4.908 | 3.268.014 | 239.042 | 239.042 | 0 | 13.543 | 90.224 |
| test-implementer | 6 | aedb6193b5d4ab579 | Test implementer pin row 22 | large | medium | 1 | 21 | 42 | 13.633 | 3.057 | 1.008.697 | 58.849 | 58.849 | 0 | 13.630 | 51.679 |
| cleaner | 3 | ae4fe777e8f61e25e | Cleaner after merge repair | medium | low | 1 | 6 | 12 | 1.373 | 0 | 88.314 | 20.620 | 20.620 | 0 | 13.463 | 7.159 |
| spec-checker | 3 | a270815e9d73bfd15 | Spec checker after merge | medium | medium | 1 | 9 | 18 | 3.676 | 425 | 231.537 | 42.137 | 42.137 | 0 | 13.155 | 28.984 |
| auditor | 2 | afb7a0d893df770dc | Auditor repair round 1 + merge | large | high | 1 | 53 | 106 | 43.541 | 25.128 | 7.157.174 | 212.697 | 212.697 | 0 | 13.183 | 199.516 |
| cleaner | 4 | a096764fa14dee3a3 | Cleaner comment fix finding #4 | medium | low | 1 | 5 | 10 | 1.968 | 0 | 91.881 | 19.156 | 19.156 | 0 | 13.493 | 12.122 |
| validator | 1 | ac3f9077ec40cc25a | Validator final tree #2181 | small | low | 1 | 55 | 110 | 9.129 | 617 | 1.479.956 | 90.145 | 90.145 | 0 | 13.116 | 27.965 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 907 | 1.883 | 704.568 | 285.882 | 94.659.335 | 3.338.956 | 3.140.859 | 198.097 |
| medium | 48 | 96 | 15.782 | 1.096 | 990.264 | 196.942 | 196.942 | 0 |
| small | 55 | 110 | 9.129 | 617 | 1.479.956 | 90.145 | 90.145 | 0 |
| **Total** | 1.010 | 2.089 | 729.479 | 287.595 | 97.129.555 | 3.626.043 | 3.427.946 | 198.097 |

## Decisions taken

22 decision rows. Worth the maintainer's eye: row 3 (comment in front of a part's first token decided by the 1A pattern), row 5 (an aligned comment or `#region` above a misindented member moves with it, after which RH5204/RH7304 report it), row 11/16 (multi-line `///` whose markers do not line up is refused to `main`'s layout), row 20 (first decided an RH3005 exception, revised to a guard repair on the spec author's evidence), row 22 (a tab before such refused lines no longer withholds the fix).

## Suggestions

- The lead's scripted edits to `00-lead.md` (string replacement) failed silently twice, so four decision rows were missing until a role pointed at an absent row. A small helper that appends a decision row, or a check that the row count grew, would prevent this.
- A merge from `main` that brings in a new caller of a utility the run changed (here RH3005 calling the kept-parts utilities) is a recurring risk; the merge step could ask the implementer to list new callers of changed signatures before resolving.
