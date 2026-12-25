Role: spec author
Commit: f2687cf
Verdict: spec written

## Changed requirements
- RH3201-010 — A comment that keeps a directive valid withholds the fix — clarified (decision 10; findings #3 and #4 of 15-auditor.md). No output changes.
  - The first paragraph is unchanged and is the only prohibition.
  - The second paragraph is a permission: where a conditional directive stands between the two tokens around the comment, the fix MAY be withheld although removing this comment alone leaves every directive valid. The sentences on the tokens the compiler reads, on a comment on a directive's own line, and on a comment that belongs to the last token of the file are gone.
  - The third paragraph promises the fix for one of several empty comments only where no conditional directive stands between the two tokens.
  - The `Why:` and the lead-ins of examples 6 and 7 follow the permission.

## Examples for the tests
_None._ No example's code or expected result changed. Blocks 6 to 8, which tests quote, are kept.

## Examples checked
- Blocks 6 to 8: `scripts/compile-fixture.sh` compiles each. `scripts/apply-fix.sh RH3201`, LF and CRLF: block 6 `no-fix-offered`; block 7 has its first comment removed, which gives block 8, and the rest is `no-fix-offered`; block 8 `no-fix-offered`. All match the text.
- Blocks 1 to 5: unchanged, with unchanged lead-ins; not run again.
- `scripts/test.sh --project architecture`: 368 passed, before a last rewording of the lead-in of example 7, which touches no requirement ID.

## Output questions
_None._

## Internal choices
- The second paragraph says that the end of the file counts as a token. Without it, the third paragraph could be read as promising the fix for a comment in front of the end of the file, which the code withholds. It only widens the permission and names no boundary of the code. The alternative is to leave it out.

## Follow-up candidates
_None._
