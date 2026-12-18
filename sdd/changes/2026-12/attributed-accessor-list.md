# An attributed accessor list ignores the initializer and the wraps the phase joins

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-024, FMT-BREAK-032, SHARED-ATTR-006, SHARED-ATTR-014, RH5530-001, RH5531-001, RH5531-002 |
| Depends on | [accessor-list-wrapped-declaration.md](accessor-list-wrapped-declaration.md) |

## What

A property or an indexer whose accessor list has an attribute on an accessor keeps that list on the declaration's line when the declaration is on one line, and otherwise has it laid out over several lines (FMT-BREAK-024). This change decides which lines count:

- **The initializer does not count.** Everything behind the accessor list's closing brace — a property's initializer, from its `=` through its value, and the `;` — is outside the declaration judged, however many lines it spans and whatever makes it span them. The list stays on the declaration's line, and the initializer is laid out as it is without the attribute. Before this change, an initializer over several lines laid the list out over several lines.
- **A line break the phase joins does not count.** The declaration is judged on the lines the line-break phase gives it, not as written. A declaration the phase joins onto one line keeps the list on that line. Before this change, an indexer whose parameter's attribute list was wrapped from the parameter (`int this[[A]⏎long a] { [B] get; }`) was joined, but its list was laid out over several lines; every other joined wrap the run checked already kept the list on the line.
- **What stays.** A line break the phase keeps in the declaration, such as one behind a comment, keeps the list laid out over several lines, and so do a line break directly in front of the list's opening brace and one inside the list, which the phase does not join for an attributed list.

The rules that check accessor attribute lists follow the first point: a placement rule (SHARED-ATTR-006) and a list-shape rule (SHARED-ATTR-014) judge the declaration without its initializer. The analyzers judge the code as written, so the second point changes no diagnostic. The attribute lists of an accessor whose list stays on the declaration's line keep the merged shape, also with an initializer over several lines (FMT-BREAK-032).

A code fix that formats such a property through the formatter produces the new layout. Among the fixes run, the RH5111 fix formats such a property, and its result changes (below). RH5113 joins only the semicolon and keeps the list on its line, before and after. RH5523 joins the parameter's attribute list and already gives the one-line indexer of the second point. RH5408 does not report a list with an attributed accessor (RH5408-002). The fixes run are examples, not a complete list for every input.

## Why

thoenissen/Reihitsu#1552 asked about a property whose attributed accessor list was spread over five lines because its initializer, an object creation the formatter lays out over several lines, made the declaration span lines. The same property without the attribute keeps its list on one line. thoenissen/Reihitsu#2059 asked about indexers whose wrap the phase joins: FMT-BREAK-024 left open whether a joined declaration counts as on one line for an attributed list, and the code answered differently by the kind of wrap. The maintainer triaged both into one run as one open question on FMT-BREAK-024.

The attribute marks one accessor. It says nothing about the initializer that follows the list, nor about a line break the phase removes from the declaration, so neither should decide the list's layout: the same property with and without the attribute then differs only by the attribute, and a reader never sees the line break that decided it.

## Visible output changes

Every *before* below is the output of `main` at 42be213, produced with `scripts/format.sh`, `scripts/apply-fix.sh`, or `scripts/apply-fix.sh --diagnostics-only`. Every *after* is derived from the requirements; it is not built yet. The columns of an initializer in an *after* are those the formatter gives the same property without the attribute today.

### Formatter — an initializer over several lines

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

    int V { [A] get; set; } // v
        = 1;

    int W
    {
        [A] get; set;
    } = 1;
}
```

Before:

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

    int V
    {
        [A]
        get;
        set;
    } // v
        = 1;

    int W
    {
        [A]
        get;
        set;
    } = 1;
}
```

After:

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

    int V { [A] get; set; } // v
        = 1;

    int W
    {
        [A]
        get;
        set;
    } = 1;
}
```

`W`, whose accessor list is itself written over several lines, keeps today's output.

### Formatter — a declaration the phase joins

Input:

```csharp
abstract class C
{
    public
        int P { [A] get; set; }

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

Before:

```csharp
abstract class C
{
    public int P { [A] get; set; }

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

After:

```csharp
abstract class C
{
    public int P { [A] get; set; }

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

Only the `long` indexer changes; the `short` indexer, which a comment keeps over two lines, keeps today's output.

### Analyzer diagnostics

Code written as the formatter's new output of the first input is no longer reported where today it is. The rules judge the code as written, so the second input changes no diagnostic: RH5530 reports the accessor attribute of every member written over two lines, before and after.

Input (written as the new output):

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

