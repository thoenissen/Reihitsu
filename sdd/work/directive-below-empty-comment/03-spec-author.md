Role: spec author
Commit: 8ac1ba405eebbea2d9092f5a58efbc320079afb4
Verdict: spec written

## Changed requirements
- RH3201-010 — A comment that keeps a directive valid withholds the fix — clarified (decisions 4 and 5). The compiler's result (CS1040) alone decides; the paragraphs that listed shapes, with the two wrong statements, are gone. The two ways a comment keeps a directive valid stand only under `Why:`, marked as not limiting. Several empty comments: no longer tied to a `///` comment.
- RH3201-005, RH3201-007 — clarified: both name RH3201-010 next to RH3201-006 and RH3201-009.

No change doc (decision 1). `Uses`, the ledger, and the rule page are unchanged.

## Examples for the tests
RH3201-010: block 1 (five diagnostics, no fix), blocks 2 and 3 (eight diagnostics, before and after), blocks 4 and 5 (two pairs of empty comments, and Fix All). New in this round: the cases with `/** */` on the directive's line, in `M` of each block. The requirement also decides every row of the tables in 02-skeptic.md. Run the cases under LF and CRLF.

## Examples checked
Each block is a file without markup in a directory outside the repository. `scripts/compile-fixture.sh`: all 5 compile. `scripts/apply-fix.sh --diagnostics-only RH3201`: 5, 8, 0, 4, and 2 diagnostics under LF and CRLF, at the marked spans.
- RH3201-010, block 1: `scripts/apply-fix.sh RH3201` gives `invalid-result` under LF and CRLF, the bug. That run stops at the first comment, so I also removed each of the five comments alone by hand and compiled the results: each gives CS1040.
- RH3201-010, blocks 2 and 3: `fixed` under LF and CRLF; the diff gives block 3.
- RH3201-010, blocks 4 and 5: `invalid-result` today, because both comments of the first pair are removed. Block 5, the expected result, compiles; it is not built yet.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test tags RH3201-010 yet.

## Output questions
_None._

## Internal choices
- The condition names CS1040 on a directive that was accepted before, not "any new compile error". Other errors that come with it (CS1027, CS1038 in 02-skeptic.md) need no mention, because CS1040 is there as well. The alternative would widen the requirement beyond directives.

## Follow-up candidates
_None_ beyond the RH5104 candidate in 02-skeptic.md.
