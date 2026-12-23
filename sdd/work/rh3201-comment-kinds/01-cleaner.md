Role: cleaner
Commit: f31fd05
Verdict: clean

## Formatted
- tests/Reihitsu.Analyzer.Test/Base/AnalysisCostVerifier.cs
- tests/Reihitsu.Analyzer.Test/Base/CommentPositionAnalyzerBaseCostTests.cs
- tests/Reihitsu.Analyzer.Test/Clarity/RH3201CommentsMustContainTextAnalysisCostTests.cs

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- scripts/build.sh: Build succeeded, 0 Warning(s), 0 Error(s)
- scripts/format.sh --check over the 9 changed C# files: 0 of 9 file(s) need formatting
- TEXT-ONLY PROOF: PASS - base=862e6db head=worktree - 3 changed file(s) (0 non-compiled, 3 C# comment/layout-only); xml-doc impact: none
- analyzer, FullyQualifiedName~RH3201|FullyQualifiedName~CommentPosition: 254 passed, 0 failed
- architecture: 367 passed, 0 failed
- selfhosting, Name~RH2008|Name~RH2111: 16 passed, 0 failed
- cost, alone, same filter as analyzer: 8 passed, 0 failed (the formatter project has no test matching the filter)

## Follow-up candidates
_None._
