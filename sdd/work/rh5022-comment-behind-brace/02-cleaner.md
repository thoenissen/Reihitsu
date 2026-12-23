Role: cleaner
Commit: 97c371622140f2b2d7b2dfd15e78351bd641e55c
Verdict: clean

## Formatted
Layout only (wrapping at 150 characters); `scripts/format.sh --check` over the 29 changed C# files afterwards: 0 need formatting.

- `src/Reihitsu.Core/TokenGapAnalysis.cs`
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalysisCostTests.cs`
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5022OpeningBraceMustNotBeFollowedByBlankLineCommentBehindBraceTests.cs`
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5031RegionDirectivesShouldBePrecededByABlankLineAnalyzerTests.cs`

## Warnings resolved
_None._ The Release build had no warnings.

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `TEXT-ONLY PROOF: PASS — base=6644f26 head=worktree — 6 changed file(s) (2 non-compiled, 4 C# comment/layout-only); xml-doc impact: none` (run before the formatting commit).
- All test runs `--no-build` on that Release build. The first three ran at the same time; the cost run ran after them, because cost tests need an idle machine.
  - `--project architecture`: 367 passed, 0 failed.
  - `--project analyzer`, classes RH5022 CommentBehindBrace and RH5031 analyzer tests: 86 passed, 0 failed.
  - `--project selfhosting`, `Name~RH2008|Name~RH2111` plus `Name~<file name>` for the 12 changed files under `src/`: 62 passed, 0 failed.
  - `--project cost`, class RH5022 AnalysisCostTests: 3 passed, 0 failed (no match in the formatter test project, as expected).

## Follow-up candidates
_None._
