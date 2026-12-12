Role: implementer
Commit: dc5ec82
Verdict: test disputed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. All handed-over tests but one leg of one test pass. The leg that still fails is disputed below: two specs conflict on it.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/EmptyTypeDeclarationSemicolonAnalysisUtilities.cs` | New private `IsGapReadByAnotherBuild` (with `IsGroupReadByAnotherBuild`) is the single reading of the gap. It finds disabled text, an `#elif`/`#else`/`#endif` whose `#if` is in front of the gap or outside the tree, or an `#if` whose `#endif` is not in the gap. The `groupOfOneBranchCounts` flag is the one clause in which the two conditions differ. `HasConditionalBoundaryInFrontOfSemicolon` now calls it with `true` (same results as the old `ContainsUnbalancedConditionalDirectives` reading). The new public `KeepsSemicolonBehindClosingBrace(SyntaxToken)` calls it with `false`. The new public overload `CanConvertSafely(…, bool isRootFollowedByDisabledText)` adds the private `KeepsBracesForAnotherBuild`: a kept semicolon, or disabled text between the brace and the next token that stays (past a removed own semicolon). Where that token lies outside the tree, the flag decides. The 3-arg and 4-arg overloads pass `false`. Unused `using Microsoft.CodeAnalysis.Text` removed | FMT-STRUCT-031, FMT-STRUCT-018, SHARED-EMPTY-004, SHARED-EMPTY-007 |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/DeclarationClosingBraceSemicolonRemovalTransform.cs` | `IsRemovedSemicolon` (behind a closing brace, and not kept) replaces the two `IsSemicolonBehindClosingBrace` calls. Summary and remarks updated | FMT-STRUCT-031 |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/EmptyTypeDeclarationSemicolonTransform.cs` | The conversion is now decided on the declaration as it stands in the visited tree, before `base.Visit*`, through a new `CanConvert` helper. That is where the tokens behind the closing brace are reachable; the node `base.Visit*` returns can be detached. It passes `FormattingContext.IsRootFollowedByDisabledText` | FMT-STRUCT-018, FMT-STRUCT-017 |
| `src/Reihitsu.Formatter/Data/FormattingContext.cs` | New fact `IsRootFollowedByDisabledText` (constructor parameter, property, carried by `WithKeptParts`) | FMT-STRUCT-018 (*Outside the formatted node*) |
| `src/Reihitsu.Formatter/Utilities/ReihitsuFormatterHelpers.cs` | New `ComputeFollowedByDisabledText(root)`: is there disabled text in the leading trivia of the document token behind the root's last token (EOF included)? | FMT-STRUCT-018 |
| `src/Reihitsu.Formatter/ReihitsuFormatter.cs` | `FormatNodeInDocumentAsync` (for its target) and `FormatContext` (for the context of `FormatNodeInDocumentWithContextAsync`) pass the new fact. Remarks and summary updated. `FormatNode` does not pass it (see *Disputed*) | FMT-STRUCT-018 |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Contributors/ContinuationLineContributor.cs` | `IsScopeToken` counts a semicolon behind a closing brace as a scope token, so it is no continuation line. Block indentation places it at the depth of the brace. After the structural phase only kept ones remain | FMT-INDENT-040 |

## Policy owners
- `rg -n "HasConditionalBoundaryInFrontOfSemicolon|KeepsSemicolonBehindClosingBrace|IsGapReadByAnotherBuild|CanConvertSafely\(" src --type cs`:
  - all definitions are in `EmptyTypeDeclarationSemicolonAnalysisUtilities`;
  - the consumers are `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase` (lines 259–260), `EmptyTypeDeclarationSemicolonTransform.CanConvert`, and `DeclarationClosingBraceSemicolonRemovalTransform.IsRemovedSemicolon`.
  - The gap reading of SHARED-EMPTY-007 and FMT-STRUCT-031 now has one owner, `IsGapReadByAnotherBuild`.
- `rg -ln "CloseBraceToken\.TrailingTrivia.*DisabledText|DisabledTextTrivia.*CloseBraceToken" src`: no private copies.
- The kept-semicolon column has no other owner. `rg -n "IsScopeToken" src` finds only `ContinuationLineContributor`.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 7 files changed, 283 insertions(+), 48 deletions(-). This is about 120 lines of code; the rest is XML documentation.

There is no new type. There are three new public or internal members:
- `EmptyTypeDeclarationSemicolonAnalysisUtilities.KeepsSemicolonBehindClosingBrace`;
- the 5-argument `CanConvertSafely` overload (added because `Reihitsu.Core.Test` calls the 4-argument one, which stays);
- `FormattingContext.IsRootFollowedByDisabledText`.

There is also one internal helper, `ReihitsuFormatterHelpers.ComputeFollowedByDisabledText`.

## Deleted special cases
_N/A._ Nothing is declared unsupported (answer 3B).

## Tests run
- `scripts/test.sh --configuration Debug --project formatter --filter "<the 05-test-implementer filter>"` gives `Failed: 1, Passed: 144`. The one failure is the `FormatNode` leg of `EmptyClassTargetKeepsItsBracesWhereDisabledTextBehindItLiesOutsideTheTarget`. Its `FormatNodeInDocumentAsync` leg passes.
- `scripts/test.sh --configuration Debug --project formatter` gives `Failed: 1, Passed: 9257`, and the failure is the same one.
- `scripts/test.sh --configuration Debug --project analyzer` gives `Passed: 15428`, which includes all 19 handed-over analyzer tests.
- `scripts/test.sh --configuration Debug --project core` gives `Passed: 1013`.
- `scripts/test.sh --configuration Debug --project architecture` gives `Passed: 282`.
- `scripts/build.sh --configuration Debug` builds with 0 warnings and 0 errors. `scripts/format.sh` on the 7 files changed nothing.

## Disputed tests or scope
1. **`ReihitsuFormatterNodeClosingBraceSemicolonTests.EmptyClassTargetKeepsItsBracesWhereDisabledTextBehindItLiesOutsideTheTarget`, `FormatNode` leg (line 115).**
   - **What it asserts:** `FormatNode` on the class `C` while `C` is attached to the parsed document `class C<T> where T : class⏎{⏎}⏎#if X⏎;⏎#endif` gives `class C<T>⏎    where T : class⏎{⏎}`, with the braces kept. Actual: `class C<T>⏎    where T : class;`.
   - **What the specs say:** the new FMT-STRUCT-018 bullet *Outside the formatted node* says "at a node-level entry point" without exception, so it reads as covering `FormatNode`. But `sdd/specs/formatter/pipeline.md` line 503 says `FormatNode` MUST NOT read the code behind the node, so an attached node gets the result the same node without a parent gets. FMT-PIPE-024 gives `FormatNode` no fact about what follows it, and says "What follows the root's last token MUST be decided as at the end of a file … the caller of `FormatNode` decides what follows the node". The parentless `C` has nothing behind it, so it is converted.
   - **What I did:** I gave the fact to the two node-in-document entry points only. The maintainer's answer 2A concerns the RH5110 and RH5404 fixes, which reach the formatter through `FormatNodeInDocumentAsync`. I left `FormatNode` under its existing contract.
   - **What it needs:** either the test's `FormatNode` expectation becomes the converted text, with FMT-STRUCT-018's bullet naming the node-in-document entry points, or FMT-PIPE-012/503 and FMT-PIPE-024 get an exception for `FormatNode`. Both are a spec author's and test implementer's change.
2. **FMT-PIPE-024 has no row for the new fact.** FMT-PIPE-024 says the node-level entry points give the phases the facts in its table "and no other". FMT-STRUCT-018's node-level reach cannot be met without a fact about the token behind the root (FMT-PIPE-023 forbids reading it). So the code adds one, `IsRootFollowedByDisabledText`: whether disabled text lies in front of the token behind the root. `FormatNode` gets none; `FormatNodeInDocumentAsync` reads it from the target and `FormatNodeInDocumentWithContextAsync` from the context. The spec author should add the row to FMT-PIPE-024's table, and a sentence to its decision list: the structural phase's empty-type conversion reads it for an empty type at the end of the root.
3. **Scope.** There is a new public overload and a new public method in `Reihitsu.Core` (listed above). The second production path is the node-level fact, which the handovers did not name. Both stay small.

## Architecture findings
_None._ The two directive readings (SHARED-EMPTY-007 and FMT-STRUCT-031) are now one walk with one flag, as decision 10 asked.

## Follow-up candidates
_None_ new. The RH5404-003 wording candidate from 02-spec-author.md stands.
