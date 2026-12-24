Role: spec author
Commit: 65b6586
Verdict: spec written

## Changed requirements
- PLAY-022 — The totals are those RH2009 computes for the code alone — clarified: a name is unknown only where the compiler reports an error for it (decision 26, finding 2 of `37`)
- PLAY-024 — A line says that a total can differ — clarified: an explicit interface implementation has no name by which a call reaches it (decision 25, finding 1 of `37`); an undeclared type goes by its name, as the compiler reports it or the code writes it (decision 28, finding 6 of `38`)

Also changed: the change doc (three rows in section 5, three limits under *What the compiler reports is taken as reported*) and line 5 of `documentation/cognitive-complexity.md` (finding 3 of `37`): "usually", and a `&` with a number beside `base` as examples of what gets no line.

## Examples for the tests
PLAY-024, three new blocks, each with its other side:
- `Read`: `value.Refresh()` no line; `"a".Refresh()` line
- `IOrders.Find`: no line; `public int Find` line
- `IsA`: `global::Kind.A` line; `Kind.A` no line

`var f = x => x.Foo;` (decision 29) is a member of the first; `object Read(bool strict) { var select = x => x.Name; return select & strict; }` shows no line.

## Examples checked
- All three blocks and their other sides, run through `ComplexityPage` in a temporary test in a copy of 65b6586 outside the repository: 6 of 6 give the stated line and total.
- `scripts/compile-fixture.sh`: all three are parsed only. Errors: `Read` CS0815, `IOrders.Find` CS0246 (`Order`), `IsA` CS0246 and CS0400 (`Kind`), all intended.
- `scripts/format.sh`: only the final line break differs.
- Probes in the same copy for the name rule: an alias of `Shop.Kind`, and `Sub.Kind` inside `namespace Shop`, show the line; `global::Kind.A | global::Kind.B` and two variables of `global::Kind` do not. A variable of `global::Kind` with `Kind.A` does not either, because the compiler reports `Kind`.

## Output questions
_None._

## Internal choices
- The name rule compares the reported with the written name, instead of listing `global::`, aliases, and partly written namespaces; they appear only as examples.

## Follow-up candidates
_None._
