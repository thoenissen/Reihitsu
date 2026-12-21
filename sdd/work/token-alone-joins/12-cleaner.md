Role: cleaner
Commit: see the commit that adds this file
Verdict: clean

## Formatted
_None._ The formatter changed 0 of 48 changed C# files.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| S3358 nested ternary | JoinedGapUtilities.cs, GetUsingDirectiveHeadGap | Extracted the last-keyword choice into `GetLastHeadKeyword` |
| RH2009 complexity 17 | JoinedGapUtilities.cs, GetGapInFrontOf | Extracted the three nested switches into `GetWhenGap`, `GetArrowGap`, `GetOpenBracketGap` |

## Unresolved
_None._

## Checks
- scripts/build.sh: Build succeeded, 0 Warning(s), 0 Error(s).
- scripts/test.sh --project formatter: Failed 1, Passed 11731, Total 11732. The one failure is `CaseKeywordSpacingTests.SpecExampleCommentInTheGapKeepsItsPlaceAndALineBreakIsKept`, which fails on purpose until the spec example is updated.

## Follow-up candidates
_None._
