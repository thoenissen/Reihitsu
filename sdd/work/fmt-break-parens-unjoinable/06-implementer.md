Role: implementer
Commit: 3842ad1
Verdict: test disputed

My prompt held no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore. The run has one issue, thoenissen/Reihitsu#1442. It also takes in the class of thoenissen/Reihitsu#2127 as an adjacent fix (`00-lead.md`, decision 6). All production code is in `LineBreakPhase`. Every handed-over test passes except one, which contradicts FMT-BREAK-022 and the change doc (below).

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/TernaryLineBreakRewriter.cs` | New `GetNestedConditional`: a branch holds a nested conditional when it is a conditional once its wrapping `ParenthesizedExpressionSyntax` layers are removed. `HasNestedConditional` reads it. `BreakOperatorsOntoOwnLines` breaks the nested conditional through its parentheses with the new `BreakNestedConditional`, which rebuilds the wrapping parentheses. New constructor flag `spreadsOnlyNestedConditionals`: when set, the run spreads only a conditional with a nested conditional and skips the multi-line check. XML summaries and the class remark are updated. | FMT-BREAK-018 (item 17); FMT-BREAK-013, FMT-BREAK-022, FMT-PIPE-004 (#2127 class) |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/LineBreakPhase.cs` | Runs `TernaryLineBreakRewriter` twice. The new first run (`true`) comes after `LineBreakBlockRewriter` and before `LineBreakInitializerRewriter`, so the initializer, collection-expression, and list rewriters judge an element that holds a nested conditional on the lines that conditional takes. The existing run (`false`) keeps its place and judges multi-line conditionals on the lines the joins leave. This follows the precedent of `ContinuationJoinRewriter`, which the phase also runs twice. | FMT-BREAK-013, FMT-BREAK-022, FMT-PIPE-004 (#2127 class, decision 6) |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/PatternLineStartUtilities.cs` | The `OpenParenToken` arm of `StartsOwnLine` now also requires `IsIntroducedByCaseLabel(parenthesized, …) == false`, the same condition the brace arm uses. Because `ContinuationJoinRewriter` (behind `not`) and `BinaryOperatorLineBreakRewriter` (behind a combinator) read `StartsOwnLine`, they now join the parenthesis in a case-label pattern. Summaries are updated. | FMT-BREAK-022, FMT-BREAK-017, FMT-BREAK-041 (item 18) |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakInitializerRewriter.cs` | `VisitParenthesizedPattern` captures `IsIntroducedByCaseLabel` before the rewrite and skips moving `(` to a new line for such a pattern. This mirrors `VisitRecursivePattern`'s `keepOpenBraceInline`. | FMT-BREAK-022, FMT-PIPE-024 (item 18) |

The #2127 part costs 7 production lines plus comments: the flag, its field and parameter, the condition, and the extra phase entry. It adds no new type, so it stays well inside decision 6's limit.

## Policy owners

- **FMT-BREAK-018's nested rule.** `rg -n "is ConditionalExpressionSyntax" src/Reihitsu.Formatter src/Reihitsu.Core` finds:
  - `TernaryLineBreakRewriter`, the only owner of the line-break decision. It is now `GetNestedConditional`.
  - `ConditionalExpressionContributor` (columns, FMT-INDENT-020). Left unchanged on purpose, as the clarified FMT-INDENT-020 says.
  - `ConditionalOperatorSpacingRule`, which only checks the token parent.
  - `Core/GetOnlyMemberExpressionBodyRewriteUtilities`, which is unrelated.

  No list rewriter restates the rule. The one-pass list layout comes from running the owner earlier, so FC-015 holds. Parenthesis-stripping copies exist only in the analyzer (`CognitiveComplexityWalker.StripParentheses`, `RH3002…GetUnparenthesizedExpression`), which the formatter cannot reference.
- **FMT-BREAK-022's case-label condition.** `rg -n "IsIntroducedByCaseLabel" src` finds 8 hits. All are reads of the one owner, `PatternLineStartUtilities.IsIntroducedByCaseLabel`, from `LineBreakInitializerRewriter` (brace and now parenthesis), `BinaryOperatorLineBreakRewriter`, and `StartsOwnLine`. No copy exists.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 4 files changed, 91 insertions(+), 30 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

```shell
scripts/build.sh --configuration Debug                       # 0 Error(s)
scripts/test.sh --no-build --configuration Debug --project formatter --filter "<test implementer's formatter filter>"
# Failed: 1, Passed: 75, Total: 76   (the disputed test below)
scripts/test.sh --no-build --configuration Debug --project analyzer --filter "<test implementer's analyzer filter>"
# Passed: 7, Total: 7
scripts/test.sh --no-build --configuration Debug --project formatter
# Failed: 1, Passed: 8833, Total: 8834   (the same disputed test)
scripts/test.sh --no-build --configuration Debug --project analyzer
# Passed: 13913, Total: 13913
scripts/test.sh --no-build --configuration Debug --project cli
# Passed: 482, Skipped: 1, Total: 483
scripts/test.sh --project architecture
# Passed: 282, Total: 282
scripts/format.sh <the 4 changed files>                       # Formatted 0 of 4 file(s)
```

An intermediate attempt is worth recording. Moving a full ternary run (multi-line check included) in front of the initializer rewriter fixed the list class but broke 11 existing tests. Among them were `RequirementExampleJudgesListAndConditionalAsTheLineTheyBecome`, `ConditionalExpressionIsJudgedAsTheLineItBecomes`, and `AssignmentWrappedInConditionalBranchLeavesListOnOneLine`. These pin the rule that a conditional is judged on the lines the joins leave. The early run is therefore limited to nested conditionals, which FMT-BREAK-018 spreads however they are written.

## Disputed tests or scope

**`PatternAnchorBehindWrapperTests.PropertyPatternsWithoutAWrapperKeepTheirAnchors`** (`tests/Reihitsu.Formatter.Test/Regression/Indentation/PatternAnchorBehindWrapperTests.cs`, around line 642)

- **What the test asserts.** The input writes the parenthesis below `case`:

  ```csharp
  case
      (
          P
          and
          {
              A: 3
          }
      ):
  ```

  The test expects it joined onto the label line, as `case (`, with the content at `(` + 4 and `)` under `(`.
- **What the spec says.** FMT-BREAK-022 (`sdd/specs/formatter/line-breaks.md`, around line 2648): in a pattern a `case` label introduces, "this requirement leaves the brace or the parenthesis on the line it is written on". The change doc (*A parenthesized pattern a `case` label introduces*) says: "Unchanged: a parenthesized pattern written below `case` (`case⏎(8 or⏎9):`) keeps its parenthesis there". No requirement joins the gap behind `case`.
- **The tests disagree with each other.** The test implementer's own `CaseLabelParenthesizedPatternLayoutTests.SpecExampleOpeningParenthesisOfAPatternTheCaseLabelIntroducesStaysOnItsLine` passes and expects `case⏎(8 or⏎9)` to keep its line (input around line 47, expected around line 96). The two tests cannot both pass.
- **Current output.** The formatter keeps `case⏎(` and lays out the content at `(` + 4 below it, consistent with the spec example test.
- **My recommendation.** The disputed test's input should write `case (` on the label line, or its expected value should keep `case⏎(`. The test is the test implementer's to change.

## Architecture findings

_None._ The #2127 class was an ordering dependency inside `LineBreakPhase`. It is repaired by running the ternary rewriter's nested-only half before the list rewriters, without a prediction or a copy of FMT-BREAK-018.

## Follow-up candidates

_None new._ The `ContinuationJoinRewriter` remark ("before the list, binary-operator, chain, and conditional rewriters, so they decide on the joined lines") still holds for the conditional run that judges lines. The early run judges no lines.