    X T { [A] [B] get; set; } = new X
                                {
                                    A = 1
                                };

    int U { [return: A] get; set; } = Compute(1,
                                              2);

    int V { [A] get; set; }
        = 1;
}
```

Before:

```csharp
class C
{
    X P { {|RH5530:[A]|} get; set; } = new X
                            {
                                A = 1
                            };

    X R { {|RH5530:{|RH5531:[A, B]|}|} get; set; } = new X
                               {
                                   A = 1
                               };

    X T { {|RH5530:[A]|} {|RH5530:[B]|} get; set; } = new X
                                {
                                    A = 1
                                };

    int U { {|RH5527:[return: A]|} get; set; } = Compute(1,
                                              2);

    int V { {|RH5530:[A]|} get; set; }
        = 1;
}
```

After:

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

    X T { [A] {|RH5531:[B]|} get; set; } = new X
                                {
                                    A = 1
                                };

    int U { [return: A] get; set; } = Compute(1,
                                              2);

    int V { [A] get; set; }
        = 1;
}
```

- RH5530 (Accessor attributes must follow placement rules) and RH5527 (Return value attributes must be on their own line), and every other placement rule that checks the lists of an accessor (SHARED-ATTR-006), no longer report an accessor's list there, so their fixes are not offered there either. Today the RH5530 fix writes `X P { [A]⏎        get; set; } = new X`.
- RH5531 (Accessor attribute lists must follow shape rules) and RH5528 (Return value attribute lists must use one attribute per list), and every other list-shape rule (SHARED-ATTR-014), no longer report a list that holds several attributes there (`[A, B]`, `[return: A, B]`), and RH5531 reports the second of two lists of one target there (`[A] [B]`), whose fix merges them into `[A, B]`, as on a property without an initializer (RH5531-002).

### Code-fix results

The RH5111 fix (Assignments must have proper line breaks) formats the whole property:

```csharp
class C
{
    X P { [A] get; set; } =
        new X { A = 1 };
}
```

Before:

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
}
```

After:

```csharp
class C
{
    X P { [A] get; set; } = new X
                            {
                                A = 1
                            };
}
```

## Decisions

### The initializer never counts (maintainer)

The maintainer answered that an initializer over several lines never counts for an attributed accessor list, whatever makes it span lines: the list stays on the property's line, the initializer is laid out as it is without the attribute, an accessor's attribute lists keep the merged shape there (`[A, B]`), and RH5530 and RH5531 stop reporting code written as that output. The rest of the reading follows from the answer's reason — the attribute says nothing about the initializer, so the same property with and without it differs only by the attribute — and gives one output in each case:

- the initializer is everything behind the list's closing brace, so a line break in front of its `=` (`int V { [A] get; set; } // v⏎= 1;`) does not count either;
- SHARED-ATTR-006 and SHARED-ATTR-014 are the shared requirements behind RH5530 and RH5531, so every rule that uses them for the lists of an accessor follows, RH5527 and RH5528 included;
- in that layout, RH5531 asks for the merged shape (RH5531-002), so it reports `[A] [B]` there, as the formatter merges it (FMT-BREAK-032);
- a code fix that formats such a property through the formatter, such as the RH5111 fix, produces the formatter's output.

### A declaration is judged on the lines the formatter gives it (maintainer)

The maintainer answered that every declaration the line-break phase joins onto one line keeps its attributed accessor list on that line, and that a wrap a comment keeps stays laid out. A line break directly in front of the list's opening brace and one inside the list stay as they count today: the phase joins neither for an attributed list, so the list written over several lines stays laid out.

### FMT-BREAK-024 keeps both sentences

The attributed list stays in FMT-BREAK-024's second sentence, and the conditions are added under it, next to the conditions of the first sentence. The existing tests of attributed accessor lists carry FMT-BREAK-024's tag, which stays correct.

## Alternatives considered

- **An initializer over several lines lays the list out over several lines, as before, with the rule reworded to say so** — rejected by the maintainer: the same property with and without the attribute would differ by five lines, and the rules would keep asking for a layout the formatter has no reason for.
- **A declaration is judged as written, so a declaration the phase joins gets its attributed list laid out** — rejected by the maintainer: it would lay out the list behind every joined wrap, which the phase keeps on the line today for all but one kind, and a reader of the output would see no reason for it.
- **A new requirement for the attributed list, split from FMT-BREAK-024** — rejected: the tests of attributed lists would all change their tags, and the two sentences share the declaration and the line they are judged on.
