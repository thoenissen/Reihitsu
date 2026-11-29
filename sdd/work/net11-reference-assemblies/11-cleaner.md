Role: cleaner
Commit: see git log (this commit)
Verdict: clean

Ignored any intended fix in the prompt; worked from 00-lead.md and 10-auditor.md finding 2.

## Formatted
_None._

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| Unused directive (auditor finding 2) | tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs line 7 | Deleted `using Microsoft.CodeAnalysis.Testing;` |

Other changed C# files: the only other added usings (`System.IO`, `Microsoft.CodeAnalysis.Testing` in TestReferenceAssemblies.cs; `Reihitsu.Analyzer.Test.Base` in CodeFixWarningWaveCheckTests.cs) are used.

## Unresolved
_None._

## Checks
scripts/build.sh: 0 Warning(s), 0 Error(s). RH5404 tests: Passed 48, Failed 0.

## Follow-up candidates
_None._
