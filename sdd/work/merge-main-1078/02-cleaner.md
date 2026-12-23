Role: cleaner
Commit: bf5dd0caa052a4a9553a9eaa5fa3bce7c4ac72f0
Verdict: clean

## Formatted
- src/Reihitsu.Analyzer.CodeFixes/Rules/Spacing/RH6002CommasMustBeSpacedCorrectlyCodeFixProvider.cs
- src/Reihitsu.Analyzer/Rules/Spacing/RH6002CommasMustBeSpacedCorrectlyAnalyzer.cs
- tests/Reihitsu.Analyzer.Test/Shared/SpacingAnalysisCostTests.cs
- tests/Reihitsu.Analyzer.Test/Shared/SpacingNextToCommentsTests.cs
- tests/Reihitsu.Core.Test/AdjacentTokenSpacingUtilitiesTests.cs

The format command of this tree's AGENTS.md ran over all 51 changed C# files, with `--force` because the confirmation prompt cannot be answered without a terminal.

## Warnings resolved
_None._

## Unresolved
_None._

## Checks
- scripts/build.sh: Build succeeded, 0 warnings, 0 errors
- analyzer (RH600x to RH602x, SpacingNextToComments, RemoveWhitespaceRun): 593 passed, 0 failed
- core (AdjacentTokenSpacing): 65 passed, 0 failed
- architecture: 367 passed, 0 failed
- selfhosting (Name~RH2008|Name~RH2111): 16 passed, 0 failed
- cost (ClassName~SpacingAnalysisCostTests): 3 passed, 0 failed (the formatter cost project has no matching test)
- TEXT-ONLY PROOF: PASS — base=37d1a3b head=worktree — 6 changed file(s) (1 non-compiled, 5 C# comment/layout-only); xml-doc impact: none

## Follow-up candidates
_None._
