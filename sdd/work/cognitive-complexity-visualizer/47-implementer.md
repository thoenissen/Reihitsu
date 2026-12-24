Role: implementer
Commit: the commit that adds this file
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Playground/PlaygroundUnknownNames.cs` | #9: the arms for `QualifiedNameSyntax` and `AliasQualifiedNameSyntax` in `GetMarkedName` are deleted, and its summary and `<returns>` say what is left | PLAY-022 |
| same | #10: `<returns>` of `GetUndeclaredType` and `ReadOperand` say "by the name the compiler reports or the code writes" | PLAY-024 |

The code that finding 8 names is unchanged. That the two arms are not needed rests on the measurement in `45-auditor.md` and on the test class; I did not repeat the mutations.

## Policy owners
Unchanged since `41-implementer.md`: only `PlaygroundUnknownNames`.

## Production diff size
This round: 1 file, 5 insertions, 6 deletions; no new type. The run before it: 19 files, 1611 insertions, 106 deletions under `src`.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project playground --filter "FullyQualifiedName~ComplexityUnknownTypeTests"`: 337 of 337, no warning in the build.
- The architecture tests were not run, as the lead limited this round to the class above.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
