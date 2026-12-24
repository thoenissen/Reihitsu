Role: implementer
Commit: e4abedc217733afbf5ae35be9c69585c3dc0b514 (base; the change and this handover are the commit on top of it)
Verdict: tests pass

Repair round 1: decisions 18 and 19. The auditor's suggested changes were not taken over as given; the cause was derived from the code and PLAY-024.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Playground/PlaygroundUnknownNames.cs`, `GetUndeclaredType` | An error type named `var` is no undeclared type: the compiler gives it to a `var` variable whose type it cannot infer. The comment says so. An operator on two such variables is no longer excused, so it causes the line | PLAY-024 |
| the same file, `GetUndeclaredType` and `IsPartOfNumericTest` | Each operator's result is kept (`_undeclaredTypes`, `_numericTests`), as `_operands` does already, so a chain is no longer walked again from each of its operators. Same results | PLAY-024, decision 19 |

## Times

Whole count (`CountAsync`: compile, analyze, look for unknown names) in a console program outside the repository, on .NET 11 and not in a browser; Debug builds of the product code before and after; best of up to 12 fresh compilations, in milliseconds. Two alternating runs, given as "first / second".

| Code | Operands | Before | After |
|---|---|---|---|
| `Kind.A1 \| Kind.A2 \| …` | 50 | 13 / 19 | 6 / 5 |
| | 100 | 84 / 61 | 8 / 7 |
| | 200 | 357 / 364 | 16 / 13 |
| `o.X1 \| o.X2 \| …` | 50 | 12 / 18 | 5 / 5 |
| | 100 | 49 / 53 | 7 / 9 |
| | 200 | 350 / 325 | 14 / 17 |
| `(o.X1 \| …) != 0` | 50 | 4 / 6 | 3 / 4 |
| | 100 | 13 / 14 | 5 / 5 |
| | 200 | 67 / 70 | 9 / 9 |
| `(a & b) & o.X1 & o.X2 & …` | 50 | 16 / 19 | 13 / 15 |
| | 100 | 82 / 95 | 41 / 61 |
| | 200 | 483 / 645 | 208 / 317 |
| statements `x = (a & a) & o.Xi;` | 50 | 14 / 21 | 17 / 20 |
| | 100 | 40 / 46 | 52 / 53 |
| | 200 | 151 / 194 | 184 / 171 |
| known enum (nothing unknown, for comparison) | 200 | 9 / 8 | 11 / 13 |

The first three rows, long flag chains, are close to linear now. The browser was not measured again; the auditor's 6.4 s for 200 flags is its number before the change.

**Left as it is:** the last two shapes with unknown names. No declaration of one name alone changes the total there, so `CanChangeTotal` counts the member again for each different unknown name; the statements are unchanged within the noise. To remove that, the recount would have to cover only the operator tree that a name touches, which needs a new entry into `CognitiveComplexityWalker` that counts one tree, plus care for recursion, which counts once per member. That is more than a small change, for code that nobody is likely to write.

## Policy owners
`rg -n "IErrorTypeSymbol|IsUnknownType" src --type cs`: what an undeclared type is, is decided in `PlaygroundUnknownNames` only.

## Production diff size
Whole run: 19 files changed, 1942 insertions(+), 111 deletions(-). This round: 1 file changed, 42 insertions(+), 9 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project playground --filter "FullyQualifiedName~ComplexityUnknownTypeTests"`: 9 failed and 122 passed before the change; 131 passed after it.
- `scripts/test.sh --configuration Debug --project playground`: 417 passed.
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, run before a last rewording of one condition without a change of behavior; the Playground project ran again after it.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
