Role: implementer
Commit: 2a73a1e5f36de587793968d0af90e633bfa0fdb2 (base; the change and this handover are the commit on top of it)
Verdict: tests pass

Repair round 2, decision 21. The auditor's suggested change was not taken over as given: "not one of the judged code's own at that place" misses a generic method that calls itself, whose open type parameter is in scope (measured, below).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Playground/PlaygroundUnknownTypes.cs` (new type) | What the compiler does not know: moved out of `PlaygroundUnknownNames`, plus `IsStandIn`, the one place that decides whether a type is a stand-in: an error type without a name or named `var`, a type parameter that is not in scope, or one in scope that a self-call of its generic method left open | PLAY-022, PLAY-024 |
| `src/Reihitsu.Playground/PlaygroundUnknownNames.cs` | Asks the new type; keeps the decision about totals, flags, and recursion | PLAY-024 |
| `sdd/specs/playground/playground.md`, `sdd/specs/README.md` | The new type under the code owners; no requirement changed | – |

The new type exists because the class passed the 500-line limit of RH2111 with the repair.

## Every place that reads a type or symbol
T = open type parameter; "error" = the type without a name, or named `var`.

| Place | Reads | Treatment of a stand-in |
|---|---|---|
| `IsUndeclaredType` | type | the boundary: an error type with a name of the code; never a stand-in |
| `IsStandIn` | type | the decision itself; for T also the call and the declaration behind a variable (`IsInScope`, `IsLeftOpen`, `IsSymbolLeftOpen`, `LeavesOpen`) |
| `IsUnknownType` | type and what it is built from | undeclared or stand-in; now also through an outer generic type (`List<T>.Enumerator`) |
| `CanOperandBeBoolean` | type of the operand | can be a `bool` when an unknown name is in the operand, otherwise not |
| `GetUndeclaredType` | type of the operand | names no type, so the flag case does not hold |
| `CanNameType` | symbol and type of the receiver | no undeclared type, so a variable of it is no type name |
| `IsNumber` | type of the compared value | no number; needs no question, because no stand-in has a numeric special type |
| `IsUnboundBitwiseOperator`, the constant test in `IsComparedWithNumber` | symbol, constant | do not read a type |
| `IsUnknownName` | symbol and type of a name | a variable or anonymous member is unknown when its initializer or `foreach` collection holds an unknown name, or it has neither (`out var`, lambda parameter); any other member gets a stand-in only from its receiver or arguments, whose names are looked at on their own |
| `IsUnknownReceiver` | type of the receiver | unknown when the receiver holds an unknown name |
| `HasUnknownMembers` | known type and its bases | only undeclared types count; stand-ins are asked for by the caller |
| `IsUnknownArgument` | type of the argument | unknown when the argument holds an unknown name |
| `IsUnknownArgument`, `TakesLambda` | type of a parameter | a written type; its own T is a real one |
| `CanBeRecursion`, `CanBind`, `IsValue` | symbols of the call and receiver | read no type; the arguments and the receiver go through the rows above. See *Disputed tests or scope* for a call that binds because of a stand-in |

**A recursive generic call as an operand.** The compiler gives `Get(o.X, o, s)` inside `T Get<T>(T v, Order o, bool s)` the type `T`, the same symbol as that of `v`. The line was missing where the member already had its point for recursion, or the call stood in a local function (total 2 against 3, and 0 against 1, with `Order` declared). It is shown now, also through `var`, `foreach`, an anonymous member, an extension or partial method, and a generic local function. It stays away for a value of `T`, for `Get<T>(…)`, and when a known argument gives `T`. No test in the repository covers this.

## Further results that changed, without a test
- `Order Load()` with an undeclared `Order`: `Load() & strict` shows the line, as `order & strict` does. The name of a method was read without its return type, so its undeclared type was not seen.
- `var a = null; … a & strict`: no line any more, because nothing in it is unknown.

## Times
`CountAsync` in a console program outside the repository, .NET 11, Debug builds, best of 8 compilations, 200 operands, before / after this round, in milliseconds. The machine was noisy: the unchanged shapes differ up to twofold between runs, so the "after" column gives both runs.

| Code | Before | After |
|---|---|---|
| `Kind.A1 \| …` | 93 | 115, 57 |
| `o.X1 \| …` | 25 | 27, 60 |
| `(o.X1 \| …) != 0` | 12 | 11, 16 |
| `Id(o.X) \| …` | 32 | 48, 41 |
| 200 variables, each `Id` of the one before | 29 | 37, 37 |
| 200 variables, each `Id(a + a)` of the one before | 161 | 187, 164 |
| known enum | 33 | 36, 31 |

The kept results of round 1 are unchanged; the answer for each variable is kept as well, so variables declared with each other do not multiply the work. The browser was not measured.

## Policy owners
`rg -n "IErrorTypeSymbol|ITypeParameterSymbol|IsUndeclaredType|IsStandIn" src/Reihitsu.Playground`: undeclared types and stand-ins are decided in `PlaygroundUnknownTypes` only.

## Production diff size
Whole run: 20 files changed, 2225 insertions(+), 111 deletions(-). This round: 2 files changed, 453 insertions(+), 170 deletions(-), of which about 190 lines are moved; one new type, `PlaygroundUnknownTypes`.

## Deleted special cases
_N/A._

## Tests run
- Focused class `ComplexityUnknownTypeTests`: 32 failed, 170 passed before; 202 passed after. No assertion changed.
- `scripts/test.sh --configuration Debug --project playground`: 488 passed, on the final code.
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, before the last change inside `LeavesOpen` and `IsInScope` (extension methods); no name or spec changed after it.

## Disputed tests or scope
- **Not repaired, for the lead to decide: a stand-in makes the compiler choose an overload.** With `void M(object o)` and `void M(int id, params Order[] o)`, the call `M(Id(o[0].X))` in the second one binds to the first, because T fits `object`. The page shows 0 for the second and no line; with `X` an `int` it is 1. The reverse (`M(int o)` next to the calling `M(object id, params Order[] o)`) shows 1 instead of 0. PLAY-024 speaks only of a call that "does not bind", and this one binds, so a line would go beyond the spec. The reverse also needs a count that takes a point away, which the shared counting cannot do.
- The two results above and the recursive generic call have no test: candidates for the test implementer.
- The new type is a growth of the round; the alternative was a class above the limit of RH2111.

## Architecture findings
_None._

## Follow-up candidates
_None._
