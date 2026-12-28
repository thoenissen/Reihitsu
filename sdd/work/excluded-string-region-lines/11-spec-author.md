Role: spec author
Commit: 9f49076
Verdict: spec written

Repair round 1, finding 1 of handover 10 (decision 11). The prompt carried no intended fix beyond the decision recorded in `00-lead.md`. The change doc `sdd/changes/2026-12/excluded-string-directive-lines.md` keeps `Status: Accepted`: the withheld fix it gains is demanded by SHARED-FIX-003 and is a rare class, so it puts nothing in question. No rule page changes: a withheld fix in a corner case.

## Changed requirements

- SHARED-FIX-018 — No fix changes a directive line that can be text of a string in another build — changed: the fix's result decides, not the place of the diagnostic (new bullet with what "changes the line" means); the bullet *A diagnostic elsewhere* no longer says that every such fix leaves the line; new bullets for other documents and for requirements that let a qualified reference pass (SHARED-CASING-009, unchanged); `Why:` extended; three RH4002 examples.
- SHARED-FIX-015 — No fix is offered in a file that holds a tab RH5601 reports — clarified: `Why:` said that a rename lays out nothing in another document; it lays out a reference it has to qualify. The normative text is unchanged.
- SHARED-CASING-010 — Fix All skips names that would collide with each other — changed: its list of fixes withheld for the text of a document gains SHARED-FIX-018, by the cause the requirement already names; `Uses` of `casing.md` follows.
- Change doc: new section 11 (RH4002, before and after, and the side where the fix stays offered); `What`, the measurement note, section 8, the decision *No fix changes a kept line*, `Alternatives considered`, and `Affected requirements` follow.

No ID is added, so the ledger is unchanged.

## Examples for the tests

- SHARED-FIX-018, the three new RH4002 examples: a kept line in front of a qualified reference (no fix); the same without the nested class (fix offered, line unchanged); the kept line in another document (no fix, and offered without the nested class). RH2001 needs its own test, because it does not use the casing base; it has no example in the spec.
- SHARED-CASING-010: a group of two colliding names of which only one fix is withheld by SHARED-FIX-018; Fix All renames neither. No example in the spec; the RH4107 example with a comment has the shape.

## Examples checked

Not run: `scripts/apply-fix.sh`, `scripts/compile-fixture.sh`, and `scripts/format.sh`, because each starts a build and the test implementer works in the same tree; and the architecture tests, which the spec checker runs (this change adds references to SHARED-FIX-018 and SHARED-CASING-010, and one `Uses` entry). So no new example was compiled or measured; the tests have to confirm these points:

- The nested class, qualified reference: the shape is the one of finding 1, reduced to one `#pragma` line without a tab. The *before* (`global::Order _value;`, the `#pragma` line without its two spaces) is taken from the finding, which measured it on the longer example with tabs, and which states that the defect also occurs on `main` without a tab.
- The nested class removed: that the fix is offered and leaves the line follows from the finding's row *renamed only: holds*.
- Another document: the finding confirms RH4002 there; the example itself is derived.

## Output questions

_None._

## Internal choices

- A line counts as changed unless the result holds it with every character, its indentation and line break included. Alternative: the looser definition of SHARED-FIX-017, which ignores the whitespace at the start and the line break; it would let this very defect through.
- A line in another document withholds the fix, although a tab and a comment there do not: here the string's value changes.
- SHARED-CASING-009 is not edited; the bullet *Other requirements about renames* covers its sentence that a qualified reference does not withhold the fix. Alternative: a reference in SHARED-CASING-009 itself.
- Section 11 lists the six rules the finding confirms as found, not as complete.

## Follow-up candidates

- SHARED-FIX-015 states that a rename leaves a reported tab in another document as written. By the mechanism of finding 1, a tab on a directive line in front of a reference the renamer qualifies there could be rewritten, also in a document without an opening. Not run. Caller: the RH4002 fix. It would change whitespace, not code; corpus hit: none known, not searched.
