Role: cleaner
Commit: 9c43f93 (plus this commit)
Verdict: clean

## Formatted
_None._

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| Auditor finding #1 (unused using, not a build warning) | tests/Reihitsu.Formatter.Test/Regression/Spacing/VerbatimIdentifierKeywordSpacingTests.cs:5 | Removed `using Microsoft.CodeAnalysis.CSharp.Syntax;` |

## Unresolved
_None._

## Checks
scripts/format.sh: Formatted 0 of 1 file(s). scripts/build.sh: 0 Warning(s), 0 Error(s). Focused tests VerbatimIdentifierKeywordSpacingTests: see report line.

## Follow-up candidates
_None._
