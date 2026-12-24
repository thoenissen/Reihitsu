Role: implementer
Commit: 70c236e (base; the change and this handover are the commit on top of it)
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Playground/PlaygroundUnknownNames.cs` | `IsPartOfNumericTest` climbs from an operator only through parentheses, `~`, and other unbound `&`, `\|`, `^`, instead of through every ancestor. An operator in a call, index, or lambda inside an operand is therefore judged on its own. XML summary updated. | PLAY-024 |

A cast between the operators ends the climb and shows the line, as PLAY-024 reads; no code names it.

## Policy owners
`rg IsPartOfNumericTest src`: one owner, `PlaygroundUnknownNames`.

## Production diff size
Run before this change: 19 files changed, 1906 insertions(+), 111 deletions(-). This change: 1 file, 6 insertions(+), 3 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project playground --filter "FullyQualifiedName~ComplexityUnknownTypeTests"`: 102 passed, 0 failed. The failing state before the change was taken from `11-test-implementer.md`, not run again.
- `scripts/test.sh --configuration Debug --project playground`: 381 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, 0 failed.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
