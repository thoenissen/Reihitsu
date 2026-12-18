Role: implementer
Commit: 1964958
Verdict: #1549: tests pass; #2237: test disputed (2 rows; every other handed-over test passes)

My prompt named the issues, the slug, the handovers, and the timing-log prefix. It carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md`, `03-skeptic.md`, `04-spec-author.md`, `05-test-implementer.md`, the change doc `sdd/changes/2026-12/attribute-list-line-breaks.md`, and `git diff origin/main...HEAD -- sdd/specs`. I followed the skeptic's FC-015 internal choice: one owner for "a lambda's own list" in `Reihitsu.Core`, read by the formatter and the analyzer base, so no per-rule overrides. Nothing from memory was used.

## thoenissen/Reihitsu#1549

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs` | New `IsJoinedAttributeListGap`: joins the gaps behind an attribute list's `[`, between the target name and `:`, behind the specifier's `:`, and in front of `]`, unless a comment, directive, or disabled text lies in the gap (`LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`). `SelectJoinableGaps` selects them next to the `GetGap` gaps. The join runs before the list, property-layout, and accessor-list rewriters, so a joined line break does not count for them (FMT-BREAK-062, FMT-BREAK-024) without a prediction. These gaps are not added to `JoinedGapUtilities.GetGap`, so the precheck refuses no trivia there. Class summary and remarks updated | FMT-BREAK-068, FMT-BREAK-001, FMT-BREAK-024, FMT-BREAK-062, FMT-STRUCT-028 |

### Policy owners
- The join's gaps: `rg -n "AttributeTargetSpecifierSyntax" src/Reihitsu.Formatter` finds `ContinuationJoinRewriter` (the join) and `AttributeTargetColonSpacingRule` (the space behind the colon, FMT-SPACE; not a join). No other line-break rewriter joins these gaps; on `main` they were kept everywhere.
- The join refusal for trivia: the shared `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`, the one `ContinuationJoinRewriter` already uses for a statement's `;`.

### Deleted special cases
_N/A._

### Tests run
See *Whole run*. All #1549 tests pass: `AttributeListBracketJoinTests` (all rows), the changed `ParameterAttributeJoinInsideListTests`, `AttributeListStructuralFinalOutputTests`, and `RH6014…FormatterTests.VerifyContinuationLineClosingAttributeBracketIsJoinedAndStaysAnalyzerClean`.

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2237

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/AttributeTargetUtilities.cs` | New public `IsLambdaAttributeList(AttributeListSyntax)`: `Parent is LambdaExpressionSyntax`. This is the one statement of "a lambda's own list" | FMT-BREAK-027, FMT-STRUCT-029, SHARED-ATTR-027 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/AttributeTargetFormattingShared.cs` | `UsesParameterLayout` returns true for a lambda's own list, whatever its specifier. Both placement (single line, `CollapseTokenToSameLine`, which refuses across a comment) and shape (merged, never split) read it, in the structural transforms and in the line-break phase. The merge groups by `HaveSameTarget`: no specifier and `method:` both resolve to Method on a lambda, `return:` to ReturnValue, and `type:` and unknown specifiers are not merged. Summary updated | FMT-BREAK-027, FMT-STRUCT-028, FMT-STRUCT-029 |
| `src/Reihitsu.Analyzer/Base/AttributeTargetRuleAnalyzerBase.cs` | `IsAttributeListInScope` excludes a lambda's own list. Every RH5501–RH5531 analyzer derives from it through the placement or shape base, and the four overrides (RH5513, RH5514, RH5530, RH5531) call `base`. Summary updated | SHARED-ATTR-027, SHARED-ATTR-001, RH5513-001, RH5514-001, RH5527-001, RH5528-001 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakListRewriter.cs` | Deleted the FMT-BREAK-014 lambda exception machinery: the `_lambdaAttributeLineBreakAnnotation` field, the `countsLambdaAttributeLineBreaks` parameter of `CanSafelyCollapseInteriorList`, `SpansLinesAfterThisPass`, and `HasElementSplitSignal`, the annotated-token replay in `SpansLinesAfterThisPass`, and the separator marking in `EnsureSeparatorsHaveEndOfLine`. Once a lambda's list stays on its line, the attribute formatter's prediction already gives the index list and the argument list the same answer. Summaries and remarks of the four methods updated (FC-031) | FMT-BREAK-013, FMT-BREAK-014, FMT-BREAK-062 (deleted exceptions) |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/AttributeListSplitTransform.cs`, `…/AttributeListMergeTransform.cs`, `…/Utilities/AttributeListShapeUtilities.cs` | Summary text only: the merged-list shape now names a lambda's own lists | FMT-STRUCT-029 |

### Policy owners
- "A lambda's own list": `rg -n "is LambdaExpressionSyntax" src --type cs` finds only `AttributeTargetUtilities.IsLambdaAttributeList`. `rg -n IsLambdaAttributeList src` finds its two readers, `AttributeTargetFormattingShared.UsesParameterLayout` (formatter) and `AttributeTargetRuleAnalyzerBase.IsAttributeListInScope` (analyzers). The one copy that existed before (`LineBreakListRewriter.SpansLinesAfterThisPass`) is deleted.
- Placement and shape mode: `rg -n "UsesMergedListShape|ResolvePlacementMode|ResolveListShapeMode" src/Reihitsu.Formatter`. Every reader goes through `AttributeTargetFormattingShared.UsesParameterLayout`.
- Rule scope: `rg -n "IsAttributeListInScope" src`. The code-fix bases (`TargetAttributePlacementCodeFixProviderBase`, `TargetAttributeListShapeCodeFixProviderBase`) keep `target == Target` and are not changed. A fix only runs for a reported diagnostic, and the shape fix's sibling filter only sees lists with one parent, so the bases never meet a lambda's list now that the analyzers no longer report it.

