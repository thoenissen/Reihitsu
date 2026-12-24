Role: spec author
Commit: eee93e6
Verdict: spec written

Amendment after the skeptic (`02-skeptic.md`, finding 1 and the internal choice on RH8202-003; decisions 3 and 4 of `00-lead.md`). The change doc `sdd/changes/2026-12/every-returns-value-reported.md` has `Status: Accepted`, on the lead's instruction. Everything `01-spec-author.md` states still holds unless named here.

## Changed requirements

- RH8202-003 — The fix removes the element — changed (points to SHARED-DOC-018 and no longer repeats its rule or its reasons; examples and required output unchanged)

Change doc: the Fix All sentence of change 2 now holds only for elements on lines of their own; new change 5, *RH8202 — Fix All on elements that share a line*, lists input, before, and after; the decision for answer 4A names it.

## Examples for the tests

In addition to the list in `01-spec-author.md`: change 5 of the change doc for RH8202 Fix All in one application. It is the RH8202 counterpart of the SHARED-DOC-018 example, and `Stop` adds two elements without a space between them.

## Examples checked

- Change 5, input: `scripts/apply-fix.sh RH8202 <dir> --max-iterations 1`, LF and CRLF, one file per line shape. With a space: `/// <value>B</value>` is left (`not-converged`). Without one: `/// ` is left (`fixed`). Both equal the *before* block. This applies one single fix; the provider's Fix All was not run, but today's one diagnostic per comment makes it the same fix.
- Change 5, after: not built, so not run by this role; `02-skeptic.md` reports the result with a probe and `DocumentOrderFixAllProvider`.
- Change 2, Fix All before: two elements on lines of their own are both removed in one application (same command).
- All three blocks of change 5, markup removed: `scripts/compile-fixture.sh` compiled 3 of 3.
- RH8202-003: no example changed.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed. It ran before a last wording and markup edit of change 5, which touches no requirement ID, `Uses` row, or code owner.

## Output questions

_None._ Change 5 is decided by answer 4A and the unchanged SHARED-FIX-002 (decision 3).

## Internal choices

- RH8202-003 also drops "A nested element is removed from the element that contains it, which stays", which is older than this run: SHARED-DOC-018 states it, and the `<remarks></remarks>` example still shows it. Alternative: keep the sentence.

## Follow-up candidates

_None._
