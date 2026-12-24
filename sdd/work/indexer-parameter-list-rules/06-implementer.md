Role: implementer
Commit: a4fb0be
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/ParameterListLayoutPolicy.cs` (new) | The one check for which parameter lists the five rules check: every list in parentheses, and the bracketed list of an indexer without an expression body (decision 6) | SHARED-JOIN-004 |
| `src/Reihitsu.Analyzer/Core/ParameterListParentPolicy.cs` (deleted) | The list of every owner is gone (decision 7); RH5106 needs none, and RH5105 states its one exception, the parenthesized lambda, itself | RH5105-001, RH5106-001 |
| RH5105 to RH5109 analyzers | Register for both list kinds, ask `ParameterListLayoutPolicy`, and read the opening and closing token of either list; the `<summary>` comments of RH5105 and RH5106 quote the new titles | RH5105-001, RH5106-001, RH5107-001, RH5108-001, RH5109-001 |
| RH5105 to RH5109 code fixes, `ConstructPartsCodeFixUtilities` | Take a `BaseParameterListSyntax`; layout and guards are unchanged, and no fix decides whether the list gets one line | SHARED-JOIN-005, RH5105-005 |
| `src/Reihitsu.Core/SyntaxNodeUtilities.cs`, `LineBreakListRewriter` (formatter) | The formatter's private `GetOpenToken` and `GetCloseToken` moved to Core as `GetOpeningToken` and `GetClosingToken`; bodies unchanged. One formatter comment no longer names the deleted class | none (FC-015) |
| `sdd/specs/shared/line-join-rules.md`, `sdd/specs/README.md` | `ParameterListLayoutPolicy` added to the code owners | SHARED-JOIN-004 |

## Policy owners
- Which indexer lists are checked: `rg "ExpressionBody: null" src -g '*.cs'` finds `ParameterListLayoutPolicy` as the only owner (the other hit is about constructors).
- Opening and closing token of either list: `rg "BracketedParameterListSyntax|OpenBracketToken" src -g '*.cs'` finds `SyntaxNodeUtilities`, and two places that read the tokens inside a type switch over several list kinds: `RH5035CommentsMustNotBePlacedInsideParameterListAnalyzer` and `ArgumentAlignmentContributor`. Both left as they are.
- Parts and guard of a parameter list in a fix: `rg "GetParameterParts|MayLayOutParameterList" src` finds `ConstructPartsCodeFixUtilities` as the only owner.

## Production diff size
` 18 files changed, 188 insertions(+), 172 deletions(-)`, resource and README texts of the spec author included. New type: `ParameterListLayoutPolicy`; deleted type: `ParameterListParentPolicy`.

## Deleted special cases
_N/A._

## Tests run
All in Debug.

- Before the change: analyzer, `FullyQualifiedName~IndexerTests` — 281 failed, 13 passed, as the handover says. After: 294 passed.
- Analyzer, RH5105 to RH5109, RH5419, and `ParameterListLayoutCodeFixCostTests` — 1028 passed.
- Analyzer, `Reihitsu.Analyzer.Test.SelfHosting`, `AnalyzerPackageMetadataTests`, `AnalyzerResourcesTests`, `CodeFixResourcesTests` — 22 passed.
- Formatter, `ParameterList`, `ListWrapByElementsTests`, `MemberAccessInsideListElementTests`, `ParameterContinuationLineAlignmentTests`, `LineBreakPhase` — 413 passed.
- Core, `SyntaxNodeUtilities` — 119 passed.
- `scripts/test.sh --project architecture` — 367 passed.
- `scripts/build.sh --configuration Debug` — 0 warnings, 0 errors. No Release build was run.

## Disputed tests or scope
No test is disputed. Scope, for the lead:

- Two new public members in `Reihitsu.Core`, `SyntaxNodeUtilities.GetOpeningToken` and `GetClosingToken`, so the diff touches `Reihitsu.Core` and one formatter file, which the skeptic listed as not involved. The alternative was a second copy of both methods in the analyzer. Formatter behavior is unchanged. They have no direct Core test; the analyzer, code-fix, and formatter tests above run them for both list kinds.
- The register entry `squad/deferred/parameter-list-parent-policy-names-every-owner.md` is fulfilled and left for the lead to delete.

## Architecture findings
_None._

## Follow-up candidates
_None._
