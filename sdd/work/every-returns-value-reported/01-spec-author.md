Role: spec author
Commit: 79727cf
Verdict: change doc written

The change doc is `sdd/changes/2026-12/every-returns-value-reported.md` (`Status: Draft`). It reverses one decision of `rh8107-owns-void-members.md`; that merged doc is history and is not edited, and the new doc names and links it (`sdd/README.md`, *Change docs*).

## Changed requirements

- RH8107-001 — A `<returns>` element on a `void` member is reported — changed (each element)
- RH8107-003 — A nested `<returns>` counts, a sample does not — changed (also next to a top-level one, and inside another `<returns>`)
- RH8107-005 — The diagnostic covers the element — changed (one per element)
- RH8107-006 — The fix removes the element and only the lines it owns — example pointer only
- RH8107-007 — The fix is withheld for an element without an end tag of its own — changed (decided per element; example added)
- RH8202-001 — A `<value>` element is reported — changed (each element)
- RH8202-002 — The diagnostic is on the element — changed (one per element)
- RH8202-003 — The fix removes the element — changed (only its own element)
- RH8202-004 — The fix is withheld for an element without an end tag of its own — changed (decided per element; example added)
- SHARED-DOC-018 — A removed element takes only the lines it owns — changed (several reported elements; Fix All example)

No requirement is added or retired, so the ledger is unchanged. `Uses`: SHARED-DIAG-006 added to RH8107 and RH8202, SHARED-FIX-001 dropped from RH8202, SHARED-FIX-002 added to SHARED-DOC.

## Examples for the tests

RH8107-001 (several), RH8107-003 (nested next to top-level; inside another), RH8107-005, RH8107-007 (closed inside unclosed), RH8202-001 (several), RH8202-002, RH8202-003 (several: single fix and Fix All), RH8202-004 (closed inside unclosed), SHARED-DOC-018 (shared line, one inside another: single fixes and Fix All).

## Examples checked

All 36 `csharp` blocks of RH8107, RH8202, SHARED-DOC-018, and the change doc, markup removed: `scripts/compile-fixture.sh` compiled 36 of 36, and `scripts/apply-fix.sh` had no `parse-error` or `invalid-result`. None is parsed only. The new diagnostics and the new RH8202 single fix are not built, so these are not confirmed by a run:

- RH8107-001, RH8107-003, RH8107-005, RH8202-001, RH8202-002: today only the first top-level element is reported (`--diagnostics-only`).
- RH8202-003: today one fix removes all three elements; that end text equals the Fix All block.
- SHARED-DOC-018: today's RH8107 fix with `--max-iterations 1` leaves `/// <returns>Second</returns>` for `Run`. Applied until nothing is reported, it gives the Fix All block. `<remarks>Outer <returns>Inner</returns></remarks>` becomes `<remarks>Outer</remarks>`, the removal the inner fix of `Pause` needs. The single fix of `Stop` was not run alone.
- RH8107-007, RH8202-004: today one diagnostic from the unclosed start tag to the end of the comment, (9,9)-(11,1), and no fix offered. The RH8107 fix removes a closed `<returns>` line inside an unclosed `<remarks>` and nothing else.
- Fix All itself (the provider's one application) was not run; `apply-fix.sh` applies single fixes one after another.

`scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._ The change doc lists four visible changes; 1A, 2A, 3A, and 4A decide them. Change 4 (a closed element inside one of the same kind without an end tag gets a diagnostic and a fix) was not shown in the batch: 3A covers the diagnostic by its words, and the unchanged SHARED-DOC-017 does not withhold the fix. Fix All on elements that share a line is decided by SHARED-FIX-002.

## Internal choices

- What several fixes in one comment give is stated in SHARED-DOC-018 for both rules; alternative: twice, in RH8107-006 and RH8202-003.
- Existing requirements are changed in place; alternative: new IDs for the count.
- The rule pages RH8107 and RH8202 and the resource texts stay: they forbid the tag and say to remove it, which holds for each element.
- RH8106-003 stays: its text and example hold however many elements RH8107 reports.

## Follow-up candidates

_None._
