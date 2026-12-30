# Formatter — Line breaks: attributes and accessors

| | |
|---|---|
| ID prefix | FMT-BREAK |
| Status | Active |
| Code owners | `PropertyLayoutLineBreakRewriter`, `AttributeTargetFormattingRewriter`, `AttributeTargetFormattingShared`, `AccessorListLayout` |
| Uses | FMT-INDENT-017, FMT-INDENT-028, FMT-INDENT-034, FMT-PIPE-002, FMT-PIPE-014, FMT-PIPE-034, FMT-PIPE-035, FMT-SPACE-008, FMT-SPACE-017, FMT-SPACE-022, FMT-STRUCT-004, FMT-STRUCT-005, FMT-STRUCT-007, FMT-STRUCT-008, FMT-STRUCT-009, FMT-STRUCT-014, FMT-STRUCT-025, FMT-STRUCT-028, FMT-STRUCT-029, FMT-UNSUP-004, FMT-UNSUP-009, FMT-UNSUP-012, FMT-UNSUP-013, FMT-UNSUP-025, SHARED-ATTR-002, SHARED-ATTR-003, SHARED-ATTR-004, SHARED-ATTR-005, SHARED-ATTR-006, SHARED-ATTR-014, SHARED-ATTR-018, SHARED-ATTR-027, SHARED-ATTR-028, SHARED-ATTR-029, SHARED-ATTR-031, SHARED-JOIN-003 |

This spec covers the line breaks of accessor lists, the arrow of every expression-bodied member, and attribute lists. It is an area spec of `LineBreakPhase`: the requirements every area relies on and the non-goals of the phase are in [line-breaks.md](line-breaks.md).

## Non-goals

- The non-goals of [line-breaks.md](line-breaks.md), which hold for every area spec of the phase.

## Requirements

### FMT-BREAK-024 — Simple auto-property accessor lists are on one line

The accessor list of a property or indexer whose accessors are all auto accessors without bodies, comments, or directives MUST be on one line, starting on the line the declaration ends on — the line of the token in front of the list's opening brace (`int P { get; set; }`) —, also when an initializer follows. An accessor list with an attribute on an accessor MUST stay on its line when the declaration, judged as stated below, is on one line and MUST otherwise be laid out over several lines; the spaces inside a list on one line are decided by FMT-SPACE-022.

The gap in front of an accessor's `;` is FMT-BREAK-009's, which joins the `;` onto the accessor's last token in either layout; this requirement lays out the gaps between the list's braces and its accessors. An accessor without a body or an expression body counts as an auto accessor here wherever the member is declared: the `get;` and `set;` of an interface member and of an abstract member are laid out as those of an auto-property.

For the requirement's first sentence, which covers a list of auto accessors none of which carries an attribute, only the line the declaration ends on counts, never the lines in front of it, and the list joins that line whether it was written on it or over several lines:

