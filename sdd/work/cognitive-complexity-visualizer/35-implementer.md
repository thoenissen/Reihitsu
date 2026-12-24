Role: implementer
Commit: the commit that adds this file
Verdict: tests pass

The prompt named the rule and decision 24, which is the task. No other fix, cause, or hoped-for verdict was handed to me.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Playground/PlaygroundUnknownNames.cs` | rewritten: PLAY-024's two conditions and five exceptions, read off the compiler's report and the written form | PLAY-024 |
| `src/Reihitsu.Playground/PlaygroundUnknownTypes.cs` | deleted | PLAY-024 |
| `src/Reihitsu.Playground/PlaygroundComplexityCounter.cs` | calls `PlaygroundUnknownNames.CanTotalDiffer` for all judged members of the code | PLAY-024 |
| `src/Reihitsu.Analyzer/Core/CognitiveComplexityWalker.cs` | counting "as if it bound" is gone (`assumedNodes`, `IsAssumed`), and `IsSameMethod`; `IsBooleanOrNullableBoolean` is private again. What RH2009 counts is unchanged | RH2009-003 |
| `sdd/specs/README.md`, `sdd/specs/playground/playground.md` | `PlaygroundUnknownTypes` left the code owners. The owners in `RH2009.md` already match | – |

Deleted with the model: the fitting call and speculative binding, stand-ins and open type arguments, unknown receivers and arguments, where a variable's type comes from, and the second counting. The new class predicts no binding.

How the checks are built, where the spec leaves it open:
- *Resolved*: the compiler gives a symbol, or the reason `LateBound`.
- *Unknown name*: no symbol and no candidate, or `Ambiguous`, on a name that a compiler error points at. The error is asked for because the compiler gives no symbol either for `var`, `nameof`, and the constraints `notnull` and `unmanaged`. No error codes are listed. A probe with about 50 unknown names in different positions found each error on the name itself.
- *Recursion counts already*: read from the shared counting's increments.
- The result for each operator is kept, so a long sequence is not read again for each of its operators. Without that, 200 flags took 358 ms.

## Production lines
| | Before | After |
|---|---|---|
| `PlaygroundUnknownNames` and `PlaygroundUnknownTypes`, all lines | 1011 | 377 |
| the same without comments, blank lines, and lone braces | 386 | 133 |
| `CognitiveComplexityWalker`, all lines | 719 | 684 |

## Times
`CountAsync` in a console program outside the repository, .NET 11, the Debug build, best of 8 compilations, in milliseconds. The "before" values are the "after" column of `27-implementer.md`, measured in another run; both runs were noisy, so read them as the same order of size. The browser was not measured.

| Code | Before | After, two runs |
|---|---|---|
| 200 operands `Kind.A1 \| …` | 115, 57 | 40, 58 |
| 200 operands `o.X1 \| …` | 27, 60 | 35, 42 |
| 200 operands `(o.X1 \| …) != 0` | 11, 16 | 37, 40 |
| 200 operands `Id(o.X) \| …` | 48, 41 | 47, 17 |
| 200 operands of a known enum | 36, 31 | 68, 32 |
| 200 operands, each in parentheses on the right | – | 20, 14 |
| `CognitiveComplexityWalker.cs` as input (it shows the line) | not measured | 48, 44 |

## Policy owners
- `rg -n "IErrorTypeSymbol|CandidateReason" src/Reihitsu.Playground`: only `PlaygroundUnknownNames`.
- Parentheses, nullable types, and the name of a call: `CognitiveComplexityWalker` (`StripParentheses`, `StripNullable`, `GetInvokedName`), reused.

## Production diff size
This round: 4 files changed, 231 insertions, 901 deletions. The run against `origin/main`: 19 files, 1550 insertions, 106 deletions under `src`. No new type.

## Deleted special cases
_N/A._

## Tests run
All in Debug after one build of the solution, with 0 warnings; the last three ran at the same time.
- `scripts/test.sh --project playground --filter "FullyQualifiedName~ComplexityUnknownTypeTests"`: 228 of 228. No test was changed. I did not run the class on the old code again; `34-test-implementer.md` gives the 51 failures.
- `scripts/test.sh --project playground`: 514 of 514.
- `scripts/test.sh --project architecture`: 368 of 368.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2008|FullyQualifiedName~RH2009"`: 343 of 343.

## Disputed tests or scope
No test is disputed. Two readings of PLAY-024 have no test:
- An explicit implementation, `int I.M(int i) { return _order.M(i); }`: no line, as before this round. The check uses the compiler's name of the method, which is `I.M` there, and no call by name reaches such a method. Read by the token alone, the name is `M`, and the line would show.
- A name on a value whose type cannot be inferred without an unknown name, `var v = null; v.Len();`: not an unknown name, because the compiler reports no error at `Len`.

## Architecture findings
_None._ The one of decision 24 is resolved by this change.

## Follow-up candidates
_None._
