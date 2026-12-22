Role: spec author
Commit: 205f44cf7917f518ba3b9ea5ffd143227ccb0ba2
Verdict: change doc written

The second batch (8A, 9A, 10A, 11B) and decisions 5 to 8 are in the specs, the change doc (now `Status: Accepted`), and the documentation. One output question came up with 11B and is open below; it is stated in no spec, and it blocks only the tests of a code fix over a wrapped `orderby` clause. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

- FMT-BREAK-088 — An `orderby` clause that is too long breaks between its orderings — added (11B)
- FMT-BREAK-086 — A break point inside or in front of a construct that is not wrapped by length stays on its line — changed, new title (8A, 9A, decision 8): one cause, the complete list with the gaps of each construct, both sides of each condition; `or` / `and` patterns and property patterns with several properties joined the list
- FMT-BREAK-082 — changed (10A): property reads behind the only call are decided, no longer unspecified
- FMT-BREAK-077 — changed: `orderby` as a break point; why the wrap ends, as the rule (decision 8); a comment in a broken gap; a line that another break moves
- FMT-BREAK-075, FMT-INDENT-041 — changed for a clause over the limit
- FMT-PIPE-042 — changed (decision 8): the phase requirements that bind the wrap (FMT-PIPE-007, -021, -022, -034, FMT-UNSUP-005), its end, the `orderby` exception
- FMT-PIPE-027 — changed: one named exception, see `Internal choices`
- FMT-BREAK-078 (UTF-16 length), FMT-BREAK-079, FMT-BREAK-080, FMT-BREAK-081 (the parameter list also breaks in front of an operator in the base list), FMT-BREAK-083 (no break point where the phases join the elements, stated by cause) — clarified

Documentation: the CLI README (`orderby`; what is not wrapped), `scripts/README.md` (decision 5), `sdd/formatter-architecture.md`. The package README needs no change. No rule page changes. Decisions 5 and 6 are also in the change doc's `Decisions`. Decision 7 concerns no document; decision 9 needs no change.

## Examples for the tests

The list of 02-spec-author.md, and: FMT-BREAK-088 (two examples), FMT-BREAK-086 (three), FMT-BREAK-082 (second), FMT-BREAK-081 (second), FMT-BREAK-077 (second).

Conditions without a C# block that need a test: the case types of a union in front of one and of two base types; a call in front of a construct inside an interpolated string; a call in front of a list pattern; a comment in a gap the wrap breaks; an author's one-per-line `orderby` clause whose joined line is over the limit; the phase-alone exception of FMT-PIPE-027.

`FormatterProducesNoChangesOnSourceFile` has to pass a length of 2147483647 (decision 5). Nested inputs of the cost tests that are not about the wrap pass a length (decision 6).

## Examples checked

The wrap is not built, so an "after" was checked as an authored wrap, as in 02-spec-author.md.

- All 34 C# blocks of FMT-BREAK-077 to FMT-BREAK-086 and FMT-BREAK-088: `compile-fixture.sh`, 34 compiled, 0 with errors.
- The same 34: `format.sh --max-line-length 80`. 30 unchanged. The other four differ only in what this change alters: the base list of the two outputs of FMT-BREAK-081, and the joined `orderby` clauses of FMT-BREAK-088 (in its first input, only the clause of `sorted`).
- The change doc's blocks are the specs' blocks, except those of its changes 7 and 16, which this pass did not touch.
- A comment in a wrapped list, chain, and clause: `format.sh` puts the line break behind it.
- The open question: `apply-fix.sh RH3202`, fixed, LF and CRLF, gives output A.
- `scripts/test.sh --project architecture`: 330 passed, 1 failed, `EveryRequirementOfAnEnforcedSpecIsCovered`, which names only the 13 new requirements without a test.

## Output questions

### 1 · Code fixes · an `orderby` clause that formatting wrapped, inside code a fix lays out

