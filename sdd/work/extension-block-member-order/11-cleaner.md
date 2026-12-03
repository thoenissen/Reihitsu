Role: cleaner
Commit: see the commit that adds this file
Verdict: clean

My prompt carried no intended fix; I re-derived the wording from the code. `GetOwningTypeDeclaration` returns any innermost `BaseTypeDeclarationSyntax`, which covers class, struct, interface, record, record struct, union, enum, and extension block.

## Formatted
_None._

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| Auditor finding #1 (FC-031) | `src/Reihitsu.Core/RegionDirectiveUtilities.cs`, summary of `GetOwningTypeDeclaration` | Summary names the innermost base type declaration and adds "union" to the list |

## Unresolved
_None._

## Checks
- `scripts/format.sh`: Formatted 0 of 1 file(s).
- `TEXT-ONLY PROOF: PASS — base=13812b0 head=worktree — 3 changed file(s) (2 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`

## Follow-up candidates
_None._
