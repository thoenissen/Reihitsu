Role: test implementer
Commit: the commit that adds this file (parent 8f45a83)
Verdict: tests written

Merge repair for decision 15. The Release build is green again. No production code is changed, nothing is suppressed, no test is dropped or weakened.

## Tests

`RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.cs` is byte-identical to `origin/main`. The two tests this run had added there are now in `RH3202ExpressionStyleMethodsShouldNotBeUsedMaximumLineLengthTests` (same folder), line for line as before (`diff` against the lines this run had added).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixLeavesALineOverTheConfiguredMaximumLineLengthOnOneLine` (LF, CRLF), moved | SHARED-FIX-014 | `Verify` with a `reihitsu.json` of 80 | passes |
| `VerifyFixJoinsTheOrderingsOfAClauseWhateverItsLength` (LF, CRLF), moved | SHARED-FIX-014, FMT-BREAK-075 | same | passes |
| `FixAllCorrectsEveryDiagnostic`, inherited; its scenario is new: two calls, each longer than the configured 80, stay on one line | SHARED-FIX-001, SHARED-FIX-002 (tags of the base class) | `BatchCodeFixTestsBase` | passes |
| `CodeFixProvidesFixAllProvider`, inherited | none | same | passes |

The base class requires a Fix All scenario of every derived class; its expected text follows the SHARED-FIX-014 example. It was not run against a changed formatter, so it is not shown to fail.

## RH3202 test count

| Tree | Tests |
|---|---|
| `origin/main`, run in a worktree | 255 |
| This run: 4 moved cases and the 2 inherited tests of the new class | 6 |
| This branch | 261, all pass |

## Results

- `scripts/build.sh`: 0 warnings, 0 errors.
- Architecture tests: 331 passed.
- Self-hosting tests: 7073 passed, 1 failed: `WorkingDocumentsDirectoryContainsNoFiles`, expected while `sdd/work` exists.
- No other test of these runs fails since the merge. The other test projects, and the analyzer tests outside RH3202, were not run.

## Not covered, and why

No matrix: no production condition changes. No text of the repository outside `sdd/work` names a moved test or its place. `05-test-implementer.md` still names the old class.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3202"`
- `scripts/test.sh --project architecture`
- `scripts/test.sh --project selfhosting`

## Follow-up candidates

_None._
