# Formatter — Line breaks: attributes and accessors

| | |
|---|---|
| ID prefix | FMT-BREAK |
| Status | Active |
| Code owners | `PropertyLayoutLineBreakRewriter`, `AttributeTargetFormattingRewriter`, `AttributeTargetFormattingShared`, `AccessorListLayout` |
| Uses | FMT-PIPE-034, FMT-SPACE-008, FMT-SPACE-017, FMT-SPACE-022, FMT-STRUCT-009, FMT-STRUCT-014, FMT-STRUCT-028, FMT-STRUCT-029, FMT-UNSUP-012, FMT-UNSUP-013, FMT-UNSUP-025, SHARED-ATTR-014, SHARED-ATTR-018 |

This spec covers the line breaks of accessor lists, expression-bodied properties, indexers, and accessors, and attribute lists. It is an area spec of `LineBreakPhase`: the requirements every area relies on and the non-goals of the phase are in [line-breaks.md](line-breaks.md).

## Non-goals

- The non-goals of [line-breaks.md](line-breaks.md), which hold for every area spec of the phase.

## Requirements

### FMT-BREAK-024 — Simple auto-property accessor lists are on one line

The accessor list of a property or indexer whose accessors are all auto accessors without bodies, comments, or directives MUST be on one line, starting on the line the declaration ends on — the line of the token in front of the list's opening brace (`int P { get; set; }`) —, also when an initializer follows. An accessor list with an attribute on an accessor MUST stay on its line when the declaration, judged as stated below, is on one line and MUST otherwise be laid out over several lines; the spaces inside a list on one line are decided by FMT-SPACE-022.

An accessor without a body or an expression body counts as an auto accessor here wherever the member is declared: the `get;` and `set;` of an interface member and of an abstract member are laid out as those of an auto-property.

For the requirement's first sentence, which covers a list of auto accessors none of which carries an attribute, only the line the declaration ends on counts, never the lines in front of it, and the list joins that line whether it was written on it or over several lines:

