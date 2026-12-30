Role: implementer
Commit: 2f58e15ff18569ed23e41171d2cbd878020e903f
Verdict: tests pass

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/BlankLines/Rewriter/BlankLineMemberSpacingRewriter.cs` | `AreOfOneFieldGroup` also compares the accessibility of both declarations, through `OrderingDeclarationUtilities.GetOrderingAccessibilityGroup`; its summary says so | FMT-BLANK-022 |

The summaries of `ApplyFieldGroupSpacing`, `SeparateFromPreviousMember`, the class, and `BlankLinePhase` speak of "one field group" only and still hold.

## Policy owners

`rg -n "GetOrderingAccessibilityGroup|GetDefaultAccessibility|AreOfOneFieldGroup" src`

- Accessibility a member counts with (SHARED-ORDACC-001, SHARED-ORDACC-002): `OrderingDeclarationUtilities.GetOrderingAccessibilityGroup` in `Reihitsu.Core`, reused unchanged. It takes the default from `DeclarationModifierUtilities.GetDefaultAccessibility`.
- Which fields form one group (FMT-BLANK-022): `BlankLineMemberSpacingRewriter.AreOfOneFieldGroup`, the only owner; its one caller is `SeparateFromPreviousMember`.

## Production diff size

1 file changed, 4 insertions(+), 2 deletions(-). No new type, member, or dependency.

## Deleted special cases

_N/A._

## Tests run

All in Debug, on the committed production code.

- Before the change, the handed-over formatter filter: 17 failed, 172 passed, as the handover says. The analyzer and Playground filters were not run on the unchanged code.
- `scripts/test.sh --project formatter`, the handed-over filter plus `Regression.BlankLines` and `Unit.BlankLines`: 905 passed, 0 failed.
- `scripts/test.sh --project analyzer`, RH5404 and RH7101 test classes: 290 passed, 0 failed.
- `scripts/test.sh --project playground`, `ComplexityTotalTests` and `ComplexityKeyboardTests`: 30 passed, 0 failed.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._
