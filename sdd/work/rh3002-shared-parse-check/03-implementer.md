Role: implementer
Commit: 5f66521d8c394b8797565e74dad435087e3897c2
Verdict: #1603: tests pass; #877: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict, beyond the binding *Decisions taken* in `00-lead.md`. I worked from those decisions and the two handovers.

## thoenissen/Reihitsu#1603

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/RewriteParseUtilities.cs` | `HaveSameTokensAndStructure` walks the two trees with an explicit `Stack<(SyntaxNode, SyntaxNode)>` instead of recursing. The per-node comparison moved into the new private `HaveSameKindAndTokens`, which queues the child-node pairs. The answer stays exact (decision 3), and it is no longer a stack overflow. | none (crash guard); decision 3 |
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` | New `internal static CreateReplacement`, moved unchanged from the code fix, so the veto and the fix share one builder (decision 2). New `internal static IsFixable`, the comment/directive check the fix used. New private `ParsesAsWrittenWithoutParentheses`, the veto: it removes the pair plus every already reported, fixable pair inside it with `CreateReplacement`, the way Fix All writes them, and asks `RewriteParseUtilities.ParsesAsWritten`. A pair is reported only when `ShouldReport` (the guards, unchanged) and the veto both hold (decision 1). | RH3002-004, RH3002-006, SHARED-DIAG-011, SHARED-FIX-003 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider.cs` | The private `CreateReplacement` is removed. The fix calls the analyzer's `CreateReplacement` and `IsFixable`. Two unused usings are dropped. What the fix writes is unchanged. | RH3002-008 (unchanged output) |

Why the veto removes nested reported pairs too: a single-removal veto would leave both pairs of `for (await ((task)); ; )` reported, because removing either one alone still parses. `DR.NestedParenthesesAroundAwaitOperandInFirstForInitializerKeepOnePair` asserts that the inner pair is reported and the outer one stays (decision 11). The analysis therefore visits pairs innermost first, in reverse document order, and re-parses each pair together with the reported pairs inside it. For the outer pair that gives `await task`, a declaration, so the veto keeps the outer pair. Nested pairs that the fix withholds (comment or directive inside, RH3002-009/-010) are left in place in the re-parsed text, as Fix All leaves them.

The guards and `RH3002TypeArgumentListUtilities` are unchanged (decision 4). `TokenSeparationUtilities.WouldMergeIntoOneToken` is unchanged (decision 5).

### Policy owners

- Replacement text of an RH3002 fix: `rg -n "CreateReplacement" src`. Before the change the only owner was the code fix. Now the only owner is `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.CreateReplacement`, and the code fix (`ApplyCodeFixAsync`, `ApplyFixAllAsync`) and the analyzer veto call it. Other `CreateReplacement`-like builders in other rules are their own rules' text.
- "Which pairs the fix removes": `rg -n "InteriorContainsCommentOrDirective" src`. The RH3002 pair rule is now owned by `RH3002…Analyzer.IsFixable`, which calls the Core helper, and the fix's `TryGetFixableExpression` calls it. The helper's other callers belong to other rules.
- "Does the rewrite parse as written": `rg -n "ParsesAsWritten\(" src`. The owner is `Reihitsu.Core.RewriteParseUtilities.ParsesAsWritten`. Callers: the code fixes of RH3001, RH3005, RH3101, RH3105, RH3201, and now the RH3002 analyzer. No private copy was added.
- Tree comparison: `rg -ln "HaveSameTokensAndStructure|IsEquivalentTo\(" src`. `RewriteParseUtilities` is the only structure comparer. `SyntaxTriviaUtilities` and `TrailingWhitespaceWriter` use `IsEquivalentTo` on trivia, which is a different decision.

### Production diff size

`git diff --shortstat origin/main...HEAD -- src`: `3 files changed, 137 insertions(+), 51 deletions(-)`. No new type. Two new `internal static` members on the analyzer class (`CreateReplacement`, `IsFixable`); see *Disputed tests or scope*.

### Deleted special cases

_N/A._

### Tests run

- `scripts/test.sh --configuration Debug --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.RewriteParseUtilitiesTests"`: `Passed! - Failed: 0, Passed: 17`. This includes the three `Deep` tests, which no longer abort the host.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"`: `Passed! - Failed: 0, Passed: 281`. This includes the 8 tests that failed before.

### Disputed tests or scope

- Scope note, not a dispute: `CreateReplacement` and `IsFixable` are now `internal static` members of the analyzer class, visible to the code-fix assembly through the existing `InternalsVisibleTo("Reihitsu.Analyzer.CodeFixes")`. This is the shared builder decision 2 asks for. It is not public, and it adds no dependency: the analyzer already references `Reihitsu.Core`.

### Architecture findings

_None_ beyond the skeptic's finding, which decision 1 addresses. The guards and `ParsesAsWritten` still both model the parse question. The guards now act only as the pre-filter and the Fix All/pair-choice model, and the parser has the last word on every reported pair.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#877

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` | Item 2: the node action registered with `RegisterStructuredTriviaAction` on `ParenthesizedExpression` (a fresh decision map per pair) is replaced by `OnSyntaxTree`, registered with `RegisterSyntaxTreeAction`. It collects every `ParenthesizedExpressionSyntax` with `DescendantNodes(descendIntoTrivia: true)` and decides all of them with one local map. There is no static or shared state (decision 7). Each tree is analyzed once, so the repeated-run check for primary-constructor trivia is no longer needed here. Cancellation is checked once per pair. Diagnostics are reported in document order. `ShouldReport`'s summary now states that it is the guards' decision and that the tree analysis adds the veto. | SHARED-DIAG-001 (generated code stays unreported), RH3002 decisions unchanged |

Item 1 is the #1603 change above. Item 3 (the test helper's linked cancellation) was done by the test implementer. Item 4 was dropped (decision 9). I edited no fixture.

Generated code: a syntax tree action still runs under `ConfigureGeneratedCodeAnalysis(None)`. The driver skips generated files, and it suppresses diagnostics inside `[GeneratedCode]` types. The three `…AnalyzerTests.ParenthesesIn…Generated…` tests confirm all three forms pass.

### Policy owners

- Repeated-run handling for structured trivia: `rg -n "RegisterStructuredTriviaAction" src`. Owner `AnalysisContextExtensions`. RH3002 no longer uses it, and the other users (RH3005, RH3006, RH7302, RH7310, RH8204, `RegionDescriptionAnalyzerBase`) are untouched.

### Production diff size

See #1603. Both issues change the same analyzer file, and the total is above.

### Deleted special cases

_N/A._

### Tests run

- RH3002 filter as above: 281 passed, including `AS.DeeplyNested…WithoutRepeatingDecisions` (count 40 each), the two directive `…ReportedOnce` tests, and the generated-code tests.

### Disputed tests or scope

_None._

### Architecture findings

_None._

### Follow-up candidates

_None._

## Whole run

- `scripts/format.sh` over the three changed production files: `Formatted 0 of 3 file(s).`
- `scripts/build.sh --configuration Debug`: 0 errors. Two `S3267` warnings in the new code were fixed by using `Where`. After that, the test builds showed no warnings from production files.
- `scripts/test.sh --configuration Debug --project core`: `Passed! - Failed: 0, Passed: 938`.
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed! - Failed: 0, Passed: 12781`.
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 281`.