### Deleted special cases
_N/A._ No shape is declared unsupported. The `LineBreakListRewriter` deletion is listed under *Changes*.

### Tests run
See *Whole run*. Every #2237 test passes except two rows, listed below.

### Disputed tests or scope
- **`LambdaOwnAttributeListLayoutTests.LineBreakBehindTheListIsRemovedInEveryParent`, the collection-expression line.**
  - The input is `Func<int, int>[] c = [null, [A]⏎    (int x) => x];`, and the test expects `Func<int, int>[] c = [null, [A] (int x) => x];`.
  - The output is `[⏎null,⏎[A] (int x) => x⏎]`: one element per line, with the join made inside the element. Every other line of the test matches.
  - FMT-BREAK-063, unchanged by this run, says a removed line break **counts** for a construct FMT-BREAK-022 decides, a collection expression first among them. Such a construct "gets one element per line, and the join is made inside its element". The output follows that.
  - `05-test-implementer.md` says the same under *Not covered*: "FMT-BREAK-063 says a removed line break still counts for a collection expression … The parents matrix pins the collection expression only in the one-line test". The removal test still holds that line.
  - The collection expression runs in `LineBreakInitializerRewriter`, before the join, as FMT-BREAK-063 intends. The fix belongs to the test: drop that line from the input and `ParentsExpected`, or give it the FMT-BREAK-063 output. I changed no test.
- **`LambdaOwnAttributeListLayoutTests.CommentOnTheLambdasLineKeepsTheListsAsWritten`, row "Delimited documentation comment between the lists".**
  - The input `Func<int, int> f = [A] /** d */ [B] (int x) => x;` is expected unchanged. The output is `Func<int, int> f = [A]⏎⏎            /** d */ [B] (int x) => x;`.
  - `scripts/trace.sh` shows the first change is made by `DocumentationCommentFormattingPhase`. FMT-DOC-001's relocation starts a new line in front of a delimited documentation comment written behind code whose owning token opens its node, and the `[` of `[B]` opens an `AttributeListSyntax`. The blank-line phase then adds the blank line. The line-break phase keeps that line break because a comment is in the gap (FMT-BREAK-001), and the merge is blocked by the comment (FMT-STRUCT-029). Both are as specified.
  - FMT-DOC-001 decides type and member positions only, and leaves "inside an expression" undecided. So no requirement asks for the expected output, and no code this run changes produces the actual one.
  - This is the same mechanism as the test implementer's follow-up candidate, the `/** d */` row it dropped from `TriviaBehindTheListKeepsItsLineBreak`. Making the row pass would mean changing the documentation-comment phase, outside the run's components. The other three rows of the test pass.
- **Scope: one new public member**, `Reihitsu.Core.AttributeTargetUtilities.IsLambdaAttributeList`. It is the shared owner the skeptic's FC-015 internal choice asked for, read by the formatter and the analyzer base. No new type. The production diff is 8 files, +79/−79, net zero.

### Architecture findings
_None._ The one existing copy of the lambda-list decision is deleted (see *Policy owners*).

### Follow-up candidates
- **`sdd/formatter-architecture.md`, `StructuralTransformPhase` row:** it still says the merged lists are those "on parameters and type parameters, and of `param:`/`typevar:` lists on any non-accessor owner". A lambda's own lists now belong there too. This is documentation wording with no damage, for the spec author or the spec checker within this run rather than an issue. I did not edit it, since it is not code.
- The documentation-comment relocation in front of a lambda's later attribute list is covered by the dispute above. It is the same mechanism as the test implementer's candidate, which is already in `00-lead.md`, so it is not a new candidate.

## Whole run

- Build: `scripts/build.sh --configuration Debug` succeeded, 0 warnings.
- I ran `scripts/format.sh` over the 8 changed source files: 0 of 8 changed.
- Focused runs (Debug), all with the timing-log prefix:
  - `scripts/test.sh --configuration Debug --project formatter --filter "<the test implementer's formatter filter plus AttributeListBracketJoinTests>"`: **Failed 2, Passed 281, Total 283** (the two disputed rows above).
  - `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH55|FullyQualifiedName~RH5111|FullyQualifiedName~RH3202|FullyQualifiedName~RH5307|FullyQualifiedName~RH6014"`: **Passed 1466 of 1466**.
  - The same filter without RH6014, which is the test implementer's: **Passed 1447 of 1447**. Their handover gives 1492 for that filter. I did not trace the difference. No test was skipped or failed in my run.
- Full projects (Debug):
  - formatter: **Failed 2, Passed 10381, Total 10383** (the same two rows)
  - analyzer: **Passed 16825 of 16825**
  - core: **Passed 1007 of 1007**
  - architecture: **Passed 302 of 302**
  - cli: **Passed 509, Skipped 1, Total 510** (the skip is pre-existing; nothing in this run touches it)
- Fixture: `/tmp/impl/doc/a.cs`, used for the trace of the disputed documentation-comment row.
- The timing log is not staged.
