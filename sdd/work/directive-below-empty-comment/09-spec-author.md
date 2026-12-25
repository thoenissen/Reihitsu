Role: spec author
Commit: 69bdc99ee7c393869ab105ad3c0ed2c6e7c18a61
Verdict: spec written

## Changed requirements
- RH3201-010 — A comment that keeps a directive valid withholds the fix — clarified (decision 8, finding #1). New second paragraph: the fix is also withheld for each reported comment between two tokens when removing all comments between them makes a directive there invalid (CS1040) and the compiler then reads other tokens. The sentences about when the fix is offered now except this case. The output is that of the code today.

No change doc (it writes down existing behavior). `Uses`, the ledger, and the rule page are unchanged.

## Examples for the tests
RH3201-010, the three blocks added at its end: block 6 (six diagnostics, no fix), blocks 7 and 8 (before and after). Run them under LF and CRLF. In block 6, each statement is a case of its own; the last one has the reported comment behind the directive, a member that 08-auditor.md does not list.

## Examples checked
Each block is a file without markup in a directory outside the repository.
- `scripts/compile-fixture.sh`: all three compile.
- RH3201-010, block 6: `--diagnostics-only` gives six diagnostics at the marked spans; `scripts/apply-fix.sh RH3201` gives `no-fix-offered` and no diff under LF and CRLF. Each of its four statements alone gives the same.
- RH3201-010, blocks 7 and 8: two diagnostics and one; `apply-fix.sh` turns block 7 into block 8 and then offers no fix, under LF and CRLF. `apply-fix.sh` applies single fixes; I did not run Fix All.
- Other side of the condition: with `/** x */ #if NEVER` on a line of its own, where the directive stays valid without the comment, the empty `//` behind the group is fixed. With only a comment as disabled text, the fix is offered.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions
_None._

## Internal choices
- The refusal stands in RH3201-010 as a second paragraph, not as a requirement of its own: finding #1 is about this requirement, and the reason, a directive that stays valid only with comments, is the same. The alternative is RH3201-011.
- It is stated for every reported comment between the two tokens, not for "several empty comments" as finding #1 suggests: a comment with text in front of the directive, and an empty comment behind the group, are withheld for the same cause.

## Follow-up candidates
_None._
