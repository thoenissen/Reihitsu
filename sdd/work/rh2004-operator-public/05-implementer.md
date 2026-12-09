Role: implementer
Commit: 218cc7f
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The change follows RH2004-007, the maintainer's answers 1A to 4A in `00-lead.md`, and the tests of `04-test-implementer.md`.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Design/RH2004AccessModifierMustBeDeclaredCodeFixProvider.cs` | `CreateUpdatedDeclaration` chooses `public` when the declaration is an `OperatorDeclarationSyntax` or `ConversionOperatorDeclarationSyntax`, before the existing container switch (RH2004-006 defaults, unchanged for every other declaration). It is a syntax-kind check, so the container (namespace, file level, extension block, union, ...) does not matter for operators. The XML summary now describes both branches (FC-031). The modifier is still placed by the unchanged shared `DeclarationModifierUtilities.AddAccessibilityModifier`. No separate placement path was added, so the test implementer's placement proof still holds. | RH2004-006, RH2004-007 |

## Policy owners
- `rg -n "AddAccessibilityModifier\(" src`: `DeclarationModifierUtilities.AddAccessibilityModifier` (the one owner of placement). Callers: RH2004 fix, RH2005 fix (always `private`, fields only, not affected).
- `rg -n "DefaultAccessibility|GetDefaultAccess" src`: no hits. `rg -n "OperatorDeclarationSyntax or ConversionOperatorDeclarationSyntax|PublicKeyword" src`: the RH2004 fix's container switch is the only place that chooses a declaration's default accessibility keyword. `DeclarationModifierUtilities.GetAccessibilityModifierKinds` maps a known `Accessibility` to keywords and does not choose a default, so it is not a copy of this policy. No private copy found.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 13 insertions(+), 9 deletions(-). No new type, member, or dependency.

## Deleted special cases
_N/A._

## Tests run
- Before the change (stash, Debug): `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Design.RH2004AccessModifierMustBeDeclaredAnalyzerTests"` -> `Failed! - Failed: 22, Passed: 60, Total: 82`, as the handover states.
- After: same command -> `Passed! - Failed: 0, Passed: 82, Total: 82`.
- `scripts/test.sh --configuration Debug --project analyzer` -> `Passed! - Failed: 0, Passed: 14365, Total: 14365`.
- `scripts/test.sh --configuration Debug --project architecture` -> `Passed! - Failed: 0, Passed: 282, Total: 282`.
- `scripts/format.sh` over the changed file: 0 of 1 file(s) changed.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
