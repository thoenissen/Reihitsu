Role: cleaner
Commit: 9279bd0faa076f8e6f53d511b96b2d094098222e
Verdict: clean

Follow-up to 15-auditor.md, for its hint. The prompt named the hint and the requirement; no suspected cause or hoped-for verdict.

## Formatted
_None._

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Comment extended (hint in 15-auditor.md)
The XML summary of `KeepsTheTokensApart` in `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3201CommentsMustContainTextCodeFixProvider.cs` now also names the conditional directive case, worded as the permission in RH3201-010 ("can be withheld"). No new compile run of an example.

## Unresolved
_None._

## Checks
- `scripts/format.sh` over the 4 changed C# files: formatted 0 of 4
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s)
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3201"`: Passed 405, Failed 0
- `scripts/test.sh --project architecture`: Passed 368, Failed 0
- `scripts/verify-text-only.sh --base c64b1ce --head worktree`: `TEXT-ONLY PROOF: PASS — base=c64b1ce head=worktree — 5 changed file(s) (4 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`

## Follow-up candidates
_None._
