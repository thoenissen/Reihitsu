Role: spec author
Commit: 8314e13
Verdict: spec written

Amendment for Decisions 4 to 6. Still a clarification without a change doc.

## Changed requirements

- SHARED-DOC-029 — now "An element with a tag the parser had to repair is not removed or unwrapped" — changed: the fix is withheld when one of the element's own tags holds a missing token or skipped text. The sentence that a written closing token never withholds the fix is gone.
- SHARED-DOC-017, SHARED-DOC-018, RH8107-007, RH8202-004, RH8204-003, and the intro of the shared spec — clarified: same wording.
- RH8107-006 and RH8202-003 only name SHARED-DOC-029, so they needed no edit.

## Examples for the tests

SHARED-DOC-029, all seven examples. New: a later `>` or `/>` for each kind of tag (RH8204) and behind the end tag (RH8202, RH8107); `id=1` (withheld) against `id="1"` and `id="a<b>c"` (offered); an element around an unclosed tag of another name (offered).

## Examples checked

Every block was extracted from the spec into a fixture.

- `scripts/compile-fixture.sh`: 9 fixtures (seven inputs and two outputs), 9 compiled.
- `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF: every reported span is the example's.
- Token facts, read with a disposable program outside the repository (LF and CRLF, modes `Parse` and `Diagnose`, all four equal): every element shown as withheld has a missing token or skipped text in an own tag; every element shown as fixed has neither.
- `scripts/apply-fix.sh RH8204`: today's fix gives the shown output for every element that keeps its fix. The withheld elements are the ones today's fix still changes: that is the bug.
- 22 further shapes, same two checks. Without a repair, and the text behind the tag stays: `/>` or `>` on a later line, `</T >`, `x="a & b"`, a repeated attribute, `a="1"b="2"`, `cref="List{int}"`, `<` or `>` in a quoted value. Repaired: `cref=""`, `cref="foo bar"`, `id=1`, `<T the file/>`, `</T the file>`.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed (`EveryRequirementOfAnEnforcedSpecIsCovered`: no test is tagged SHARED-DOC-029 yet).

## Output questions

_None._

## Internal choices

- The requirement says "repair" and defines it as a supplied token or skipped text, instead of naming syntax-tree members. Alternative: name `IsMissing` and `ContainsSkippedText` in the spec, which is implementation detail.
- An example with `id=1` shows a repair that loses no text, so a test pins that the repair alone decides. Alternative: state it in words only.

## Follow-up candidates

None new; RH8309 stays as in `01-spec-author.md`.
