Role: implementer
Commit: 3f2c7db6
Verdict: tests pass

This round carries out decision 18, as revised by decision 19 and the batch 3 answer (A). It is an architecture-finding change, not a repair round. My prompt asked me to make handover 25's failing tests pass by following the spec, to decide RH3002-013 and RH3002-014 the same way at every depth, and to keep the checks cheap and the cost tests green. It carried no suspected cause or hoped-for verdict beyond that. I worked from RH3002-013 and RH3002-014 as they read at 5e9f51f.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` | `IsUnnecessary`: the two checks are now guards. They sit in the guard list next to `WouldStartDeclaration` and the type-argument guards, so they decide every pair at every depth. `ParsesAsWrittenWithoutParentheses`: when the re-parse is refused for stack depth, the catch returns `true` (the guards' decision stands), as on `main`. The re-parse remains the general backstop. I updated the summaries of `IsUnnecessary`'s guard comment, `IsWholeExpressionPosition`, and `ParsesAsWrittenWithoutParentheses` (FC-031). | RH3002-013, RH3002-014 |
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002ReadingChangeUtilities.cs` | Both checks are restated by cause. **`StartsElementAsSpreadOrWithElement`:** the position check is unchanged. It then takes the content's first token and reads past every `(` whose parent is a `ParenthesizedExpressionSyntax`; a tuple's or cast's `(` is not read past. It keeps the pair when that token is `..`, or is an identifier with `ValueText == "with"` whose `Text` does not start with `@` and that is followed by `(`. **`KeepsQueryFromTakingInInto`:** the position check is unchanged, and the four-arm walk is replaced. From the content's last token, it walks up while each node's `Span.End` equals the token's end; a `QueryExpressionSyntax` on that walk keeps the pair. Otherwise, when the token is the `)` of a parenthesized expression, it steps to the previous token and repeats. Token navigation uses `SyntaxTokenNavigationUtilities` (see *Tests run*). | RH3002-013, RH3002-014 |

Cost:
- Both checks start with an O(1) position test by token neighbour.
- Only at an element start does `GetFirstToken` run, plus one step per leading pair.
- Only in front of `into` does the walk run. Each step climbs only the nodes that end with the current token, so the walk stays inside the content and is linear in its trailing pairs.
- Neither check recurses.

## Policy owners
- `rg -n "DotDotToken|\"with\"" src/Reihitsu.Analyzer src/Reihitsu.Core` finds only `RH3002ReadingChangeUtilities` as an owner. The other hits are doc comments.
- `rg -n "IntoKeyword|QueryContinuationSyntax" src/Reihitsu.Analyzer` finds `RH3002ReadingChangeUtilities` as the only owner. `RangeVariableDeclarationUtilities` reads the continuation's identifier, which is another decision.
- The parse-safety decision: the re-parse still owns every reading the guards do not model (decision 11). RH3002-013 and RH3002-014 now have one owner, the guards, at every depth. The catch no longer carries a second copy of them, so the class from audits 10, 17, and 23 has no second owner left.
- Token navigation reuses `Reihitsu.Core.SyntaxTokenNavigationUtilities`, which owns the position-based neighbour lookup.

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 154 insertions(+), 10 deletions(-).
- This round: 2 files, 54 insertions(+), 50 deletions(-).
- No new type. `RH3002ReadingChangeUtilities` already exists (escalation 9, answer A). It now serves every depth, not only the stack-depth case.

## Deleted special cases
_N/A._ No shape is declared unsupported. The catch's special case from decision 17 is gone (it returns `true` again), because the guards now cover what it did.

## Tests run
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- First run of `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"`: 2 failed.
  - The failures were `KeptPairsBeginningManyFieldInitializerElementsAreAnalyzedInLinearTime` and `KeptPairsEndingManyFieldInitializerElementsAreAnalyzedInLinearTime`.
  - Cause: Roslyn's `GetPreviousToken`/`GetNextToken` scans a parent's children one by one, which is quadratic over a 1 000-element initializer. The checks now run for every pair, not only in the catch, so this cost showed.
  - Fix: I switched to `SyntaxTokenNavigationUtilities`.
- Same filter after that fix: Passed 572, Failed 0, of 572.
- `DOTNET_TieredCompilation=0 scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesDeepStatementTests"`: Passed 46, Failed 0.
- `scripts/test.sh --project analyzer` (Release): Passed 15424, Failed 0, of 15424.
- `scripts/test.sh --project architecture`: Passed 282, Failed 0.
- `scripts/format.sh` on both changed files: 0 of 2 reformatted.
- Probe: `scripts/apply-fix.sh --diagnostics-only RH3002 /tmp/im26/fx`, LF and CRLF. Results:
  - `select (from b in ys select (b + 1)) into g`: only the inner `(b + 1)` is reported.
  - `select (xs.Concat(from b in ys select b)) into g`: the outer pair is reported.

## Disputed tests or scope
- **RH3002-014 wording, for the spec author (no test disputed).** The spec says the content's last token is read past the `)` of every trailing pair, and *then* compared with the last token of a query. It also says "the content is a query expression" is kept. These two disagree when a query itself ends with a pair, as in `select (from b in ys select (b + 1)) into g`.
  - Under the read-past-then-compare reading, the token `1` ends no query, so the outer pair would be reported. Fix All would then remove both pairs and give `select from b in ys select b + 1 into g`, which takes in the `into`.
  - I implemented the other reading: the check looks for a query ending at the token before each step past a `)`, so the content-is-a-query clause holds. No current test covers this shape.
  - Suggestion: the spec author words the read-past as "at the last token or at any token reached by reading past a trailing pair's `)`", and the test implementer adds this cell at 2 and at 100 000 terms.

## Architecture findings
_None._ RH3002-013 and RH3002-014 are now one syntactic guard each, read at every depth. Each `DataRow(2)` / `DataRow(100000)` twin passes with the same expected spans.

## Follow-up candidates
_None._
