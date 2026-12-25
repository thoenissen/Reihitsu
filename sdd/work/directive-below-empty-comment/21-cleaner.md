Role: cleaner
Commit: 322a95a51b7949599504af444fb4ca85021cba66
Verdict: clean

Follow-up to decision 11 of 00-lead.md and 20-spec-author.md. The prompt named the summary to align; no suspected cause or hoped-for verdict.

## Formatted
_None._

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Comment aligned
The XML summary of `KeepsTheTokensApart` in `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3201CommentsMustContainTextCodeFixProvider.cs` now words the directive case as the second paragraph of RH3201-010 does: a directive of any kind between the token in front of the comment and the token after it, or the end of the file. No new compile run of an example.

## Unresolved
_None._

## Checks
- `scripts/format.sh` over the changed C# files: Formatted 0 of 4 file(s)
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s)
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3201"`: Passed 405, Failed 0
- `scripts/test.sh --project architecture`: Passed 368, Failed 0
- `scripts/verify-text-only.sh --base 75abc61 --head worktree`: `TEXT-ONLY PROOF: PASS — base=75abc61 head=worktree — 5 changed file(s) (4 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`

## Follow-up candidates
_None._