RH3202 · Expression-style methods should not be used, as an example; the project's maximum line length is 80. The first clause does not fit on one line, so formatting writes and keeps it one ordering per line; the second one fits, and formatting joins it.

Input:
```csharp
    object GetOrdered(List<string> names, List<string> others) => from name in names
                                                                  orderby name.Length,
                                                                          others.Count(x => x + x == name),
                                                                          name.Trim()
                                                                  select name;

    object GetSorted(List<string> names) => from name in names
                                            orderby name.Length,
                                                    name.Trim()
                                            select name;
```

Before (`main`): the output of A.

After, A (recommended): the fix joins the orderings, as today. Formatting the document afterwards wraps a clause that is too long again.
```csharp
    object GetOrdered(List<string> names, List<string> others)
    {
        return from name in names
               orderby name.Length, others.Count(x => x + x == name), name.Trim()
               select name;
    }

    object GetSorted(List<string> names)
    {
        return from name in names
               orderby name.Length, name.Trim()
               select name;
    }
```

After, B: the fix keeps a clause that is already one ordering per line. Formatting the document afterwards joins one that fits.
```csharp
    object GetOrdered(List<string> names, List<string> others)
    {
        return from name in names
               orderby name.Length,
                       others.Count(x => x + x == name),
                       name.Trim()
               select name;
    }

    object GetSorted(List<string> names)
    {
        return from name in names
               orderby name.Length,
                       name.Trim()
               select name;
    }
```

It holds for every code fix that lays out code around such a clause. Wrapped chains, argument lists, and parameter lists stay wrapped in both.

Why A: nothing changes for code fixes, and the case needs a clause over the limit in the code a fix rewrites.

(For the lead: FMT-BREAK-075, SHARED-FIX-014. FMT-BREAK-075 demands A on `main`, and a fix does not read the limit, so it cannot tell the two clauses apart. The reason given for 11B, that an author's one-per-line layout survives where the joined line is too long, points to B, so I do not call it decided. The specs as they stand give A; B adds a sentence to each of the two.)

### Cases the answers or unchanged requirements decide, for checking

- **A line moved by the break above it** is measured where it then stands, so its own list stays on one line (FMT-BREAK-077, second example): only a line over the limit is wrapped. An engine that breaks every long line of a statement in one run would break it needlessly. No query or list can move left through a break below it, so going from the top is enough.
- **A clause that fits after a later break** is joined again (FMT-BREAK-088, second example): "a clause that fits is joined as today". Without it, a second run would change the output (FMT-PIPE-004).
- **An operator inside an interpolated string or an attribute** behind a call holds nothing back: 4A and 6B never wrap it, so 8A's "until" would never come.
- **The parameter list of a primary constructor** breaks also in front of an operator in the base type's arguments: the confirmed rule, which 8A keeps.
- **A union with two or more base types** stays on one line, by 8A's complete list; with one base type its case types break.
- **A property pattern with one property, a list pattern, and a positional pattern** behind a call hold nothing back (9A, and the complete list of 3A).
- **After the last list has broken**, a construct in its first element still stands behind an earlier call: `Find(a, b).Value = Load(x + y,` keeps `Find(a, b)` on its line, by the words of 8A.

## Internal choices

- FMT-PIPE-027 gets one exception: the line-break phase run alone on the output joins an `orderby` clause that is wrapped only by its length. Alternative: the phase predicts the length, which FMT-PIPE-001 and FMT-PIPE-025 rule out. The phase-stability checks, the self-hosting row included, have to allow it.
- The specs state that the phases keep the line breaks the wrap wrote between orderings, not how they know them. The implementer needs a fact that reaches the line-break phase in the repeated runs.
- The `orderby` clause has a requirement of its own beside FMT-BREAK-075, which keeps the layout within the limit. Alternative: one requirement for both.
- `scripts/README.md` says that the formatter stability rows format without a limit; the sentence goes when the files are rewritten.

## Follow-up candidates

_None._ The rewrite of `src/` and `tests/` is already in `00-lead.md`.
