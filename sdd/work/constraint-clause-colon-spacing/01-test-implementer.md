Role: test implementer
Commit: 6fa112f697a4ca57de6c9666be64d3f9cb9505b2
Verdict: tests written

Repair round 2. Both test methods RH2010 reported are split by behavior, so each stays below the limit of 10. Every data row, expected value, and requirement tag is kept; no suppression and no configuration change.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH6028…AnalyzerTests.AGapOfNoOrRepeatedSpacesIsReportedAndBecomesOneSpace` (5 rows) | RH6028-001, RH6028-003, RH6028-004 | `VerifyCodeFixWithEndOfLine`, LF and CRLF, through the private `VerifyGapIsReportedAndBecomesOneSpace` | pass |
| `RH6028…AnalyzerTests.AGapWithOtherWhitespaceIsReportedAndBecomesOneSpace` (9 rows) | RH6028-001, RH6028-003, RH6028-004 | as above | pass |
| `SpacingNextToCommentsTests.VerifyGapWithACommentBehindAKeywordOrCommaIsNotReported` (8 rows) | SHARED-SPACING-001 | `AssertGapWithACommentBehindTheTokenIsNotReported` | pass |
| `SpacingNextToCommentsTests.VerifyGapWithACommentBehindAColonIsNotReported` (3 rows) | SHARED-SPACING-001 | as above | pass |

The first two replace `AGapOtherThanOneSpaceIsReportedAndBecomesOneSpace` (14 rows); its body moved unchanged into the private helper. The last two replace `VerifyGapWithACommentBehindAKeywordCommaOrColonIsNotReported` (11 rows). No Markdown file outside this folder names the replaced methods.

## Evidence

| Run | Before | After |
|---|---|---|
| Self-hosting row `AnalyzerReportsNoViolationsOnOwnSourceCode ("RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer")` | failed, 2 violations: 14 rows at `RH6028…Tests.cs:194`, 11 rows at `SpacingNextToCommentsTests.cs:108` | passed |
| Self-hosting filter run, with the line-count rows (RH2008, RH2111) | 26 passed, 1 failed (the row above) | 33 passed, 0 failed; 6 more rows selected, the formatter rows of the two changed files |
| `RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyAnalyzerTests` | 83 passed | 83 passed |
| `SpacingNextToCommentsTests` | 99 passed | 99 passed |
| Architecture tests | not run | 375 passed |

The Release build has no warnings, and the format command changed neither file.

## Not covered, and why

No new case: the repair changes no behavior.

## Commands

```shell
scripts/test.sh --no-build --project selfhosting --filter "Name~RH2010|Name~RH2008|Name~RH2111|Name~RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyAnalyzerTests|Name~SpacingNextToCommentsTests"
scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyAnalyzerTests"
scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~SpacingNextToCommentsTests"
scripts/test.sh --no-build --project architecture
```

The run before the change used the first filter without its last two terms.

## Follow-up candidates

_None._
