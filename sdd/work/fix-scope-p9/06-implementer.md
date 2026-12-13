Role: implementer
Commit: f09e99b
Verdict: blocked

My prompt carried no intended fix, suspected cause, or hoped-for verdict to ignore. It did name the issue, the handovers, and escalation 9, which I applied.

Summary: RH5403, RH5404, and RH5417 are built. Their tests pass, except two existing tests that I dispute below. RH5110 is built on the layout-only mode, and 253 of its 264 test rows pass. The remaining 11 rows (7 tests) need two capabilities that FMT-PIPE-035 and the precheck do not have. Building them would change formatter requirements, although the change doc says these do not change, and one of them needs a non-destructiveness argument I cannot make with a cheap check. Following escalation 9 and *Special cases do not grow the source*, I did not build them. See *Disputed tests or scope*.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Core/ConstructPartsCodeFixUtilities.cs` | New `GetTokenRunPart(construct, behind, inFrontOf)`: returns the span of the construct's token run between two own tokens. It returns no span when no token lies between them. | SHARED-FIX-013, RH5403-003, RH5404-003, RH5417-003, RH5110-003 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5403StatementMustNotBeOnSingleLineCodeFixProvider.cs` | `GetParts` adds three parts: the header in front of the first own block, the code between two own blocks, and the code behind the last one. `GetOwnBlocks` drops the `catch`, `finally`, and switch-section cases. No caller reaches them (decision 10, SHARED-BLOCK-001), and RH5403-003 no longer names them. | RH5403-003 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5404ElementMustNotBeOnSingleLineCodeFixProvider.cs` | `GetParts` adds the header (first token through the token in front of `{`). | RH5404-003 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5417FunctionAndAccessorBodyBracesMustNotShareLineCodeFixProvider.cs` | `GetParts` adds the signature in front of the body or accessor-list `{`. It also adds, for each accessor, its code in front of its body `{`, or the whole accessor where it has no block body. | RH5417-003 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider.cs` | The fix now uses the layout-only mode, with the declaration as target and two parts: the code in front of the first `where`, and the code behind the last clause. It passes `keepsLinesAboveParts: false`, so the gap in front of the tail stays the formatter's (RH5110-003). The fix is withheld where the body's `{` follows the last clause on its line (`HasOpeningBraceOnLastClauseLine`). The RH5110-005 withholding is deleted (`HasMeaningfulTriviaInFrontOfSemicolon` call and comment). | RH5110-003, RH5110-005 retired |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptParts.cs` | New `IsKeptToken(token)` and `IsInKeptNode(node)`. | FMT-PIPE-035 (class T) |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/ControlFlowBraceTransform.cs` | An `if` or `else` body inside a kept node gets no braces. | FMT-PIPE-035, RH5403-003 (§13) |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Utilities/AttributeListShapeUtilities.cs` | A kept attribute list is not split, and a mergeable group that holds a kept list is not merged. This is the one owner of split and merge, so the structural transforms and the line-break phase's accessor lists are covered at once. | FMT-PIPE-035, RH5404/5417/5110-003 (§14) |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Utilities/ExpressionBodiedTransformUtilities.cs` | `RequiresExpressionBodyPreservation` is true for a kept expression body. All six expression-bodied transforms consult it. | FMT-PIPE-035, RH5110-003 (§2) |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/EmptyTypeDeclarationSemicolonTransform.cs` | An empty type whose `{` is a kept token keeps its braces. | FMT-PIPE-035, RH5110-003 (§4) |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/DeclarationClosingBraceSemicolonRemovalTransform.cs` | A kept `;` behind a closing brace is not removed. | FMT-PIPE-035, RH5110-003 (§4, §5) |

FC-031: I re-read the summaries of every changed method and of the RH5110 registration loop, and rewrote them for the new code.

## Policy owners
- Kept-part checks: `rg -n "IsKeptNode|IsInKeptNode|IsKeptToken" src --glob '*.cs'` finds `KeptParts` (owner, three predicates), `KeptPartSkippingRewriter`, `FieldDeclarationSplitTransform`, `AttributeListSplitTransform`, `AttributeListMergeTransform`, `AttributeListShapeUtilities`, `ExpressionBodiedTransformUtilities`, `ControlFlowBraceTransform`, `EmptyTypeDeclarationSemicolonTransform`, and `DeclarationClosingBraceSemicolonRemovalTransform`. No private copy exists: every guard calls `KeptParts`.
- Attribute-list split and merge: `rg -n "SplitAttributeLists|MergeAttributeLists\(" src` finds only `AttributeListShapeUtilities` as owner. The callers are the two structural transforms and `AttributeTargetFormattingRewriter`.
- Expression-body preservation: `rg -n "RequiresExpressionBodyPreservation\(" src` finds the owner `ExpressionBodiedTransformUtilities` and six transforms.
- Construct parts: `rg -n "FormatAroundPartsAsync|HoldsTabInFrontOfALineOfAPart" src` finds the owner `ConstructPartsCodeFixUtilities` and the fixes that use it. The new `GetTokenRunPart` sits next to `GetStatementParts` there.
- `EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulTriviaInFrontOfSemicolon` still has a caller: the RH5404 provider (line 101). Decision 6, the cleaner's dead-code check, finds the utility still in use.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 11 files changed, 235 insertions(+), 55 deletions(-). No new type. The new members are `ConstructPartsCodeFixUtilities.GetTokenRunPart` (public in an internal class), `KeptParts.IsKeptToken` and `KeptParts.IsInKeptNode` (public in an internal class), and private helpers in the RH5110 provider.

## Deleted special cases
_N/A._ (The run declares no shape unsupported. The retired RH5110-005 withholding is deleted as part of RH5110-003, listed under *Changes*.)

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraints|FullyQualifiedName~RH5403StatementMustNotBeOnSingleLine|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLine|FullyQualifiedName~RH5417FunctionAndAccessorBodyBraces"`: before, 131 failed and 781 passed. Now `Failed: 15, Passed: 897, Total: 912`.
- `scripts/test.sh --configuration Debug --project analyzer` (whole project): `Failed: 15, Passed: 16431, Total: 16446`. The 15 failures are the ones listed below, and there are no others.
- `scripts/test.sh --configuration Debug --project formatter`: `Passed: 9597`.
- `scripts/test.sh --configuration Debug --project core`: `Passed: 1007`.
- `scripts/test.sh --configuration Debug --project architecture`: `Passed: 302`.
- `scripts/format.sh` was run over the 11 changed files, and two were reformatted. The Debug build is warning-free after it.

## Disputed tests or scope

### 1. RH5110: two capabilities the layout-only mode lacks (11 rows, 7 tests). Blocked, escalation 9 / spec gap
RH5110 is built as the change doc implies: the declaration is the target, and the code in front of the first clause and behind the last clause are the parts. The class-T guards above make the expression body, the empty type, the semicolon behind the brace, and the attribute lists stay. The tail's gap is the formatter's (decisions 7 and 8). Two classes of the accepted RH5110-003 still fail. The cause is the formatter's contract, not the fix:

- **(a) Joins inside the kept parts.** RH5110-003 says the code in front of the first clause "keeps its code and its lines, also where formatting the document would … join a line break inside it". It also says the body's later lines keep their offset. FMT-PIPE-035 joins every joinable line break inside every part. RH5403-003, RH5404-003, and RH5417-003 accept those joins ("apart from the line breaks formatting would join inside it"); RH5110-003 does not. Failing:
  - `RH5110…AnalyzerTests.VerifyFixKeepsTheLineBreakBehindAnAttributeListInTheParameterList` (LF, CRLF): the result is `void P<T>([A] int a, T b)`.
  - `…VerifyFixKeepsTheWrappedParameterListOfAnIndexerOfTheType` (LF, CRLF): the result is `int this[int a, int b] => a;`.
  - `…VerifyFixesOfTwoTypesKeepTheWrappedParameterListsOfTheirIndexers`.
- **(b) The precheck refuses the whole target.** RH5110-003 and decision 4 say that a shape the formatter refuses in the kept code does not withhold the fix. The pipeline's precheck (FMT-UNSUP-001/002) refuses the whole layout-only target, its parts included. So the entry point returns the document unchanged, and the provider's own `FindUnsupportedSyntax(declaration)` check still withholds. Failing:
  - `…AnalyzerTests.VerifyFixIsOfferedForACommentBetweenTheReturnTypeAndTheName` (LF, CRLF).
  - `…FixIsOfferedWhenTheConstrainedDeclarationHoldsACommentTheFormatterRefuses`.
  - `…FixIsOfferedWhenTheConstrainedTypeHoldsACombinedFieldWithADirectiveInside`.
  - `…CodeAroundTheClausesTests.VerifySpecificationExampleOfShapesTheFormatterRefusesInTheKeptCodeIsFixed` (LF, CRLF).

What each would need. I built neither, because each changes a formatter requirement the change doc says does not change:
- (a) A variant of the layout-only mode in which the parts keep every line break, with no join inside a part. Mechanically it is small: a flag on the internal `FormatNodeInDocumentAsync(…, parts, keepsLinesAboveParts, …)`, carried in `FormattingContext`, with `KeptParts.KeepAfterLineBreakRewriter` skipping `MarkJoinedGaps`. I estimate 30–40 lines. But it is a new FMT-PIPE-035 behavior that needs a requirement, examples, and formatter tests from the spec author and the test implementer.
- (b) A precheck that refuses only shapes outside the parts. The phases would then run on refused shapes inside parts. A kept part's gaps are put back, but a phase that moves such trivia out of the part, onto a token of the target, would leave it duplicated. Showing that no phase does this is beyond a cheap check (*Special cases do not grow the source*). A refusal-by-cause alternative is to keep withholding for a refused shape anywhere in the declaration, which is `main`'s behavior and the alternative the change doc rejected in *RH5110 is withheld only for a shape the formatter refuses in what it lays out*.

Options for the lead:
- (A) Amend the formatter spec to add (a), and decide (b) separately.
- (B) Narrow RH5110-003 to the other three rules' rule. Joins inside the header and the body are made, as in RH5403, RH5404, and RH5417 ("a line break that formatting would join inside a header is still joined"). Decision 4 is reverted to withholding for a refused shape anywhere in the declaration. The 7 tests' expectations would then return to `main`'s values. This is a visible output change for the maintainer only where it departs from decisions already taken: decision 4, and the three "keeps its lines" tests.
- (C) A mix: (B) for (b), and (A) for (a).

The rest of RH5110 is built and passes, so whichever option is chosen, the fix needs no further structural change beyond (a) or (b).

### 2. Two existing tests pin the lines above a construct token that is now a part
- `RH5403StatementMustNotBeOnSingleLineLinesAboveStatementsTests.FixLaysOutACommentAboveTheElseAndMovesACommentAboveAStatementOfTheElseBlockWithTheStatement` (LF, CRLF).
- `RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests.FixLaysOutACommentAboveTheSetAccessorAndMovesACommentAboveItsStatementWithTheStatement` (LF, CRLF).

Both tests assert that a comment line above `else` or above `set` is laid out to the construct's column, here column 8. Their summaries give the reason: it stands "in front of a token of the construct the fix lays out". Under the new RH5403-003 and RH5417-003, `else` and the accessor's `set` belong to parts. SHARED-FIX-013 says the lines above each part stay with it (FMT-PIPE-037), unless the rule's spec says the formatter lays them out, and neither spec says so. The built fix keeps `// c` in its column 12. The blank line in front of it is still inserted, because that gap is the phases'.

The tests and SHARED-FIX-013 disagree, and the test implementer's `Not covered` entry did not notice the RH5403 test already pins this value. I did not add a per-part flag to make the tests pass, because that would go against SHARED-FIX-013 as written. The test implementer should rewrite both expectations, or the spec author should state an exception in RH5403-003 and RH5417-003. Rare shape: a comment between `}` and `else`, or between two accessors, indented away from them. No corpus hit named; no damage either way.

### 3. Scope notes (no dispute)
- `RH5403…GetOwnBlocks` no longer lists `catch`, `finally`, or switch-section blocks. This applies decision 10 and the amended RH5403-003. No caller reaches those blocks, so no output changes.
- RH5110 passes `keepsLinesAboveParts: false`. The comment lines between the last clause and the body, semicolon, or arrow belong to the gap RH5110-003 gives the formatter. Passing `true` failed `VerifyFixIsOfferedForAClassWithoutBracesWithACommentInFrontOfItsSemicolon`, which keeps a column-0 comment in column 0 where the test expects column 4.

## Decision 16 measurements (built change f09e99b, `scripts/apply-fix.sh`, LF and CRLF identical, each converged in 1 iteration)
- **RH5110, `=>` on a later line behind the last clause:** `int M<T>() where T : class⏎        => 1+2;` becomes `int M<T>()⏎        where T : class⏎        => 1+2;`. The arrow keeps its line and stays in column 8, and the body is not converted.
- **RH5403, comment line above the `else` part:** `if (b) { x++; }⏎            // c⏎        else⏎        {…}` becomes `if (b)⏎        {⏎            x++;⏎        }⏎⏎            // c⏎        else …`. The comment keeps column 12 and a blank line is inserted above it. See dispute 2: an existing test pins column 8.
- **RH5404, a record parameter list that spans lines:** `record  R(int  A,⏎          int B) { public int C => A; }` becomes `record  R(int  A,⏎          int B)⏎{⏎    public int C => A;⏎}`. The header keeps its spacing and its second line's column.
- **RH5404, a comment in front of the brace of an empty type:** `[Obsolete]  public  class B /* c */ { }` becomes `[Obsolete]  public  class B /* c */⏎{⏎}`. The braces are kept on two lines and the type is not converted to `;`; RH5404 does not report it again.
- **Documentation-comment ownership, RH5417 and RH5110 headers** (`[Obsolete]⏎    /// <summary>x</summary>⏎    public  … M…()`, apply-fix's default parse options): the `///` line stays between the attribute list and the modifiers, in its column, and the header keeps its spacing. The RH5417 result is `public  int  M()⏎    {⏎        return 1;⏎    }`; the RH5110 result is `public  void M<T>()⏎        where T : class⏎    {⏎    }`. I did not measure with documentation mode `None`.

## Architecture findings
_None._ The class-T defect was the run's own mechanism, as decision 9 states. Every guard goes through the `KeptParts` predicates, and attribute lists go through their one owner, `AttributeListShapeUtilities`.

## Follow-up candidates
_None._
