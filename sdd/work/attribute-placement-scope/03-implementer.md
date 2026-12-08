Role: implementer
Commit: fef6735a
Verdict: tests pass

My prompt carried no intended fix, no suspected cause, and no hoped-for verdict. I worked from the handovers and the lead's decisions 1–3.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` | New public `TryGetEnclosingBraces(SyntaxNode node, int position, out SyntaxToken openBrace, out SyntaxToken closeBrace)`. It is now the only list of the brace-scope kinds and their brace tokens: block, `TypeDeclarationSyntax`, block-scoped namespace, enum, switch statement, accessor list, initializer, and anonymous object. It returns true when the node is such a scope, has braces (kind not `None`, so a type declared with a semicolon is excluded), and the position lies after the opening brace and before the closing brace. A missing brace counts at the position the parser gave it. `IsIndentingAncestor` keeps its switch-section arm and otherwise reads `TryGetEnclosingBraces` and requires both braces present. The private `IsBetweenBraces` is deleted, because its check now lives in the new method. The summary is updated. | SHARED-ATTR-008 (count unchanged), decision 1 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributePlacementCodeFixProviderBase.cs` | `GetScopeBraces` (the private kind list) is deleted. `HasUnusableEnclosingScope` walks the ancestors and asks `TryGetEnclosingBraces` with `attributeList.SpanStart`. A missing brace on an enclosing scope withholds the fix. The first enclosing scope outside an anchor scope is checked for its column, as before. The list's own declaration does not enclose the list, because its braces follow it, so a missing brace there withholds nothing (cell 6). The stale "mirror / checks parity explicitly" summary is rewritten. | SHARED-ATTR-012, SHARED-ATTR-021, RH5505/5507/5509/5521-003; decisions 2 and 3 |

Behavior is unchanged except for cell 6:
- The column arm's former condition `Open.SpanStart < attributeList.SpanStart` is the new enclosing test, because a descendant always precedes its scope's closing brace.
- The semicolon skip is the `None`-kind check.

## Policy owners
- `rg -n "OpenBraceToken, \w+\.CloseBraceToken\)" src --glob '*.cs'` finds the switch in `SyntaxIndentationUtilities.TryGetEnclosingBraces`, plus unrelated single-kind uses (`PatternLineStartUtilities`, `BinaryOperatorLineBreakRewriter`, RH2111, `LineCountAnalyzerBase`), which pick no scope list.
- `rg -n "ComputeBaseIndentLevel\(|TryGetEnclosingBraces|IsIndentingAncestor\(" src --glob '*.cs'` finds the owner in Core and its only consumer, the fix base (`ComputeBaseIndentLevel`, `IsOffItsDepthColumn`, `HasUnusableEnclosingScope`).
- `GetIndentingScopeRange` (behind `IsIndentingScope` and `GetChildIndentLevel`) also has a brace switch. I kept it separate on purpose: it answers the layout model's question. It returns no range for a missing brace, excludes initializers and anonymous objects, includes switch sections, and uses `BaseTypeDeclarationSyntax`. The skeptic (*Surfaces*) states it must stay.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 59 insertions(+), 92 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~MissingItsClosingBrace|FullyQualifiedName~MissingItsOpeningBrace|FullyQualifiedName~ASemicolonRecordWhenTheEnclosingBraceIsOffItsDepthColumn|FullyQualifiedName~FixIndentsAMethodOfAnExtensionBlockAtTheBlocksDepth|FullyQualifiedName~TargetAttributePlacementCodeFixProviderBaseCostTests"`
  - Before the change: `Failed! - Failed: 14, Passed: 29, Total: 43`. These are exactly the cell-6 runs, as handed over.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5505ClassAttributesMustFollow|…|FullyQualifiedName~TargetAttributePlacementCodeFixProviderBaseCostTests"` (the second command of `02-test-implementer.md`)
  - After the change: `Passed! - Failed: 0, Passed: 175, Total: 175`.
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed! - Failed: 0, Passed: 14010`.
- `scripts/test.sh --configuration Debug --project core`: `Passed! - Failed: 0, Passed: 1003`.
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 282`.
- `scripts/build.sh --configuration Debug`: 0 errors.
- `scripts/format.sh` on both files: formatted 0 of 2.

## Disputed tests or scope
- **New public member in `Reihitsu.Core`:** `SyntaxIndentationUtilities.TryGetEnclosingBraces`. This is what decision 1 calls for, because the fix base lives in another assembly and needs the brace tokens. Its only consumer outside Core is the fix base. It has no direct Core unit test. The analyzer tests above cover it through both callers: cell 5, cell 6, the semicolon cells, and the depth-count cells. Whether to add a Core test is the lead's call under coverage-first.

## Architecture findings
_None._ This change resolves the finding the issue names (FC-015).

## Follow-up candidates
_None._
