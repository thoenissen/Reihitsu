Role: spec author
Commit: bf59493
Verdict: spec written

Repair round 1, finding 1 of `08-spec-checker.md` (check 4, code owners of `sdd/specs/shared/ordering-accessibility.md`). My prompt carried no intended fix, cause, or verdict beyond pointing at the finding; the finding's suggestion (name `OrderingDeclarationUtilities`) was not taken, see Internal choices.

## Changed requirements
None. Header of `sdd/specs/shared/ordering-accessibility.md` and its row in `sdd/specs/README.md`: Code owners `—` -> `OrderingAccessibilityGroup`.

## Examples for the tests
None (no requirement changed).

## Examples checked
No example changed. `scripts/test.sh --project architecture`: Passed 281, Failed 0.

## Output questions
_None._

## Internal choices
- Code owner of SHARED-ORDACC is `OrderingAccessibilityGroup` (Reihitsu.Core), the enumeration whose members are the groups the spec defines (including `None` for the declarations in no group, SHARED-ORDACC-003/005/006, and `ExplicitInterfaceImplementation`, SHARED-ORDACC-004); it is used only by the four rules' analyzers and code fixes and was owned by no spec. `OrderingDeclarationUtilities` is not named: `sdd/README.md` allows a type to own at most one spec, and it is already a code owner of `shared/ordering-move-safety.md` (SHARED-ORDER); naming it twice would break that rule and the spec-structure test. Alternative, for the lead to decide: move `GetOrderingAccessibilityGroup` and `TryGetStaticOrderingAccessibilityGroup` out of `OrderingDeclarationUtilities` into a type of their own and name that type as the owner as well — a code change (implementer), not needed for the spec to be consistent; I recommend against it in this round.

## Follow-up candidates
_None._
