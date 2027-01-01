Role: cleaner
Commit: 5643fb7bccea99bfef55fb0b3b4073869adb1161
Verdict: clean

## Comment change
Finding 1 of `12-auditor.md`, code half: the summary of `TryCreateChanges` in `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider.cs` no longer says where the skipped text would end up; it states the refusal and points to RH7004-009. `sdd/specs/` is not touched by this role.

## Formatted
_None._ (`Formatted 0 of 1 file(s).`)

## Warnings resolved
_None._

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/verify-text-only.sh --base 5643fb7bccea99bfef55fb0b3b4073869adb1161 --head worktree`: `TEXT-ONLY PROOF: PASS — base=5643fb7 head=worktree — 3 changed file(s) (2 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`
- No test run; the validator runs the full set next.

## Follow-up candidates
_None._