- **A declaration the phase joins.** A line break inside the declaration that the phase joins — such as one in front of an indexer's opening bracket or in front of its closing bracket (FMT-BREAK-011), one between two parameters of an indexer (FMT-BREAK-058), or one between the declaration's type and its name (FMT-BREAK-056) — no longer shows in the output, and the list joins the line the joined declaration ends on.
- **A declaration that stays over several lines, for whatever reason.** Examples of such a reason are a line break the phase keeps behind a comment or a directive (FMT-BREAK-001), a wrap that another requirement lays out over several lines (an indexer's parameter list that a comment keeps from being joined, with one parameter per line, FMT-BREAK-012, FMT-BREAK-058), and a literal or a comment that itself spans several lines; the reasons are not limited to these. The list still joins the line the declaration ends on: `int this[int a, // a⏎         int b] { get; }`, not the list laid out over several lines below it.

This holds for that sentence only. For the requirement's second sentence, on an accessor list with an attribute on an accessor, the declaration is judged from its first token behind its own attribute lists through the list's closing brace, on the lines this phase gives it before it shapes and places the attribute lists of the declaration's accessors (FMT-BREAK-032, FMT-BREAK-027), which follow the layout judged here:

- **A line break the phase joins before that point does not count.** Such a line break, in the declaration in front of the list or inside the list — such as one in front of an indexer's opening bracket (FMT-BREAK-011), one between two parameters of an indexer (FMT-BREAK-058), one behind a parameter's attribute list (FMT-BREAK-027), one between the declaration's type and its name (FMT-BREAK-056), one behind an accessor's modifier (FMT-BREAK-041), or one in a member access, in a parameter's default value or in an attribute's argument, a parameter's or an accessor's (FMT-BREAK-019, FMT-BREAK-061) — no longer shows in the output, and a declaration the phase joins onto one line keeps the list on that line: `int this[[A]⏎long a] { [B] get; }` becomes `int this[[A] long a] { [B] get; }`, and `int P { [A(int.⏎MaxValue)] get; set; }` becomes `int P { [A(int.MaxValue)] get; set; }`.
- **A line break the declaration still holds at that point counts.** Such a line break, from the declaration's first token judged through the list's closing brace, in front of the list or inside it, keeps the declaration over several lines, and the list is laid out over several lines. Examples are a line break behind a comment (FMT-BREAK-001); a wrap another requirement lays out over several lines, in front of the list (FMT-BREAK-012, FMT-BREAK-058) or in an accessor attribute's argument (`[A(1⏎+ 2)]`, FMT-BREAK-017); and a line break the phase does not join before that point: one directly in front of the list's opening brace, and one between the list's braces, its accessors, and their attribute lists, a line break between an accessor's attribute list and the accessor or between two of an accessor's attribute lists included. Such a line break counts also where the phase removes it afterwards, when it shapes and places the accessors' attribute lists on the layout judged here — behind a `param:` or `typevar:` list, or between two lists it merges (FMT-BREAK-032). So `int this[short a, // a⏎short b] { [A] get; }`, `int S { [A]⏎get; set; }`, `int U { get; [param: A]⏎set; }`, `int V { get; [param: A]⏎[param: B] set; }`, and `int W⏎{⏎[A] get; set;⏎}` are laid out over several lines; where `U`'s and `V`'s `param:` list stands in that layout is FMT-BREAK-027's to decide, which leaves it unspecified.
- **The initializer does not count.** What follows the list's closing brace — a property's initializer, from its `=` through its value, and the `;` — is not part of the declaration judged here, however many lines it spans and whatever makes it span them: a value the formatter lays out over several lines, such as an object creation's initializer or a lambda's block, a literal or an argument list written over several lines, or a line break in front of the `=` that a comment keeps. The list stays on its line, and the initializer is laid out as it is without the attribute: `X P { [A] get; set; } = new X { A = 1 };` keeps `X P { [A] get; set; } = new X` on its line, as `X P { get; set; } = new X { A = 1 };` does.

A list of the first sentence never joins across a comment, a directive, or disabled text: the formatter refuses an input that holds one in the gap between the token in front of such a list's opening brace and the brace, whether that trivia keeps the brace off the token's line (`int R // r⏎{ get; set; }`) or not (`int Q /* q */ { get; set; }`) (FMT-UNSUP-025).

Why: An auto-property is a single declaration; spreading `get;` and `set;` over four lines adds height without information. RH5408 reports the same shape. An interface or abstract member's accessors are written exactly like an auto-property's and read the same way. The list belongs to the end of the declaration, not to its whole height: a wrap in front of it, whether the phase removes it or keeps it, says nothing about the accessors, so it must not change how a list of auto accessors without attributes is laid out — the same declaration written without the wrap gets the one-line list, and so does the same list written over several lines. The maintainer decided that the list joins the line the declaration ends on also behind a declaration that stays over several lines, however the list was written. A list with an attribute on an accessor is more than a plain list of auto accessors: whether its declaration spans lines decides its layout, as it decides where RH5530 and RH5531 want its attributes. The maintainer decided which lines count: the initializer follows the list and says nothing about its accessors, and a line break the phase joins no longer shows in the output, so neither decides the layout — the same property with and without the attribute differs only by the attribute, and a reader never sees the line break that would have decided it. The accessors' attribute lists are shaped and placed on the layout this requirement decides (FMT-BREAK-032), so the layout is judged before that shaping and placement, and a line break only they remove is judged as it stands in front of them.

Example:

```csharp
class C
{
    int P
    {
        get; set;
    } = 5;

    int Q { get;
        set; }
}
```

```csharp
class C
{
    int P { get; set; } = 5;

    int Q { get; set; }
}
```

Example — interface indexers whose declaration was wrapped in front of the opening bracket or the closing bracket of their parameter list: FMT-BREAK-011 joins the brackets, and the accessor list stays on, or joins, the declaration's line:

```csharp
interface I
{
    int this
        [int a] { get; }

    int this
        [string a]
    {
        get;
    }

    int this[long a
        ] { get; }
}
```

```csharp
interface I
{
    int this[int a] { get; }

    int this[string a] { get; }

    int this[long a] { get; }
}
```

Example — the same holds for an abstract indexer:

```csharp
abstract class C
{
    public abstract int this
        [int a] { get; set; }
}
```

```csharp
abstract class C
{
    public abstract int this[int a] { get; set; }
}
```

Example — a declaration that stays over several lines: an indexer's parameter list that a comment keeps from being joined keeps one parameter per line (FMT-BREAK-012, FMT-BREAK-058); the list stays on, or joins, the line the declaration ends on:

```csharp
interface I
{
    int this[int a, // a
             int b] { get; }

    int this[long a, // a
             long b]
    {
        get;
        set;
    }
}
```

```csharp
interface I
{
    int this[int a, // a
             int b] { get; }

    int this[long a, // a
             long b] { get; set; }
}
```

Example — an accessor list with an attribute on an accessor and an initializer over several lines: the initializer does not count, and the list stays on the property's line, whether the formatter lays the value out over several lines (`P`), the author wrote it so (`U`), or a comment keeps the `=` on a line of its own (`V`); a list written over several lines is laid out (`W`):

```csharp
class C
{
    X P { [A] get; set; } = new X { A = 1 };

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

```csharp
class C
{
    X P { [A] get; set; } = new X
                            {
                                A = 1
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

Example — an accessor list with an attribute on an accessor behind a declaration the phase joins stays on the joined line, whether the wrap stood in front of the opening bracket or behind a parameter's attribute list; behind a declaration a comment keeps over two lines, it is laid out:

```csharp
abstract class C
{
    public abstract int this
        [int a] { [A] get; }

    public abstract int this[[A]
                             long a] { [B] get; }

    public abstract int this[short a, // a
                             short b] { [A] get; }
}
```

```csharp
abstract class C
{
    public abstract int this[int a] { [A] get; }

    public abstract int this[[A] long a] { [B] get; }

    public abstract int this[short a, // a
                             short b]
    {
        [A]
        get;
    }
}
```

### FMT-BREAK-025 — Other accessor lists put one accessor per line

Every other accessor list — of properties, indexers, and events with accessor bodies or expression bodies, or with a comment or directive inside — MUST have its braces on their own lines and each accessor starting its own line. A comment behind an accessor MUST stay on that accessor's line.

Why: Once an accessor has a body, the list is a block of members, and the Allman rule of FMT-BREAK-002 applies to it like to a type body.

Example:

```csharp
class C
{
    int R { get { return _r; } set { _r = value; } }

    event Action E { add { } remove { } }

    int Q
    {
        get; // c
        set;
    }
}
```

```csharp
class C
{
    int R
    {
        get => _r;
        set => _r = value;
    }

    event Action E
    {
        add
        {
        }
        remove
        {
        }
    }

    int Q
    {
        get; // c
        set;
    }
}
```

The accessor bodies of `R` become expression bodies by FMT-STRUCT-009.

### FMT-BREAK-026 — Expression-bodied properties, indexers, and accessors are on one line with their arrow

The `=>` of an expression-bodied property or indexer and the start of its expression MUST be on the line of the declaration, and the `=>` of an expression-bodied accessor and the start of its expression MUST be on the line of the accessor's keyword. An accessor is every `get`, `set`, `init`, `add`, or `remove` accessor, of a property, an indexer, or an event. Both gaps count: the one in front of the `=>` and the one behind it. The phase joins them with the separator of FMT-BREAK-031 and writes no other whitespace around the arrow, also where it joins nothing; the arrow is spaced by FMT-SPACE-017. An accessor with a block body has no arrow and is not laid out by this requirement; its braces start their own lines (FMT-BREAK-002).

The joins never meet a comment, a directive, or disabled text: the formatter refuses an input that holds one in front of or behind the `=>` of an expression body (FMT-UNSUP-012, FMT-UNSUP-013), the arrow of an accessor included.

Why: An expression-bodied property is a one-line declaration by intent (FMT-STRUCT-014 creates them from get-only properties); a wrapped arrow makes it look like a statement. RH5401 reports the same shape for properties, RH5419 for indexers. An expression-bodied accessor is a one-line accessor by the same intent — FMT-STRUCT-009 writes `get => _v;` on one line when it converts an accessor body —, so its arrow is laid out as a property's is, as the maintainer decided; no rule reports a wrapped accessor arrow, which the formatter may do (P11). The arrow of a property is spaced like every other arrow, so its spacing is not this phase's.

Example:

```csharp
class C
{
    int S
        => 5;

    int T =>
        5;

    int this[int i]
        => i;
}
```

```csharp
class C
{
    int S => 5;

    int T => 5;

    int this[int i] => i;
}
```

Example — the arrow of an accessor, and an expression written below it, join the accessor keyword's line, in a property, an indexer, and an event alike; an accessor with a block body keeps its braces on lines of their own:

```csharp
using System;

class C
{
    private int _v;
    private Action _h;

    int V
    {
        get
            => _v;
        set =>
            _v = value;
    }

    int this[int i]
    {
        get
            =>
            i;
        set
        {
            _v = i;
            _v += value;
        }
    }

    event Action E
    {
        add
            => _h += value;
        remove
            => _h -= value;
    }
}
```

```csharp
using System;

class C
{
    private int _v;
    private Action _h;

    int V
    {
        get => _v;
        set => _v = value;
    }

    int this[int i]
    {
        get => i;
        set
        {
            _v = i;
            _v += value;
        }
    }

    event Action E
    {
        add => _h += value;
        remove => _h -= value;
    }
}
```

### FMT-BREAK-027 — Attribute lists of declarations start their own line

Each attribute list of a type, member, accessor, or other declaration MUST start its own line, and the declaration MUST start its own line behind its last list. Attribute lists of parameters and type parameters MUST stay on the parameter's line; a line break this removes does not wrap a parameter list (FMT-BREAK-062). An attribute list of a parenthesized lambda itself, in front of its parameter list, whose target is `param:` or `typevar:` MUST likewise stay on the lambda's line: `Func<int, int> f = [param: A]⏎(int a) => a;` becomes `Func<int, int> f = [param: A] (int a) => a;`, and a line break this removes does not wrap a list around the lambda (FMT-BREAK-062). The attribute lists of an accessor whose accessor list stays on the declaration's line (FMT-BREAK-024) MUST stay on that line. How many attributes a list holds is decided before this phase (FMT-STRUCT-028, FMT-STRUCT-029), and for the lists of an accessor by FMT-BREAK-032. This requirement leaves the placement of a list with a comment or directive between its brackets unspecified, the placement of a `param:` or `typevar:` list on an owner other than a parameter, a type parameter, or a parenthesized lambda, and the placement of a lambda's own list of another target.

Why: A list on its own line keeps each attribute visible and diffable on declarations, while parameter attributes stay inline so that a parameter list keeps one parameter per line. The RH55xx attribute placement rules report the same shapes.

Example:

```csharp
class C
{
    [A, B] void M([C] int a, [D, E] int b) { }

    [return: F] [G] int N() { return 0; }
}
```

```csharp
class C
{
    [A]
    [B]
    void M([C] int a, [D, E] int b)
    {
    }

    [return: F]
    [G]
    int N()
    {
        return 0;
    }
}
```

### FMT-BREAK-032 — The attribute lists of an accessor follow its accessor list's layout

In an accessor list that this phase lays out over several lines (FMT-BREAK-024, FMT-BREAK-025), an attribute list of an accessor that holds several attributes MUST be split into one list per attribute, as FMT-STRUCT-028 states for a declaration, with its conditions and with what it states a created list holds between its brackets. A list whose specifier is `param:` or `typevar:` is the exception there, as in FMT-STRUCT-028: it MUST NOT be split, and the accessor's `param:` lists and its `typevar:` lists MUST each be merged into the first of them, as FMT-STRUCT-029 states and with its conditions. In an accessor list that stays on the declaration's line (FMT-BREAK-024), the attribute lists of an accessor MUST NOT be split, and its lists of one target MUST be merged into the first of them, as FMT-STRUCT-029 states for a parameter and with its targets and conditions. In either layout, a merge of an accessor's lists keeps no line break of the stretch it rewrites, and the space it writes is FMT-BREAK-031's recorded exception. The merge MUST write every comma between two attributes of the merged list — a comma it creates between the attributes of two merged lists and a comma the first list already held — with no trivia in front of it or behind it, no whitespace and no elastic trivia (FMT-PIPE-034); the space behind each such comma is the horizontal-spacing phase's (FMT-SPACE-008), and the recorded exception does not cover it. A comma the first list already held lies in the stretch the merge rewrites, so it loses a space it had behind it in the input, and the spacing phase writes that space again; the final output is the same. The merge of the attribute-list code fixes is no part of this phase and keeps its output (SHARED-ATTR-018). Which of the two layouts an accessor list has is the layout this phase gives it, not the one it was written in: an accessor list written on one line that the phase lays out over several lines is split, and one written over several lines that the phase joins onto the declaration's line is merged. This holds for the accessors of properties, indexers, and events.

Why: The shape follows from where the lists stand. On lines of their own, each attribute gets a line, as on any other declaration; on the declaration's line, a second list only repeats the brackets, and the list-shape rules do not report it there (SHARED-ATTR-014). A `param:` or `typevar:` list keeps the parameter shape in either layout, as on every owner (FMT-STRUCT-029). Whether an accessor list stays on the declaration's line is decided by this phase, on the lines it gives the declaration (FMT-BREAK-024), when it lays out the accessor list, so the shape of its attribute lists is decided here, behind that layout; a structural transform would have to predict it.

Example:

```csharp
class C
{
    int P { [A] [B] get; [C, D] set; }

    int Q
    {
        [A, B] get;
        [C] [D] set;
    }

    int R { [A, B] get => 1; }

    int S { [A] [B] get; set; } =
        1;

    X T { [A] [B] get; set; } = new X { A = 1 };
}
```

```csharp
class C
{
    int P { [A, B] get; [C, D] set; }

    int Q
    {
        [A]
        [B]
        get;
        [C]
        [D]
        set;
    }

    int R
    {
        [A]
        [B]
        get => 1;
    }

    int S { [A, B] get; set; } = 1;

    X T { [A, B] get; set; } = new X
                               {
                                   A = 1
                               };
}
```

Example — in an accessor list over several lines, the `param:` lists of a setter are merged, not split:

```csharp
class C
{
    int _v;

    int T
    {
        get => _v;
        [param: A] [param: B] set => _v = value;
    }
}
```

```csharp
class C
{
    int _v;

    int T
    {
        get => _v;
        [param: A, B] set => _v = value;
    }
}
```
