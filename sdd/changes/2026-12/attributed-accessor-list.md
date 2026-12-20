# An attributed accessor list ignores the initializer and the wraps the phase joins

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-024, FMT-BREAK-032, SHARED-ATTR-006, SHARED-ATTR-014, RH5530-001, RH5531-001, RH5531-002 |
| Depends on | [accessor-list-wrapped-declaration.md](accessor-list-wrapped-declaration.md) |

## What

A property or an indexer whose accessor list has an attribute on an accessor keeps that list on the declaration's line when the declaration is on one line, and otherwise has it laid out over several lines (FMT-BREAK-024). This change decides which lines count:

- **The initializer does not count.** Everything behind the accessor list's closing brace — a property's initializer, from its `=` through its value, and the `;` — is outside the declaration judged, however many lines it spans and whatever makes it span them: a value laid out or written over several lines, a verbatim or raw string literal, or a comment or directive between the list's closing brace and the `=`. The list stays on the declaration's line, and the initializer is laid out as it is without the attribute. Before this change, an initializer over several lines laid the list out over several lines.
- **A line break the phase joins does not count.** The declaration is judged on the lines the line-break phase gives it, not as written: on the lines it has once every join of the phase in front of the list and inside it is made, before the phase shapes and places the attribute lists of the accessors (FMT-BREAK-032, FMT-BREAK-027), which follow the layout judged. A declaration the phase joins onto one line keeps the list on that line, whichever requirement joins the line break. Before this change, that held only for a join the phase made before it decided the list's layout — a modifier, the type and the name (FMT-BREAK-056), `this` and `[` (FMT-BREAK-011), two parameters (FMT-BREAK-058). A line break the phase joined after that decision left the list laid out over several lines on a joined declaration: a line break behind a parameter's attribute list (FMT-BREAK-027; `int this[[A]⏎long a] { [B] get; }`, also in several parameters and with a comment behind the list), and a line break in a member access inside a parameter's default value or inside a parameter attribute's argument (FMT-BREAK-019, FMT-BREAK-061; `int this[int a = int.⏎MaxValue]`, `int this[long a = long⏎.MaxValue]`, `int this[[A(int.⏎MaxValue)] short a]`). Every such declaration now keeps the list on its joined line.
  The same holds for a line break inside the list that the phase joins. Before this change, a line break in a member access inside an accessor attribute's argument (FMT-BREAK-019, FMT-BREAK-061; `int P { [A(int.⏎MaxValue)] get; set; }`) left the list laid out over several lines; it now keeps the list on the line. A line break inside the list the phase joined before it decided the list's layout — behind an accessor's modifier (FMT-BREAK-041; `private⏎set;`) or inside an argument such as `typeof(System.⏎String)` — already kept it there. A line break the phase removes only when it shapes and places the accessors' attribute lists — behind an accessor's `param:` or `typevar:` list, or between two lists it merges — is still there when the declaration is judged, so it counts, as before this change (*What stays*).
- **What stays.** A line break the phase keeps, in the declaration in front of the list or inside the list, keeps the list laid out over several lines: one behind a comment; a wrap another requirement lays out over several lines, such as a binary operator's in an accessor attribute's argument (`[A(1⏎+ 2)]`, FMT-BREAK-017); and a line break the phase does not join before the declaration is judged — one directly in front of the list's opening brace, and one between the list's braces, its accessors, and their attribute lists (`{ [A]⏎get; set; }`), also where the phase removes it afterwards when it shapes and places the accessors' attribute lists (`{ get; [param: A]⏎set; }`, `{ get; [param: A]⏎[param: B] set; }`).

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

### Formatter — a raw string, and trivia in front of the initializer's `=`

What makes the initializer span lines can also be a raw string literal, or a comment or a directive between the list's closing brace and the `=`. The list stays on the line there too, and the initializer is laid out as it is without the attribute: a raw string's content lines move under its opening quotes, and a comment on a line of its own in front of the `=` gets a blank line in front of it, as without the attribute; that blank line is today's output for the property without the attribute, and this change does not touch it.

Input:

```csharp
class C
{
    string R { [A] get; set; } = """
        a
        """;

    int G { [A] get; set; }
        /* g */
        = 1;

    int K { [A] get; set; } /* k */ = 1 +
                                      2;

    int H { [A] get; set; }
#pragma warning disable CS0169
        = 1;
#pragma warning restore CS0169

    int D { [A] get; set; }
#if DEBUG
        = 1;
#else
        = 2;
#endif
}
```

Before:

```csharp
class C
{
    string R
    {
        [A]
        get;
        set;
    } = """
        a
        """;

    int G
    {
        [A]
        get;
        set;
    }

        /* g */
        = 1;

    int K
    {
        [A]
        get;
        set;
    } /* k */ = 1
                + 2;

    int H
    {
        [A]
        get;
        set;
    }
#pragma warning disable CS0169
        = 1;
#pragma warning restore CS0169

    int D
    {
        [A]
        get;
        set;
    }
#if DEBUG
        = 1;
#else
        = 2;
#endif
}
```

