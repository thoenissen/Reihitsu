Role: spec author
Commit: 337cb8c
Verdict: #1552: shape question; #2059: shape question

Both issues are the open output question itself: which reading of FMT-BREAK-024's second sentence (`sdd/specs/formatter/line-breaks-attributes-accessors.md`) holds decides the whole spec diff and the change doc, and in #1552 it also decides analyzer output (RH5530, RH5531). So no draft is written yet; the two questions below are handed over for the run's first batch. No intended fix, suspected cause, or hoped-for verdict was in my prompt; the issues' own "recommended" options are agent proposals and are treated as such.

## thoenissen/Reihitsu#1552

### Changed requirements

None yet. Depends on the answer to question 1.

### Examples for the tests

None yet.

### Examples checked

- Inputs and outputs of question 1: `scripts/format.sh` on today's code (42be213 tree at 337cb8c) over `/tmp/sa/fmt-s/s1552.cs` and `/tmp/sa/fmt-out/i1552.cs`; the *Before* blocks are that output verbatim. The *After, A* columns were derived by formatting the same members without `[A]`, with the member name padded by the length of `[A] ` (`/tmp/sa/pad/p.cs`), so the initializer's column is the one the formatter gives today without the attribute.
- Analyzer facts: `scripts/apply-fix.sh RH5530 /tmp/sa/an` and `scripts/apply-fix.sh RH5531 /tmp/sa/an`; `/tmp/sa/an/a1552.cs` (the A-shaped output, compiles) — RH5530 reports `[A]` and `[A, B]` and its fix writes `X P { [A]⏎        get; set; } = new X`; RH5531 reports `[A, B]`, no fix offered. `/tmp/sa/an/b1552.cs` (the issue's one-line input) — neither rule reports.

### Output questions

Facts for the follow-up filter and the rare-shape rule (`squad/maintainer.md`): the shape damages no user code under either option. Corpus: no hit — `rg` for an attribute list directly in front of `get`, `set`, or `init` finds none in this repository's `src/` and none in `thoenissen/Scruffy` (shallow clone of its default branch, 988 `.cs` files). So the case is a rare shape by the filter; the maintainer did triage both issues into milestone 1.8.0 as one open question (comment on #2059). Whether to ask or decide as a rare shape is the lead's.

**1 · Formatter · attributed accessor list of a property whose initializer spans several lines**

Input:
```csharp
class C
{
    X P { [A] get; set; } = new X { A = 1 };

    X R { [A, B] get; set; } = new X { A = 1 };

    string S { [A] get; set; } = @"a
b";

    Func<int> T { [A] get; set; } = () =>
    {
        return 1;
    };

    int U { [A] get; set; } = Compute(1,
                                      2);

    int V { [A] get; set; } = 1;

    int W
    {
        [A] get; set;
    } = 1;
}
```

Before (`main`):
```csharp
class C
{
    X P
    {
        [A]
        get;
        set;
    } = new X
        {
            A = 1
        };

    X R
    {
        [A]
        [B]
        get;
        set;
    } = new X
        {
            A = 1
        };

    string S
    {
        [A]
        get;
        set;
    } = @"a
b";

    Func<int> T
    {
        [A]
        get;
        set;
    } = () =>
        {
            return 1;
        };

    int U
    {
        [A]
        get;
        set;
    } = Compute(1,
                2);

    int V { [A] get; set; } = 1;

    int W
    {
        [A]
        get;
        set;
    } = 1;
}
```

After, A (recommended) — the initializer does not count, whatever makes it span lines; the accessor list stays on the property's line and the initializer is laid out as it is without the attribute. `V` (one-line initializer) and `W` (accessor list itself written over several lines) are the two sides of the boundary and keep today's output:
```csharp
class C
{
    X P { [A] get; set; } = new X
                            {
                                A = 1
                            };

    X R { [A, B] get; set; } = new X
                               {
                                   A = 1
                               };

    string S { [A] get; set; } = @"a
b";

    Func<int> T { [A] get; set; } = () =>
                                    {
                                        return 1;
                                    };

    int U { [A] get; set; } = Compute(1,
                                      2);

    int V { [A] get; set; } = 1;

    int W
    {
        [A]
        get;
        set;
    } = 1;
}
```
Analyzer, with A: code written as A's output above is no longer reported by RH5530 (Accessor attributes must follow placement rules) on `[A]` and `[A, B]`, nor by RH5531 (Accessor attribute lists must follow shape rules) on `[A, B]`; today both report it. Without this, the rules would keep asking for a layout the formatter decided against.

After, B: unchanged from today (the `Before` block); the rule's text is reworded to say the list is laid out over several lines when the initializer spans lines. RH5530 and RH5531 keep reporting code written as A's output.

The list of members is complete for the kinds of reason an initializer spans lines that the run found (laid out by the formatter: `P`, `R`, `T`; written so and kept: `S`, `U`); A covers every reason, not only these.

Why A: the attribute marks one accessor and says nothing about the initializer, so the same property with and without it should differ only by the attribute.

### Internal choices

None yet.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2059

### Changed requirements

None yet. Depends on the answer to question 2.

### Examples for the tests

None yet.

### Examples checked

- Inputs and outputs of question 2: `scripts/format.sh` over `/tmp/sa/w-out/w2059.cs` (copy of `/tmp/sa/w/w2059.cs`); the *Before* block is that output verbatim (attribute class declarations omitted). `scripts/compile-fixture.sh /tmp/sa/w`: compiles.
- `scripts/apply-fix.sh --diagnostics-only RH5530 /tmp/sa/w`: RH5530 reports the accessor attribute of all six members as written (each declaration is written over two lines), under LF and CRLF. Neither option of question 2 changes that: the rule judges the code as written.
- The *After, A* and *After, B* blocks of question 2 are written by hand from the *Before* layouts (the `long` indexer in A as the unattributed form of the same indexer gives it; each list in B as the `short` indexer's list is laid out today); no code produces them yet.
- `int this[[A]⏎ long a] { get; }` (no accessor attribute) formats to one line and is stable in a second run (`/tmp/sa/id/id.cs`), so the idempotency issue the issue text mentions no longer reproduces for that shape.

### Output questions

Facts for the follow-up filter: as for question 1 — damages no user code, no corpus hit (same search). An indexer or property with an accessor attribute and a wrapped head is rare.

**2 · Formatter · attributed accessor list behind a declaration the formatter joins onto one line**

Input:
```csharp
abstract class C
{
    public
        int P { [A] get; set; }

    int
        Q { [A] get; set; }

    public abstract int this
        [int a] { [A] get; }

    public abstract int this[[A]
                             long a] { [B] get; }

    public abstract int this[string a,
                             string b] { [A] get; }

    public abstract int this[short a, // a
                             short b] { [A] get; }
}
```

Before (`main`):
```csharp
abstract class C
{
    public int P { [A] get; set; }

    int Q { [A] get; set; }

    public abstract int this[int a] { [A] get; }

    public abstract int this[[A] long a]
    {
        [B]
        get;
    }

    public abstract int this[string a, string b] { [A] get; }

    public abstract int this[short a, // a
                             short b]
    {
        [A]
        get;
    }
}
```

After, A (recommended) — the declaration is judged on the lines the formatter gives it: every declaration it joins onto one line keeps its list on that line. Only the `long` indexer changes; the `short` indexer, which a comment keeps over two lines, is the other side of the boundary and keeps today's output:
```csharp
abstract class C
{
    public int P { [A] get; set; }

    int Q { [A] get; set; }

    public abstract int this[int a] { [A] get; }

    public abstract int this[[A] long a] { [B] get; }

    public abstract int this[string a, string b] { [A] get; }

    public abstract int this[short a, // a
                             short b]
    {
        [A]
        get;
    }
}
```

After, B — the declaration is judged as written: every declaration written over several lines gets its list laid out, also where the formatter joins the declaration itself onto one line:
```csharp
abstract class C
{
    public int P
    {
        [A]
        get;
        set;
    }

    int Q
    {
        [A]
        get;
        set;
    }

    public abstract int this[int a]
    {
        [A]
        get;
    }

    public abstract int this[[A] long a]
    {
        [B]
        get;
    }

    public abstract int this[string a, string b]
    {
        [A]
        get;
    }

    public abstract int this[short a, // a
                             short b]
    {
        [A]
        get;
    }
}
```

The members are complete for the kinds of wrap the run checked (modifier, type and name, `this` and `[`, a parameter's attribute list, between two parameters, a wrap a comment keeps); A and B each cover every kind.

Why A: the same declaration written without the wrap keeps the list on its line, and the formatter already does so for every joined declaration but the `long` indexer.

### Internal choices

None yet.

### Follow-up candidates

_None._

## Whole run

The two questions are independent: A or B on one does not decide the other. Together, with A on both, the rule reads: an attributed accessor list stays on the declaration's line when the declaration, as the formatter lays it out and without its initializer, is on one line. Once the answers are in, I write one change doc covering both issues (one shared rule) and the spec diff on FMT-BREAK-024, FMT-BREAK-027, FMT-BREAK-032, and — under A on question 1 — SHARED-ATTR-006 and SHARED-ATTR-014.
