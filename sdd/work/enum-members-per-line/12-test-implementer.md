Role: test implementer
Commit: 2ee1e38
Verdict: tests written

This is repair round 1, for the auditor's finding #1 (`10-auditor.md`), against the FMT-BREAK-065 text and example as `11-spec-author.md` changed them. My prompt named the repair, and no intended fix, suspected cause, or hoped-for verdict. The expected value comes from the spec's extended example, not from the code.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `EnumMemberLineStartTests.RequirementExampleLineBreakInsideAMultiLineCommentDoesNotCount` (changed: input and expected output gain member `D` behind a multi-line comment `/* u⏎v */` that starts its own line, exactly as the spec example; summary states both sides of the boundary); FC-003 keep side | FMT-BREAK-065 | `AssertRuleResult` (LF and CRLF, second pass, phase stability) | pass |

The test passes on head `2ee1e38`: the keep side equals today's output and `main`'s (`10-auditor.md`, `11-spec-author.md`). It fails on any code that puts `D` on a new line behind `v */`, which is the reading the old sentence allowed, because the helper asserts the exact output. The break side (`B` behind `y */`) stays pinned in the same test, so both sides of the boundary sit next to each other in one fixture.

`EnumMemberLineStartTests`: 35 of 35 passed.

## Scenarios (bug fix)

_N/A_ (behavior change).

## Not covered, and why

- **A separate test for the auditor's minimal case `A,⏎/* x⏎y */ B`.** Not added: the changed example test pins the same shape (a multi-line comment that starts its own line behind the comma's line, member behind its `*/`, as the last member), so per `coverage-first.md` a pinned value gets no new test.
- **Other existing tests.** The spec diff changes no output: `rg -n "y \*/ B|v \*/ D" tests/` finds only this test. No other test asserts the multi-line-comment boundary (the auditor's search of the formatter and analyzer tests, `MultiLineGluedCommentBlankLineTests` included, found none). The other tests of 05 and 07 are unaffected by the wording change.
- **Failure classes.** Unchanged from `05-test-implementer.md`; the repair adds no condition, only pins the existing keep side of FMT-BREAK-065's boundary (FC-003).

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.EnumMemberLineStartTests"
```

## Follow-up candidates

_None._
