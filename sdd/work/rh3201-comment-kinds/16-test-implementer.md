Role: test implementer
Commit: 6be407a (production code unchanged from c5fb100)
Verdict: tests written

Repair round 2, finding 3 of `15-auditor.md` and the row `14-spec-checker.md` notes as missing. On this commit, filter `FullyQualifiedName~RH3201`: 236 tests, 7 fail, each on one RH3201 diagnostic too many. Architecture tests: 367 pass.

A failing row stops at its first difference, so its later variants have not run on this commit. To check the tests themselves, they ran once in a deleted copy outside the repository with the change `15-auditor.md` suggests: all 236 passed. The expected values come from RH3201-002 and RH3201-001, not from that copy. The auditor's suggested change stands in the finding this run was given; it decided no expected value.

## Tests

All in `RH3201EmptyLineBetweenCommentsTests` (`tests/Reihitsu.Analyzer.Test/Clarity/`), under LF and CRLF, each with documentation mode `Parse` and `None`. The first two ignore compiler errors, because a misplaced directive does not compile.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `EmptyLineOfACommentBlockBelowALineWithOtherContentIsNotReported`, 7 rows: `#endregion` behind a statement and behind `}`; `#region`, `#if`, `#pragma`, and a lone `#` behind a statement; `#region` behind a comment | RH3201-002; FC-002, FC-003 | `VerifyDiagnostics` | fail |
| the same test, 5 rows: blank line below the directive, another skipped token, `///` behind a statement, a directive at the start of its line, disabled text | RH3201-002; FC-003 | `VerifyDiagnostics` | pass |
| `EmptyLineNextToSkippedTextIsReported`, 8 rows: the misplaced directive on the line above or below; a comment behind it or behind another skipped token on that line, also on two lines; a comment behind code on the line below the directive | RH3201-001; FC-003 | `VerifyDiagnostics` | pass |
| `EmptyCommentsOnTheLinesOfAnEmptyCommentOnTwoLinesAreReportedAndRemoved`, new row "Text between two comments on two lines" | RH3201-001, SHARED-FIX-002 | `VerifySingleFixesAndFixAll` | pass |

Each row of the first test runs with `// First.` and with a comment on two lines as the first comment, and with `//`, `/* */`, and an empty comment on two lines followed by either of them as the empty line. The last two are the "joined block" member of the finding.

`VerifyDiagnostics` has a new optional parameter for the compiler diagnostics; its other callers keep `CompilerDiagnostics.Errors`, the default of the test framework.

## Not covered, and why

- **The fix on a source with a misplaced directive**: the repair changes only which comments are reported; the fix is unchanged and pinned by the existing tests.
- **`int _a; #if true` as a member**: the finding names it with a field; the rows use a statement. The analyzer reads the skipped text of both in `AddTriviaList`, without looking at the node it belongs to.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3201"`
- `scripts/test.sh --project architecture`

## Follow-up candidates

_None._
