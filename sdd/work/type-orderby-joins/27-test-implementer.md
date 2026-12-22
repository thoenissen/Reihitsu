Role: test implementer
Commit: 50f5ddf
Verdict: tests written

The missing test `26-implementer.md` names, for decision 16. Production code is untouched. That handover describes the change that makes the tests pass; the expected values do not use it.

## thoenissen/Reihitsu#2105

### Tests

One new row in each of three existing tests of `InterpolatedAttributeListLayoutTests`, all named "Argument list with several arguments in the interpolation". The element is `$"{N(xs.Count(z => { [Obsolete] bool F() { return true; } return F(); }), 1)}".Length`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `OneLineOrderByClauseStaysOnOneLineInCSharp10` | FMT-BREAK-044, FMT-BREAK-073 | `AssertRuleResult` | pass |
| `OneLineArgumentListStaysOnOneLineInCSharp10` | FMT-BREAK-044, FMT-BREAK-012, FMT-BREAK-013 | as above | pass |
| `WrappedIndexListIsJoinedInCSharp10` | FMT-BREAK-044, FMT-BREAK-014 | as above | pass |

Expected values: FMT-BREAK-044 lets no line break into the interpolation, so the element spans one line. FMT-BREAK-073, FMT-BREAK-012 with FMT-BREAK-013, and FMT-BREAK-014 then put the clause or list on one line.

With `LineBreakListRewriter.VisitInterpolation` removed, exactly these 3 rows fail and the other 21 pass. Each failure is one line break behind the outer comma where the requirement demands a space. The file is restored byte-exact (`git diff --exit-code -- src` is clean).

`scripts/compile-fixture.sh --lang-version 10` compiles a fixture with the three inputs.

### Not covered, and why

- Other lists with several elements inside the interpolation (an index list, an `orderby` clause, a parameter list): the override returns the interpolation unvisited, so no list visitor runs there, whatever the kind of list.
- The holding side (C# 11, or `$@"..."`) with several arguments inside the interpolation: `ElementWhoseInterpolationHoldsLineBreaksWrapsTheList` pins the same condition with a single call inside.

### Commands

```shell
scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~InterpolatedAttributeListLayoutTests"
scripts/test.sh --configuration Debug --project architecture
```

Results after the restore: 24 passed; 331 passed.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2106

Nothing to do: the missing test concerns decision 16 only.
