Role: test implementer
Commit: 4146ec89364c9970feed31b950cbf9554d330969
Verdict: tests written

Follow-up pass: resolution of the merge conflict with `origin/main` (4b65ffc). No test was written or changed in behavior.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.VerifyNoFixIsOfferedForACommentInFrontOfTheOpeningBraceOfAnAccessorList` (this branch, unchanged) | SHARED-FIX-010, FMT-UNSUP-025 | `VerifyNoCodeFixIsOffered` | pass |
| `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.FixGivesTheClosingBraceOfTheNamespaceBehindTheLaidOutTypeALineOfItsOwn` (main, unchanged) | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | pass |

The conflict in `tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs` was two tests added at the same place, interleaved by git; both are kept whole, this branch's first, main's second, at the end of the `Tests` region. `scripts/format.sh` changed nothing.

## Scenarios (bug fix)
_None — no reproduction in this pass._

## Not covered, and why
Nothing new to cover: the merge adds no condition; both tests keep their assertions as each side wrote them.

## Commands
- `scripts/build.sh` — succeeded, 0 warnings (the Release build also checks RH2008/RH2111 with the bump's analyzers).
- `scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~RH5404"` — 375 passed, 0 failed.
- `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"` — 18 passed, 0 failed.

## Follow-up candidates
_None._
