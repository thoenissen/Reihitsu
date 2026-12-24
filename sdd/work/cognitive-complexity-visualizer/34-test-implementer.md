Role: test implementer
Commit: c567982 (the tests and this handover are the commit on top of it)
Verdict: tests written

Expected values come from PLAY-024 with its five exceptions (c567982). The verdicts in the tables of `31` and `32` were compared, not used as the source. No intended fix or hoped-for verdict was handed to me.

Focused class on the current code: 228 tests, 177 pass, 51 fail. All 51 fail in the assertion of the line, after the assertion of the total passed: 50 miss the line, and `~(order.Flags & 4)` shows one too many.

## Tests

All in `tests/Reihitsu.Playground.Test/ComplexityUnknownTypeTests.cs`, all tagged PLAY-024. Helpers: `AssertLine` (unknown base and field), `AssertLineInPlainClass`, `AssertLineOfSource`; each asserts the exact total and the exact line.

| Test | Requirement / failure class | Rows | Expected now |
|---|---|---|---|
| `SpecExampleUnresolvedOperatorOrCallShowsTheLine` (renamed; `Compared` new) | PLAY-024 | 6 | pass |
| `SpecExampleNothingUnresolvedShowsNoLine` (`Count`, `And`, `Late`, `Find`) | PLAY-024 | 4 | pass |
| `SpecExampleUnneededLineIsShown` (`Same`, `Text`, `Load`; were "no line") | PLAY-024 | 3 | 3 fail |
| `SpecExampleUnknownNameFarFromTheCallShowsTheLine` (`Mark`, with and without `using`) | PLAY-024, finding 3 | 1 | fail |
| `UnresolvedCodeShowsTheLineOnlyWithAnUnknownName` (`Text`, `Empty`, three more; without an unknown name, then with one as a field, a base type, a member, an attribute, a `using`) | PLAY-024 | 5 | 5 fail, at the first source with an unknown name |
| `SpecExampleOperandThatCannotBeABoolShowsNoLine` | PLAY-024, exception 1 | 4 | pass |
| `SpecExampleOperandThatMayBeABoolShowsTheLine` (`Date`, `Based`, `Generic`, `Unknown`) | PLAY-024, exception 1 | 4 | 3 fail, `Unknown` passes |
| `OperandOfABuiltInTypeOrAKnownEnumShowsNoLine` (both orders of the operands) | PLAY-024, exception 1 | 15 | 1 fails, `~(order.Flags & 4)` |
| `OperandOfAnotherKnownTypeShowsTheLine` | PLAY-024, exception 1 | 6 | 5 fail, `bool?` passes |
| `RecursionThatCountsAlreadyShowsNoLine` (both sides, with `Next`) | PLAY-024, exception 4 | 6 | pass |
| `CallOnBaseShowsNoLine` | PLAY-024, exception 5 | 4 | pass |
| `CallThatIsNotOnBaseShowsTheLine` (`Load`, `Open`, `Show`, four more) | PLAY-024, exception 5 | 7 | 1 fails, `base[0].M(id)` |
| `SpecExampleResolvedCallIsTakenAsReported` (`Chosen`) | PLAY-024 | 1 | pass |
| `UnresolvedOperatorOrCallShowsTheLine` (renamed; `this`, `?.`, written type argument new; "too many arguments" moved here from "no line") | PLAY-024 | 14 | 1 fails, "too many arguments" |
| `CodeWithoutAnUnresolvedOperatorOrCallShowsNoLine` (renamed) | PLAY-024 | 7 | pass |
| `ResultOfARecursiveGenericCallAsAnOperandShowsTheLine` | PLAY-022, PLAY-024, finding 4 | 10 | 7 fail |
| `RecursiveGenericExtensionMemberAsAnOperandShowsTheLine` | PLAY-022, PLAY-024, finding 4 | 2 | 1 fails, the extension block |
| `OperandOfAKnownTypeWithAnUnknownPartShowsTheLine` | PLAY-022, PLAY-024, finding 3 | 14 | 13 fail |
| `VariableFromAKnownTypeWithAnUnknownBaseTypeShowsTheLine` | PLAY-022, PLAY-024, finding 3 | 10 | 10 fail |
| `ExceptedOperatorOnSuchAValueShowsNoLine` | PLAY-024, other side of finding 3 | 3 | pass |

