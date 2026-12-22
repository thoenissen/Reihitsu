Role: spec author
Commit: 75bdfbac830c16d139cece3c6e72b3af5b901fc4
Verdict: change doc written

The change doc (`sdd/changes/2026-12/wrap-by-width.md`), the spec diff, and the documentation are complete for everything the answers and unchanged requirements decide. Four output questions are open; none blocks the rest, and no requirement states an undecided case. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

- FMT-BREAK-077 — A line over the maximum line length is wrapped at its break points — added
- FMT-BREAK-078 — The length of a line ends with its code — added (5A)
- FMT-BREAK-079 — The outermost break point of a line breaks first, and fully — added
- FMT-BREAK-080 — Of two break points side by side, the last one on the line breaks first — added (1A)
- FMT-BREAK-081 — The parameter list of a primary constructor breaks before its base type's arguments — added (2A)
- FMT-BREAK-082 — A chain with several calls breaks behind its first call — added (7A)
- FMT-BREAK-083 — An argument list or a parameter list breaks between its elements — added
- FMT-BREAK-084 — Attributes are not wrapped because of their length — added (6B)
- FMT-BREAK-085 — Nothing inside an interpolated string is wrapped because of its length — added (4A)
- FMT-BREAK-086 — A break point inside a construct that is not wrapped by length stays on its line — added (3A)
- FMT-BREAK-087 — The base list behind a primary constructor's multi-line parameter list starts its own line — added (2.1A, 2.2A)
- FMT-PIPE-042 — A document wrapped by width is laid out by the phases again — added (decision 1)
- FMT-PIPE-040, SHARED-CHAIN-002, SHARED-FIX-014 — changed, with new titles
- FMT-BREAK-041, FMT-INDENT-017 — changed for FMT-BREAK-087
- FMT-PIPE-001, FMT-PIPE-025 — changed: one named exception each
- FMT-BREAK-012, FMT-BREAK-019, FMT-UNSUP-017, SHARED-CHAIN-008, SHARED-LIMIT-003, CLI-025, CLI-026 — clarified: wording and pointers
- FMT-BREAK-075 — its 193-character example replaced by one within 150; the requirement is unchanged (question 3)

