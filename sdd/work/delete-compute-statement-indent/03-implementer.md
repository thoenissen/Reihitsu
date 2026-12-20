Role: implementer
Commit: 54844b8
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the lead's recorded decisions 3 and 4, which I carried out.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` | Deleted `ComputeStatementIndentLevel` (pass-through to `ComputeIndentLevel`) and its summary | Issue #2288; no requirement (Core is internal) |
| `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` | `ComputeIndentLevel` summary: cref retargeted from the deleted method to `GetIndentingScopeRange` (which states why initializers and anonymous objects are omitted); moved in the deleted summary's contrast with `ComputeBaseIndentLevel` | Decision 4, FC-031 |
| `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` | `HasAnchorScopeAncestor` summary: cref `ComputeStatementIndentLevel` replaced by `ComputeIndentLevel`; the sentence still holds for it (same model) | Decision 4, FC-031 |

## Policy owners
No policy changes. `rg -n "ComputeStatementIndentLevel" --glob '!sdd/work/**' .` finds nothing after the change; `ComputeIndentLevel` remains the single owner of the full-tree statement/node indent level.

## Production diff size
`git diff --shortstat` over `src`: 1 file changed, 4 insertions(+), 17 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
```shell
scripts/format.sh src/Reihitsu.Core/SyntaxIndentationUtilities.cs                                                 # Formatted 0 of 1 file(s)
scripts/build.sh                                                                                                  # Release, 0 Warning(s), 0 Error(s)
scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.SyntaxIndentationUtilitiesTests"   # Passed 15, Failed 0
scripts/test.sh --project architecture                                                                            # Passed 331, Failed 0
```
No red state existed (deletion of an unreferenced method; see `02-test-implementer.md`). The Release build was run instead of Debug so `TreatWarningsAsErrors` would catch any dangling cref.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