- **A declaration the phase joins.** A line break inside the declaration that the phase joins — such as one in front of an indexer's opening bracket or in front of its closing bracket (FMT-BREAK-011), one between two parameters of an indexer (FMT-BREAK-058), or one between the declaration's type and its name (FMT-BREAK-056) — no longer shows in the output, and the list joins the line the joined declaration ends on.
- **A declaration that stays over several lines, for whatever reason.** Examples of such a reason are a line break the phase keeps behind a comment or a directive (FMT-BREAK-001), a wrap that another requirement lays out over several lines (an indexer's parameter list that a comment keeps from being joined, with one parameter per line, FMT-BREAK-012, FMT-BREAK-058), and a literal or a comment that itself spans several lines; the reasons are not limited to these. The list still joins the line the declaration ends on: `int this[int a, // a⏎         int b] { get; }`, not the list laid out over several lines below it.

This holds for that sentence only. For the requirement's second sentence, on an accessor list with an attribute on an accessor, the declaration is judged from its first token behind its own attribute lists through the list's closing brace, on the lines this phase gives it before it shapes and places the attribute lists of the declaration's accessors (FMT-BREAK-032, FMT-BREAK-027), which follow the layout judged here:

- **A line break the phase joins before that point does not count.** Such a line break, in the declaration in front of the list or inside the list — such as one in front of an indexer's opening bracket (FMT-BREAK-011), one between two parameters of an indexer (FMT-BREAK-058), one behind a parameter's attribute list (FMT-BREAK-027), one between the declaration's type and its name (FMT-BREAK-056), one behind an accessor's modifier (FMT-BREAK-041), one in front of an accessor's `;` (FMT-BREAK-009), one in a member access, in a parameter's default value or in an attribute's argument, a parameter's or an accessor's (FMT-BREAK-019, FMT-BREAK-061), or one inside a parameter's or an accessor's attribute list behind its `[`, around its specifier's colon, or in front of its `]` (FMT-BREAK-068) — no longer shows in the output, and a declaration the phase joins onto one line keeps the list on that line: `int this[[A]⏎long a] { [B] get; }` becomes `int this[[A] long a] { [B] get; }`, `int P { [A(int.⏎MaxValue)] get; set; }` becomes `int P { [A(int.MaxValue)] get; set; }`, `int S { [return:⏎A] get; set; }` becomes `int S { [return: A] get; set; }`, and `int T { [A] get⏎; set; }` becomes `int T { [A] get; set; }`.
- **A line break the declaration still holds at that point counts.** Such a line break, from the declaration's first token judged through the list's closing brace, in front of the list or inside it, keeps the declaration over several lines, and the list is laid out over several lines. Examples are a line break behind a comment (FMT-BREAK-001); a wrap another requirement lays out over several lines, in front of the list (FMT-BREAK-012, FMT-BREAK-058) or in an accessor attribute's argument (`[A(1⏎+ 2)]`, FMT-BREAK-017); and a line break the phase does not join before that point: one directly in front of the list's opening brace, and one between the list's braces, its accessors, and their attribute lists, a line break between an accessor's attribute list and the accessor or between two of an accessor's attribute lists included. So `int this[short a, // a⏎short b] { [A] get; }`, `int S { [A]⏎get; set; }`, `int U { get; [param: A]⏎set; }`, `int V { get; [param: A]⏎[param: B] set; }`, and `int W⏎{⏎[A] get; set;⏎}` are laid out over several lines; in that layout, each `param:` list of `U` and `V` starts its own line, and `set` starts its own line behind the last of them (FMT-BREAK-027, FMT-BREAK-032): `[param: A]⏎set;` and `[param: A]⏎[param: B]⏎set;`.
- **The initializer does not count.** What follows the list's closing brace — a property's initializer, from its `=` through its value, and the `;` — is not part of the declaration judged here, however many lines it spans and whatever makes it span them: a value the formatter lays out over several lines, such as an object creation's initializer or a lambda's block, a literal or an argument list written over several lines, or a line break in front of the `=` that a comment keeps. The list stays on its line, and the initializer is laid out as it is without the attribute: `X P { [A] get; set; } = new X { A = 1 };` keeps `X P { [A] get; set; } = new X` on its line, as `X P { get; set; } = new X { A = 1 };` does.

A list of the first sentence never joins across a comment, a directive, or disabled text: the formatter refuses an input that holds one in the gap between the token in front of such a list's opening brace and the brace, whether that trivia keeps the brace off the token's line (`int R // r⏎{ get; set; }`) or not (`int Q /* q */ { get; set; }`) (FMT-UNSUP-025).

Why: An auto-property is a single declaration; spreading `get;` and `set;` over four lines adds height without information. RH5408 reports a property, never an indexer, whose accessors are all auto accessors without attributes when its declaration spans several lines, unless every line break is one inside the initializer's value, or a comment or a directive behind the name and outside that value keeps the rule silent. The declaration it judges leaves out the property's attribute lists and includes the initializer and the `;`, so it also reports line breaks this requirement does not join, such as one in front of the initializer's `=` (FMT-BREAK-016) or of a `;` (FMT-BREAK-009). Where the formatter puts a list of auto accessors on one line and the rule is silent, the formatter does more than the rule ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). An interface or abstract member's accessors are written exactly like an auto-property's and read the same way. The list belongs to the end of the declaration, not to its whole height: a wrap in front of it, whether the phase removes it or keeps it, says nothing about the accessors, so it must not change how a list of auto accessors without attributes is laid out — the same declaration written without the wrap gets the one-line list, and so does the same list written over several lines. The maintainer decided that the list joins the line the declaration ends on also behind a declaration that stays over several lines, however the list was written. A list with an attribute on an accessor is more than a plain list of auto accessors: whether its declaration spans lines decides its layout, as it decides where RH5530 and RH5531 want its attributes. The maintainer decided which lines count: the initializer follows the list and says nothing about its accessors, and a line break the phase joins no longer shows in the output, so neither decides the layout — the same property with and without the attribute differs only by the attribute, and a reader never sees the line break that would have decided it. The maintainer confirmed this for the line break in front of an accessor's `;`, which FMT-BREAK-009 joins: `int S { [Obsolete] get⏎; set; }` keeps its list on one line. The accessors' attribute lists are shaped and placed on the layout this requirement decides (FMT-BREAK-032), so the layout is judged before that shaping and placement, and a line break only they remove is judged as it stands in front of them.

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

### FMT-BREAK-026 — The arrow of an expression-bodied member is on one line with its expression, and starts a line only behind a constraint clause or a constructor initializer

The start of the expression of a member's expression body MUST stand on the line of its `=>`. The `=>` MUST start a line of its own where the token in front of it is the last token of a constraint clause or of a constructor initializer, and MUST stand on the line of the token in front of it otherwise. A member here is every declaration that can hold an expression body: a method, a local function, a constructor, a finalizer, an operator, a conversion operator, a property, an indexer, and an accessor — every `get`, `set`, `init`, `add`, or `remove` accessor, of a property, an indexer, or an event. Both gaps count: the one in front of the `=>` and the one behind it, also where a blank line stands in it. The phase joins a gap with the separator of FMT-BREAK-031 and writes no other whitespace around the arrow, also where it joins nothing; the arrow is spaced by FMT-SPACE-017. Where the `=>` starts a line, the gap in front of it holds one line break and no blank line, and the indentation phase places the `=>` one level deeper than the line on which the member starts (FMT-INDENT-034), which is the column of the clause or the initializer in front of it (FMT-INDENT-017). A member with a block body has no arrow and is not laid out by this requirement; the braces of an accessor's block start their own lines (FMT-BREAK-002).

- **Whatever kept the body.** The requirement is decided by the `=>` of a member's expression body that this phase receives, not by the reason the member still has one. The reasons are named here only as explanation: a property, an indexer, and an accessor keep their expression body (FMT-STRUCT-008), and a member that FMT-STRUCT-004 or FMT-STRUCT-005 converts keeps it where the conversion is not applied — an `async` method or local function whose return type is not written as a task type (FMT-STRUCT-025), a conditional group that the conversion would split (FMT-STRUCT-007), or a part whose code the layout-only mode keeps (FMT-PIPE-035). A body kept for any other reason is laid out alike.
- **The token in front of the `=>`.** It is the last token of the member's head: a property's name, the `]` of an indexer's parameter list, an accessor's keyword, and the `)` of the parameter list of every other member, or, where a constraint clause or a constructor initializer follows that list, the last token of the last clause or of the initializer. Which of the two placements the `=>` gets is decided by the node that token ends, not by the lines of the head: behind the last token of a constraint clause (`TypeParameterConstraintClauseSyntax`) of a method or a local function, or of a constructor initializer (`ConstructorInitializerSyntax`), `: this(…)` or `: base(…)`, the `=>` starts a line of its own, also where it was written on the clause's or the initializer's line; behind every other token — a name, an accessor keyword, a `]`, or the `)` of a parameter list, also one that spans lines — the `=>` joins that token's line. The line breaks in front of that token are not this requirement's: a constraint clause and a constructor initializer start their own lines (FMT-BREAK-023, FMT-BREAK-010), and a parameter list keeps the lines the other requirements of the phase give it.
- **Only the two gaps.** A line break inside the expression, behind its first token, is not this requirement's: it stays or is joined as the other requirements of the phase decide, and the line it starts is placed by the indentation phase.
- **Code the build compiles.** A member in a branch of a conditional group that the build does not compile is disabled text, whose code no phase changes (FMT-PIPE-002): its arrow stays as written, while the arrow of the member in the branch the build compiles is joined.

The joins never meet a comment, a directive, or disabled text: the formatter refuses an input that holds one in front of or behind the `=>` of an expression body (FMT-UNSUP-012, FMT-UNSUP-013), the arrow of an accessor included.

Why: An expression-bodied property is a one-line declaration by intent (FMT-STRUCT-014 creates them from get-only properties); a wrapped arrow makes it look like a statement. RH5401 reports a property whose `=>` or the start of whose expression is not on the line of the property's name, and RH5419 an indexer whose `=>` or the start of whose expression is not on the line of the `]` that closes its parameter list; RH5419 also reports an indexer whose parameter list spans several lines, which FMT-BREAK-058 lays out, not this requirement, and both report a wrapped head (SHARED-JOIN-003), whose line breaks other requirements join. An expression-bodied accessor is a one-line accessor by the same intent — FMT-STRUCT-009 writes `get => _v;` on one line when it converts an accessor body —, so its arrow is laid out as a property's is, as the maintainer decided. A method, a local function, a constructor, a finalizer, an operator, and a conversion operator reach this phase with an arrow only where the formatter could not convert their body, and the maintainer decided that their arrow is laid out as a property's is, whatever kept it: an `async` method behind an alias or a custom task type keeps its arrow only because the formatter cannot see what its task type is, and a member kept for a conditional group or by a code fix's kept part is no different; a rule keyed on the reasons would leave the next reason out, while every arrow is one family (FMT-PIPE-014). The maintainer decided that no `=>` stands on the line of a constraint clause or a constructor initializer, where it would hang behind code that is not the member's signature, but on a line of its own below it, in the formatter and in the RH5110 fix alike, while behind a parameter list that spans lines the `=>` follows the `)`. The clause and the initializer start their own lines (FMT-BREAK-023, FMT-BREAK-010), so the `=>` behind them always starts a line too, and the expression behind it joins the arrow's line as everywhere else. The joined gaps are the ones directly at the arrow, so the line breaks inside a head that spans lines stay. No rule reports a wrapped arrow of an accessor or of a member the formatter could not convert, which the formatter may do (P11). The arrow of a property is spaced like every other arrow, so its spacing is not this phase's.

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

Example — an `async` method and an `async` local function whose return type is an alias keep their expression body (FMT-STRUCT-025), and their arrow and expression join the line of the parameter list's `)`, also across a blank line:

```csharp
using T = System.Threading.Tasks.Task;

class C
{
    async T RunAsync()
        => await T.Delay(1);

    async T StartAsync() =>
        await T.Delay(1);

    async T GoAsync()

        => await T.Delay(1);

    void M()
    {
        async T LocalAsync()
            => await T.Delay(1);
    }
}
```

```csharp
using T = System.Threading.Tasks.Task;

class C
{
    async T RunAsync() => await T.Delay(1);

    async T StartAsync() => await T.Delay(1);

    async T GoAsync() => await T.Delay(1);

    void M()
    {
        async T LocalAsync() => await T.Delay(1);
    }
}
```

Example — only the two gaps at the arrow are joined: the line break inside the expression stays, and the line it starts is placed from the joined arrow's line:

```csharp
using T = System.Threading.Tasks.Task;

class C
{
    T _first;
    T _second;

    async T RunAsync()
        => await (_first
                  ?? _second);
}
```

```csharp
using T = System.Threading.Tasks.Task;

class C
{
    T _first;
    T _second;

    async T RunAsync() => await (_first
                                     ?? _second);
}
```

Example — a method, a constructor, a finalizer, an operator, and a conversion operator keep their expression body because a conditional group crosses the span from the arrow to the semicolon (FMT-STRUCT-007); the arrow of the branch the build compiles joins, and the branch the build does not compile — here the `#if DEBUG` branches, with `DEBUG` undefined — stays as written:

```csharp
class C
{
    int _x;

#if DEBUG
    int M()
        => 1
#else
    int M() =>
        0
#endif
        ;

#if DEBUG
    C()
        => _x = 1
#else
    C() =>
        _x = 0
#endif
        ;

#if DEBUG
    ~C()
        => _x = 1
#else
    ~C() =>
        _x = 0
#endif
        ;

#if DEBUG
    public static C operator +(C a, C b)
        => a
#else
    public static C operator +(C a, C b) =>
        b
#endif
        ;

#if DEBUG
    public static explicit operator int(C c)
        => 1
#else
    public static explicit operator int(C c)
        => 0
#endif
        ;
}
```

```csharp
class C
{
    int _x;

#if DEBUG
    int M()
        => 1
#else
    int M() => 0
#endif
        ;

#if DEBUG
    C()
        => _x = 1
#else
    C() => _x = 0
#endif
        ;

#if DEBUG
    ~C()
        => _x = 1
#else
    ~C() => _x = 0
#endif
        ;

#if DEBUG
    public static C operator +(C a, C b)
        => a
#else
    public static C operator +(C a, C b) => b
#endif
        ;

#if DEBUG
    public static explicit operator int(C c)
        => 1
#else
    public static explicit operator int(C c) => 0
#endif
        ;
}
```

Example — where the head spans lines, the `=>` starts a line of its own behind the last constraint clause and behind a constructor initializer, `: this(…)` or `: base(…)`, also where it was written on the clause's or the initializer's line, and without a blank line in front of it, and the expression joins the arrow's line; behind the `)` of a parameter list over several lines the `=>` joins the `)`; the line breaks inside the head stay:

```csharp
using T = System.Threading.Tasks.Task;

class B
{
    protected B(int x)
    {
    }
}

class C : B
{
    int _x;

    C(int x)
        : base(x)
    {
        _x = x;
    }

    async T RunAsync<U>(U u) where U : class => await T.Delay(1);

    async T StartAsync<U>(U u)
        where U : class

        =>
        await T.Delay(1);

    async T GoAsync(int a,
                    int b)
        => await T.Delay(a + b);

    void M()
    {
        async T LocalAsync<U>(U u) where U : class
            => await T.Delay(1);
    }

#if DEBUG
    C()
        : this(1)
        => _x = 1
#else
    C() : this(0) =>
        _x = 0
#endif
        ;

#if DEBUG
    C(string s)
        : base(1)
        => _x = 1
#else
    C(string s)
        : base(0) => _x = 0
#endif
        ;
}
```

```csharp
using T = System.Threading.Tasks.Task;

class B
{
    protected B(int x)
    {
    }
}

class C : B
{
    int _x;

    C(int x)
        : base(x)
    {
        _x = x;
    }

    async T RunAsync<U>(U u)
        where U : class
        => await T.Delay(1);

    async T StartAsync<U>(U u)
        where U : class
        => await T.Delay(1);

    async T GoAsync(int a,
                    int b) => await T.Delay(a + b);

    void M()
    {
        async T LocalAsync<U>(U u)
            where U : class
            => await T.Delay(1);
    }

#if DEBUG
    C()
        : this(1)
        => _x = 1
#else
    C()
        : this(0)
        => _x = 0
#endif
        ;

#if DEBUG
    C(string s)
        : base(1)
        => _x = 1
#else
    C(string s)
        : base(0)
        => _x = 0
#endif
        ;
}
```

### FMT-BREAK-027 — Attribute lists of declarations start their own line

Each attribute list of a type, member, accessor, or other declaration MUST start its own line, and the declaration MUST start its own line behind its last list. What a list's specifier names does not change this: on a type, a delegate, a member, an enum member, a local function, and an accessor in an accessor list this phase lays out over several lines, a list with the specifier `param:` or `typevar:` starts its own line like a list without a specifier or with `return:`, and the declaration starts its own line behind it — `[typevar: A] class D<T>;` becomes `[typevar: A]⏎class D<T>;`, `[param: A] [B] void U()` becomes `[param: A]⏎[B]⏎void U()`, and in an accessor list over several lines `[param: A] set;` becomes `[param: A]⏎set;`. Attribute lists of parameters and type parameters MUST stay on the parameter's line, whatever their specifier; a line break this removes does not wrap a parameter list (FMT-BREAK-062). Which of the two placements a list gets is decided by the node it is attached to, not by its specifier: `[param: A] void M([param: B]⏎int a)` becomes `[param: A]⏎void M([param: B] int a)`. Every attribute list of a parenthesized lambda itself, in front of its parameter list — an `AttributeListSyntax` whose parent is the lambda expression —, MUST likewise stay on the lambda's line, whatever its specifier — none, a known target such as `method:`, `return:`, `param:`, `typevar:`, or `field:`, or one the compiler does not know — and whatever the lambda's body, an expression or a block: `Func<int, int> f = [A]⏎(int a) => a;` becomes `Func<int, int> f = [A] (int a) => a;`, and a line break this removes does not wrap a list around the lambda (FMT-BREAK-062). The line break this removes is the one behind such a list, in front of the token behind it: another of the lambda's lists, a modifier such as `static` or `async`, the lambda's return type, or its parameter list's `(`. The attribute lists of the lambda's parameters are a parameter's lists, and those of a local function, also one inside a lambda's block, are a declaration's. The attribute lists of an accessor whose accessor list stays on the declaration's line (FMT-BREAK-024) MUST stay on that line, whatever their specifier: `int P { get; [param: A] set; }` keeps its list on its line. How many attributes a list holds is decided before this phase (FMT-STRUCT-028, FMT-STRUCT-029), and for the lists of an accessor by FMT-BREAK-032. What stands between a list's brackets does not change its placement either (FMT-BREAK-069).

Why: A list on its own line keeps each attribute visible and diffable on declarations, while parameter attributes stay inline so that a parameter list keeps one parameter per line. The maintainer decided that the target a list names does not matter for its place: on a declaration a `param:` or `typevar:` list is laid out like every other list of the declaration, as a `return:` list is, and on a parameter or a type parameter every list stays inline, so the node the list is attached to decides alone. The attribute placement rules check the lists of declarations, accessors, and parameters against these placements, each rule the lists of one target: they compare each list's closing bracket with the token behind it (SHARED-ATTR-004) and, for a list that belongs on its own line, its opening bracket with the token in front of it (SHARED-ATTR-031), check the lists of a parameter by the parameter target (SHARED-ATTR-003), check a `param:` or `typevar:` list on any other declaration by that declaration's own target (SHARED-ATTR-028), and do not ask for the list of an accessor of an inline auto-property on a line of its own (SHARED-ATTR-006). SHARED-ATTR-006 judges the property as written, so a property that the author wrapped in front of its accessor list does not get this exemption, also where the formatter joins the property and keeps the accessor's list on its line. No placement rule checks a type parameter's list, a list whose specifier is not a C# attribute target (SHARED-ATTR-002), or a list for the token behind it when a comment or a directive stands between the two (SHARED-ATTR-005). The formatter places the first two like every other list of their owner, as it may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). A lambda is no declaration: it is an expression inside a statement or an argument, and its attribute lists are part of it. On a line of their own they left the lambda at a continuation column, split a short lambda over two lines, and made an argument list one argument per line for a single marker, which an index list then had to except again. The lists of every target stay on the lambda's line alike, as its `param:` and `typevar:` lists already did, so one rule covers every list the lambda carries; no attribute rule reports a lambda's own lists (SHARED-ATTR-027).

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

Example — the attribute lists of a lambda stay on its line, whatever their target and whatever the lambda's body; a line break written behind such a list is removed, and a comment keeps it (FMT-BREAK-001). A local function inside the method is a declaration, and its list starts its own line. The block of `b` aligns under the lambda's `(` (FMT-INDENT-028):

```csharp
using System;

class A : Attribute;

class C
{
    void P(Func<int, int> f, int i)
    {
    }

    void M()
    {
        Func<int, int> a = [A] (int x) => x;
        Func<int, int> b = [A] (int x) => { return x; };
        Func<int, int> r = [return: A] (int x) => x;
        Func<int, int> s = [method: A] static (int x) => x;
        P([A] (int x) => x, 1);
        Func<int, int> w = [A]
            (int x) => x;
        Func<int, int> k = [A] // k
            (int x) => x;
        [A] int L(int x) => x;
    }
}
```

```csharp
using System;

class A : Attribute;

class C
{
    void P(Func<int, int> f, int i)
    {
    }

    void M()
    {
        Func<int, int> a = [A] (int x) => x;
        Func<int, int> b = [A] (int x) =>
                               {
                                   return x;
                               };
        Func<int, int> r = [return: A] (int x) => x;
        Func<int, int> s = [method: A] static (int x) => x;

        P([A] (int x) => x, 1);

        Func<int, int> w = [A] (int x) => x;
        Func<int, int> k = [A] // k
            (int x) => x;
        [A]
        int L(int x)
        {
            return x;
        }
    }
}
```

Example — a `param:` or `typevar:` list on a type, a delegate, an enum member, a method, a local function, a finalizer, and a setter in an accessor list over several lines starts its own line like every other list, also next to a list of another target, and the declaration starts its own line behind it; a blank line behind such a list stays, as behind every list of a declaration (FMT-BREAK-030); a parameter's `param:` list stays on the parameter's line, and so does a setter's list in an accessor list on the declaration's line (the input compiles):

```csharp
using System;

class A : Attribute;
class B : Attribute;
class R : Attribute;

[typevar: A] class D<T>;

[param: A] delegate void E(int x);

enum G
{
    [param: A] X
}

class C
{
    private int _v;

    [param: A] [return: R] void M([param: B]
        int a)
    {
        [param: A] void L()
        {
        }
    }

    [param: A] [B] void U()
    {
    }

    [param: A]

    void V()
    {
    }

    [B] [param: A] ~C()
    {
    }

    int P { get; [param: A] set; }

    int Q
    {
        get => _v;
        [param: A] set => _v = value;
    }
}
```

```csharp
using System;

class A : Attribute;

class B : Attribute;

class R : Attribute;

[typevar: A]
class D<T>;

[param: A]
delegate void E(int x);

enum G
{
    [param: A]
    X
}

class C
{
    private int _v;

    [param: A]
    [return: R]
    void M([param: B] int a)
    {
        [param: A]
        void L()
        {
        }
    }

    [param: A]
    [B]
    void U()
    {
    }

    [param: A]

    void V()
    {
    }

    [B]
    [param: A]
    ~C()
    {
    }

    int P { get; [param: A] set; }

    int Q
    {
        get => _v;
        [param: A]
        set => _v = value;
    }
}
```

### FMT-BREAK-069 — A comment or directive between an attribute list's brackets does not change its placement

An attribute list that holds a comment, a directive, or disabled text between its brackets MUST be placed as FMT-BREAK-027 places every other list of its owner, in both directions: on a type, a delegate, a member, an enum member, a local function, and an accessor in an accessor list this phase lays out over several lines, the declaration starts its own line behind the list, and behind a list of a parameter, a type parameter, or a lambda, the token behind it is joined onto the line of the list's `]`. On the compilation unit, a file attribute list (`assembly:` or `module:`) behind such a list starts its own line, as FMT-BREAK-064 requires behind the `]` of every file attribute list: `[assembly: A /* c */] [assembly: B]` becomes `[assembly: A /* c */]⏎[assembly: B]`. Between its brackets means in the trivia between two tokens of the list, from its `[` through its `]`: behind the `[`, around the target's `:`, in front of the `]`, between two attributes, and inside the argument list of one of its attributes — `[return: /* c */ A] int M()` becomes `[return: /* c */ A]⏎int M()`. The placement changes only the gap between the list's `]` and the token behind it; the trivia between the brackets stays between the same two tokens, and so does each line break that a comment or directive keeps there (FMT-BREAK-001, FMT-BREAK-068). A list that such trivia keeps over several lines is placed by the line of its `]`: `[A // c⏎] void M()` becomes `[A // c⏎]⏎void M()`, and `void P([A // c⏎]⏎int a)` becomes `void P([A // c⏎] int a)`. A list that the structural transforms leave whole because of a comment or directive between its brackets (FMT-STRUCT-028) is placed the same way: `[A /* c */, B] void O()` becomes `[A /* c */, B]⏎void O()`.

Trivia in front of the `[` or behind the `]` is not between the brackets, and this requirement does not decide it: `/* c */ [A] void Q()` becomes `/* c */ [A]⏎void Q()`, and `[A] /* c */ void R()` becomes `[A] /* c */⏎void R()`, as without this requirement. A comment between an accessor's brackets lies inside its accessor list, so that list is laid out over several lines (FMT-BREAK-024), and the accessor's list then starts its own line: `int P { get; [A /* c */] set; }` becomes `int P⏎{⏎get;⏎[A /* c */]⏎set;⏎}`. A comment between the brackets of a field's or an event field's list lies in the span of a variable declaration, so the formatter refuses the input before this phase runs (FMT-UNSUP-004), and such a list is not placed: `[A /* c */] int _a;` is left as written. A directive or disabled text there is no comment, and such a field's list is placed like the others: `[A⏎#if DEBUG⏎, B⏎#endif⏎] int _b;` becomes `[A⏎#if DEBUG⏎, B⏎#endif⏎]⏎int _b;`.

Why: The maintainer decided that such a list is placed like every other list, in both directions. The comment or directive stays inside the brackets, between the tokens it was written between, and only the gap behind the `]` changes, which a placement may rewrite only where it holds no comment, directive, or disabled text (FMT-BREAK-001). The list then sits where every other list of its owner sits, and the attribute placement rules, which compare the line of the list's `]` with that of the token behind it (SHARED-ATTR-004) and the line of its `[` with that of the token in front of it (SHARED-ATTR-031), have nothing left to report on the output it formats; their fixes write the same layout (SHARED-ATTR-029). Before, the phase left such a list where it was written, and on a declaration the formatted output kept a diagnostic no fix could clear. A comment inside an attribute list is rare: RH5044 reports it.

Example — a declaration's lists start their own line, a parameter's and a lambda's list are joined onto the line of what follows them, and an accessor's list starts its own line in the accessor list its comment lays out over several lines (the input compiles). The input is parsed with no `DEBUG` symbol defined, as the CLI parses it, so the `, Obsolete` of `O` is disabled text; with `DEBUG` defined, that comma would stand behind a directive on a later line than `A`, and the formatter would refuse the input (FMT-UNSUP-009):

```csharp
using System;

class A : Attribute;

class C
{
    public int Value { [A /* c */] get; set; }

    [A /* c */] void M()
    {
    }

    void N([A /* c */]
        int a, int b)
    {
        Func<int, int> f = [A /* c */]
            (int x) => x;
    }

    [A
#if DEBUG
    , Obsolete
#endif
    ] void O()
    {
    }
}
```

```csharp
using System;

class A : Attribute;

class C
{
    public int Value
    {
        [A /* c */]
        get;
        set;
    }

    [A /* c */]
    void M()
    {
    }

    void N([A /* c */] int a, int b)
    {
        Func<int, int> f = [A /* c */] (int x) => x;
    }

    [A
#if DEBUG
    , Obsolete
#endif
     ]
    void O()
    {
    }
}
```

Example — a line comment in front of the `]`, a comment in an attribute's argument list, a list the split leaves whole, and, on the other side of the boundary, a comment in front of the `[` and behind the `]` (the input compiles):

```csharp
using System;

class A : Attribute
{
    public A(int x = 0)
    {
    }
}

class B : Attribute;

class C
{
    [A // c
    ] void M()
    {
    }

    [A(1 /* c */)] void N()
    {
    }

    [A /* c */, B] void O()
    {
    }

    void P([A // c
        ]
        int a)
    {
    }

    /* c */ [A] void Q()
    {
    }

    [A] /* c */ void R()
    {
    }
}
```

```csharp
using System;

class A : Attribute
{
    public A(int x = 0)
    {
    }
}

class B : Attribute;

class C
{
    [A // c
     ]
    void M()
    {
    }

    [A(1 /* c */)]
    void N()
    {
    }

    [A /* c */, B]
    void O()
    {
    }

    void P([A // c
            ] int a)
    {
    }

    /* c */ [A]
    void Q()
    {
    }

    [A] /* c */
    void R()
    {
    }
}
```

Example — file attribute lists: the list behind a file attribute list with a comment between its brackets starts its own line (FMT-BREAK-064), and the comment stays where it was written (the input compiles):

```csharp
using System;

[assembly: A /* c */] [assembly: B]
[module: A /* c */] [module: B]

[AttributeUsage(AttributeTargets.All)]
class A : Attribute;

[AttributeUsage(AttributeTargets.All)]
class B : Attribute;
```

```csharp
using System;

[assembly: A /* c */]
[assembly: B]
[module: A /* c */]
[module: B]

[AttributeUsage(AttributeTargets.All)]
class A : Attribute;

[AttributeUsage(AttributeTargets.All)]
class B : Attribute;
```

### FMT-BREAK-068 — Line breaks behind `[`, around the target's colon, and in front of `]` are joined

In every attribute list, wherever it stands — on the compilation unit, a type, a delegate, a member, an enum member, an accessor, a local function, a parameter, a type parameter, or a lambda —, the phase MUST join a line break in each of these gaps:

- between the list's `[` and the token behind it, the target name or the first attribute;
- between the target name and its `:`;
- between the `:` and the first attribute;
- between the list's `]` and the token in front of it.

Blank lines in such a gap are removed with the line break. A line break between two attributes, in front of or behind their comma, and a line break inside an attribute, such as in its argument list, are in none of these gaps: this requirement does not join them, and they are kept or removed as other requirements state — on a declaration, the split of FMT-STRUCT-028 drops the line breaks between two attributes, whatever the list's specifier, while on a parameter they are kept (FMT-BREAK-062). A comment, a directive, or disabled text in a gap keeps its line break (FMT-BREAK-001), and the column of the line it keeps is the indentation phase's. The join writes the minimal separator (FMT-BREAK-031); the space behind the colon and the absence of a space next to the brackets are the horizontal-spacing phase's. Where a list with a line break in its target specifier is split (FMT-STRUCT-028), every list the split creates holds that specifier, and the join removes the line break in each of them: `[method:⏎A, B]` on a method becomes `[method: A]⏎[method: B]`.

A line break this requirement removes does not make a construct span several lines (FMT-BREAK-063): `void P([⏎A] int a, int b)` stays on one line (FMT-BREAK-062), and `int S { [return:⏎A] get; set; }` becomes `int S { [return: A] get; set; }` (FMT-BREAK-024).

Why: A line break behind `[`, around the colon, or in front of `]` separates nothing: the target and its attribute read as one annotation, a `]` on a line of its own closes nothing new, and an attribute below its target leaves the target alone at the end of a line. The list reads the same whatever owns it, so the gaps are joined on every owner alike. A line break between two attributes is a different gap: on a declaration the split gives every attribute a line of its own anyway, and on a parameter it is the author's wrap of the list's attributes, which this requirement leaves alone. A comment in a gap cannot be crossed; it is rare, since RH5044 reports a comment inside an attribute list. RH6013 and RH6014 report whitespace behind `[` and in front of `]` on one line; no rule reports the line break, and the join is a formatter-only decision ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

Example:

```csharp
using System;

class A : Attribute;
class B : Attribute;

class C
{
    [return
        : A]
    int M() => 1;

    [return:
        A]
    int N() => 1;

    [A
    ]
    void K()
    {
    }

    [
        A]
    void L()
    {
    }

    [method:
        A, B]
    void U()
    {
    }

    void P([
        A] int a, int b)
    {
    }

    int S { [return:
        A] get; set; }

    void T()
    {
        Func<int, int> f = [param:
            A] (int x) => x;
    }
}
```

```csharp
using System;

class A : Attribute;

class B : Attribute;

class C
{
    [return: A]
    int M()
    {
        return 1;
    }

    [return: A]
    int N()
    {
        return 1;
    }

    [A]
    void K()
    {
    }

    [A]
    void L()
    {
    }

    [method: A]
    [method: B]
    void U()
    {
    }

    void P([A] int a, int b)
    {
    }

    int S { [return: A] get; set; }

    void T()
    {
        Func<int, int> f = [param: A] (int x) => x;
    }
}
```

Example — the other side: a comment behind the colon keeps its line break, and a line break between two attributes of a parameter stays, so that parameter list keeps one parameter per line (FMT-BREAK-062):

```csharp
using System;

class A : Attribute;
class B : Attribute;

class C
{
    [method: // c
        A]
    void O()
    {
    }

    void Q([A,
        B] int a, int b)
    {
    }
}
```

```csharp
using System;

class A : Attribute;

class B : Attribute;

class C
{
    [method: // c
        A]
    void O()
    {
    }

    void Q([A,
            B] int a,
           int b)
    {
    }
}
```

### FMT-BREAK-032 — The attribute lists of an accessor follow its accessor list's layout

In an accessor list that this phase lays out over several lines (FMT-BREAK-024, FMT-BREAK-025), an attribute list of an accessor that holds several attributes MUST be split into one list per attribute, as FMT-STRUCT-028 states for a declaration, with its conditions and with what it states a created list holds between its brackets, whatever the list's specifier, `param:` and `typevar:` included, and the accessor's lists MUST NOT be merged: `[param: A] [param: B, F]⏎set => _v = value;` becomes `[param: A]⏎[param: B]⏎[param: F]⏎set => _v = value;`. In an accessor list that stays on the declaration's line (FMT-BREAK-024), the attribute lists of an accessor MUST NOT be split, and its lists of one target MUST be merged into the first of them, as FMT-STRUCT-029 states for a parameter and with its targets and conditions, `param:` and `typevar:` included: `int P { get; [param: A] [param: B] set; }` becomes `int P { get; [param: A, B] set; }`. This merge keeps no line break of the stretch it rewrites, and the space it writes is FMT-BREAK-031's recorded exception. The merge MUST write every comma between two attributes of the merged list — a comma it creates between the attributes of two merged lists and a comma the first list already held — with no trivia in front of it or behind it, no whitespace and no elastic trivia (FMT-PIPE-034); the space behind each such comma is the horizontal-spacing phase's (FMT-SPACE-008), and the recorded exception does not cover it. A comma the first list already held lies in the stretch the merge rewrites, so it loses a space it had behind it in the input, and the spacing phase writes that space again; the final output is the same. The merge of the attribute-list code fixes is no part of this phase and keeps its output (SHARED-ATTR-018). Which of the two layouts an accessor list has is the layout this phase gives it, not the one it was written in: an accessor list written on one line that the phase lays out over several lines is split, and one written over several lines that the phase joins onto the declaration's line is merged. This holds for the accessors of properties, indexers, and events.

Why: The shape follows from where the lists stand. On lines of their own, each attribute gets a line, as on any other declaration; on the declaration's line, a second list only repeats the brackets, and the list-shape rules do not report it there (SHARED-ATTR-014). The maintainer decided that a list's specifier does not change this: in an accessor list over several lines a `param:` or `typevar:` list is split and placed like every other list of a declaration (FMT-STRUCT-028, FMT-BREAK-027), and on the declaration's line the lists of every target are merged alike. Whether an accessor list stays on the declaration's line is decided by this phase, on the lines it gives the declaration (FMT-BREAK-024), when it lays out the accessor list, so the shape of its attribute lists is decided here, behind that layout; a structural transform would have to predict it.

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

Example — the specifier does not change the shape: in an accessor list over several lines, a setter's `param:` lists are split and not merged; on the declaration's line, they are merged and not split (the input compiles):

```csharp
using System;

class A : Attribute;
class B : Attribute;
class F : Attribute;

class C
{
    private int _v;

    int P { get; [param: A] [param: B] set; }

    int R { get; [param: A, B] set; }

    int S
    {
        get => _v;
        [param: A] [param: B, F] set => _v = value;
    }
}
```

```csharp
using System;

class A : Attribute;

class B : Attribute;

class F : Attribute;

class C
{
    private int _v;

    int P { get; [param: A, B] set; }

    int R { get; [param: A, B] set; }

    int S
    {
        get => _v;
        [param: A]
        [param: B]
        [param: F]
        set => _v = value;
    }
}
```
