# extension-block-member-order

| | |
|---|---|
| Date | 2026-12-03 |
| Run | issue #1845 |
| Pull request | #2070 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | RH7103: report and fix static-after-instance inside an extension block, no-modifier member counts as private? | A | yes |
| 2 | output question | RH7110: report accessibility order inside an extension block? | A | yes |
| 3 | output question | Compare a block's members only within the same block (not across blocks or with the containing type)? | A | yes |
| 4 | output question | Regions inside an extension block: each checked on its own, as in a class? | A | yes |

## Cost

Two stops: the shape batch (questions 1–3, raised by the spec author before its full draft) and batch 2 (question 4, the region scope inside a block, found by the spec author while drafting and confirmed by the skeptic as not covered by the first answers). No repair round. The spec author ran twice (draft continued after the shape answer, then a fresh amendment); the test implementer ran twice, once to correct a test the implementer disputed (it expected a fix across a `#region` line that SHARED-ORDER-004 withholds); the cleaner ran twice, the second time for the auditor's one comment finding, proven text-only. The production change was two lines; the expensive parts were the skeptic and the auditor (each about 165k context growth), and the spec author's first spawn checking seven rules of which five could not change any output.

## Usage


Session `a4b00e39-0f71-5f0f-bfaa-d00fa1025469`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 16 | 64 | 151 | 25.799 | 2.667 | 6.965.535 | 114.813 | 0 | 114.813 | 52.543 | 95.649 |
| spec-author | 1 | a1bc9494bc57a5a8a | Spec author for #1845 | large | medium | 2 | 48 | 98 | 41.177 | 13.071 | 3.862.016 | 198.785 | 198.785 | 0 | 13.482 | 118.623 |
| skeptic | 1 | a0497f339b60adf54 | Skeptic for #1845 spec diff | large | high | 1 | 47 | 94 | 55.693 | 34.483 | 4.962.213 | 179.604 | 179.604 | 0 | 12.998 | 166.608 |
| spec-author | 2 | a7f01a47e0a280bd2 | Spec author amendment #1845 | large | medium | 1 | 17 | 34 | 10.391 | 2.393 | 649.686 | 48.272 | 48.272 | 0 | 13.590 | 41.082 |
| test-implementer | 1 | afe40ec953defedd7 | Test implementer for #1845 | large | medium | 1 | 35 | 70 | 33.243 | 8.359 | 2.697.314 | 122.733 | 122.733 | 0 | 13.429 | 115.706 |
| implementer | 1 | a54af77a2e1ded397 | Implementer for #1845 | large | medium | 1 | 30 | 60 | 12.216 | 2.227 | 1.588.120 | 149.808 | 149.808 | 0 | 13.457 | 71.110 |
| test-implementer | 2 | a3f52cb0abff156f7 | Correct disputed test #1845 | large | medium | 1 | 11 | 22 | 6.308 | 1.075 | 356.828 | 41.439 | 41.439 | 0 | 13.606 | 33.590 |
| cleaner | 1 | a944bfcf6bf45b900 | Cleaner for #1845 | medium | low | 1 | 5 | 10 | 1.914 | 0 | 84.439 | 25.422 | 25.422 | 0 | 13.525 | 11.899 |
| spec-checker | 1 | a7cd5120e814be7e8 | Spec checker for #1845 | medium | medium | 1 | 8 | 16 | 3.381 | 445 | 182.068 | 43.216 | 43.216 | 0 | 12.973 | 30.245 |
| auditor | 1 | aa2fa78e8c27d1955 | Auditor for #1845 | large | high | 1 | 39 | 78 | 33.278 | 19.957 | 3.938.870 | 169.911 | 169.911 | 0 | 13.016 | 162.833 |
| cleaner | 2 | aa23bb2541365e69f | Cleaner comment fix #1845 | medium | low | 1 | 5 | 10 | 1.935 | 94 | 84.178 | 24.605 | 24.605 | 0 | 13.535 | 11.072 |
| validator | 1 | a8d9c7096d4fad6da | Validator for #1845 | small | low | 1 | 14 | 28 | 4.966 | 882 | 246.663 | 64.173 | 64.173 | 0 | 12.930 | 14.306 |
| issue-manager | 1 | a2b3ea45651df4192 | Issue manager for #1845 | medium | medium | 1 | 9 | 18 | 4.219 | 248 | 259.904 | 42.458 | 42.458 | 0 | 12.996 | 29.464 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 291 | 607 | 218.105 | 84.232 | 25.020.582 | 1.025.365 | 910.552 | 114.813 |
| medium | 27 | 54 | 11.449 | 787 | 610.589 | 135.701 | 135.701 | 0 |
| small | 14 | 28 | 4.966 | 882 | 246.663 | 64.173 | 64.173 | 0 |
| **Total** | 332 | 689 | 234.520 | 85.901 | 25.877.834 | 1.225.239 | 1.110.426 | 114.813 |

## Decisions taken

Five: dropping RH7102, RH7104, RH7105, RH7106, RH7109 from scope (nothing compiling changes for them); defining a block's regions by reference to SHARED-TYPEREGION-006; stating that a region between a block's members belongs to the block; a comment-only adjacent fix in `RegionDirectiveUtilities`; and correcting a test that contradicted SHARED-ORDER-004. The scope drop is the one the maintainer might want to see, since the issue's title names all seven rules.

## Suggestions

- An issue that lists several rules whose premise was "read from code and not run" for most of them cost a full spec-author pass to discard five of seven. The issue writer could run `scripts/compile-fixture.sh` on each rule's shape before listing it.
- The test implementer's first draft placed a `#region` line as the target's leading trivia in a "fixed" test; the failure-class catalog could name "directive in the crossed span" as a matrix row for ordering fixes so the expected output is derived against SHARED-ORDER-003/004 up front.
