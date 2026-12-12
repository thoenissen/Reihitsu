Role: test implementer
Commit: 9b11e58d
Verdict: tests written

This round carries out decision 20. It is not a repair round. The expected values come from `sdd/specs/analyzer/RH3002.md` as of 9d001783, which is RH3002-014 as clarified by `27-spec-author.md` with its example `q10`, and RH3002-001 for the pairs that requirement hands back. My prompt carried no intended fix or hoped-for verdict.

## Tests

D = `RH3002StatementMustNotUseUnnecessaryParenthesesDelimitedPositionTests` (`Verify`, compiled, with fix). S = `RH3002StatementMustNotUseUnnecessaryParenthesesDeepStatementTests` (`AssertReportedPairsAsync`, `[DataRow(2)]` and `[DataRow(100000)]`). Both are in `tests/Reihitsu.Analyzer.Test/Clarity/`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| D `OtherParenthesesInFrontOfIntoAreReportedAndFixed` (existing spec-example test) gains `q10`: `select (from b in ys select {\|RH3002:(b + 1)\|}) into g`, fixed to `select (from b in ys select b + 1) into g` | RH3002-014, RH3002-006 (tags unchanged) | `Verify` | passes |
| S `PairInFrontOfIntoAroundAQueryEndingWithAPairIsNotReportedAtAnyDepthWhileTheQuerysTrailingPairIs`: `select (from q in ys select (q + 1)) into g`, only `(q + 1)` reported (q10) | RH3002-014, RH3002-001 | `AssertReportedPairsAsync` | passes, both rows |
| S `PairInFrontOfIntoAroundAPairAroundAQueryEndingWithAPairIsNotReportedAtAnyDepthWhileTheInnerPairsAre`: `select ((from q in ys select (q + 1))) into g`. The query ends at a token reached by reading past one `)`, not at the content's own last token. The outer pair is kept, and `(from q in ys select (q + 1))` and `(q + 1)` are reported | RH3002-014, RH3002-001 | `AssertReportedPairsAsync` | passes, both rows |

The second S test is the other side of the clarified condition. In q10 the query ends at the content's own last token; in this test it ends only at a token reached after one step past a `)`. Fix All would remove both reported pairs and leave `select (from q in ys select q + 1) into g`, the q10 fix result.

Watched results: all new tests pass on head. That is expected, because `26-implementer.md` already implemented the per-token check, and `27-spec-author.md` confirmed that head produces the spec's output. I also ran the three tests, in a temporary worktree I have since removed, against `3f2c7db6^` (the code before implementer 26's commit). They pass there too: that code already kept the outer pair in both shapes. So no commit in this run shows the read-past-then-compare reading the old wording described, and no failing run exists to watch. These tests pin the behavior against a regression to that reading. On `origin/main`, the spec author recorded that neither q10 pair is reported, because a `select` expression is a new position in this run.

Focused run: `…Clarity.RH3002` has 576 passed and 0 failed. That is 572 before, plus 4 new cases (2 S tests × 2 rows). The D change adds a line to an existing test.

Existing tests checked against the clarified wording:
- I ran `rg` over `tests/` for `) into` and `)) into` in every RH3002 test file. The hits are q4 to q10 and r1 to r4 in D, the cost tests in `…AnalysisCostTests` (`(s + (s + … from …))` and the `F(from …)` twin), and the S cells at lines 359 to 513.
- Each hit's expected output is the same under the old and the clarified wording. In none of them does a query end at the content's own last token while the token reached past the trailing pairs ends no query. The only shape where the two wordings differ is a query that itself ends with a pair, and no existing test had one.
- No test changed its assertion.

## Scenarios (bug fix)

Not a bug-fix run.

## Not covered, and why

- **The second S shape as a compiled `Verify` fix test:** the spec gives no example for it. The S test pins its diagnostics at both depths. Its fix converges to the q10 fix result, which D's `Verify` checks together with re-analysis.
- **Line endings, comments, and directives in the gap; formatter, rename, trivia, and unsupported-shape classes:** the reasons in handovers 12, 19, and 25 still hold. This round changes no production code and covers only the analyzer's keep decision.
- **FC-046 (cost):** the existing `into` cost tests in `…AnalysisCostTests` cover nested trailing pairs. No production code changed in this round.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~QueryEndingWithAPair|FullyQualifiedName~OtherParenthesesInFrontOfIntoAreReportedAndFixed"
```

## Follow-up candidates

_None._
