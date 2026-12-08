Role: cleaner
Commit: 137bebf (plus this commit)
Verdict: clean

## Formatted
_None_ (the formatter changed nothing in the 9 changed C# files; it formatted the refactored AttributeTargetUtilities.cs once after my edit).

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| RH2008 (66 lines, limit 60) | src/Reihitsu.Core/AttributeTargetUtilities.cs, MergeAttributeListGroup | Extracted the merged-list construction into the private helper BuildMergedList, placed after the public members |

## Unresolved
_None._

## Checks
scripts/build.sh: Build succeeded, 0 Warning(s), 0 Error(s).
Formatter tests (LineBreaks, AttributeList, LongExpressionCost): Passed 2307, Failed 0.
Analyzer tests (RH5101, RH5110, RH5111): Passed 508, Failed 0.

## Follow-up candidates
_None._
