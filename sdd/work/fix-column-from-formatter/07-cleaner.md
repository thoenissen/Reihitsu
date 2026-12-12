Role: cleaner
Commit: see git log
Verdict: clean

## Formatted
_None._ (formatter changed 0 files)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| none | | |

Decision 13: the `IsIndentingAncestor` summary in `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` said "the code fixes in Reihitsu.Analyzer.CodeFixes" read the anchor column; now only the attribute-placement code fixes do. Comment corrected.

## Unresolved
_None._

## Checks
- scripts/build.sh: 0 Warning(s), 0 Error(s)
- text-only proof: PASS, 1 C# comment/layout-only file (documentation trivia)
- Focused tests not run: comment-only change.

## Follow-up candidates
_None._
