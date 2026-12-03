Role: cleaner
Commit: see git log (commit after 007314b)
Verdict: clean

## Formatted
_None._ (`scripts/format.sh` over the 4 changed C# files and the Core file: 0 changed.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | |

Decision 4: the doc comment of `RegionDirectiveUtilities.GetOwningTypeDeclaration` in `src/Reihitsu.Core/RegionDirectiveUtilities.cs` now lists the extension block among the declaration kinds returned.

## Unresolved
_None._

## Checks
- `scripts/build.sh`: 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~ExtensionBlockTests"`: Passed, 38 of 38.
- `TEXT-ONLY PROOF: PASS — base=007314b head=worktree — 1 changed file(s) (0 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`

## Follow-up candidates
_None._
