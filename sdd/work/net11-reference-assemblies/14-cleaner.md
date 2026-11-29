Role: cleaner
Commit: see the commit that adds this file
Verdict: clean

Prompt carried no intended fix or verdict; none used. Scope: decision 8 of `00-lead.md`, finding #3 of `13-auditor.md`.

## Formatted
_None._ `scripts/format.sh` formatted 0 of 4 files.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| IDE0005 (unused using, made unused by the PR) | `Base/CompiledAssemblyReference.cs` line 9; `Formatting/RH5307...Tests.cs` line 6; `Naming/RH4102...Tests.cs` line 14; `Shared/CodeFixInteractionTests.cs` line 4 (all under `tests/Reihitsu.Analyzer.Test/`) | Deleted `using Microsoft.CodeAnalysis.Testing;` |

## Unresolved
_None._

## Checks
Set command: in scratch worktrees of the head and of `origin/main`, append `[*.cs]` / `dotnet_diagnostic.IDE0005.severity = warning` to `.editorconfig` (scratch only), then `dotnet build tests/Reihitsu.Analyzer.Test -c Debug -p:EnforceCodeStyleInBuild=true -p:GenerateDocumentationFile=true -p:TreatWarningsAsErrors=false`, filter IDE0005 lines to the 15 changed C# files of `git diff --name-only origin/main...HEAD` (all in the analyzer test project; no other project's files changed).
- Before: 6 lines in changed files: the four above, plus RH1001 line 3 and `CodeFixWarningWaveCheckTests` line 5, both also reported on `origin/main` (pre-existing, left alone).
- After: only those 2 pre-existing lines remain.
- `scripts/build.sh`: 0 Warning(s), 0 Error(s).
- Analyzer tests RH5307, RH4102, CodeFixInteractionTests: Passed 117, Failed 0.
- Analyzer configuration unchanged in the commit.

## Follow-up candidates
`Reihitsu.Analyzer.Test` does not enforce IDE0005 (183 unused directives); a build never reports the class.
