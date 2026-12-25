Role: spec author
Commit: 353544f
Verdict: spec written

## Changed requirements
- RH3201-010 — A comment that keeps a directive valid withholds the fix — clarified (decision 11; finding #5 of 19-auditor.md). No output changes.
  - The first paragraph, the only prohibition, is unchanged.
  - Second paragraph: the permission covers a directive of any kind between the token in front of the comment and the token after it, or the end of the file.
  - Third paragraph: the general promise that the fix is offered is gone, and so is the sentence that this requirement withholds nothing else. What stays is that, with Fix All, the first paragraph decides on the code the fixes before it leave (SHARED-FIX-002), so a fix can be offered first and withheld later.
  - `Why:` names a directive of any kind, alone or together with later ones, as what decides which code is read.
  - Lead-ins: each statement that a fix is offered or withheld now speaks of its own example. This includes the lead-ins of examples 2 and 4, which promised the fix in general.

Sentence check: no sentence states a boundary for the permission or a general promise that the fix is offered.

## Examples for the tests
_None._ No example's code or expected result changed.

## Examples checked
- All eight blocks, `scripts/apply-fix.sh RH3201`, LF and CRLF: blocks 1, 5, 6, and 8 are unchanged with `no-fix-offered`; block 2 becomes block 3; block 3 has no diagnostic; block 4 becomes block 5 and block 7 becomes block 8, each with the rest `no-fix-offered`. All match the text.
- `scripts/compile-fixture.sh` was not run again: the code of the blocks is unchanged.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions
_None._

## Internal choices
- The end of the file stays in the permission, as "or the end of the file" instead of a sentence of its own. It only widens the permission. The alternative is to drop it, which leaves open whether a comment in front of the end of the file is covered; the code withholds the fix for such comments.

## Follow-up candidates
_None._
