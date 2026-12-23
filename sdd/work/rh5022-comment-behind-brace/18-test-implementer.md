Role: test implementer
Commit: 6e876e7
Verdict: tests written

Repair round 1, addition for decision 21: the SHARED-BLANK-011 example with a comment glued to the closing brace. The expected values come from the spec example. Both tests pin existing behavior and passed on their first run; no production code and no existing test changed.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `tests/Reihitsu.Formatter.Test/Regression/BlankLines/BlankLineThatDirectiveNeedsTests.BlankLineAboveCommentGluedToClosingBraceIsRemoved` | FMT-BLANK-018, SHARED-BLANK-011 | `AssertRuleResult` (LF, CRLF, second pass) | passes |
| `tests/Reihitsu.Analyzer.Test/Formatting/RH5022OpeningBraceMustNotBeFollowedByBlankLineKeptBlankLineTests.VerifyBlankLineAboveCommentGluedToClosingBraceIsReportedWithoutFix` | RH5022-001, RH5022-004, SHARED-BLANK-011 | `VerifyNoCodeFixIsOffered` (LF, CRLF) | passes |

## Not covered, and why

- The boundary shapes listed in `17-spec-author.md` (no brace in front, a comment on its own line, an `#if` group or `#pragma` in the gap): outside the task, which is the new example alone.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5022OpeningBraceMustNotBeFollowedByBlankLineKeptBlankLineTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~BlankLineThatDirectiveNeedsTests"
scripts/test.sh --project architecture
```

Results: 26 of 26, 24 of 24, and 367 of 367 passed.

## Follow-up candidates

_None._
