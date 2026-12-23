Role: spec author
Commit: ccd1612
Verdict: spec written

Repair round 1, for the one finding of `07-spec-checker.md`. The finding holds: RH8106-002's second sentence demanded diagnostics on every declaration with several empty elements, which RH8106-003 forbids on a `void` member.

## Changed requirements

- RH8106-002 — The diagnostic is on the element — changed: its second sentence is limited to a declaration that returns a value (RH8106-003), the condition RH8106-001 uses.
- Change doc `sdd/changes/2026-12/rh8107-owns-void-members.md` — `Affected requirements` gains RH8106-002 (changed). Its text already describes the behavior; no visible output change is added or altered.

RH8106-001, RH8106-003, SHARED-DIAG-006, and SHARED-DOC-014 were reread: none demands an RH8106 diagnostic on a `void` member.

## Examples for the tests

None new. RH8106-002's example shows the side that returns a value, RH8106-003's the `void` side, and the second input of the change doc a `void` member with two empty elements.

## Examples checked

No example changed, so none was run again; the results in `01-spec-author.md` stand.

`scripts/test.sh --project architecture`: 367 passed, 0 failed.

## Output questions

_None._

## Internal choices

- RH8106-002 is marked `changed`, not `clarified`, in the change doc: before this run it did demand a diagnostic for each empty element of a `void` member.
- No `void` example is added to RH8106-002; alternative: repeat one there. RH8106-003 owns that side and is referenced by its ID.

## Follow-up candidates

_None._
