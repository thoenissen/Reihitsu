Role: cleaner
Commit: see git log
Verdict: clean

The prompt carried no intended fix; none was used.

## Formatted
_None._ Formatter ran on both files and changed nothing further.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| Audit finding 3 (comment) | `JoinedGap.cs` type summary and `RefTypeKeyword` summary | Now say FMT-UNSUP-024 refuses wherever the type stands |
| Audit finding 4 (comment) | `CliDeclarationKeywordAndDesignationCommentEndToEndTests.cs`, `RefTypeUsingAliasSource` and `RefTypeTypeofSource` summaries | Dropped "The auditor's example of" |

## Unresolved
_None._ `sdd/formatter-architecture.md` is the spec author's.

## Checks
TEXT-ONLY PROOF: PASS — base=7015113 head=worktree — 4 changed file(s) (2 non-compiled, 2 C# comment/layout-only); xml-doc impact: 2 file(s). The two non-compiled files were the lead's uncommitted work files; no build or tests run (comments only).

## Follow-up candidates
_None._
