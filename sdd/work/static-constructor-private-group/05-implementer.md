Role: implementer
Commit: 1b524c4
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/DocumentationAnalysisUtilities.cs` | `IsPurePrivateDeclaration` returns `true` for a constructor declaration with the `static` modifier before it reads the access modifiers; summary and return text describe the group | SHARED-DOC-002, RH8017-001, RH8018-001 |
| `src/Reihitsu.Analyzer/Enumerations/DocumentationAccessibilityGroup.cs` | Summaries of `Private` and `NonPrivate` describe the groups (*Decisions taken*, row 5) | none, comments only |

## Policy owners
`rg -n "IsPurePrivateDeclaration|GetDefaultAccessibility" src` and `rg -n "StaticKeyword" src`:

- Documentation group: `DocumentationAnalysisUtilities.IsPurePrivateDeclaration` alone, reached only through `MatchesAccessibilityGroup`. Extended in place.
- Default accessibility: `DeclarationModifierUtilities.GetDefaultAccessibility`, unchanged, because the ordering rules, the naming classification, and the RH2004 fix share it.
- Static constructor in the ordering rules and RH2004: `OrderingDeclarationUtilities` and `RH2004AccessModifierMustBeDeclaredAnalyzer` make their own decisions, unchanged (SHARED-ORDACC-003).

## Production diff size
 2 files changed, 13 insertions(+), 4 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
Debug. Before the change, the RH8017 and RH8018 classes: 19 passed, 5 failed, as handed over.

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8017NonPrivate|FullyQualifiedName~RH8018Private|FullyQualifiedName~RH8020NonPrivate|FullyQualifiedName~PartialMember|FullyQualifiedName~RuleDocumentation"` — 387 passed, 0 failed
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"` — 16 passed, 0 failed
- `scripts/test.sh --project architecture` — 367 passed, 0 failed

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