Documentation: the CLI README, the package README, `scripts/README.md` (the trace's `--max-line-length`; the trivia-free limit), `sdd/formatter-architecture.md`. No rule page changes. The architecture doc names no type for the wrap; the implementer adds it, and the `Code owners` of `line-breaks.md`, once it exists.

## Examples for the tests

FMT-BREAK-077 to FMT-BREAK-087, FMT-PIPE-040, FMT-PIPE-042, FMT-INDENT-017 (its `class D`), SHARED-CHAIN-002, SHARED-FIX-014, FMT-BREAK-075 (its replaced example), and the code fixes of change 13 in the change doc: RH5412, RH5413, RH5415, RH5416, RH5404.

Existing tests the change makes wrong: those of FMT-PIPE-040 that expect one output for every length (`ReihitsuFormatterMaximumLineLengthTests`, `CliMaxLineLengthEndToEndTests`), and the 193-character case in `OrderByClauseLayoutTests`. `FormatterProducesNoChangesOnSourceFile` compares this repository's own files with their formatted form: `src/` and `tests/` hold 5,325 lines over 150 characters that start neither with an attribute nor with a `///` comment, so the files the test covers have to be reformatted with the built formatter in this run. A text search found no type in `src/` or `tests/` with a primary constructor over several lines and a base list.

## Examples checked

The wrap and FMT-BREAK-087 are not built, so an "after" was checked as an authored wrap: formatting it today returns it unchanged, so its columns and its layout are the formatter's.

- FMT-BREAK-077 to FMT-BREAK-086 and FMT-PIPE-042: `compile-fixture.sh` on each input and output, all compile; `format.sh --max-line-length 80` on both, unchanged, except the output of FMT-BREAK-081, whose base list today's FMT-BREAK-041 joins. Line lengths counted per file.
- FMT-BREAK-087 and `class D` of FMT-INDENT-017: inputs and outputs compile; today's formatter differs from the output only in the base list. Its "before" in the change doc is that output.
- FMT-PIPE-040: compiles; the output for 150 matches; the output for 80 is unchanged as an authored wrap.
- FMT-BREAK-075: compiles, and matches at 150.
- SHARED-FIX-014: `apply-fix.sh RH3202`, fixed, matches the example, LF and CRLF.
- SHARED-CHAIN-002: parsed only; it uses an undeclared `items`, as before. Its new output was not run.
- Change 13: `apply-fix.sh` for RH5412, RH5413, RH5415, RH5416, and RH5404 gives the "before"; the "after" is derived from FMT-BREAK-087.
- The questions: every input and the outputs of 1A, 1B, 2A, and 3A come back unchanged from today's formatter at 80, and all compile. 3B and 4B compile; today's formatter joins the clause and the base list.
- `scripts/test.sh --project architecture`: 330 passed, 1 failed, `EveryRequirementOfAnEnforcedSpecIsCovered`, which names only the 12 new requirements that have no test yet.

## Output questions

All at a maximum line length of 80. Every line shown as too long is.

### 1 · Formatter · a chain with one call, followed by property reads

Input:
```csharp
        var street = repository.GetCustomerByName(name).PostalAddress.Street.OriginalText;
        var city = repository.GetCustomer(name, owner).PostalAddress.City.OriginalText.Value;
```

Before (`main`): unchanged.

After, A (recommended): the property reads stay behind the call, also when the line stays too long.
```csharp
        var street = repository.GetCustomerByName(name).PostalAddress.Street.OriginalText;
        var city = repository.GetCustomer(name,
                                          owner).PostalAddress.City.OriginalText.Value;
```

After, B: the property reads get lines of their own when wrapping the arguments is not possible or not enough.
```csharp
        var street = repository.GetCustomerByName(name)
                               .PostalAddress
                               .Street
                               .OriginalText;
        var city = repository.GetCustomer(name,
                                          owner)
                             .PostalAddress
                             .City
                             .OriginalText
                             .Value;
```

Where wrapping the arguments is enough, the reads stay behind them in both, as question 1 of the first batch showed. With a second call in the chain, every link behind the first call gets its own line in both.

Why A: a run of property reads stays on one line in front of a call too.

(For the lead: SHARED-CHAIN-005, FMT-BREAK-082. The first answers point both ways: 7A says that what follows the first call is wrapped, and that a run of property reads stays together.)

### 2 · Formatter · a call in front of `is` or `as`

Input:
```csharp
        if (access.Find(module.Name, module.Owner, module.Priority, value) is not null)
        {
            access.Clear();
        }

        var isText = access.Find(module.Name, module.Owner, module.Priority) is string;
        var text = access.Find(module.Name, module.Owner, module.Priority, 1) as string;
```

Before (`main`): unchanged.

After, A (recommended): the call is wrapped now.
```csharp
        if (access.Find(module.Name,
                        module.Owner,
                        module.Priority,
                        value) is not null)
        {
            access.Clear();
        }

        var isText = access.Find(module.Name,
                                 module.Owner,
                                 module.Priority) is string;
        var text = access.Find(module.Name,
                               module.Owner,
                               module.Priority,
                               1) as string;
```

After, B: `is` and `as` count as operators, so the lines stay long, like a call in front of `== null` or `&&`; whether they wrap in front of `is` and `as` is then decided with the work on operators.

The list is complete: `is` with a pattern, `is` with a type, and `as`.

Why A: the planned work on operators does not name `is` or `as`, so the lines could stay long for good, and `is not null` is common.

(For the lead: FMT-BREAK-017, FMT-BREAK-086; thoenissen/Reihitsu#2229 lists `??`, `|`, `==`, `!=`, `+`, `/`, `&&`, and `||`.)

### 3 · Formatter · an `orderby` clause that is too long on one line

Input:
```csharp
        var ordered = from name in names
                      orderby name.Length, others.Count(x => x == name), name.Trim()
                      select name;
        var ranked = from name in names
                     orderby others.Where(x => x == name).Distinct().Count(), name.Length
                     select name;
```

Before (`main`): unchanged; orderings written one per line are joined onto one line, however long.

After, A: only the chains and lists inside the orderings are wrapped; a clause without one stays long.
```csharp
        var ordered = from name in names
                      orderby name.Length, others.Count(x => x == name), name.Trim()
                      select name;
        var ranked = from name in names
                     orderby others.Where(x => x == name)
                                   .Distinct()
                                   .Count(),
                             name.Length
                     select name;
```

After, B (recommended): the orderings are wrapped first, one per line; what is inside one only when its line is still too long.
```csharp
        var ordered = from name in names
                      orderby name.Length,
                              others.Count(x => x == name),
                              name.Trim()
                      select name;
        var ranked = from name in names
                     orderby others.Where(x => x == name).Distinct().Count(),
                             name.Length
                     select name;
```

A clause that fits on one line is joined onto it in both, as today.

Why B: the orderings are the outermost list of the line, and an author's one-per-line layout then survives where the joined line would be too long.

(For the lead: FMT-BREAK-075, FMT-INDENT-041. The maintainer's list of break points does not name `orderby`, which speaks for A; the decision on FMT-BREAK-075 said that wrapping long lines "is separate work that can cover every construct alike". B adds a fourth break point to this run.)

### 4 · Formatter · the base list of a union whose case types span several lines

Input:
```csharp
union Payment(int,
              string) : IPayment;
```

Before (`main`): unchanged; a base list on a line of its own is joined to this.

After, A (recommended): unchanged.

After, B: the base list starts its own line, as behind a primary constructor.
```csharp
union Payment(int,
              string)
    : IPayment;
```

The same holds when the width wraps the case types. Under B, the RH5418 fix (empty unions should use semicolon declarations) writes the layout of B too. A record with the same shape gets the layout of B in either case.

Why A: a union's list names its case types and is no primary constructor, and the rule was limited to those.

(For the lead: FMT-BREAK-041, FMT-BREAK-087; FMT-BREAK-011 lays the list out like a primary constructor's.)

### Cases the answers or unchanged requirements decide, for checking

- A parameter list over several lines only because of a multi-line literal or comment inside it: the base list starts its own line, by the words of answer 2, "spans several lines".
- A blank line the author wrote in front of the base list's colon: kept (FMT-BREAK-030), as in front of a constructor initializer today.
- Base types the author wrapped behind a primary constructor's parameters: they stay wrapped, aligned under the first (an authored wrap that fits is kept).
- A base list with one base type holds back nothing: its arguments break when the line is still too long (2A). With two or more, they wait (3A).
- A list with one element, an index list, angle-bracket lists, and an indexer's parameters: no break point (FMT-BREAK-012, FMT-BREAK-014, FMT-BREAK-058).
- A call inside a one-line query, outside every operator: wrapped, since a query is not in the complete list of 3A.
- A comment in front of the base list's colon: still refused (FMT-UNSUP-017).
- RH5412, RH5413, RH5415, RH5416, and RH5404 follow the base list rule (SHARED-EMPTY-003, RH5404-003). The line break has nothing to do with length, so the rule for code fixes does not forbid it. RH5110 keeps the header's line breaks (FMT-PIPE-038) and the fixes of RH5105 to RH5109 lay out only the parameter list, so neither changes.

## Internal choices

- The wrap stands in `line-breaks.md`, not in an area spec of its own: the issue names that file, and no type owns it yet. Alternative: a new area spec.
- FMT-PIPE-042 also states that FMT-PIPE-015 and FMT-PIPE-026 hold within each run, instead of an exception in each. Alternative: two more exceptions.
- FMT-PIPE-040 leaves a node-level entry point with a length below 2147483647 undecided, since no caller passes one. Alternative: require the wrap there too.
- SHARED-FIX-014 states once that "as formatting lays it out" means formatting without a limit, instead of a qualifier in each fix's spec; only SHARED-CHAIN-008 repeats it.
- `scripts/README.md` describes the trace option as the issue asks: `--max-line-length`, or else the nearest `reihitsu.json`. The implementer builds it to that text.

## Follow-up candidates

_None._
