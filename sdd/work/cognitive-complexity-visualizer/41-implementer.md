Role: implementer
Commit: the commit that adds this file
Verdict: tests pass

Repair round 3, finding 5. No intended fix or hoped-for verdict was handed to me; the suggestion in `38-auditor.md` was checked against the compiler and is one part of the change.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Playground/PlaygroundUnknownNames.cs` | `UsesUnknownName` asks for every error which name it is about (`IsAboutUnknownName`, `GetMarkedName`) and no longer needs the error to mark exactly the name. Its summary no longer says that each unknown name has an error of its own kind | PLAY-022, PLAY-024 |

## Which errors are read
Every error of the compiler, by default without its code. The name it is about is the last name of the marked node: the name itself, `?.Name`, `A.Name`, `N.Name`, `X::Name`, also in parentheses or before `!`. It is unknown when the compiler gives no declaration for it, or an ambiguous one.

| Codes that report a missing or ambiguous name | Node marked |
|---|---|
| CS0103, CS0104, CS0117, CS0159, CS0229, CS0246, CS0400, CS0426, CS0432, CS0576, CS0699, CS1614, CS1739, CS1746, CS1937, CS1938, CS8516 | the name |
| CS0234 | the name in a type, `N.Name` in an expression |
| CS1061 | the name, or `.Name` after `?.` |
| CS0185 (`lock`), CS1674 (`using`), CS8410 (`await using`) | the whole operand. This is the only error for `lock (text.Unknown)` and the like, in which the compiler takes the unknown member for a method group |

Six codes are read by their number, because the question "no declaration?" gives the wrong answer there:

| Code | Node marked | The line appears |
|---|---|---|
| CS0115 (nothing to override), CS0539 (not a member of the interface), CS0430 (extern alias) | the name in the declaration | when the marked token is a name, so not for an indexer or operator |
| CS8517 (name in a positional pattern) | the name | always; the compiler gives the parameter at the same position |
| CS0121 (ambiguous call), CS9339 (ambiguous extension property) | the name, `.Name`, or `a.Name` | when the name has no symbol; the compiler gives the candidates as unfit ones, not as ambiguous |

## How the list was established
Three steps with Roslyn 5.13.0, in a console program outside the repository:
1. All error messages of the compiler (about 1660) were searched by wording for a missing or ambiguous name.
2. In a code of about 100 lines with most constructs of C#, each of the 600 names in use was replaced in turn by an undeclared one. For 592 the compiler reports an error that contains the name, and the check finds each. Of the other 8, 6 rename a namespace or alias where it is declared, 1 is a member of a `dynamic` value, and 1 is the member in a `lock`, which is found through CS0185.
3. 157 small codes for the forms the first two steps left open.

A wording that my search missed, for a construct that is in neither code, would not be seen by this. Because errors are read without their code, only a new form of node could then hide a name, not a new code.

Left out on purpose:
- CS1929 and CS0411: an extension method of that name exists, but for another receiver. The name has a declaration. CS1929 marks the receiver and shows no line. CS0411 marks the name and shows the line, as before this round.
- CS1579, CS1936, CS8129, and CS1061 for `await`: the code does not write the missing name.
- CS8890, `unmanaged[Unknown]`: only the core library can declare it.
- CS9106: the compiler gives a declaration.
- CS0433, CS0434, CS1068 to CS1070, CS7012: need other references than the page has, so not tried. If they occur, the default covers them.
- `M(x => text.Unknown)` for a parameter that is no delegate: the compiler reports CS1660 for the lambda and nothing for the name, so by PLAY-022 the name is not unknown.

## Policy owners
`rg -n "CandidateReason|GetDiagnostics" src/Reihitsu.Playground`: only `PlaygroundUnknownNames`.

## Production diff size
This round: 1 file, 67 insertions, 6 deletions; no new type. The run before it: 19 files, 1550 insertions, 106 deletions under `src`.

## Deleted special cases
_N/A._

## Tests run
All in Debug, no test changed:
- `scripts/test.sh --project playground --filter "FullyQualifiedName~ComplexityUnknownTypeTests"`: 321 of 321, the 33 cases among them. This ran before a last edit to the CS0121, CS8517, and CS9339 branches; the next run covers the final code. I did not run the class on the old code; `40` gives its failures.
- `scripts/test.sh --project playground`: 607 of 607.
- `scripts/test.sh --project architecture`: 368 of 368.

## Disputed tests or scope
No test is disputed. These forms have no test, and the first three are my reading of PLAY-022:
- CS0115 and CS0539 show the line also where the base type or interface has a member of that name with other parameters, as `override string ToString(int i)`.
- CS0121: `F(null)` with two fitting `F` in the code shows the line, by PLAY-022's "more than one that it cannot choose between". The same happens when an extension method of the code meets one of an implicit using.
- CS8517 shows the line also when two declared names are only swapped.
- `lock`, `using`, and `await using` with an unknown member.
- A member of a value without a type shows an unneeded line in `lock (value.Foo)`, `using (value.Foo)`, and as the statement `value.Foo;`, because an error marks the name there. A member of a `dynamic` value does so where a constant is needed, as in `case item.Foo:`.

## Architecture findings
_None._

## Follow-up candidates
_None._
