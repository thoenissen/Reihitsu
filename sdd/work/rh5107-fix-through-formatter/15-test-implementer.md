Role: test implementer
Commit: 9facc87 (base; the tests and this handover are in the commit that adds this file)
Verdict: tests written

Repair round 1, decision 16. My prompt named the issue, slug, lane, branch, head, the handovers to read, and the change asked: a formatter-level regression test for the cost fix of `LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine` (9f4bf73). It carried no intended fix, suspected cause, or hoped-for verdict.

No requirement in `sdd/specs/` states a cost, so the tests carry no `[Requirement]` tag. They guard FC-046 under the matrix *Cost on the analyzer path*: size axis list length, a small input and the deep end. The formatter is on the analyzer path because the RH5107 fix delegates to it.

## Tests

File: `tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs`. The three tests use that class's existing harness, `AssertCostGrowsLinearly`, through whole-document formatting (`ReihitsuFormatter.FormatSyntaxTree`). It compares 500 elements with 4000, under LF and CRLF, and bounds the ratio of allocated memory, and the smaller of the processor-time and wall-clock ratios, at 16. A cost in proportion to the length gives about 8, and a cost that grows with the square gives about 64. Each test first formats the 500-element document under LF and CRLF and asserts that it is not refused and that no output line starts with a comma. That shows the input reaches the move of every comma (FMT-BREAK-038), so the cost test cannot pass on an input that skips the helper.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ParameterListWithLeadingCommasGrowsLinearly` (method parameter list, every later comma starts its line; LF, CRLF) | FC-046 | `AssertLeadingCommasMoveAtLinearCost` → `AssertCostGrowsLinearly` | Passes on 9facc87 (memory ratio 7.8). Fails on bc4cde8, before the fix: memory 59.5 MB against 3190.5 MB, ratio 53.7; processor-time ratio 42.5 |
| `ArgumentListWithLeadingCommasGrowsLinearly` (invocation argument list; LF, CRLF) | FC-046 | same | Passes (7.7). Fails on bc4cde8: memory ratio 52.4, time ratio 39.3 |
| `ArrayInitializerWithLeadingCommasGrowsLinearly` (array initializer, `LineBreakInitializerRewriter`; LF, CRLF) | FC-046 | same | Passes (7.6). Fails on bc4cde8: memory ratio 52.4 |

How I saw the failures: a throwaway worktree at bc4cde8 (now removed) held only the new test file, and I built and ran it there. The memory ratio is exact for a given input, so the guard against the pre-fix code does not depend on machine load. The margin is 52 to 54 against the bound of 16.

As a further check, I put a variant in that worktree that builds every edit first and calls `ReplaceTokens` once. That is the intermediate step `14-implementer.md` describes, and the code comment in the helper names it as quadratic. All three tests fail against it on time, with ratios of 18.8 to 39.1, while the memory ratio stays at 7.8. That margin is narrower, so these tests guard that variant less firmly than they guard the pre-fix code.

The timing ratios on head, over three runs plus the first one, were between 4.0 and 15.6. The highest values came from the argument list, under whichever line ending ran second. The harness takes up to 9 rounds and stops once a round is under the bound, so a reported value near the bound shows a noisy round, not the steady cost. The existing tests of the class use the same harness and bound. The whole class, 20 tests, passed in 46 s.

## Scenarios (bug fix)

_N/A_: a test for a fix already made (repair round), in the behavior-change lane.

## Not covered, and why

- **The six other call sites** (base list, attribute argument list, bracketed parameter list, object creation initializers, switch expression arms, and the `selectElements` initializer site at `LineBreakInitializerRewriter.cs:174`). `rg -n "CollapseSeparatorsToPreviousElementLine" src --type cs` lists 9 call sites in `LineBreakListRewriter` and `LineBreakInitializerRewriter`. All of them pass the list node and an element selector to the one static method, and the cost the fix changed lives entirely inside that method. The tests cover the reported shape (parameter list), a second list in the same rewriter (argument list), and one list in the other rewriter (array initializer). A call site's own code around the call is outside this fix.
- **Correct output of the moved commas:** this fix does not change it (`14-implementer.md`). The existing line-break tests pin it, for example `InitializerLeadingCommaTests`, and the full formatter run (9219 passed) covers it. The new tests assert only that no comma still starts a line.
- **Idempotency, CRLF:** CRLF runs in every test. A second pass is not a cost question, and the output is unchanged.
- **Node-level entry points (`FormatNode`), the CLI, the code-fix path:** they reach the same phase. The analyzer path is guarded by `RH5107…CodeFixCostTests`.
- **Nesting depth axis:** the helper does not recurse per nesting level. It walks one list once.
- **Other failure classes:** the change is cost-only, with no trivia, token-gap, or output decision, so FC-001 to FC-045 cannot be reached through it.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~LongExpressionCostTests&FullyQualifiedName~LeadingCommas"
scripts/test.sh --project formatter --filter "FullyQualifiedName~LongExpressionCostTests"
scripts/test.sh --project architecture
```

Results on 9facc87 plus this test file: 3 passed, 20 passed, and 282 passed. The formatter test project builds with 0 warnings, and `scripts/format.sh` formatted 0 of 1 files.

## Follow-up candidates

_None._ The other batch `ReplaceTokens` calls are already decision 17.
