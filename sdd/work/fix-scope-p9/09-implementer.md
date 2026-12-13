Role: implementer
Commit: 28beaf5
Verdict: tests pass

My prompt named the change it wanted: build FMT-PIPE-038 with RH5110 as its only caller (decisions 17 and 18). It carried no suspected cause and no hoped-for verdict. Escalation 9 did not trigger: there is no new type, and the change adds 69 production lines and removes 15.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/ReihitsuFormatter.cs` | The internal `FormatNodeInDocumentAsync(Document, SyntaxNode, IReadOnlyList<TextSpan>, bool keepsLinesAboveParts, bool keepsLineBreaksInParts, CancellationToken)` gained `keepsLineBreaksInParts`, with the position and name that `08-test-implementer.md` asked for. The private `FormatAroundPartsAsync` passes it to `KeptParts.Mark`. The public parts overload passes `false`. | FMT-PIPE-038 |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptParts.cs` | New `_keepsLineBreaks` field, set by `Mark`. `KeepAfterLineBreakRewriter` skips `MarkJoinedGaps` when the field is set, so no gap is joined and no part fails for a move: every gap is put back as written. New `KeepsLineBreaksIn(node)`: true when the flag is set and the node's first and last tokens are part tokens. It reads token annotations, so it also works on a detached node. | FMT-PIPE-038 (*No join*, *No other mode for a move*) |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakListRewriter.cs` | `IsMultiLineAfterChainLayout` reads an element as written where `KeepsLineBreaksIn(element)` holds. Before, it predicted the chain layout's join (FMT-BREAK-020), and inside a part whose every line break stays that join never happens. Without this guard, `ParameterListDecidesItsShapeOnAPartThatKeepsItsLineBreak` failed: `int a = K⏎.V` was judged to be on one line. | FMT-PIPE-038 (*The rest of the mode*: shape decided on the part as written) |
| `src/Reihitsu.Analyzer.CodeFixes/Core/ConstructPartsCodeFixUtilities.cs` | New `FormatAroundPartsAsync` overload with `keepsLineBreaksInParts`. The existing overload delegates to it with `false`, so the ~20 SHARED-FIX-013 callers are unchanged. One `cref` now names its overload explicitly, which clears CS0419. | FMT-PIPE-038, SHARED-FIX-013 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider.cs` | Both calls pass `keepsLineBreaksInParts: true`. The summary of `ApplyCodeFixAsync` now says so. | RH5110-003 |

FC-031: I re-read the summaries of `FormatNodeInDocumentAsync` (internal overload), `FormatAroundPartsAsync` (formatter, private), `Mark`, `KeepAfterLineBreakRewriter`, `IsMultiLineAfterChainLayout`, both `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` overloads, and RH5110's `ApplyCodeFixAsync`. Each now describes the new parameter or branch.

Decision 18 needed no production change. The fix on f09e99b already withheld for a refused shape anywhere in the declaration: the provider's `FindUnsupportedSyntax(declaration)` check and the precheck refusal over the whole target. The four reverted tests passed before this pass and still pass.

## Policy owners
- Join classification inside parts: `rg -n "MarkJoinedGaps|KeepAfterLineBreakRewriter" src --glob '*.cs'` finds one owner, `KeptParts`, and one caller, `SingleLineInterpolationUtilities.RunKeepingSingleLineInterpolations`. The new flag sits inside that owner.
- Predictions of a later join in the line-break phase: `rg -n "new ChainLineBreakRewriter|AfterThisPass|AfterChainLayout" src/Reihitsu.Formatter --glob '*.cs'` finds only `LineBreakListRewriter.SpansLinesAfterThisPass` → `IsMultiLineAfterChainLayout`, the one place that predicts a join. It is now gated. No other rewriter predicts a join.
- Kept-part predicates: `rg -n "KeepsLineBreaksIn|_keepsLineBreaks" src --glob '*.cs'` finds `KeptParts` (owner) and `LineBreakListRewriter` (the one reader).

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src`: 13 files changed, 301 insertions(+), 67 deletions(-).
- This pass (`HEAD~1..HEAD`): 5 files changed, 69 insertions(+), 15 deletions(-), most of them XML documentation.
- No new type. New members: the `keepsLineBreaksInParts` parameter, `KeptParts._keepsLineBreaks` and `KeptParts.KeepsLineBreaksIn` (public in an internal class), and one `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` overload (public in an internal class).

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~ReihitsuFormatterLayoutOnlyMode"`: the first run failed 1 of 11 (`ParameterListDecidesItsShapeOnAPartThatKeepsItsLineBreak`, the chain-join prediction above). After the guard, `Passed: 11`.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraints|FullyQualifiedName~RH5403StatementMustNotBeOnSingleLine|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLine|FullyQualifiedName~RH5417FunctionAndAccessorBodyBraces"`: `Failed: 0, Passed: 928, Total: 928`.
- Whole projects (Debug):
  - formatter: `Passed: 9604`
  - core: `Passed: 1007`
  - architecture: `Passed: 302`
  - analyzer: `Failed: 0, Passed: 16462, Total: 16462`
- `scripts/format.sh` changed none of the 5 files. The Debug build has 0 warnings and 0 errors.

## Disputed tests or scope
_None._ One scope note: the `LineBreakListRewriter` guard is a second production path, beyond the flag that decision 17 estimated. FMT-PIPE-038 (*The rest of the mode*) requires it, and a formatter test pins it. It is a cheap syntactic check (two token annotations).

## Architecture findings
_None._ The chain-join prediction in `LineBreakListRewriter` already existed and is specified (FMT-BREAK-061/063). I only gated it for the variant.

## Follow-up candidates
_None._
