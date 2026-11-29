Role: implementer
Commit: 7c4e5ec
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside. No test file was touched.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Design/RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer.cs` | `OnPropertySymbol` keeps the private, no explicit implementation, and backing-field (`IsAutoProperty`) checks, requires exactly one declaring syntax reference, and replaces the `GetAttributes().IsEmpty` check with the new syntactic `AddsNoLogic(PropertyDeclarationSyntax)`: no attribute list on the property or any accessor, no `partial` modifier, a property expression body that is `SyntaxKind.FieldExpression`, and every accessor passing `AccessorAddsNoLogic` (no body; `get => field;` / `{ return field; }`; `set`/`init` `=> field = value;` / `{ field = value; }`, checked by `IsFieldAssignedValue`: a `SimpleAssignmentExpression` with a `FieldExpression` left and an `IdentifierName` right whose token text is exactly `value`, so `@value` fails) | RH2001-001, RH2001-002, RH2001-013 |

The code fix is unchanged: `IsSupportedPropertyShape` already withholds the fix for any accessor body or expression body (RH2001-014), and the properties it now no longer sees (attributed, partial) were already rejected there or are no longer reported.

The check is syntax only, so a conditional attribute list or accessor body is judged in the build that compiles it (SHARED-DIAG-008); comments, `#pragma`, and disabled text are trivia and are not logic.

## Policy owners
- `rg -n "SyntaxKind.FieldExpression|FieldExpressionSyntax" src` — no owner before this change; only the new RH2001 helpers.
- `rg -n "IsAutoProperty" src` — `PropertySymbolExtensions.IsAutoProperty` (the backing-field check, reused) and `SyntaxNodeUtilities.IsAutoPropertyAccessorList` in `Reihitsu.Core` (accessor-list shape for layout: RH5408 and `AttributeTargetUtilities`; it accepts only bodiless accessors and does not judge `field` forms, so it is not a copy of this decision).
- `rg -n "PartialKeyword" src` — per-rule modifier checks (RH2004, RH7104, region bases, Core ordering); none is a shared "is partial property" policy.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 97 insertions(+), 2 deletions(-). No new type or public member; three new private static methods.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Design.RH2001"` before the change: `Failed: 27, Passed: 363, Total: 390` (as the test implementer stated); after: `Passed! - Failed: 0, Passed: 390, Total: 390`.
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed! - Failed: 0, Passed: 12809, Total: 12809`.
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 281, Total: 281`.
- `scripts/format.sh` over the changed file: `Formatted 0 of 1 file(s)`.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
