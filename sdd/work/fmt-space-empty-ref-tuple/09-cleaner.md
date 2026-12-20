Role: cleaner
Commit: d3856be
Verdict: clean

## Formatted
_None_ (the formatter changed only HorizontalSpacingRewriter.cs after my own edit).

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| S3267 (x2) | HorizontalSpacingRewriter.cs, BuildTrailingTriviaBehindLabelColon and BuildLeadingTriviaBehindLabelColon | Moved the whitespace filter into `.Where(...)` on the foreach source |

## Unresolved
_None._

## Checks
scripts/build.sh: Build succeeded, 0 Warning(s), 0 Error(s).
Formatter tests filter Spacing: Passed 668, Failed 0.

## Follow-up candidates
_None._
