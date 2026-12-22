Role: implementer
Commit: 807d922
Verdict: tests pass

Repair round 1; worklist: finding 1 of 04. Only Markdown changed.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/README.md` | The paragraph on started apps names the proof inside `lane-check.sh` as the exception: its build errors are hidden like its warnings, and the script continues and classifies C# files by path. The paragraph on parallel runs no longer says that a proof lost inside `lane-check.sh` names the file | finding 1, decision 7 |

The header of `scripts/lane-check.sh` does not make the wrong statement: it says nothing about build output or a failing build of the proof. The comment at the proof call already says that a tool error leaves every C# file classified by its path. The script is unchanged.

## Policy owners
_N/A._ No policy changed.

## Production diff size
No file under `src` changed. Delta of the round: `scripts/README.md`, two paragraphs.

## Deleted special cases
_N/A._

## Tests run
- With a temporary `dotnet` stand-in on `PATH` that fails only the build of `verify-text-only.cs`: `scripts/lane-check.sh tooling --head worktree --no-install` exited with `0`, printed `TEXT-ONLY PROOF: not available (exit code 2)` and the lane report, and left standard error empty. `scripts/verify-text-only.sh --no-install` exited with `2` and showed the error. The README now states this.
- `scripts/test.sh --configuration Debug --project architecture` — 331 passed, 0 failed.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
