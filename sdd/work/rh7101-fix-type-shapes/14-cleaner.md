Role: cleaner
Commit: see git log
Verdict: clean

## Formatted
_None._ (formatter changed 0 of 3 files)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| none | | Doc comments in ReihitsuFormatter.cs (returns clause, FindUnsupportedSyntax(SyntaxNode) and (SyntaxNode, SyntaxNode) summaries) and PrecheckPhase.cs cite SHARED-FIX-010 instead of restating the query form; four unused usings removed and the FormatSplitFieldInContext remark rewrapped in ReihitsuFormatter.SplitField.cs |

## Unresolved
_None._

## Checks
Release build: 0 Warning(s), 0 Error(s).
Text-only proof: `TEXT-ONLY PROOF: FAIL ... 1 of 8 changed file(s)`. The only flagged file is ReihitsuFormatter.SplitField.cs, because the tool compares tokens and the removed usings are tokens ("token stream differs (at index 45: Data became Pipeline)"). The change there is the four unused using directives (the auditor showed the build clean without them) and comment rewrap; the other two files are text-only (documentation trivia only). No compiled behavior changed.

## Follow-up candidates
_None._
