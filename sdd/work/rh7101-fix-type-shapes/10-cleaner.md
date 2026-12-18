Role: cleaner
Commit: see git log
Verdict: clean

Repair round 1. My prompt carried no intended fix or verdict to ignore.

## Formatted
_None._ The formatter changed 0 of 2 files.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| Finding 1 (doc) | `ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)` summary | Now says a context fix asks about the context, and asks the pair form about target and context together where the field split splits the target; agrees with SHARED-FIX-010 / FMT-UNSUP-007 |
| Finding 2 (1) | `ReihitsuFormatter.SplitField.cs` type summary | Duplicate summary replaced by one naming the split-field path |
| Finding 2 (2) | same | Removed unused usings Tasks, DocumentationComments, Precheck, UsingDirectives (Data, Data.Enumerations, Pipeline kept, build is clean with them) |
| Finding 2 (3) | `FindCorrespondingNode` | Moved to `ReihitsuFormatter.cs`, where its only caller is |
| Finding 2 (4) | `FormatSplitFieldInContext` remarks | Long line rewrapped |

## Unresolved
_None._

## Checks
scripts/build.sh: Build succeeded, 0 Warning(s), 0 Error(s). Focused tests: ReihitsuFormatterFieldSplitTests run (see report).

## Follow-up candidates
_None._
