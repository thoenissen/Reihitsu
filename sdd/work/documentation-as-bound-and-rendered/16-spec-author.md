Role: spec author
Commit: a9b43ea
Verdict: spec written

The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the maintainer's answer of batch 3. This amends the text for finding 1 of `15-spec-checker.md`; the output of the branch stays, so no test or code changes.

## Changed requirements
- SHARED-DOC-010 — A summary without text — clarified: only the `Why:`. It now says that the editor writes the prefix for `<paramref>` and `<typeparamref>`, and why a prefix alone is still no text. The normative part already demanded the output
- Change doc, entry 2 of *Visible output changes*: classes `AE` to `AJ`, on both sides of the boundary
- Change doc, *What counts as text* under *Decisions*: the maintainer's decision as a paragraph of its own; the bullet about the prefix now covers `<see>`, `<seealso>`, and `<a>` only

## Examples for the tests
_None new._ `12-test-implementer.md` and `15-spec-checker.md` name the existing tests of SHARED-DOC-010.

## Examples checked
- Change doc, entry 2, `AE` to `AJ`: `scripts/compile-fixture.sh` compiles the file. `scripts/apply-fix.sh --diagnostics-only RH8030`, LF and CRLF alike: on the branch `AE` to `AH` are reported and `AI` and `AJ` are not; on efa8bef, the merge base with `main`, none is. Both columns match.
- The tooltip texts are the measurements of the lead's prompt (Roslyn's tooltip formatter of SDK 11.0.101); `11-spec-author.md` measured `!:` for `<paramref cref=""/>` as well. They were not run again.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed (before one paragraph of the change doc moved within its section).

For the run's note: `timing.log` also holds one run of this role in a temporary clone of efa8bef; leave it out.

## Output questions
_None._

## Internal choices
- SHARED-DOC-010 gets no new example, because the normative text and the existing tests cover the case; the change doc shows it. Alternative: add `<paramref cref=""/>` to the examples of the requirement.

## Follow-up candidates
_None._
