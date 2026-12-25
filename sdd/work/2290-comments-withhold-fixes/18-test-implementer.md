Role: test implementer
Commit: d04a51b
Verdict: tests written

Finding 2 of `16-spec-checker.md` is resolved, and its note on the SHARED-BODY-003 tag is decided: the tag is removed. No production code and no spec was edited.

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5602 `VerifyTrailingWhitespaceBehindCodeAndACommentOnItsOwnLineIsDeleted` (new; LF and CRLF) | RH5602-004 | `Verify` | passes; input and output are the spec example verbatim |
| RH3202 `VerifyCommentThatEndsInFrontOfASwitchSectionBlockInLambdaOfMethodWithholdsTheFix` (tag only) | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | passes; input and assertion unchanged |

The new test pins behavior that already exists, so it was not seen failing.

The SHARED-BODY-003 tag went because the test is not derived from that requirement: it asserts only that no fix is offered, for the reason SHARED-FIX-017 states, and never sees the converted block that SHARED-BODY-003 specifies. This replaces the tags `14-test-implementer.md` lists for the test.

## Scenarios (bug fix)

Not a bug fix.

## Not covered, and why

- **The comment that shares its line with code**: `VerifyTrailingWhitespaceBehindACommentIsReportedAndTheCommentWithholdsTheFix` already pins it (RH5602-001, SHARED-FIX-017).
- **Fix All with a comment on its own line**: `ACommentInFrontOfTheReportedWhitespaceWithholdsTheFixInFixAll` already pins it.

## Commands

```shell
scripts/test.sh --project analyzer --filter "ClassName~RH5602CodeMustNot|ClassName~RH3202ExpressionStyleMethods"
scripts/test.sh --project architecture
```

Results: 324 of 324 and 368 of 368 passed. `scripts/format.sh` on both files changed nothing.

## Output questions

_None._

## Follow-up candidates

_None._
