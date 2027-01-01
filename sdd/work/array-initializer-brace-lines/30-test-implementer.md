Role: test implementer
Commit: 107bb582d9b016437e8e2845263637e1521b4426
Verdict: tests written

Repair of row 19 of *Decisions taken* in `00-lead.md`. In `tests/Reihitsu.Analyzer.Test/Formatting/RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCodeFixTests.cs`, the 11 data rows of one test moved, in the same order and with the same text, into the static property `ExpressionPositions`, which the test reads through `[DynamicData]`, as `documentation/rules/RH2010.md` recommends for cases that belong together. Test name, body, assertion, and requirement tag are unchanged.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ArrayIsLaidOutFromItsOwnColumnInEveryStatement` (11 cases) | RH5310-005 | `VerifyFix` | passes |

## Limits checked

- RH2010 (10 data rows): no other test method in the test files the run adds or changes exceeds it; the next largest is `CommentOnALineTheFixChangesWithholdsIt` with 9.
- RH2111 (3000 lines of code in a test type): the longest changed test file, `ArrayInitializerBraceLineTests.cs`, has 1736 lines in total; the file changed here has about 1035.

## Results

Run in a separate worktree at 0dc47d8 plus this test change, without the spec author's two later commits:

- `scripts/format.sh` on the file: nothing to format.
- `scripts/build.sh`: 0 warnings, 0 errors.
- The changed class: 47 passed, 0 failed.
- Self-hosting rows of RH2010 and RH2111: 19 passed, 0 failed. A first run of the RH2010 rows failed because `Reihitsu.Tooling` was not restored in the new worktree; the run after `scripts/build.sh` passed.
- Architecture tests: 375 passed, 0 failed.

## Not covered, and why

No new test: the repair changes only how the cases are supplied.

## Commands

```shell
scripts/build.sh
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCodeFixTests"
scripts/test.sh --no-build --project selfhosting --filter "Name~RH2010|Name~RH2111"
scripts/test.sh --no-build --project architecture
```

## Follow-up candidates

_None._
