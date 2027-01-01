# Lead — rh2005-required-field

- **Issue:** thoenissen/Reihitsu#2577 (`agent-filed`: its goals are proposals)
- **Slug:** `rh2005-required-field`
- **Branch:** `claude/issue-2577-rh2005-required-field`; **PR:** #2581 (draft)
- **Base at the claim:** `80f77a3d0`
- **Intake check:** the goal does not hold yet. `scripts/apply-fix.sh RH2005` on the issue's input reports `invalid-result` under LF and CRLF, with the result `private required int Y;`.
- **Lane:** bug-fix. A reported observed-versus-expected difference; SHARED-FIX-003, unchanged, already demands that the fix is withheld when its result has a new compile error.
- **Roles:** skeptic, spec author (clarification, decision 3), test implementer, implementer, cleaner, spec checker, auditor, validator.  Issue manager only when a follow-up candidate is marked `issue`.
- **Maintainer's clarifications:** none. The one issue comment carries the agent footer; it places the issue in 1.12.0 as a run of its own.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Which `required` fields lose the fix? | Every one, whatever the accessibility of the containing type | `private required` reports CS9032 in every containing type compiled (`01-skeptic.md`, *Premise*) | SHARED-FIX-003, unchanged, demands it | pending |
| 2 | Skeptic | How is a `required` that an `#if` excludes recognized? | Option A of `01-skeptic.md`, *Internal choices* 1: disabled text in the gaps of the declaration's modifiers that holds the word `required` withholds the fix; the rare safe shapes it also refuses are accepted | One cheap check on the cause, for every position | SHARED-FIX-003 holds in every build configuration; the safe shapes refused with it are a rare input class | pending |
| 3 | Skeptic | Is the spec clarified? | Yes, in `sdd/specs/analyzer/RH2005.md`; the spec author joins the run | The class left to manual correction is recorded in the rule's spec (`sdd/policy.md`, *Code-fix coverage*), and RH2005-005 reads as if it decided the directive line in front of the first modifier alone | No demanded output changes | pending |
| 4 | Skeptic | Is the named attribute argument (CS0617) taken in as an adjacent fix? | No, a follow-up issue | Another mechanism with semantic cases of its own, among them derived attributes and excluded code; not a few lines | Nothing changes in this run | – |
| 5 | Spec author | Which excluded `required` counts (replaces decision 2)? | Every one in code that a directive excludes between the first and the last token of the declaration of the containing type that holds the field (that part alone for a `partial` type, the innermost type for a nested one), outside comments and literals. No condition on which `#if` block reaches the field | Decision 2 missed four shapes, and the block rule of `02-spec-author.md` still leaves one whose fix does not compile, a safety-rail defect. This check is on the cause, needs no model of `#if` blocks, and covers all of them | The demanded outputs follow from SHARED-FIX-003. The harmless fields refused with them, a reportable public field in a type that also holds a conditionally `required` member, are a rare input class; the PR names it | pending |

## Follow-up candidates

1. `issue` (damages user code: the fix result does not compile, CS0617) — RH2005 offers the fix for a field that its own attribute class names as an attribute argument. `01-skeptic.md`, *Follow-up candidates* 1.
2. `register` (compiles, alters no user code, no corpus hit) — RH2005's fix on a base record's field lets a derived record's positional parameter of the same name declare a property, which changes its run-time behavior. `01-skeptic.md`, *Follow-up candidates* 2.

## State

- Audited SHA: none
- Open worklist: none
- Last step finished: spec author, first draft `6f409c9`
- Next step: spec author carries out decision 5, then test implementer
