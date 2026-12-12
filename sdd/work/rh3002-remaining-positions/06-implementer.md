Role: implementer
Commit: 1256364
Verdict: test disputed

My prompt carried no intended fix, suspected cause, or verdict. All tests pass except one cost test, which I dispute below. I did not change it, and I did not add a guard to satisfy it.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` | `IsWholeExpressionPosition` gains these parents: `UsingStatementSyntax.Expression`, `CheckedExpressionSyntax` (both kinds), `FromClauseSyntax`, `JoinClauseSyntax`, `LetClauseSyntax`, `WhereClauseSyntax`, `OrderingSyntax`, `SelectClauseSyntax`, `GroupClauseSyntax`, `ExpressionElementSyntax`, `SpreadElementSyntax`, `ArrayRankSpecifierSyntax` (sizes of `new` and `stackalloc`), `GotoStatementSyntax` of kind `GotoCaseStatement`, and `AnonymousObjectMemberDeclaratorSyntax` with `NameEquals` | RH3002-001 |
| same | New private `IsSimpleNameContent`: the content, through every pair inside it (`GetUnparenthesizedExpression`), is an `IdentifierNameSyntax`. It excludes the `select` expression and the `group` element in front of `by` from the whole-expression position. The `by` key is unaffected | RH3002-015, RH3002-006 |
| same | `IsOperandOrReceiverPosition` gains these parents: prefix `AddressOfExpression`, `PointerIndirectionExpression`, and `IndexExpression`; `PostfixUnaryExpressionSyntax` (its only kinds are `++`, `--`, and `!`); `RangeExpressionSyntax`; `ConditionalExpressionSyntax.Condition`; `SwitchExpressionSyntax.GoverningExpression`; and `WithExpressionSyntax.Expression`. The existing `IsPrimaryContent` check decides them | RH3002-002 |
| same | XML summaries of both position methods now describe the new parents (FC-031). The summary of `IsWholeExpressionPosition` states that the `..` / `with (` element and the query in front of `into` are left to `ParsesAsWrittenWithoutParentheses` | — |

RH3002-013 and RH3002-014 get no guard of their own. The existing whole-root re-parse (`ParsesAsWrittenWithoutParentheses` → `RewriteParseUtilities.ParsesAsWritten`) already keeps every pair whose removal changes the parse. That covers the element that would become a spread or a `with` element, the receiver or operand at its start, and the query that would take in `into`. The pair stays outermost under RH3002-006, because inner pairs are decided and re-parsed first. This is the skeptic's *Refuse option* note: a guard would be a second owner of a decision the parse check already makes. Every RH3002-013 and RH3002-014 example test passes this way.

## Policy owners

- `rg -n "IsWholeExpressionPosition|IsOperandOrReceiverPosition" src`: one owner, the analyzer itself (lines 656 to 657 call them, 680 and 749 define them).
- `rg -n "SelectClauseSyntax|GroupClauseSyntax|QueryContinuationSyntax|IntoKeyword|ExpressionElementSyntax|SpreadElementSyntax" src`: hits outside RH3002 are only formatter spacing and gap utilities (`JoinedGapUtilities`, `QueryKeywordSpacingRule`), RH1002, and naming helpers. None of them decides parentheses. RH3002 has no private copy.
- The simple-name check reuses `GetUnparenthesizedExpression`, which already exists in the same class. The parse-safety decision stays with `ParsesAsWrittenWithoutParentheses`.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 50 insertions(+), 5 deletions(-). No new type. There is one new private method, `IsSimpleNameContent`.

## Deleted special cases

_N/A._

## Tests run

- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"`: Failed 1, Passed 514, Total 515. The 1 failure is the disputed test below.
- `scripts/test.sh --configuration Debug --project analyzer`: Failed 1, Passed 15366, Total 15367. Same single failure.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 282, Failed 0.
- `scripts/format.sh` on the changed file: 0 of 1 file(s) formatted.

## Disputed tests or scope

**`RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests.KeptPairInFrontOfIntoAroundAQueryBehindNestedRightOperandsIsAnalyzedInLinearTime`**

- **What it asserts:** 0 diagnostics for this input, and linear growth:
  ```csharp
  var q = from a in xs select (s + (s + (s + … from b in ys select b))) into g select g;
  ```
  Every inner pair `(s + …)` is the right operand of `+` around binary content, so RH3002-002 keeps it. Only the outermost pair is in question. The test reports 1 diagnostic on that pair.
- **What the spec says** (RH3002-014): "Other content in front of `into` MUST be reported under RH3002-001, a content whose last token closes a pair, a bracket, or a brace after the query included." Its *Why* says: "A query that a `)`, `]`, or `}` closes ends there."
  - Here the inner query is closed by the `)` of a kept pair, so the content's last token closes a pair after the query.
  - Removing the outer pair gives `select s + (s + … from b in ys select b)) into g`. That parses as written and means the same. The parse check confirms it, which is why the pair is reported.
- **Why they disagree:** the test reads "through the pairs inside it, a query expression ends at the last token of its content" as following kept pairs as well. Its handover says "depth of RH3002-014's follow, through kept pairs". The *MUST be reported* sentence and the *Why* say such a content is reported.
  - Making the test pass would take a guard that keeps a pair whose removal changes neither meaning nor parse. That would contradict the sentence above and the rule's premise.
- **Suggested routing:** test implementer.
  - Either expect 1 diagnostic: the base input and every size report the outer pair. `getExpectedCount` becomes `static _ => 1`, and the test still measures linear growth.
  - Or use a chain where each nested operand is followed without a pair, which keeps the follow deep. The sibling test `…BehindAChainOfAssignmentsAndLambdas…` already does this, and it passes.
  - If the lead instead reads the spec as following kept pairs, the spec author should first remove the conflicting "closes a pair" clause. Then I would add a syntactic follow guard for RH3002-014 in `IsUnnecessary`.
- **Related reading, no test affected:** RH3002-013's "through the pairs inside it" has the same ambiguity for a kept pair at the element's start, such as `[((..a) + b)]`.
  - With this implementation, the parse check decides it. The outer pair is reported whenever its removal leaves the parse unchanged. I did not run this shape.
  - No test pins it. I name it so that the spec checker can see the reading.

## Architecture findings

_None._

## Follow-up candidates

_None._ FC-046 is already recorded in `00-lead.md`.
