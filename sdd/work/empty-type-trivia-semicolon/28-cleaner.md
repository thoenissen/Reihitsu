Role: cleaner
Commit: see git log (this commit)
Verdict: clean

## Formatted
_None._

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| Finding #7 (code comment) | `src/Reihitsu.Analyzer.CodeFixes/Base/EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase.cs`, summary of `HasDocumentationCommentBehindSemicolon` | The summary now says the line ends at the first end-of-line trivia (a line break between two trivia, outside a comment), and that a line break inside a delimited comment does not end it, as SHARED-EMPTY-012 states. |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: 0 Warning(s), 0 Error(s)
- `TEXT-ONLY PROOF: PASS — base=ccd5db9 head=worktree — 6 changed file(s) (5 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`
- Focused tests not run: comment text only.

## Follow-up candidates
_None._