After:

```csharp
class C
{
    string R { [A] get; set; } = """
                                 a
                                 """;

    int G { [A] get; set; }

        /* g */
        = 1;

    int K { [A] get; set; } /* k */ = 1
                                      + 2;

    int H { [A] get; set; }
#pragma warning disable CS0169
        = 1;
#pragma warning restore CS0169

    int D { [A] get; set; }
#if DEBUG
        = 1;
#else
        = 2;
#endif
}
```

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

    public abstract int this[[A]
                             ulong a,
                             [A]
                             char b] { [B] get; }

    public abstract int this[[A]
                             byte a] { [B] get; } // e

    public abstract int this[uint a = uint.
                                  MaxValue] { [A] get; }

    public abstract int this[sbyte a = sbyte
                                   .MaxValue] { [A] get; }

    public abstract int this[[A(int.
                                MaxValue)] ushort a] { [B] get; }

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

    public abstract int this[[A] ulong a, [A] char b]
    {
        [B]
        get;
    }

    public abstract int this[[A] byte a]
    {
        [B]
        get;
    } // e

    public abstract int this[uint a = uint.MaxValue]
    {
        [A]
        get;
    }

    public abstract int this[sbyte a = sbyte.MaxValue]
    {
        [A]
        get;
    }

    public abstract int this[[A(int.MaxValue)] ushort a]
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

    public abstract int this[[A] ulong a, [A] char b] { [B] get; }

    public abstract int this[[A] byte a] { [B] get; } // e

    public abstract int this[uint a = uint.MaxValue] { [A] get; }

    public abstract int this[sbyte a = sbyte.MaxValue] { [A] get; }

    public abstract int this[[A(int.MaxValue)] ushort a] { [B] get; }

    public abstract int this[string a, string b] { [A] get; }

    public abstract int this[short a, // a
                             short b]
    {
        [A]
        get;
    }
}
```

The indexers whose line break the phase joins only after it decides the list's layout change: behind a parameter's attribute list (`long`, `ulong` and `char`, `byte`, whose comment behind the list stays behind it) and in a member access (`uint`, `sbyte`, `ushort`). `P`, `int`, and `string`, whose line break is joined before that decision, already keep the list on the line; the `short` indexer, which a comment keeps over two lines, keeps today's output.

### Formatter — a line break the phase joins inside the list

The *after* of this subsection is the output of the code at 8f309c3, produced with `scripts/format.sh`.

Input:

```csharp
abstract class C
{
    int P { [A(int.
        MaxValue)] get; set; }

    int Q { [A] get; [A(int
        .MaxValue)] set; } = 1;

    public abstract int this[int a] { [A(int.
        MaxValue)] get; }

    int R { [A(typeof(System.
        String))] get; set; }

    int S { [A]
        get; set; }

    int T { [A(1
        + 2)] get; set; }

    int U { get; [param: A]
        set; }

    int V { get; [param: A]
        [param: B] set; }
}
```

Before:

```csharp
abstract class C
{
    int P
    {
        [A(int.MaxValue)]
        get;
        set;
    }

    int Q
    {
        [A]
        get;
        [A(int.MaxValue)]
        set;
    } = 1;

    public abstract int this[int a]
    {
        [A(int.MaxValue)]
        get;
    }

    int R { [A(typeof(System.String))] get; set; }

    int S
    {
        [A]
        get;
        set;
    }

    int T
    {
        [A(1
           + 2)]
        get;
        set;
    }

    int U
    {
        get;
        [param: A] set;
    }

    int V
    {
        get;
        [param: A, B] set;
    }
}
```

After:

```csharp
abstract class C
{
    int P { [A(int.MaxValue)] get; set; }

    int Q { [A] get; [A(int.MaxValue)] set; } = 1;

    public abstract int this[int a] { [A(int.MaxValue)] get; }

    int R { [A(typeof(System.String))] get; set; }

    int S
    {
        [A]
        get;
        set;
    }

    int T
    {
        [A(1
           + 2)]
        get;
        set;
    }

    int U
    {
        get;
        [param: A] set;
    }

