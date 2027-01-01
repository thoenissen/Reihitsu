Role: spec author
Commit: bff6cfbd1b69967c346bb52d1f2f5294e910eaf4
Verdict: spec written

Repair round 1, 07-auditor.md finding 1, on 00-lead.md decision 10.

## Changed requirements

- RH2005-008 — The fix is withheld for a conditional directive inside the declaration — added (clarification; SHARED-FIX-003, unchanged, demands it). Ledger extended; `Uses` and code owners unchanged.
- RH2005-001 — clarified: names RH2005-008 next to the other requirements that withhold the fix for a directive.
- RH2005-004, RH2005-007 — clarified: the fields they look at are those the analyzed build declares; RH2005-008 is named for a declaration that can declare others in another build. No example of theirs changed or became stale.
- `documentation/rules/RH2005.md`: unchanged, since only a withheld fix changes. No change doc (00-lead.md, decision 1).

## Examples for the tests

RH2005-008, all examples. Today every one of them gets the fix, so each no-fix example fails until the change is built; the last example is the boundary and keeps the fix.

Stated in the text without a block of its own: `#elif`; a directive between two declarators; a directive deeper in an initializer, such as in a lambda body; a directive among the modifiers behind `public`; `#region` inside the declaration (the text says "another directive", the example shows `#pragma`).

## Examples checked

Each block as its own file outside the repository: `scripts/apply-fix.sh RH2005 <dir>` on inputs and output, and `scripts/compile-fixture.sh <dir>` on them as written, with `#define NEVER` in front, and with `NEVER` and the field `private`. LF and CRLF agree. Every block compiles as written, with and without `NEVER`.

| RH2005-008 example | `apply-fix.sh` today | With the field `private` and `NEVER` defined |
|---|---|---|
| further declarator, `[My(B = 1)]` | `fixed` (must become withheld) | CS0617 |
| other name, read outside the type | `fixed` (must become withheld) | CS0122 |
| only the comma excluded | `fixed` (must become withheld) | CS0617 |
| whole declaration behind `public`; conditional initializer; no references | both `fixed` (must become withheld) | compiles (the harmless class decision 10 refuses) |
| directives in front of the first modifier and behind the `;`, `#pragma` inside | `fixed`, diff is the example's | compiles |

`scripts/test.sh --project architecture`: 374 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, "RH2005-008: no test covers it". It fails until the test implementer tags a test.

## Output questions

_None._

## Internal choices

1. **A requirement of its own instead of more text in RH2005-007.** The worklist in 00-lead.md names RH2005-007. The cause, a declaration that declares other fields in another build, also breaks a reference outside the type (RH2005-004, CS0122; run above), and the refusal has its own reason and does not depend on any reference. Alternative: state it in RH2005-007, which would leave the CS0122 member under a requirement about attribute arguments. What the code has to do is the same. Recommendation: as written.

## Follow-up candidates

_None._
