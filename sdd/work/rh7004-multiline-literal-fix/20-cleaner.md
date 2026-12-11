Role: cleaner
Commit: (this commit)
Verdict: clean

## Formatted
_None._ `scripts/format.sh` over the six changed C# files: 0 of 6 reformatted.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| none (decision 20 hint) | `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider.cs`, summary of `TryCreateChanges` | Re-wrapped the ragged summary lines to the column of the neighbouring lines; words unchanged |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7004"`: Passed: 193, Failed: 0.
- `TEXT-ONLY PROOF: PASS — base=4e3f1f6 head=worktree — 1 changed file(s) (0 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`

## Follow-up candidates
_None._