    int V
    {
        get;
        [param: A, B] set;
    }
}
```

The members whose line break in a member access inside an accessor attribute's argument the phase joins change: `P`, `Q` (on the second accessor, with an initializer), and the indexer. `R`, whose line break is joined before the list's layout is decided, already keeps the list on the line. `S`, whose line break between the attribute list and its accessor the phase keeps, and `T`, whose binary operator's wrap the phase keeps, keep today's output. So do `U` and `V`: the line break behind the `param:` list, and the one between two `param:` lists, are still there when the declaration is judged, and the phase removes them only afterwards, when it places and merges the accessor's attribute lists on the laid-out list; where a `param:` list on an accessor stands is not specified (FMT-BREAK-027).

### Analyzer diagnostics

Code written as the formatter's new output of the first two inputs is no longer reported where today it is. Today RH5530 reports the accessor attribute of each member of the second input written as its *After* (`R`, `G`, `K`, `H`, `D`); after the change it reports none of them, as for `V` below. The rules judge the code as written, so the input of the declarations the phase joins changes no diagnostic: RH5530 reports the accessor attribute of every member written over two lines, before and after.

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

The maintainer answered that an initializer over several lines never counts for an attributed accessor list, whatever makes it span lines: the list stays on the property's line, the initializer is laid out as it is without the attribute, an accessor's attribute lists keep the merged shape there (`[A, B]`), and RH5530 and RH5531 stop reporting code written as that output. The rest of the reading follows from the answer's reason — the attribute says nothing about the initializer, so the same property with and without it differs only by the attribute — and gives one output in each case. The lead recorded each of these cases as an answered pattern of this answer; none is asked again:

- the initializer is everything behind the list's closing brace, so a line break in front of its `=` that an end-of-line comment keeps (`int V { [A] get; set; } // v⏎= 1;`) does not count either;
- the same holds for any other trivia in the gap between the list's closing brace and the `=`: a `/* */` or `/** */` comment, on the `}`'s line or on a line of its own, and a directive — `#pragma`, or `#if`/`#else`/`#endif` with disabled text — on the lines in front of the `=`. The list stays on the line, and the gap keeps the output it has without the attribute;
- a raw string literal as the value counts no more than any other value: the list stays on the line, and the content lines and closing quotes move under the opening quotes, as without the attribute;
- SHARED-ATTR-006 and SHARED-ATTR-014 are the shared requirements behind RH5530 and RH5531, so every rule that uses them for the lists of an accessor follows, RH5527 and RH5528 included;
- in that layout, RH5531 asks for the merged shape (RH5531-002), so it reports `[A] [B]` there, as the formatter merges it (FMT-BREAK-032);
- a code fix that formats such a property through the formatter, such as the RH5111 fix, produces the formatter's output.

### A declaration is judged on the lines the formatter gives it (maintainer)

The maintainer answered that every declaration the line-break phase joins onto one line keeps its attributed accessor list on that line, and that a wrap a comment keeps stays laid out. The answer covers every requirement that joins a line break in front of the list, also one the phase applies after it has laid out the accessor list: a line break behind a parameter's attribute list (FMT-BREAK-027), in one parameter or in several, and with a comment behind the list's closing brace; and a line break in a member access inside a parameter's default value or inside a parameter attribute's argument (FMT-BREAK-019, FMT-BREAK-061). The lead recorded these as answered patterns of this answer. So is a line break inside the list that the phase joins, such as one in a member access inside an accessor attribute's argument (FMT-BREAK-019, FMT-BREAK-061; `int P { [A(int.⏎MaxValue)] get; set; }`): only a line break the phase keeps counts, wherever it stands from the declaration's first token judged through the list's closing brace, because the same declaration written without the joined line break keeps its list on its line. A line break the phase keeps inside the list stays as it counts today — a wrap another requirement keeps, such as `[A(1⏎+ 2)]`, and a line break the phase does not join for an attributed list: one directly in front of the list's opening brace, and one between the list's braces, its accessors, and their attribute lists. The list then stays laid out. Analyzers judge the code as written (SHARED-ATTR-006), so RH5530 still reports the accessor attribute of `int P { [A(int.⏎MaxValue)] get; set; }`, as it reports that of a declaration whose head the phase joins.

The lead decided the opposite case on its own, as a rare shape: a line break the phase removes only when it shapes and places the accessors' attribute lists. Those lists follow the layout of the accessor list (FMT-BREAK-032), so the phase judges the declaration before it shapes and places them, and a line break they remove — behind an accessor's `param:` or `typevar:` list (`int P { get; [param: A]⏎set; }`), or between two lists the merge joins (`[param: A]⏎[param: B] set;`) — still counts, and the list is laid out. That is the output before this change. The reason of the maintainer's answer would keep such a list on the line, but following it would mean placing and merging these lists before the layout is decided, which grows the formatter for a shape with no hit in the repository's sources.

### FMT-BREAK-024 keeps both sentences

The attributed list stays in FMT-BREAK-024's second sentence, and the conditions are added under it, next to the conditions of the first sentence. The existing tests of attributed accessor lists carry FMT-BREAK-024's tag, which stays correct.

## Alternatives considered

- **An initializer over several lines lays the list out over several lines, as before, with the rule reworded to say so** — rejected by the maintainer: the same property with and without the attribute would differ by five lines, and the rules would keep asking for a layout the formatter has no reason for.
- **A declaration is judged as written, so a declaration the phase joins gets its attributed list laid out** — rejected by the maintainer: it would lay out the list behind every joined wrap, which the phase keeps on the line today for the joins it makes before the accessor-list layout, and a reader of the output would see no reason for it.
- **A new requirement for the attributed list, split from FMT-BREAK-024** — rejected: the tests of attributed lists would all change their tags, and the two sentences share the declaration and the line they are judged on.
