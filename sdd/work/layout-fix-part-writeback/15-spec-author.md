Role: spec author
Commit: e4ab3b40
Verdict: spec written

Repair round 1, finding 1 of `14-spec-checker.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements
FMT-INDENT-034 — A continuation line no other requirement places is indented one level deeper than the line its construct starts on — clarified: the stale last paragraph about the RH5308 fix now says this requirement does not place `x + 3) > 0` there. The condition is a part of the construct, which keeps its code and moves as one piece with its first token (FMT-PIPE-035, RH5308-004). `(` keeps column 16, so `x + 3) > 0` keeps column 8 as written, and `? 1` / `: 2;` go to column 20 (FMT-INDENT-020). Also added FMT-PIPE-035 to the spec's `Uses` row. The RH5302 example above it is outside the run's rules and is unchanged.

## Examples for the tests
None new. The changed sentence is already covered by `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzerTests.VerifyFixKeepsTheContinuationLineOfAConditionThatSpansLines` (RH5308-004, FMT-PIPE-035), which expects column 8 and column 20.

## Examples checked
- FMT-INDENT-034 RH5308 sentence: `scripts/apply-fix.sh RH5308` on the input `var s = ( // c⏎x + 3) > 0 ? 1 :⏎2;` inside `int M(int x)`, LF and CRLF, gave fixed output with `x + 3) > 0` at column 8 and `? 1` / `: 2;` at column 20. This matches the sentence and the test's expected output. `scripts/compile-fixture.sh` reported that it compiles.
- `scripts/test.sh --project architecture`: Passed 282/282.

## Output questions
_None._

## Internal choices
- I kept the sentence as a boundary example of FMT-INDENT-034 rather than deleting it. It cites FMT-PIPE-035 (added to `Uses`) and names the RH5308 fix without an analyzer ID, because the formatter spec references no analyzer requirement IDs. The alternative was to drop the sentence.

## Follow-up candidates
_None._