Exceptions 2 (one undeclared type) and 3 (compared with a number) keep their tests on both sides unchanged: `SpecExampleEnumFlagsShowNoLine`, `SpecExampleOperatorThatIsNoFlagTestShowsTheLine`, `ValuesOfOneUndeclaredTypeShowNoLine`, `ValuesThatAreNotOfOneUndeclaredTypeShowTheLine`, `VariablesOfANamedType…`, `Comparison…` (two), `OperatorInsideAnOperand…`, `OperandOfAComparedOperator…`, `FlagTest…`. The examples `Package` and `Tick` stay in `ComplexityCompilationTests`, the partial type and `#if NET` in `SpecExampleTotalThatDiffersWithoutAnUnknownNameShowsNoLine`.

## Groups reduced

The rule asks whether the compiler resolves the operator or call and what type it reports. How an operand became unknown makes no difference.

| Old group | Kept | Why nothing stated loses its test |
|---|---|---|
| `VariablesWhoseTypeCannotBeInferred…` (9) and `OtherVariablesWithoutAWrittenType…` (14, deleted) | 6 rows in the first: `var (a, b)`, two `foreach`, `out var`, `~`, `var`, lambda parameter | all are one check, an unresolved operator whose operands have no type the code names; `var` as no undeclared type stays pinned |
| `GenericCallWithoutAnInferredType…` (13), `ValueOfATypeBuilt…` (11), `OtherGenericCalls…` (7, deleted) | 2 and 2 rows | the reported type is a type parameter, `T?`, or missing; each has a row |
| `GenericCallWithAKnownTypeArgument…` (10) | 4 rows: `bool`, two of `int`, undeclared type | the written, inferred, and receiver forms report the same type |
| `ValueOfATypeParameterInScope…` (8, all now with the line; deleted) | `Generic` and `T?` in the tests of exception 1 | the scope of the type parameter makes no difference |
| `OperandWithoutAnInferredType…` (11) | 7 rows | the dropped rows repeat `~`, "compared with a number", and "compared with `true`" |
| `RecursionWithoutAnInferredType…` (7), `RecursionWithAnArgumentOfAKnownType…` (4, deleted) | 2 rows, and "too many arguments", `Text`, "argument of the parameter's type" | one check, a call that is or is not resolved |
| `RecursiveGenericCall…` (6 and 9), `RecursiveGenericExtensionMethod…` (5) | the 10 and 2 rows above | known and unknown argument give the same result now |
| `CallOfAMethod…` (10) | 4 rows | the boundary of exception 2 stays; known return types are in the tests of exception 1 |
| `VariableWithoutAType…` (4, deleted) | `Empty` and `default` in `UnresolvedCode…`, each without and with an unknown name | – |
| `OperatorWithANumberShowsNoLineWithoutAComparison` (2, deleted) | `Number`, and 15 operands in both orders | – |

Totals: the deleted rows had 0, or points of `?:`, `switch`, `foreach`, `&&`, recursion, and their nesting. The shared counting is pinned by the RH2009 analyzer tests and by the `ComplexitySamples` the note and total tests show; the kept rows still pin a total next to an unresolved operator for `foreach` (3), `?:`, `&&`, and recursion.

## Not covered, and why

- Constructor calls (`new C()` in a constructor): no invocation by the member's own name.
- `null` or `default` written as an operand next to an unknown value: the page's compiler reports no type, so it is the same check as `Unknown`.
- Line endings, comments, directives: the rule reads no trivia.
- `scripts/test.sh --project architecture` was not run: the lead asked for the focused class only.

## Commands

`scripts/test.sh --project playground --filter "FullyQualifiedName~ComplexityUnknownTypeTests"`

## Follow-up candidates

_None._
