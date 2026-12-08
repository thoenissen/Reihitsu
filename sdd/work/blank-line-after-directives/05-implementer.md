Role: implementer
Commit: (this commit; see `git log` for the "Make statement blank-line fixes insert behind directives that open the gap" commit)
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The change follows SHARED-STMT-006 and SHARED-STMT-004 as amended in 6dd6842 and the tests of 224bf54.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Base/StatementShouldBePrecededByABlankLineCodeFixProviderBase.cs` | `ApplyCodeFixAsync` passes `behindLeadingDirectives: SyntaxTriviaUtilities.IsFollowedByDirective(firstToken.LeadingTrivia)` instead of `false`; XML summary states the two placements | SHARED-STMT-006, SHARED-STMT-004 |
| `src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs` | Doc of the `behindLeadingDirectives` parameter names SHARED-STMT-006 next to SHARED-AFTERBRACE-001; no code change | SHARED-STMT-006 |

The `behindLeadingDirectives` flag stays (decision 3 in `00-lead.md` left it to the implementer): RH5030 and RH3208 keep passing `true` unconditionally (SHARED-AFTERBRACE-001, unchanged), the statement base now passes the condition. The placement itself is the existing `SyntaxTriviaUtilities.FindIndexAfterLeadingDirectives`, the same index the formatter's `BlankLineEditor` uses for FMT-BLANK-016. The flag only affects the branch where a line break already separates the token from the previous one; the shared-line branch is unchanged, and there the leading trivia cannot open with a directive (a directive starts its own line). No directive kind is singled out.

## Policy owners
- "Is the first content trivia a directive": `rg -n "IsFollowedByDirective" src` — owner `SyntaxTriviaUtilities.IsFollowedByDirective` (Reihitsu.Core); also used by `StatementShouldBeFollowedByABlankLineAnalyzerBase{TStatement}`. Reused, no copy written.
- "Index behind the last directive": `rg -n "FindIndexAfterLeadingDirectives" src` — owner `SyntaxTriviaUtilities.FindIndexAfterLeadingDirectives`; callers `BlankLineCodeFixUtilities.TryInsertBlankLineBefore`, `BlankLineEditor` (two sites). Reused through the existing flag.
- Blank-line insertion in front of a statement: `rg -n "TryInsertBlankLineBefore" src` — owner `BlankLineCodeFixUtilities`; callers the statement base, RH5030, RH3208.

## Production diff size
`git diff --shortstat -- src` before commit: 2 files changed, 10 insertions(+), 3 deletions(-). No new type, no new public member.

## Deleted special cases
_N/A._

## Tests run
- `scripts/build.sh --configuration Debug` — 0 warnings, 0 errors.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5002IfStatementsShouldBePrecededByABlankLineAnalyzerTests|FullyQualifiedName~RH5008ReturnStatementsShouldBePrecededByABlankLineAnalyzerTests"` — Passed: 115, Failed: 0 (the 39 formerly red cases and the 5 comment-opened cases all green).
- `scripts/test.sh --configuration Debug --project analyzer` — Passed: 14011, Failed: 0.
- `scripts/test.sh --configuration Debug --project architecture` — Passed: 282, Failed: 0.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._ The two in `00-lead.md` (RH5011, RH5030 comment-opened gap) stand unchanged.
