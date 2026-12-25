Role: spec author
Commit: a35ed98651af45d35ab0fcc903caf5ac2deb7f20
Verdict: spec written

## Changed requirements
- RH3201-010 — A comment that keeps a directive valid withholds the fix — added (clarification: SHARED-FIX-003 already demands it). `Uses` gains SHARED-BLANK-011; the ID is in the ledger.

No change doc (decision 1). The rule page is unchanged: a withheld fix in a corner case.

## Examples for the tests
RH3201-010: first block (four diagnostics, no fix), second and third block (six diagnostics, before and after), fourth and fifth block (two empty comments, and Fix All). Run the withheld cases under LF and CRLF.

## Examples checked
Each block is a file without markup in a directory outside the repository. `scripts/compile-fixture.sh`: all 5 compile. `scripts/apply-fix.sh --diagnostics-only RH3201`: the reported spans are those marked (4, 6, 0, 2, 1), under LF and CRLF.
- RH3201-010, block 1 (withheld): `scripts/apply-fix.sh RH3201` gives `invalid-result` today under LF and CRLF. That is the bug.
- RH3201-010, blocks 2 and 3 (offered): `fixed` today under LF and CRLF; the diff gives block 3.
- RH3201-010, blocks 4 and 5 (two empty comments): `invalid-result` today, because both are removed. The expected result, block 5, compiles; it is not built yet.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` fails because no test tags RH3201-010 yet; the test implementer's tests resolve it.

Facts from 47 further fixtures, for the tests and the implementation:
- Every kind of directive tried fails alike: `#pragma`, `#if`, `#endif`, `#region`, `#nullable`; also in front of the first token and at the end of the file.
- A `///` line below the removed comment joins the one above, so a directive below both fails too (last case of block 1). With a `//`, `/* */`, or `/** */` comment below the removed comment, the result compiles.

## Output questions
_None._

## Internal choices
- The requirement refuses by the compiler's result. The alternative is to apply SHARED-BLANK-011 as it stands, which keeps the line for any comment, directive, or disabled text behind the run. `FormattingTextAnalysisUtilities.IsBlankLineRequiredForDirective` implements that wider condition and also skips blank lines in front of the content, so called with the removed lines it would withhold the fix where a blank line stays or a `// d` line follows (block 2, first and third case). Those results compile and are offered today. The issue suggests this helper; the requirement does not follow that suggestion.
- Of several empty comments, each fix is offered while another one stays, so Fix All leaves the last. The alternative is to withhold all of them, as RH3201-006 and RH3201-009 do. SHARED-FIX-002 covers the chosen result, and withholding all would refuse fixes whose result compiles.

## Follow-up candidates
_None._
