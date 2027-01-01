Role: test implementer
Commit: 8ebd16e
Verdict: tests written

Correction of the three disputed tests (decisions 17 and 18). No input, expected diagnostic, or expected fixed code changed, and no case needs another expected value. No production code and no shared test helper changed. The prompt carried the lead's decisions on the disputes, no intended fix of production code, no suspected cause, and no hoped-for verdict.

## thoenissen/Reihitsu#1271

### Tests

All rows run under LF and CRLF. The requirement tags are unchanged.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5303…CodeInFrontTests.ExpressionsOfAComplexElementBehindOtherCodeAreReportedAndFixed` | SHARED-INIT-002, RH5303-003, RH5303-004, RH5303-005 | `VerifyFixAllInOneIterationWithEndOfLine`, single-fix count 1 instead of 2 | passes |
| `RH5303…CodeInFrontTests.BracesAndTheFirstExpressionOfAComplexElementBehindOtherCodeAreReportedAndFixed` | SHARED-INIT-002, RH5303-003, RH5303-004, RH5303-005 | the same, count 1 instead of 2 | passes |
| `RH5301…AssignedInitializerTests.TheFixOfAMisplacedBraceLaysOutTheAssignmentInsideAReportedObjectCreation` | RH5301-001, RH5301-004, SHARED-FIX-010 | `Verify`, `TryApplyCodeFixAtAsync`, `VerifyNoCodeFixIsOffered` | passes |

- **The count of 1** follows from RH5303-005: the fix lays out the reported object creation, the complex elements in it included.
- **The RH5301 test** replaces `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` by its parts:
  - `Verify` with the same settings as that helper: the marked diagnostics before and after, one single fix, one Fix All iteration.
  - The raw-text comparison, line endings included, now applies the fix at the assignment. `TryApplyCodeFixAtAsync` builds its diagnostic from a location and does not run the analyzer; the `Verify` call in front of it covers the diagnostic the analyzer reports.
  - `VerifyNoCodeFixIsOffered` on the result: the object creation stays reported and no diagnostic has a fix. The helper checked only the first diagnostic.

### Each test fails when its behavior breaks

Checked by temporary edits of the production code, one build per row, run on the three tests alone and reverted with `git checkout`.

| Edit | RH5303 tests (4 rows) | RH5301 test (2 rows) |
|---|---|---|
| `IsAlignedAt` ignores code in front of a token | fail, diagnostics of the test state | see next row (same build) |
| RH5301 fix of a misplaced brace lays out the object creation around the assignment | see previous row | fail, iterative code fix application |
| RH5303 fix lays out only the complex element | fail, `Expected '1' iterations but found '2' iterations` | see next row (same build) |
| RH5301 fix without its `FindUnsupportedSyntax` check | see previous row | fail, `Expected '1' iterations but found '2' iterations` |
| RH5301 does not judge assigned initializers | not reached, pass | fail, diagnostics of the test state |

Every failure came from the verifier run, which comes first, so the raw-text comparison and the last check of the RH5301 test were not seen failing on their own.

### Not covered, and why

Nothing new: the correction adds no case. See `05-test-implementer.md`.

### Commands

```shell
scripts/test.sh --project analyzer --configuration Debug --filter "FullyQualifiedName~RH5301|FullyQualifiedName~RH5303|FullyQualifiedName~RH5304"
scripts/test.sh --project architecture --configuration Debug
```

Results with the production code restored: analyzer 400 passed, 0 failed; architecture 375 passed, 0 failed.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2052

Nothing to correct: none of the three tests covers a shape of this issue alone. Its tests from `05-test-implementer.md` are in the filter above and pass.
