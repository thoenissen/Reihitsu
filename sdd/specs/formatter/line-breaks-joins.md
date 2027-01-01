# Formatter — Line breaks: joins

| | |
|---|---|
| ID prefix | FMT-BREAK |
| Status | Active |
| Code owners | `DeclarationSemicolonLineBreakRewriter`, `AttachedPartLineStartRewriter`, `AttachedPartGapUtilities`, `ContinuationJoinRewriter`, `JoinedGap`, `JoinedGapUtilities`, `JoinedConstructScopeUtilities`, `JoinedConstructUtilities`, `JoinedConstructJoinRewriter`, `JoinedConstructLineBreakRewriter`, `JoinedLineStarts` |
| Uses | FMT-BLANK-001, FMT-INDENT-012, FMT-INDENT-026, FMT-INDENT-028, FMT-INDENT-034, FMT-INDENT-035, FMT-INDENT-042, FMT-PIPE-002, FMT-PIPE-004, FMT-PIPE-035, FMT-PIPE-042, FMT-SPACE-002, FMT-SPACE-021, FMT-SPACE-024, FMT-SPACE-029, FMT-SPACE-030, FMT-SPACE-031, FMT-SPACE-040, FMT-SPACE-044, FMT-STRUCT-004, FMT-STRUCT-005, FMT-STRUCT-017, FMT-STRUCT-021, FMT-STRUCT-031, FMT-UNSUP-004, FMT-UNSUP-010, FMT-UNSUP-011, FMT-UNSUP-014, FMT-UNSUP-017, FMT-UNSUP-021, FMT-UNSUP-024, SHARED-CHAIN-001, SHARED-CHAIN-005, SHARED-FIX-014 |

This spec covers the line breaks of the joins that put a token onto the line of the code in front of it: declaration semicolons, attached parts, the closing parenthesis of an argument list, and the continuations behind keywords, operators, and names. It also covers two constructs whose authored line breaks are all joined: the header of a `for` statement, with the lines it gets when it does not fit on one, and a tuple. It is an area spec of `LineBreakPhase`: the requirements every area relies on and the non-goals of the phase are in [line-breaks.md](line-breaks.md).

## Non-goals

- The non-goals of [line-breaks.md](line-breaks.md), which hold for every area spec of the phase.

## Requirements

### FMT-BREAK-009 — A declaration's or a directive's `;` joins the line of the code in front of it

The formatter MUST remove the line breaks, and the blank lines with them, between the `;` that ends a declaration or a directive and the token in front of it, so that the `;` stands at the end of the declaration's or the directive's last line. This holds for every such `;` that is not a statement's (FMT-BREAK-051):

- the `;` of a using directive, of an extern alias directive, and of a file-scoped namespace's head;
- the `;` of a field, an event field, and a delegate;
- the `;` of a property behind its initializer;
- the `;` of a method, a constructor, a finalizer, an operator, and a conversion operator without a body — abstract, extern, partial, or in an interface —, also behind a constraint clause;
- the `;` behind the expression body of a property, an indexer, or an accessor, and of a method, a constructor, a finalizer, an operator, or a conversion operator whose expression body the formatter keeps (FMT-STRUCT-004, FMT-STRUCT-005);
- the `;` of an accessor without a body, in an accessor list on one line and in one laid out over several lines alike;
- the `;` of a type declared with a `;` instead of a body — a class, a struct, an interface, a record, a record struct, or a union —, also behind a parameter list, a base list, or a constraint clause.

The conditions, each with both sides:

- **The `;` that ends the declaration.** The `;` behind the closing brace of a type, an enum, or a namespace ends no declaration of its own: the formatter removes it (FMT-STRUCT-031), and this requirement does not join it. A `;` that ends a statement, a local function included, is FMT-BREAK-051's.
- **The one owner of the gap.** This requirement is the one owner of the gap in front of each of these `;`, the accessor's included: FMT-BREAK-024 lays out an accessor list around its accessors, and the line break this requirement joins in front of an accessor's `;` does not decide that layout (FMT-BREAK-024).
- **Whatever stands in front of it.** The token in front of the `;` may end a parameter list, a constraint clause, a base list, an initializer's value, an expression, or a name, and may close a construct written over several lines; the `;` joins that token's line alike.
- **A comment against a directive.** A comment in the gap is refused (FMT-UNSUP-004, FMT-UNSUP-017), so the join never meets one. A preprocessor directive or disabled text in the gap is supported — a conditional group that ends a member has to close in front of the `;` both builds share —, and the join is refused across it (FMT-BREAK-001): the `;` keeps its line below the directive, where FMT-INDENT-034 places it.

The join writes the minimal separator (FMT-BREAK-031).

Why: A `;` alone on a line looks like an empty statement and splits a single declaration over lines for no reason. RH5113 reports the shape for a field, an event field, a delegate, and a property with an initializer, and for no other declaration or directive; the formatter may do more than the rule ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). The cause is the same for every `;` that ends a declaration or a directive, so the maintainer chose the join for all of them, the `;` behind an expression body the formatter keeps included, as for every statement's `;` (FMT-BREAK-051). The maintainer kept a directive in front of the `;` supported and refused a comment there, the rule chosen for a statement's `;`: a conditional tail of a member, such as a part of its expression that only one build compiles, is written with its group closing in front of the `;`, which must stand outside the group for both builds to compile.

Example:

```csharp
extern alias Foo
    ;
using System
    ;

namespace N
    ;

abstract class C
{
    int _a
        ;

    event Action E1
        ;

    int Q { get; set; }
        = 5
        ;

    int B
    {
        [Obsolete]
        get
            ;
        set;
    }

    public abstract void M()
        ;

    public extern C()
        ;

    extern ~C()
        ;

    public static extern C operator -(C c)
        ;

    public static extern implicit operator int(C c)
        ;

    public abstract void G<T>()
        where T : class
        ;

    public int P => 1
        ;

    public int this[int i] => i
        ;

    public event Action E2
    {
        add => M()
            ;
        remove => M()
            ;
    }
}

interface I
{
    void N()
        ;
}

partial class D
{
    partial void O()
        ;
}

delegate void H()
    ;

record R(int X)
    ;

record struct S(int Y)
    ;

class F : D
    ;
```

```csharp
extern alias Foo;

using System;

namespace N;

abstract class C
{
    int _a;

    event Action E1;

    int Q { get; set; } = 5;

    int B
    {
        [Obsolete]
        get;
        set;
    }

    public abstract void M();

    public extern C();

    extern ~C();

    public static extern C operator -(C c);

    public static extern implicit operator int(C c);

    public abstract void G<T>()
        where T : class;

    public int P => 1;

    public int this[int i] => i;

    public event Action E2
    {
        add => M();
        remove => M();
    }
}

interface I
{
    void N();
}

partial class D
{
    partial void O();
}

delegate void H();

record R(int X);

record struct S(int Y);

class F : D;
```

Example — the other side: a conditional group or a `#pragma` pair that closes in front of a member's `;` keeps the `;` on its line below the directive, and the `;` behind a type's closing brace is removed (FMT-STRUCT-031), not joined:

```csharp
abstract class C
{
    public abstract void M()
#if DEBUG
        ;
#else
        ;
#endif

    public abstract void N()
#pragma warning disable CS0618
        ;
#pragma warning restore CS0618
}

class D
{
    int _x;
}
;
```

```csharp
abstract class C
{
    public abstract void M()
#if DEBUG
        ;
#else
        ;
#endif

    public abstract void N()
#pragma warning disable CS0618
        ;
#pragma warning restore CS0618
}

class D
{
    int _x;
}
```

### FMT-BREAK-039 — An argument list starts on the line of the code in front of it

When a line break separates the opening parenthesis of an argument list from the token in front of it, the parenthesis MUST be joined onto that token's line. This holds for the argument list of an invocation, whatever expression is invoked (`Foo⏎(4)`, `(f ?? g)⏎(1)`, `Make(1)⏎(2)`), of an object creation (`new List<int>⏎(4)`) and an implicit object creation (`new⏎(4)`), of a constructor initializer (`: base⏎(1)`, `: this⏎()`), of a primary-constructor base type (`class E() : B⏎(1)`), and of the `with(…)` element of a collection expression (`[with⏎(4)]`), wherever the argument list stands: in a chain, inside a list element, inside a lambda's block, and everywhere else. This requirement is the one owner of that gap; FMT-BREAK-020 and FMT-BREAK-015 leave it to it. Blank lines in the gap go with the join (FMT-BREAK-030).

Where a construct around the argument list is laid out by whether it spans several lines, the line break the join removes counts as FMT-BREAK-063 states for every join of this phase: a construct FMT-BREAK-022 decides still counts it, so one that spans several lines only because of it gets one element per line, and a list FMT-BREAK-012 lays out and a conditional expression (FMT-BREAK-018) are judged as the line they become, wherever the argument list stands inside an element of the list (`Baz($"{Bar⏎(1)}", 2)` becomes `Baz($"{Bar(1)}", 2)`), while a collection expression nested in an element is judged as written.

This requirement specifies the outcome only for the argument lists it names. It does not decide the gap in front of the `[` of a bracketed argument list, nor in front of the `(` of an attribute argument list, which FMT-BREAK-107 decides; the spaces of such a gap on one line are FMT-SPACE's.

Why: An argument list belongs to the expression or keyword in front of it; on a line of its own it reads as a parenthesized expression that starts a new line, and no column the indentation phase can give it shows that it belongs to the code above. The phase already joined such an argument list in a chain (FMT-BREAK-020) and inside a list element (FMT-BREAK-015); this requirement makes the join everywhere and states it once. A surrounding construct counts the removed line break as it counts the phase's other joins inside it: the constructs of FMT-BREAK-022 keep the one-element-per-line layout their author's line breaks give them (FMT-BREAK-022), and lists and conditional expressions are judged as the line they become, as after a join of FMT-BREAK-015 inside a list and the joins of FMT-BREAK-015 and FMT-BREAK-020 inside a conditional expression. A list is judged so wherever the argument list stands in an element, also inside an interpolation hole, a query clause after the first, or an array or `stackalloc` initializer of the element, so the line break the join removes never counts for the list itself; it reaches the list only through a construct of the first bullet nested in the element, such as a collection expression, which is judged as written. RH5124 reports such an argument list, and RH5105 the opening parenthesis of a parameter list. The join never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in the gap (FMT-UNSUP-014), so FMT-BREAK-001 never has to refuse this join.

Example:

```csharp
using System;
using System.Collections.Generic;

class B
{
    public B(int x)
    {
    }
}

class D : B
{
    public D()
        : base
        (1)
    {
    }
}

class E() : B
    (1);

class C
{
    void M(Func<int, int> f, Func<int, int> g)
    {
        Foo
        (4);

        var l = new List<int>
        (4);
        List<int> k = new

        (4);
        var r = (f ?? g)
        (1);
    }

    void Foo(int x)
    {
    }
}
```

```csharp
using System;
using System.Collections.Generic;

class B
{
    public B(int x)
    {
    }
}

class D : B
{
    public D()
        : base(1)
    {
    }
}

class E() : B(1);

class C
{
    void M(Func<int, int> f, Func<int, int> g)
    {
        Foo(4);

        var l = new List<int>(4);
        List<int> k = new(4);
        var r = (f ?? g)(1);
    }

    void Foo(int x)
    {
    }
}
```

Example — the argument list of a `with(…)` element and of an element joins its name; the collection expressions and the complex element initializer were written over several lines and keep one element per line:

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        HashSet<int> h = [with
        (4), 1, 2];
        int[] a = [Bar
        (4)];
        var e = new Dictionary<int, int> { { Bar
            (1), 2 } };
    }

    int Bar(int x)
    {
        return x;
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        HashSet<int> h = [
                             with(4),
                             1,
                             2
                         ];
        int[] a = [
                      Bar(4)
                  ];
        var e = new Dictionary<int, int>
                {
                    {
                        Bar(1),
                        2
                    }
                };
    }

    int Bar(int x)
    {
        return x;
    }
}
```

Example — an argument list and a conditional expression that spanned several lines only because of the join are judged as the line they become:

```csharp
class C
{
    int M(bool a)
    {
        Baz(Bar
            (1), 2);

        var x = a ? Bar
        (1) : 2;

        return x;
    }

    void Baz(int x, int y)
    {
    }

    int Bar(int x)
    {
        return x;
    }
}
```

```csharp
class C
{
    int M(bool a)
    {
        Baz(Bar(1), 2);

        var x = a ? Bar(1) : 2;

        return x;
    }

    void Baz(int x, int y)
    {
    }

    int Bar(int x)
    {
        return x;
    }
}
```

Example — an argument list inside an interpolation hole, a query clause after the first, or an array initializer of a list element joins its name, in a chain or not, and the list is judged on the lines this leaves; the query gets one clause per line (FMT-BREAK-104), so its list gets one argument per line:

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(object x, List<int> list)
    {
        Baz($"{x.ToString
        ()}", 2);
        Baz($"{Bar
        (1)}", 2);
        Baz(from v in list select Bar
        (v), 2);
        Baz(new[] { x.GetHashCode
        () }, 2);
    }

    void Baz(object a, int b)
    {
    }

    int Bar(int x)
    {
        return x;
    }
}
```

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(object x, List<int> list)
    {
        Baz($"{x.ToString()}", 2);
        Baz($"{Bar(1)}", 2);
        Baz(from v in list
            select Bar(v),
            2);
        Baz(new[] { x.GetHashCode() }, 2);
    }

    void Baz(object a, int b)
    {
    }

    int Bar(int x)
    {
        return x;
    }
}
```

Example — a comment, a directive, or disabled text in the gap refuses the input as a whole (FMT-UNSUP-014):

```csharp
class C
{
    void M()
    {
        Foo // four
        (4);
        Foo /* four */
        (4);
        Foo
#if X
        (4);
#else
        (5);
#endif
    }

    void Foo(int x)
    {
    }
}
```

is returned unchanged and reported as unsupported.

### FMT-BREAK-107 — An attribute's argument list starts on the line of the attribute's name

When a line break separates the opening parenthesis of an attribute argument list from the attribute's name, the parenthesis MUST be joined onto the name's line, whatever owns the attribute and also when the list holds no arguments. Blank lines in the gap go with the join (FMT-BREAK-030).

A comment, a preprocessor directive, or disabled text in that gap keeps the line break (FMT-BREAK-001): the parenthesis stays at the start of its line.

This requirement specifies the line break only; the spaces of a gap on one line are FMT-SPACE's.

Why: The arguments of an attribute belong to its name as those of a call do (FMT-BREAK-039). Unlike a comment in front of any other argument list (FMT-UNSUP-014), one in this gap is not refused: the gap is no gap of an attached part, and the list is left where the author put it. RH5124 reports an opening parenthesis that starts a line in both cases.

Example — the last two attributes of `C` keep the line break, because a comment or a directive stands in front of the parenthesis:

```csharp
using System;

[A
    (1)]
[A

    ()]
[A // c
    (1)]
[A
#pragma warning disable CS0168
    (2)]
class C
{
    void M([A
               (1)] int a, int b)
    {
    }
}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
class A : Attribute
{
    public A(params int[] values)
    {
    }
}
```

```csharp
using System;

[A(1)]
[A()]
[A // c
 (1)]
[A
#pragma warning disable CS0168
 (2)]
class C
{
    void M([A(1)] int a, int b)
    {
    }
}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
class A : Attribute
{
    public A(params int[] values)
    {
    }
}
```

### FMT-BREAK-040 — An element access or a null-forgiving operator starts on the line of the code in front of it

When a line break separates an element access, a conditional element access, or a null-forgiving operator — the attached parts of SHARED-CHAIN-001 other than an argument list — from the token in front of it, the part MUST be joined onto that token's line. The part's first token is the one joined: the `[` of an element access's bracketed argument list (`arr⏎[0]`, `this⏎[0]`, `d["k"]⏎[0]`, `(arr)⏎[0]`), the `?` of a conditional element access (`n⏎?[0]`), and the `!` of a null-forgiving operator (`Get()⏎!`, `s⏎! + ""`). A line break between the `?` and the `[` of a conditional element access MUST be removed as well (`n?⏎[0]` becomes `n?[0]`). This holds wherever the part stands: in a chain with links, in an expression without any link, inside a list element, inside an interpolation hole, inside a lambda, as an assignment's target, and everywhere else. This requirement is the one owner of these gaps; FMT-BREAK-020 and FMT-BREAK-015 leave them to it. Blank lines in the gap go with the join (FMT-BREAK-030).

A null-forgiving operator is an attached part only when no `.` or `?.` follows it (SHARED-CHAIN-001). In `s⏎!;` and `s⏎! + ""` the `!` is one and joins `s`; in `s⏎!.Length` the `!` is the first token of the link operator `!.`, whose gap is laid out as the gap in front of a link (FMT-BREAK-019), not by this requirement. The `[` this requirement joins is the opening bracket of the bracketed argument list of an `ElementAccessExpressionSyntax`, or of the `ElementBindingExpressionSyntax` that a conditional element access holds behind its `?`. Every other `[` is not the first token of an attached part, and this requirement does not decide the gap in front of it. For example: the bracketed argument list of an implicit element access (`ImplicitElementAccessSyntax`, the `["a"]` of `["a"] = 1` in an object or dictionary initializer), which has no element in front of it, only the initializer's `{` or a `,`; the `[` of an implicit array creation (`new[] { 1 }`) and of an implicit `stackalloc` array creation (`stackalloc [] { 1 }`), which belongs to the `new` or `stackalloc` expression itself and whose gap FMT-BREAK-041 joins; an array rank specifier (`new int[3]`, `stackalloc int[3]`, `int[]`), whose gap FMT-BREAK-054 joins; a collection expression; a list pattern; an attribute list; an indexer's parameter list; and a function pointer's calling-convention list.

Where a construct around the part is laid out by whether it spans several lines, the line break the join removes counts as FMT-BREAK-063 states: a construct FMT-BREAK-022 decides still counts it, and a list FMT-BREAK-012 lays out and a conditional expression (FMT-BREAK-018) are judged as the line they become.

Why: An element access and a null-forgiving operator belong to the expression in front of them, as an argument list does (FMT-BREAK-039): `[0]` on a line of its own reads as a collection expression or an attribute list, and `!` as a negation of what follows, and no column the indentation phase can give the line shows that it belongs to the code above. The phase already joined these parts in a chain with at least one link, and a conditional element access everywhere; this requirement makes the join everywhere and states it once. The removed line break counts for a surrounding construct as every join's does (FMT-BREAK-063), so an attached part split from its element lays out alike whichever part it is. RH5115 reports such an element access or conditional element access, and RH5116 such a null-forgiving operator. Neither the join in front of the part's first token nor the removal of a line break between a conditional element access's `?` and `[` ever meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in either gap (FMT-UNSUP-014), so FMT-BREAK-001 never has to refuse it there.

Example:

```csharp
#nullable enable

class C
{
    void M(int[] arr, int[]? n, string? s)
    {
        var a = arr
        [0];
        var b = n
        ?[0];
        var c = Get()
        !;
        var d = s

        ! + "";
        arr
        [0] = 1;
    }

    object? Get()
    {
        return null;
    }
}
```

```csharp
#nullable enable

class C
{
    void M(int[] arr, int[]? n, string? s)
    {
        var a = arr[0];
        var b = n?[0];
        var c = Get()!;
        var d = s! + "";
        arr[0] = 1;
    }

    object? Get()
    {
        return null;
    }
}
```

Example — a list and a conditional expression that spanned several lines only because of the join are judged as the line they become; a collection expression written over several lines keeps one element per line:

```csharp
#nullable enable

class C
{
    int M(bool a, int[] arr, int[]? n, string? s)
    {
        Baz(s
            !, 2);
        Baz(n
            ?[0], 2);
        Baz($"{arr
        [0]}", 2);

        var x = a ? arr
        [0] : 2;
        int[] e = [arr
        [0], 2];

        return x;
    }

    void Baz(object? x, int y)
    {
    }
}
```

```csharp
#nullable enable

class C
{
    int M(bool a, int[] arr, int[]? n, string? s)
    {
        Baz(s!, 2);
        Baz(n?[0], 2);
        Baz($"{arr[0]}", 2);

        var x = a ? arr[0] : 2;
        int[] e = [
                      arr[0],
                      2
                  ];

        return x;
    }

    void Baz(object? x, int y)
    {
    }
}
```

Example — a `[` that is not the first token of an attached part is not joined by this requirement: the implicit element accesses of a dictionary initializer stay on their own lines, and the `[` of `new[]`, `new int[3]`, and `stackalloc []` belongs to the `new` or `stackalloc` expression or to an array rank specifier, whose gaps FMT-BREAK-041 and FMT-BREAK-054 decide. The input below is kept as written:

```csharp
using System;
using System.Collections.Generic;

class C
{
    void M(int[] arr)
    {
        var d = new Dictionary<string, int>
                {
                    ["a"] = 1,
                    ["b"] = arr[0]
                };
        var e = new[] { 1, 2 };
        var f = new int[3];
        Span<int> g = stackalloc [] { 1, 2 };
        Span<int> h = stackalloc int[3];
    }
}
```

### FMT-BREAK-041 — A continuation behind a keyword, `is`, `not`, a modifier, a cast, an arm, a base list, a filter, a loop header, a lambda, or `with` joins its line

The formatter MUST remove the line breaks, and the blank lines with them, from each of these gaps, so that the token behind the gap stands on the line of the token in front of it:

- between the `return` of a return statement with an expression or of a `yield return` statement, the `throw` of a throw statement with an expression or of a throw expression, or the `await` of an await expression and the first token of the expression behind it;
- between the `await` of an `await foreach` statement, of an `await using` statement, or of an `await using` declaration and the `foreach` or `using` behind it;
- between the `new` of an object creation, an array creation, or an implicitly typed array creation and the token behind it: the first token of the created type, or the `[` of `new[]`;
- between the `stackalloc` of a `stackalloc` array creation or of an implicitly typed `stackalloc` array creation and the token behind it: the first token of the element type, or the `[` of `stackalloc []`;
- between the `is` of an `is` pattern expression and the first token of its pattern, and between the `is` of a type test (FMT-BREAK-017) and the first token of its type;
- between the `not` of a negated pattern and the first token of its pattern;
- between the last token of a switch-expression arm's pattern and the `when` of its `when` clause, and between the last token of the arm's pattern, or of its `when` clause, and the arm's `=>`;
- between the token in front of a base list's `:` and the `:`, unless FMT-BREAK-087 starts the base list on a line of its own, behind a primary constructor's parameter list that spans several lines;
- between each modifier of a declaration and the token behind it — the next modifier, or the first token of what the modifiers precede, such as the type, the `class`, `struct`, `interface`, `record`, `enum`, `delegate`, or `event` keyword, a constructor's name, or the `implicit` or `explicit` of a conversion operator —, in a member, type, or delegate declaration, a local declaration, a local function, an accessor, a lambda, and an anonymous method;
- between the token in front of the `when` of a catch filter clause and the `when`;
- between each `;` of a `for` statement's header and the token behind it, unless FMT-BREAK-099 starts the part behind the `;` on a line of its own, an empty part included;
- between the token in front of the `in` of a `foreach` statement — the last token of the loop variable, or of the deconstruction that declares the loop variables — and the `in`, and between the `in` and the first token of the statement's expression;
- between the `)` of a cast expression and the first token of its operand;
- between the last token of a lambda's parameter list — the parameter of a simple lambda, or the `)` of a parenthesized lambda's parameter list — and the lambda's `=>`, whatever the lambda's body;
- between the `=>` of a lambda with an expression body and the first token of that expression;
- between the last token of the expression a `with` expression copies and the `with`.

The gaps are those FMT-UNSUP-017 names, with the same conditions on both sides, except those that other requirements join and FMT-UNSUP-017 still refuses: the gap between a pattern combinator (`and`, `or`) and its right pattern, which FMT-BREAK-017 joins; the gaps in front of and behind the `=` of an anonymous-object member and of a `let` clause, which FMT-BREAK-016 joins; and the gaps behind the modifiers of a parameter or of a function-pointer parameter (`delegate*<ref⏎int, void>`), which stand inside a list element whose wraps FMT-BREAK-015 joins; and the gaps FMT-BREAK-009, FMT-BREAK-048, FMT-BREAK-049, FMT-BREAK-050, FMT-BREAK-051, FMT-BREAK-052, FMT-BREAK-053, FMT-BREAK-054, FMT-BREAK-070, FMT-BREAK-071, FMT-BREAK-072, and FMT-BREAK-076 join. Conversely, the gap behind the `is` of a type test is joined by this requirement and refused by FMT-UNSUP-011. A gap next to the same tokens but outside this list — such as the gap behind a switch arm's `=>`, behind a base list's `:` (FMT-BREAK-042 joins it), in front of the first modifier, behind the `(` of a `for` header, in front of a cast's `)`, behind the `=>` of a lambda with a block body, behind `with`, or between `return` or `throw` and the `;` of a statement without an expression (`return⏎;`, `throw⏎;`, which FMT-BREAK-051 joins) — is not joined by this requirement and keeps its line breaks unless another requirement joins it, as FMT-BREAK-099 does for the gaps of a `for` header. A line that starts behind such a gap is a continuation line (FMT-INDENT-034). A comment, a directive, or disabled text behind a switch arm's `=>` is refused (FMT-UNSUP-021); a line break alone there is kept. The `new` of an anonymous object creation is not in the list: the opening brace behind it starts its own line (FMT-BREAK-021). The `(` behind the `new` of an implicit object creation (`new()`) is joined by FMT-BREAK-039.

The pattern behind `is` or `not` is not joined where FMT-BREAK-022 starts its first token on a line of its own, and only there; FMT-BREAK-022 alone decides it, by its own conditions, behind `not` as behind `is`. That token is the opening parenthesis of a parenthesized pattern and the opening brace of a property pattern without a type, each when it spans several lines, unless a `case` label introduces that pattern (FMT-BREAK-022); it keeps its own line below the `is` or the `not`. A `case` label introduces a pattern behind its `not` (FMT-BREAK-022), so there the brace or the parenthesis is a first token like any other and joins the `not`: `case not⏎{` becomes `case not {` and `case not⏎(` becomes `case not (`, while `o is not⏎{` and `o is not⏎(` keep the brace and the parenthesis below the `not`.

The join writes the minimal separator (FMT-BREAK-031); the `in` of a `foreach` statement joined onto the `)` of a deconstruction then gets its space from FMT-SPACE-029, as it does when written on one line. It never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in these gaps (FMT-UNSUP-011, FMT-UNSUP-017), the gap in front of a lambda's `=>` included, so FMT-BREAK-001 never has to refuse this join. The join applies wherever the gap stands, also inside a list element, and in a node-level root as in a whole document. This requirement is the one owner of each gap of the list: inside a list element, FMT-BREAK-015 leaves it to it, as FMT-BREAK-015 states.

The join removes only the line breaks of the gap. The construct the gap stands in — the statement, expression, pattern, or declaration whose two tokens the gap separates — is then laid out by the requirements that lay that construct out when it is written on one line, which this requirement does not override: the initializer behind a joined `with` starts its own line (FMT-BREAK-021), the block of an anonymous method behind a joined modifier has its braces and statements on lines of their own (FMT-BREAK-002, FMT-BREAK-006), and an empty type behind a joined modifier becomes a semicolon declaration (FMT-STRUCT-017). A construct around that one that is laid out by whether it spans several lines counts the removed line break as FMT-BREAK-063 states: a construct FMT-BREAK-022 decides still counts it, so a collection expression or a pattern written over several lines only at the gap keeps one element per line (`[x⏎=> x]` becomes `[⏎x => x⏎]`); a list FMT-BREAK-012 lays out and a conditional expression (FMT-BREAK-018) are judged as the line they become (`N(x⏎=> x, 1)` becomes `N(x => x, 1)`).

Why: The token behind each of these gaps belongs to the token in front of it: a `return` and its value, an `await` and the loop or `using` it makes asynchronous, a `new` or a `stackalloc` and what it creates, a pattern or a type and its `is`, a `not` and its pattern, an arm and its guard and arrow, a type and its base list, a modifier and the declaration it modifies, a catch clause and its filter, the three parts of a `for` header, a `foreach` loop's variable, its `in`, and the collection it iterates, a cast and its operand, a lambda's parameter list and its arrow, a lambda and its body, an expression and the `with` that copies it. A line break there carries no meaning, and the line it leaves reads as a new statement or needs a column of its own; joining it makes the construct read as one, as the maintainer decided for every gap of the list. The arrow of a lambda belongs to its parameter list whatever the body is, so the gap in front of it is joined for a lambda with a block body too, whose block then gets the layout it has when written as `x => {`; a lambda inside an argument list was already joined there by FMT-BREAK-015, and a switch arm's arrow by this requirement. A comment, a directive, or disabled text in front of a lambda's `=>` is refused (FMT-UNSUP-017), as the maintainer decided, as in every other gap of the list: the join then needs no refusal of its own, and no `=>` is left alone on a continuation line behind a comment. A blank line there separates nothing, so it goes with the join, as for every join of this phase (FMT-BREAK-030). The gap in front of a `foreach` statement's `in` and the gaps behind `stackalloc` joined the list on the maintainer's answer, so that a loop header reads as one line on both sides of its `in`, as it already did behind it, and `stackalloc`, the `new` of an array on the stack, lays out as `new` does; a line break between the loop variable's type and its name is not in the list: FMT-BREAK-056 joins it. The opening delimiter of a multi-line property or parenthesized pattern starts its own line so that its content reads as a block below the `is` (FMT-INDENT-026); joining it onto the `is` would undo that layout. In a pattern a `case` label introduces, FMT-BREAK-022 leaves the brace of a property pattern where it is written, and then nothing stands in the gap behind `not`, so it joins like every other gap of the list, as the maintainer's scheme decides; reading FMT-BREAK-022's condition rather than a copy of it gives one layout for one tree.

Example:

```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class B;

public
class D
: B
{
    private static
    readonly int _f = 1;

    public
    event Action E;

    public
    D()
    {
    }

    async Task<int> M(int x, object o, Task<int> t, int[] a, IAsyncEnumerable<int> s)
    {
        var p = o is
        not
        null;
        var r = o switch
                {
                    int i
        when i > 0
        => 2,
                    _ => 0,
                };

        try
        {
        }
        catch (Exception e)
        when (e != null)
        {
        }

        for (var i = 0;
        i < 3;
        i++)
        {
        }

        foreach (var y in
        a)
        {
        }

        await
        foreach (var z in s)
        {
        }

        Func<int> u = () =>
        a.Length;
        var n = new
        List<int>();
        int[] m = new
        [] { 1 };
        var c = (long)
        x;
        var q = await
        t;

        if (x > 0)
        {
            throw
            new Exception();
        }

        return
        x;
    }

    IEnumerable<int> Y(int x)
    {
        yield return
        x;
    }
}

record R
{
    void M(R r)
    {
        var w = r
        with
        {
        };
    }
}
```

```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class B;

public class D : B
{
    private static readonly int _f = 1;

    public event Action E;

    public D()
    {
    }

    async Task<int> M(int x, object o, Task<int> t, int[] a, IAsyncEnumerable<int> s)
    {
        var p = o is not null;
        var r = o switch
                {
                    int i when i > 0 => 2,
                    _ => 0,
                };

        try
        {
        }
        catch (Exception e) when (e != null)
        {
        }

        for (var i = 0; i < 3; i++)
        {
        }

        foreach (var y in a)
        {
        }

        await foreach (var z in s)
        {
        }

        Func<int> u = () => a.Length;
        var n = new List<int>();
        int[] m = new[] { 1 };
        var c = (long)x;
        var q = await t;

        if (x > 0)
        {
            throw new Exception();
        }

        return x;
    }

    IEnumerable<int> Y(int x)
    {
        yield return x;
    }
}

record R
{
    void M(R r)
    {
        var w = r with
                  {
                  };
    }
}
```

Example — the `in` of a `foreach` statement joins the line of the loop variable, also behind a deconstruction, where it gets one space in front of it (FMT-SPACE-029), and across a blank line, and `stackalloc` joins what it allocates; the line break between the loop variable's type and its name is not one of the gaps; FMT-BREAK-056 joins it:

```csharp
using System;

class C
{
    void M(int[] xs, (int, int)[] ps)
    {
        foreach (var x
            in xs)
        {
        }

        foreach (var (a, b)

            in ps)
        {
        }

        foreach (var
            y in xs)
        {
        }

        Span<int> s = stackalloc
            int[3];
        Span<int> t = stackalloc
            [] { 1 };
    }
}
```

```csharp
using System;

class C
{
    void M(int[] xs, (int, int)[] ps)
    {
        foreach (var x in xs)
        {
        }

        foreach (var (a, b) in ps)
        {
        }

        foreach (var y in xs)
        {
        }

        Span<int> s = stackalloc int[3];
        Span<int> t = stackalloc [] { 1 };
    }
}
```

Example — after the join, the requirements that lay out the construct on one line decide its shape: the initializer behind `with` starts its own line, the block of the anonymous method spans several lines, and the empty type becomes a semicolon declaration:

```csharp
using System;

record R;

static class C
{
    public
    class N
    {
    }

    static void M(R r)
    {
        Func<int> g = static
            delegate { return 1; };
        var w = r
            with { };
    }
}
```

```csharp
using System;

record R;

static class C
{
    public class N;

    static void M(R r)
    {
        Func<int> g = static delegate
                             {
                                 return 1;
                             };
        var w = r with
                  {
                  };
    }
}
```

Example — a blank line in the gap goes with the join:

```csharp
class C
{
    int M(int x)
    {
        return

            x;
    }
}
```

```csharp
class C
{
    int M(int x)
    {
        return x;
    }
}
```

Example — the opening parenthesis of a parenthesized pattern that spans several lines keeps its own line below the `is`, and its content is indented as FMT-INDENT-026 states:

```csharp
class C
{
    bool M(object o)
    {
        return o is (
            int or long
        );
    }
}
```

```csharp
class C
{
    bool M(object o)
    {
        return o is
                 (
                     int or long
                 );
    }
}
```

Example — behind the `not` of a pattern a `case` label introduces, directly or behind a combinator, the brace of a multi-line property pattern without a type joins the `not`, because FMT-BREAK-022 leaves it on the line it is written on there; behind `is not`, FMT-BREAK-022 starts it on a line of its own, so it stays below the `not`:

```csharp
class P
{
    public int A { get; set; }
}

class C
{
    bool M(object o)
    {
        switch (o)
        {
            case not
            {
            A: 1
            }:
                break;

            case 1 or not
            {
            A: 2
            }:
                break;
        }

        return o is not
        {
        A: 3
        };
    }
}
```

```csharp
class P
{
    public int A { get; set; }
}

class C
{
    bool M(object o)
    {
        switch (o)
        {
            case not {
                     A: 1
                 }:
                break;

            case 1
                 or not {
                     A: 2
                 }:
                break;
        }

        return o is not
                 {
                     A: 3
                 };
    }
}
```

The same input with each brace written behind its `not` (`case not {`, `or not {`, `o is not {`) gives the same output.

Example — inside an argument list, the gap behind a lambda's modifier and the gap behind a lambda's `=>` are joined by this requirement, as anywhere else:

```csharp
using System;

class C
{
    void M()
    {
        N(static
          (int x) => x);
        N(x =>
          x + 1);
    }

    void N(Func<int, int> f)
    {
    }
}
```

```csharp
using System;

class C
{
    void M()
    {
        N(static (int x) => x);
        N(x => x + 1);
    }

    void N(Func<int, int> f)
    {
    }
}
```

Example — the `=>` of a lambda joins the line of its parameter list, whatever the lambda's body, and an expression body behind it joins too; the block of a lambda with a block body then gets the layout of FMT-INDENT-028; a comment above the statement is outside the gap, and the `=>` below it joins as well:

```csharp
using System;

class C
{
    void M()
    {
        Func<int> f = ()
            =>
            1;
        Func<int, int> g = x
            => x + 1;
        Func<int, int> h = (int x)
            => {
                return x;
            };
        // c
        Func<int, int> k = x
            => x + 1;
    }
}
```

```csharp
using System;

class C
{
    void M()
    {
        Func<int> f = () => 1;
        Func<int, int> g = x => x + 1;
        Func<int, int> h = (int x) =>
                           {
                               return x;
                           };

        // c
        Func<int, int> k = x => x + 1;
    }
}
```

### FMT-BREAK-048 — A query clause's keywords join the tokens next to them

The formatter MUST remove the line breaks, and the blank lines with them, from every gap between two neighbouring tokens of a query expression where one of the two tokens is a keyword of the innermost query clause that holds both, so that the token behind the gap stands on the line of the token in front of it. The clauses and their keywords are:

- a `from` clause: `from` and `in`;
- a `join` clause, its `into` part included: `join`, `in`, `on`, `equals`, and `into`;
- a `let` clause: `let`;
- a `where` clause: `where`;
- an `orderby` clause, its orderings included: `orderby`, and the `ascending` or `descending` of each ordering;
- a `select` clause: `select`;
- a `group` clause: `group` and `by`;
- a query continuation: its `into`.

The conditions, each with both sides:

- **Next to a keyword.** The gaps behind and in front of each keyword join, inside the clause: `from⏎int y`, `y⏎in arr`, `in⏎arr`, `join⏎b`, `x⏎equals b`, `equals⏎b`, `b⏎into g` and `into⏎g` of a `join` clause, `let⏎n`, `where⏎y > 0`, `orderby⏎y`, `y⏎descending`, `descending⏎, -y`, `select⏎n`, `group⏎y`, `y⏎by y`, and the `into⏎z` of a query continuation. A gap between two tokens of which neither is a keyword of the clause is not this requirement's, such as a wrap inside a clause's expression (`where y > 0⏎&& y < 9`, FMT-BREAK-017), the gap in front of or behind an ordering's comma where no `ascending` or `descending` stands next to it (`orderby y,⏎-y`), which FMT-BREAK-075 decides, and the gap between a range variable's type and its name (`from int⏎y`), which FMT-BREAK-056 joins. The `=` of a `let` clause is no keyword: the gaps around it are FMT-BREAK-016's.
- **Inside one clause.** A gap between two clauses — between the last token of a clause and the keyword that starts the next one, or the `into` that starts a query continuation (`select x⏎into z`) — lies inside no clause and is not this requirement's: FMT-BREAK-104 starts a line at every clause, and FMT-BREAK-105 joins the `into` of a query continuation. A query continuation holds the clauses behind its name, but they are clauses of their own: the innermost clause that holds the continuation's name and the first token behind it is the continuation, whose only keyword is its `into`, so FMT-BREAK-104 decides that gap too.
- **The clause's own keyword.** A keyword counts by the clause it belongs to in the syntax tree, not by its token kind: the `in` of a `foreach` statement, of a parameter modifier, or of a type parameter's variance is no keyword of a query clause, and in a query nested inside a clause's expression the nested query's clauses are the innermost ones. In `where (from y in ys⏎select y).Any()`, the gap in front of the nested `select` lies between two clauses of the nested query, so FMT-BREAK-104 decides it, while `from⏎y` of the nested query joins as any `from`.

The join writes the minimal separator (FMT-BREAK-031) and applies wherever the query stands, also inside a list element; a keyword and a punctuation neighbour it joins then get one space between them from FMT-SPACE-030, as they do when written on one line (`select⏎(x, x)` becomes `select (x, x)`, `on F(x)⏎equals F(y)` becomes `on F(x) equals F(y)`). It never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in these gaps (FMT-UNSUP-017), so FMT-BREAK-001 never has to refuse it.

Why: A query is read clause by clause, and a clause that starts a line aligns under the query's first token (FMT-INDENT-035). A line break next to one of a clause's keywords leaves a line that reads as part of no clause, at a column that relates it to none: the keywords and the tokens next to them are the frame of the clause. Joining every gap next to a keyword is one rule for the construct, as the maintainer chose, rather than joining the two gaps the first report named. A wrap inside a clause's expression is laid out by the requirements of that expression, and the gap between two clauses is where the query itself is laid out (FMT-BREAK-104, FMT-BREAK-105).

Example — every gap next to a keyword inside one clause is joined; the gap in front of the query continuation's `into` lies between two clauses and joins under FMT-BREAK-105:

```csharp
using System.Linq;

class C
{
    void M(int[] arr, int[] brr)
    {
        var q = from x in
            arr
            join b in brr on x
                equals b
                into g
            let
                n = g.Count()
            select n;
        var r = from
                int y
            in arr
            where
                y > 0
            orderby y
                descending
                , -y
            group y
                by y
            into
                z
            select z;
    }
}
```

```csharp
using System.Linq;

class C
{
    void M(int[] arr, int[] brr)
    {
        var q = from x in arr
                join b in brr on x equals b into g
                let n = g.Count()
                select n;
        var r = from int y in arr
                where y > 0
                orderby y descending, -y
                group y by y into z
                select z;
    }
}
```

Example — the other side: a wrap inside a clause's expression, and the line breaks between two clauses, are not next to a keyword inside one clause; the input below is kept as written:

```csharp
using System.Linq;

class C
{
    void M(int[] arr)
    {
        var q = from x in arr
                where x > 0
                      && x < 9
                select x into z
                select z;
    }
}
```

### FMT-BREAK-105 — The `into` of a query continuation joins the clause in front of it

The formatter MUST remove the line breaks, and the blank lines with them, from the gap in front of the `into` that starts a query continuation, so that the `into` stands on the line on which the `select` or `group` clause in front of it ends, also behind a closing brace of that clause. The continuation's name follows on the same line (FMT-BREAK-048), and the clause behind the name starts a new line (FMT-BREAK-104). The conditions, each with both sides:

- **A gap that holds a comment, a directive, or disabled text.** The join is refused, and the `into` keeps its own line, at the column of the query's clauses (FMT-INDENT-035). A comment in a gap without a line break stays between the clause and the `into`, on their line. The formatter does not refuse such an input (FMT-UNSUP-017, *These gaps only*).
- **A query continuation.** The `into` of a `join` clause is a keyword inside that clause and joins as FMT-BREAK-048 states.
- **A line that is too long.** The formatter MUST NOT break the line in front of the `into` because of its length: the gap is no break point (FMT-BREAK-077), and a construct inside the `select` or `group` clause is wrapped instead.
- **Not inside an interpolated string.** The gap stays as written there, unless a tuple or a `for` header joins it (FMT-BREAK-106).
- **In a part a code fix keeps.** The join is made there as well (FMT-PIPE-035, *Joins inside a part*, case 2). The line break in front of the clause behind the continuation's name is a decision of its own (FMT-BREAK-104), which the layout-only mode does not write into the part, so it does not turn the join into a move, and the part keeps its other code: `group x by x%2⏎into y select y` becomes `group x by x%2 into y select y`.

The join writes the minimal separator (FMT-BREAK-031), and FMT-SPACE-030 spaces the gap.

Why: The `into` names the result of the clause in front of it and reads like the `into` of a `join` clause; on a line of its own it reads like a clause that does something. The maintainer decided its place. A comment at the end of the clause in front of the `into` stands in a normal place, and refusing the join there is the guard every join has, so the shape is not declared unsupported.

Example — the `into` of `d` belongs to a `join` clause:

```csharp
using System.Linq;

class C
{
    void M(int[] xs, int[] ys)
    {
        var a = from x in xs group x by x % 2 into parity where parity.Any() select parity.Key;
        var b = from x in xs
                group x by x % 2

                into parity
                select parity.Key;
        var c = from x in xs
                select new { Value = x, Next = x + 1 } into entry
                select entry.Next;
        var d = from x in xs
                join y in ys on x equals y into matches
                select matches.Count();
    }
}
```

```csharp
using System.Linq;

class C
{
    void M(int[] xs, int[] ys)
    {
        var a = from x in xs
                group x by x % 2 into parity
                where parity.Any()
                select parity.Key;
        var b = from x in xs
                group x by x % 2 into parity
                select parity.Key;
        var c = from x in xs
                select new
                       {
                           Value = x,
                           Next = x + 1
                       } into entry
                select entry.Next;
        var d = from x in xs
                join y in ys on x equals y into matches
                select matches.Count();
    }
}
```

Example — the comment in `a` stays on its line, and the comment in `b` and the directive in `c` keep the line break in front of the `into`:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = from x in xs
                select x /* c */ into y
                select y;
        var b = from x in xs
                select x // c
                into y
                select y;
        var c = from x in xs
                select x
#pragma warning disable CS0618
                into y
                select y;
    }
}
```

is left unchanged.

Example — with the maximum line length 80, the clause is wrapped inside:

```csharp
using System.Collections.Generic;
using System.Linq;

class Customer
{
    public string LastName { get; set; }
}

class C
{
    void M(List<Customer> customers)
    {
        var a = from customer in customers
                group customer by customer.LastName.Trim().ToUpperInvariant() into initial
                select initial.Key;
    }
}
```

```csharp
using System.Collections.Generic;
using System.Linq;

class Customer
{
    public string LastName { get; set; }
}

class C
{
    void M(List<Customer> customers)
    {
        var a = from customer in customers
                group customer by customer.LastName.Trim()
                                                   .ToUpperInvariant() into initial
                select initial.Key;
    }
}
```


### FMT-BREAK-049 — A relational pattern's value joins its operator

The formatter MUST remove the line breaks, and the blank lines with them, between the operator of a relational pattern — `<`, `<=`, `>`, or `>=` — and the first token of its value, wherever the pattern stands: behind `is`, behind `not`, `and`, or `or`, in a switch-expression arm, a `case` label, a property, positional, or list pattern, and everywhere else.

The gap in front of the operator is not this requirement's: behind `is` and `not` FMT-BREAK-041 joins it, and behind `and` and `or` FMT-BREAK-017 does. The operator of a relational expression (`x >⏎1`) is a binary operator, which FMT-BREAK-017 lays out, not the operator of a pattern.

The join writes the minimal separator (FMT-BREAK-031) and never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in the gap (FMT-UNSUP-017), so FMT-BREAK-001 never has to refuse it.

Why: The operator and its value are one pattern, as a `not` and its pattern are (FMT-BREAK-041); a value below its operator reads as an expression of its own, and the gap in front of the operator was already joined behind `is` and behind a combinator. The maintainer chose the join wherever the pattern stands.

Example:

```csharp
class C
{
    int M(object o, int i)
    {
        var k = o is >
            1;
        var m = o is <=
            1 or >=

            9;

        return i switch
        {
            <
                0 => -1,
            _ => 0,
        };
    }
}
```

```csharp
class C
{
    int M(object o, int i)
    {
        var k = o is > 1;
        var m = o is <= 1 or >= 9;

        return i switch
               {
                   < 0 => -1,
                   _ => 0,
               };
    }
}
```

### FMT-BREAK-050 — A prefix operator's operand joins the operator

The formatter MUST remove the line breaks, and the blank lines with them, between the operator of a prefix unary expression — `+`, `-`, `!`, `~`, `++`, `--`, `^`, `&`, or `*` — and the first token of its operand, wherever the expression stands: a statement, a value, an argument, an index, a pattern's constant, and everywhere else. Where the operator and the operand's first token written without whitespace would read as one token, the join writes one space (FMT-BREAK-031): `-⏎-a` becomes `- -a`.

These are all the operators of a prefix unary expression. A keyword that takes an operand — `await`, `new`, `stackalloc`, `throw` — and a cast are FMT-BREAK-041's, a `not` pattern is FMT-BREAK-041's, and the range operator `..` is not a prefix unary operator and not this requirement's.

The join never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in the gap (FMT-UNSUP-017), so FMT-BREAK-001 never has to refuse it.

Why: A prefix operator and its operand are one expression; on a line of its own, the operator reads as the end of the line above, and the operand below it as a new expression. Inside a list element the join was already made (FMT-BREAK-015); the maintainer chose it wherever the expression stands.

Example — the blank lines around the expression statement `++a;` are FMT-BLANK's, as for the statement written on one line:

```csharp
class C
{
    void M(int a, bool b, int[] r)
    {
        var n = -
            a;
        var t = !
            b;
        var u = ~
            a;
        var v = -
            -a;
        ++
            a;
        var w = r[^
            1];
    }
}
```

```csharp
class C
{
    void M(int a, bool b, int[] r)
    {
        var n = -a;
        var t = !b;
        var u = ~a;
        var v = - -a;

        ++a;

        var w = r[^1];
    }
}
```

The address-of `&` and the indirection `*` of an unsafe context join their operand alike: `int* q = &⏎a;` becomes `int* q = &a;`.

### FMT-BREAK-051 — A statement's `;` joins the line of the code in front of it

The formatter MUST remove the line breaks, and the blank lines with them, between the `;` that ends a statement and the token in front of it, so that the `;` stands at the end of the statement's last line. This holds for every statement whose syntax ends in a `;` of its own: an expression statement, a local declaration, a `using` declaration included, a `return`, `throw`, `break`, `continue`, `goto`, `yield return`, or `yield break` statement, a `do` statement, and a local function with an expression body or without a body (`static extern void X()⏎;`).

The conditions, each with both sides:

- **A statement's own `;`.** An empty statement is not joined: its `;` is the whole statement, no token of the statement stands in front of it, and it keeps its line — also as the embedded statement of `while (x)⏎;`, `if (b)⏎;`, `for (;;)⏎;`, `foreach (…)⏎;`, `lock (o)⏎;`, or a label (`L:⏎;`), while the `;` that ends a `do` statement (`do { } while (x)⏎;`) is that statement's own and joins. The two `;` of a `for` header separate its parts and end no statement; FMT-BREAK-041 joins the gaps behind them, and FMT-BREAK-099 those in front of them, except where FMT-BREAK-099 gives every part of the header a line of its own: the second `;` then starts a line when the condition is empty. The `;` of a member declaration or a directive ends no statement: FMT-BREAK-009 joins it.
- **Whatever stands in front of it.** The token in front of the `;` may close a construct written over several lines — the `}` of a lambda's block or of an initializer (`() =>⏎{⏎}⏎;`, `new C⏎{⏎}⏎;`) — and the `;` joins that token's line alike.
- **Wherever the statement stands.** A statement inside a block, a switch section, a lambda, a local function, or at the top level of a file joins alike.
- **A comment against a directive.** A comment in the gap is refused (FMT-UNSUP-004, FMT-UNSUP-017), so the join never meets one. A preprocessor directive or disabled text in the gap is supported — a conditional group or a `#pragma` pair that ends a statement has to close in front of the `;` both builds share —, and the join is refused across it (FMT-BREAK-001): the `;` keeps its line below the directive, where FMT-INDENT-034 places it.

The join writes the minimal separator (FMT-BREAK-031).

Why: A `;` alone on a line behind a statement or a declaration reads as an empty statement, which is why the formatter already keeps a declaration's `;` on its line (FMT-BREAK-009); the cause is the same for every statement, so the maintainer chose the join for all of them rather than for `return⏎;` and `throw⏎;` alone. A local function without a body ends in a `;` of its own like one with an expression body; the maintainer chose the join for it with every declaration's `;` (FMT-BREAK-009). A conditional tail of a statement, such as a call of a fluent chain that only one build makes, is written with its group closing in front of the `;`, because the `;` must stand outside the group for both builds to compile; it is the one way to write that tail without repeating the statement, so the maintainer kept it supported, with the `;` below the group as before, and refused only a comment in front of the `;`.

Example:

```csharp
using System.Collections.Generic;

class C
{
    IEnumerable<int> M(int x)
    {
        try
        {
        }
        catch
        {
            throw
                ;
        }

        while (x > 0)
        {
            x = 1
                ;
            break
                ;
        }

        do
        {
        }
        while (x > 0)

            ;
        M(1)
            ;
        yield break
            ;
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    IEnumerable<int> M(int x)
    {
        try
        {
        }
        catch
        {
            throw;
        }

        while (x > 0)
        {
            x = 1;

            break;
        }

        do
        {
        }
        while (x > 0);
        M(1);

        yield break;
    }
}
```

Example — a local function without a body is a statement, and its `;` joins like the `;` of one with an expression body:

```csharp
class C
{
    void M()
    {
        static extern int X()
            ;
    }
}
```

```csharp
class C
{
    void M()
    {
        static extern int X();
    }
}
```

Example — the other side: the `;` of an empty statement is the whole statement and keeps its line, while the `;` of `return` joins:

```csharp
class C
{
    void M(bool b)
    {
        if (b)
        {
            return
                ;
        }

        ;
    }
}
```

```csharp
class C
{
    void M(bool b)
    {
        if (b)
        {
            return;
        }

        ;
    }
}
```

Example — the other side: a conditional group that closes in front of a statement's `;` keeps the `;` on its line below the `#endif`, where FMT-INDENT-034 places it; the chain in front of the group is laid out as any chain:

```csharp
using System.Text;

class C
{
    void M(StringBuilder b)
    {
        b
            .Append(1)
#if DEBUG
            .Append(2)
#endif
            ;

        var s = new StringBuilder()
            .Append(1)
#if DEBUG
            .Append(2)
#endif
            ;
    }
}
```

```csharp
using System.Text;

class C
{
    void M(StringBuilder b)
    {
        b.Append(1)
#if DEBUG
            .Append(2)
#endif
            ;

        var s = new StringBuilder().Append(1)
#if DEBUG
            .Append(2)
#endif
            ;
    }
}
```

### FMT-BREAK-052 — A name split at its `.` or `::` is joined

The formatter MUST remove the line breaks, and the blank lines with them, on both sides of the `.` of a qualified name, of the `::` of an alias-qualified name, and of the `.` that ends an explicit interface specifier: between the last token of the part in front of the separator and the separator, and between the separator and the token behind it — the first token of the next part, or, behind an explicit interface specifier, the member's name or its `this` or `operator` keyword. This holds wherever the name stands: in a using directive of every kind, a namespace name, a base list, a constraint, an attribute's name, the type of a member, a local, a parameter, or a pattern, a cast, `typeof`, `default`, `sizeof`, an object or array creation, a type argument, the explicit interface specifier of a method, a property, an event, an indexer, or an operator, and everywhere else. This requirement is the one owner of these gaps: FMT-BREAK-015 and FMT-BREAK-037 leave them to it.

The `.` of a member access or a member binding is not a name's separator but a link of a chain, which FMT-BREAK-019 and FMT-BREAK-020 lay out (`System⏎.Console.WriteLine()`, `nameof(System.⏎String)`). A name inside a documentation comment is part of the comment. The gaps of a type argument list are not this requirement's (FMT-BREAK-014, FMT-BREAK-015).

The join writes the minimal separator (FMT-BREAK-031) and never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in these gaps (FMT-UNSUP-017), so FMT-BREAK-001 never has to refuse it. The join removes only the line breaks of the gap; the construct around the name is then laid out by the requirements that lay it out when it is written on one line, such as a property's accessor list (FMT-BREAK-024).

Why: A name is one reference written as a sequence of identifiers, and a line break inside it has no reading: the part below the separator reads as a new line of code in whatever column it gets. The formatter already joined a name split at its dot inside a constraint, an attribute's name, and a list element; the maintainer chose the join in every position and on both sides of the separator.

Example — the using directives are ordered by their joined names (FMT-USING):

```csharp
using static System.
    Math;
using System
    .Text;
using X = global::
    System.IO;

namespace A.
    B
{
    class C : System.
        IDisposable
    {
        System.
            String P { get; set; }

        void System.IDisposable.
            Dispose()
        {
        }

        void M(object o)
        {
            var t = typeof(System.
                String);
            var n = new System.
                Text.StringBuilder();
            var c = (System
                .Int32)o;
            var d = default(global
                ::System.Int32);
            var e = o is System.
                String s;
        }
    }
}
```

```csharp
using System.Text;

using static System.Math;

using X = global::System.IO;

namespace A.B
{
    class C : System.IDisposable
    {
        System.String P { get; set; }

        void System.IDisposable.Dispose()
        {
        }

        void M(object o)
        {
            var t = typeof(System.String);
            var n = new System.Text.StringBuilder();
            var c = (System.Int32)o;
            var d = default(global::System.Int32);
            var e = o is System.String s;
        }
    }
}
```

### FMT-BREAK-053 — A postfix `++` or `--` joins its operand's line

The formatter MUST remove the line breaks, and the blank lines with them, between the last token of the operand of a postfix `++` or `--` and the operator, wherever the expression stands. The null-forgiving `!`, the only other postfix operator, is FMT-BREAK-040's.

The removed line break counts for a construct around the expression as FMT-BREAK-063 states: a list FMT-BREAK-012 lays out and a conditional expression (FMT-BREAK-018) are judged as the line they become, and a construct FMT-BREAK-022 decides still counts it.

The join writes the minimal separator (FMT-BREAK-031) and never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in the gap (FMT-UNSUP-017), so FMT-BREAK-001 never has to refuse it.

Why: The operator belongs to its operand, as a null-forgiving `!` does (FMT-BREAK-040), and a `++` at the start of a line reads as the prefix operator of what follows. The line break split an argument list one argument per line for a single expression; the maintainer chose the join, with the list laid out as the one-line list it becomes, as for `!`.

Example — the collection expression was written over several lines and keeps one element per line (FMT-BREAK-022):

```csharp
class C
{
    void M(int i)
    {
        i
            ++;
        Baz(i
            --, 2);
        int[] e = [i
            ++, 2];
    }

    void Baz(int a, int b)
    {
    }
}
```

```csharp
class C
{
    void M(int i)
    {
        i++;
        Baz(i--, 2);

        int[] e = [
                      i++,
                      2
                  ];
    }

    void Baz(int a, int b)
    {
    }
}
```

### FMT-BREAK-054 — An array rank specifier joins the token in front of it

The formatter MUST remove the line breaks, and the blank lines with them, in front of the `[` of every array rank specifier, so that it stands on the line of the token in front of it — the last token of the element type, or the `]` of the rank specifier in front of it — wherever the array type stands: an array creation, a `stackalloc` array creation, the type of a field, a local, a parameter, or a member, a cast, `typeof`, `default`, a pattern, a type argument, and everywhere else.

No other `[` is this requirement's: the `[` of `new[]` and of `stackalloc []` belongs to the creation and FMT-BREAK-041 joins it, the `[` of an element access is FMT-BREAK-040's, and an attribute list, a collection expression, and a list pattern are not array types. Neither are the gaps between the brackets of a rank specifier (`[,⏎]`), which FMT-BREAK-102 joins where the brackets hold no size, or the other parts of a type: in front of the `?` of a nullable type, the `*` of a pointer type, and the `<` of a type argument list, FMT-BREAK-076 joins.

The join writes the minimal separator (FMT-BREAK-031) and never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in the gap (FMT-UNSUP-017), so FMT-BREAK-001 never has to refuse it.

Why: The brackets are part of the array type wherever it is written; `[3]` or `[]` on a line of its own reads as an attribute list, a collection expression, or an element access. The maintainer chose the join wherever the array type stands, not only in a creation behind `new`.

Example:

```csharp
class C
{
    int
        [] _a;

    void M(object o)
    {
        var f = new int
            [3];
        var g = new int[3]
            [];
        var t = typeof(int
            []);
        var c = (int
            [])o;
    }
}
```

```csharp
class C
{
    int[] _a;

    void M(object o)
    {
        var f = new int[3];
        var g = new int[3][];
        var t = typeof(int[]);
        var c = (int[])o;
    }
}
```

### FMT-BREAK-056 — A declaration's type and the name it declares are joined

The formatter MUST remove the line breaks, and the blank lines with them, from the gap between the last token of a declaration's type and the token behind it that starts what the declaration declares, so that this token stands on the line of the type. These are the declarations, each with the token behind its type:

- a variable declaration — of a field, an event field, a local declaration (a `const` local, a `ref` local, and a `using` declaration included), the initializer of a `for` statement, a `using` statement, and a `fixed` statement: the name of its first declarator;
- a property, an indexer, and an event declared with an accessor list: its name, its `this`, or the first token of its explicit interface specifier;
- a method, a local function, a delegate, and an operator: behind the return type, the name, the `operator` keyword, or the first token of the explicit interface specifier;
- a `foreach` statement that declares one loop variable: the variable's name;
- a `catch` declaration that has a name: the name;
- a declaration expression, wherever it stands — in an argument (`out int x`), in a deconstruction (`var (a, b) = t`, `(int c, int d) = t`), and as the loop variables of a `foreach` statement (`foreach (var (p, q) in ps)`): the first token of its designation;
- a declaration pattern (`o is int i`) and a `var` pattern (`o is var v`): the first token of its designation, behind the type or the `var`;
- a range variable that has a type, of a `from` or a `join` clause (`from int y in xs`): its name.

The conditions, each with both sides:

- **The first declarator.** The gap in front of a variable declaration's first declarator is joined. The gap in front of a later declarator stands behind a `,`; it is not this requirement's, and `int⏎x1 = 1,⏎x2 = 2;` becomes `int x1 = 1,⏎x2 = 2;`, the later declarator on its line; in the header of a `for` statement, FMT-BREAK-099 joins it.
- **A type in front of the name.** The token in front of the gap is the last token of the declaration's type, or the `var` of a `var` pattern. A designation behind a pattern that is no type — behind a recursive pattern (`o is { }⏎r`) or a list pattern (`o is [1]⏎f`) — is FMT-BREAK-067's. A parameter's type and its name are a wrap inside a list element that FMT-BREAK-015 joins, and the type and the name of an element of a tuple type are FMT-BREAK-100's; a type declaration's keyword and its name (`class⏎C`) are FMT-BREAK-066's.
- **Only this gap.** The gaps in front of the type are other requirements': an attribute list (FMT-BREAK-027), a modifier (FMT-BREAK-041), the keyword of a delegate, an event, or an operator head (FMT-BREAK-057), and the `using` of a using declaration (FMT-BREAK-066). The gaps inside the type are decided as anywhere else, such as the gaps behind the keywords of a `ref` or `scoped` type (FMT-BREAK-066), the gap in front of an array rank specifier (FMT-BREAK-054) or between its brackets (FMT-BREAK-102), next to the `.` of a qualified name (FMT-BREAK-052), or in front of a `?`, a `*`, or a type argument list (FMT-BREAK-076), and a comment, a directive, or disabled text inside the type refuses the input (FMT-UNSUP-024); the gaps behind the name are decided as anywhere else as well, such as the one in front of a parameter list (FMT-BREAK-011).

A comment, a directive, or disabled text in the gap refuses the input (FMT-UNSUP-017), on a line of its own and on one line alike, so the join never meets one and leaves no continuation line behind the type. Inside a variable declaration, a comment in the gap gives FMT-UNSUP-004's reason, and a directive or disabled text in a field declaration with several declarators FMT-UNSUP-010's.

The join writes the minimal separator (FMT-BREAK-031): no whitespace behind a type that ends in `?`, `]`, `>`, `*`, or `)`, and one space behind a type that ends in an identifier or a keyword. The space between the type and the name is then FMT-SPACE-021's, the space between the `var` of a `var` pattern and an identifier written with `@` FMT-SPACE-031's, and the space between `var` and a parenthesized designation FMT-SPACE-024's, as when the declaration is written on one line. The join removes only the line breaks of the gap: the declaration is then laid out by the requirements that lay it out when it is written on one line, which this requirement does not override, so the accessor list of a simple auto-property joins the property's line (FMT-BREAK-024), and every field that the field split creates from one declaration (FMT-STRUCT-021) is joined as a field written alone. This requirement is the one owner of these gaps wherever they stand: inside a list element, FMT-BREAK-015 leaves them to it. The removed line break counts for a construct around the declaration as FMT-BREAK-063 states: a construct FMT-BREAK-022 decides still counts it, so `[Ov(out int⏎z), 2]` gets one element per line, and a list FMT-BREAK-012 lays out and a conditional expression (FMT-BREAK-018) are judged as the line they become, so `N(Ov(out int⏎z), 2)` becomes `N(Ov(out int z), 2)`.

Why: A declaration's type and its name are the head of one declaration. The formatter already joined the gaps around them — every modifier gap in front of the type (FMT-BREAK-041), the type and the name of a parameter (FMT-BREAK-015) and of a tuple element (FMT-BREAK-100) — so the gap behind the type was the one place where a head stayed split, and the line it left behind read as a statement of its own. The maintainer decided to join it on every declaration kind, a long type included: the formatter has no line-length rule, and a long parameter type is joined as well. The maintainer first kept a comment in the gap, which the join did not cross (FMT-BREAK-001), and later declared a comment, a directive, or disabled text there unsupported for every declaration this requirement names (FMT-UNSUP-017): it keeps the head from being formatted as one line, and it is no place for a comment; with it refused, the join needs no refusal of its own. A later declarator is a declaration of its own, separated from the one in front by a `,`; this requirement joins the head, not the list of declarators.

Example:

```csharp
using System;
using System.Linq;

class C
{
    private int
        _f;

    public event Action
        E;

    public int
        Get()
    {
        return 1;
    }

    int
        this[int i] => i;

    void M(int[] xs, object o, (int, int) t)
    {
        int
            x = 1;
        var

            y = 2;
        foreach (var
            z in xs)
        {
        }
        try
        {
        }
        catch (Exception
            e)
        {
        }
        if (o is int
            i)
        {
        }
        var
            (a, b) = t;
        var q = from int
                    w in xs
                select w;
        int
            Local() => 1;
    }
}
```

```csharp
using System;
using System.Linq;

class C
{
    private int _f;

    public event Action E;

    public int Get()
    {
        return 1;
    }

    int this[int i] => i;

    void M(int[] xs, object o, (int, int) t)
    {
        int x = 1;
        var y = 2;

        foreach (var z in xs)
        {
        }

        try
        {
        }
        catch (Exception e)
        {
        }

        if (o is int i)
        {
        }

        var (a, b) = t;
        var q = from int w in xs
                select w;
        int Local()
        {
            return 1;
        }
    }
}
```

Example — only the first declarator joins the type; a type that ends in `?` gets its space from FMT-SPACE-021:

```csharp
class C
{
    void M()
    {
        int
            x1 = 1,
            x2 = 2;
        int?
            n = null;
    }
}
```

```csharp
class C
{
    void M()
    {
        int x1 = 1,
            x2 = 2;
        int? n = null;
    }
}
```

Example — after the join, the requirements that lay out the declaration on one line decide its shape: the accessor list of the auto-property joins its line, and each field of a split declaration is joined:

```csharp
using System.Collections.Generic;

class C
{
    public int
        P { get; set; }

    private Dictionary<string, List<int>>
        _map1, _map2 = new();
}
```

```csharp
using System.Collections.Generic;

class C
{
    public int P { get; set; }

    private Dictionary<string, List<int>> _map1;
    private Dictionary<string, List<int>> _map2 = new();
}
```

### FMT-BREAK-057 — The keyword of a delegate, an event, or an operator head joins the token behind it

The formatter MUST remove the line breaks, and the blank lines with them, from each of these gaps, so that the token behind the gap stands on the line of the keyword in front of it:

- between the `delegate` keyword of a delegate declaration and the first token of its return type;
- between the `event` keyword of an event field or of an event declared with an accessor list and the first token of its type;
- between the `implicit` or `explicit` keyword of a conversion operator and the token behind it: the `operator` keyword, or the first token of an explicit interface specifier;
- between the `operator` keyword of an operator or a conversion operator and the token behind it: the `checked` keyword, the operator token, or the first token of the conversion's type;
- between the `checked` keyword of a checked operator or a checked conversion operator and the token behind it: the operator token, or the first token of the conversion's type.

A gap next to the same keywords outside this list is not this requirement's: the gap between a modifier and the `delegate`, `event`, `implicit`, or `explicit` keyword behind it is FMT-BREAK-041's, the gap between an operator's return type and its `operator` keyword is FMT-BREAK-056's, the gap in front of a parameter list is FMT-BREAK-011's, the `.` of an explicit interface specifier is FMT-BREAK-052's, and the `delegate` of an anonymous method (`delegate⏎(int x) { }`) is not a declaration's keyword and is not joined by this requirement.

A comment, a directive, or disabled text in the gap refuses the input (FMT-UNSUP-017), on a line of its own and on one line alike, so the join never meets one; inside an event field, a comment in the gap gives FMT-UNSUP-004's reason. The join writes the minimal separator (FMT-BREAK-031), and the spaces of the joined gap are FMT-SPACE's, as for the same tokens written on one line (FMT-SPACE-002). This requirement is the one owner of these gaps.

Why: The keyword of a delegate, an event, or an operator belongs to the declaration's head as much as its modifiers and its type do. With the gaps on both sides of it joined (FMT-BREAK-041, FMT-BREAK-056), a line break behind the keyword would be the one place where the head stays split, for no reason the reader sees; the maintainer decided to join it together with the gap behind the type, first kept a comment there as in that gap, and later declared a comment, a directive, or disabled text there unsupported, as in that gap (FMT-UNSUP-017).

Example:

```csharp
using System;

delegate
    int D();

class C
{
    public event
        Action E;

    public static C operator
        -(C a, C b)
    {
        return a;
    }

    public static implicit
        operator
        int(C c)
    {
        return 0;
    }
}
```

```csharp
using System;

delegate int D();

class C
{
    public event Action E;

    public static C operator -(C a, C b)
    {
        return a;
    }

    public static implicit operator int(C c)
    {
        return 0;
    }
}
```

### FMT-BREAK-059 — The closing parenthesis of an argument list joins the last argument

When a line break separates the closing parenthesis of an argument list or of an attribute argument list from the token in front of it, the parenthesis MUST be joined onto that token's line: behind the last token of the last argument, or behind the opening parenthesis in a list without arguments. This holds for the argument list of an invocation, of an object creation and an implicit object creation, of a constructor initializer, of a primary-constructor base type, and of the `with(…)` element of a collection expression — every parenthesized argument list, the one syntax node kind those constructs share — and for the argument list of an attribute. It holds whatever the list's layout: on one line, one element per line (FMT-BREAK-012), and behind a last argument that spans several lines, such as a lambda or an anonymous method with a block body, an object initializer, a nested multi-line argument list, or a multi-line raw string literal, where the parenthesis joins the line on which that argument ends. Blank lines in the gap go with the join (FMT-BREAK-030).

Where a construct around the argument list is laid out by whether it spans several lines, the line break the join removes counts as FMT-BREAK-063 states: a construct FMT-BREAK-022 decides still counts it, and a list FMT-BREAK-012 lays out, a bracketed argument list FMT-BREAK-014 joins, and a conditional expression (FMT-BREAK-018) are judged as the line they become, at every depth of nested argument lists.

A comment, a preprocessor directive, or disabled text in the gap between the token in front of the parenthesis and the parenthesis keeps the line break (FMT-BREAK-001): the parenthesis stays at the start of its line. That gap holds a `//` or a `/* */` comment behind the last argument on its line, and a comment or a directive on a line of its own in front of the parenthesis. A comment in front of the last argument, or inside it, is not in the gap and does not keep the parenthesis on its own line.

The bracketed argument list of an element access is joined by FMT-BREAK-014, and the closing parenthesis or bracket of a parameter list is placed by FMT-BREAK-011. This requirement specifies the closing parenthesis only of the argument lists it names and leaves every other parenthesized construct as the requirements that name it decide, such as FMT-BREAK-099 for the closing parenthesis of a `for` header and FMT-BREAK-100 for that of a tuple expression or a tuple type.

Why: A closing parenthesis alone on a line carries nothing and makes a call look unfinished on the line above it. A parameter list keeps its closing parenthesis on the line of the last parameter (FMT-BREAK-011), and the commas of an argument list already follow the parameter list (FMT-BREAK-012); the closing parenthesis follows them, so an argument list and a parameter list end alike. A `//` comment ends its line, and a directive must start one, so the parenthesis cannot join across either; a block comment in the gap stays where the author put it, as everywhere else this phase joins (FMT-BREAK-001). The removed line break counts for a surrounding construct as every join's does (FMT-BREAK-063), so an argument list split in front of either of its parentheses lays out alike; the maintainer decided this for the list around the argument list, at every depth. RH5118 reports a closing parenthesis on its own line.

Example — in an invocation, an object creation, and a constructor initializer, behind a single-line and a multi-line list, in an empty list, and behind a last argument with a block body:

```csharp
using System;

class C
{
    C(int a, int b)
    {
    }

    C(int a)
        : this(a, 2
            )
    {
    }

    void M(int a, int b)
    {
        Foo(a, b
            );
        Foo(a,
            b
            );
        Foo(
            );
        var c = new C(a, b
            );
        Foo(a,
            () =>
            {
            }
            );
    }

    void Foo(params object[] values)
    {
    }
}
```

```csharp
using System;

class C
{
    C(int a, int b)
    {
    }

    C(int a)
        : this(a, 2)
    {
    }

    void M(int a, int b)
    {
        Foo(a, b);
        Foo(a,
            b);
        Foo();

        var c = new C(a, b);

        Foo(a,
            () =>
            {
            });
    }

    void Foo(params object[] values)
    {
    }
}
```

The blank lines around `var c` are FMT-BLANK-001's.

Example — a comment behind the last argument and a directive in front of the parenthesis keep it on its own line; a blank line in the gap goes with the join:

```csharp
class C
{
    void M(int a, int b)
    {
        Foo(a, b // c
            );
        Foo(a, b /* c */
            );
        Foo(a,
            b

            );
        Foo(a,
            b
#pragma warning disable CS0168
            );
#pragma warning restore CS0168
    }

    void Foo(params int[] values)
    {
    }
}
```

```csharp
class C
{
    void M(int a, int b)
    {
        Foo(a, b // c
            );
        Foo(a, b /* c */
            );
        Foo(a,
            b);
        Foo(a,
            b
#pragma warning disable CS0168
            );
#pragma warning restore CS0168
    }

    void Foo(params int[] values)
    {
    }
}
```

Example — attribute argument lists, an empty one included:

```csharp
using System;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true
    )]
class A : Attribute
{
    public A()
    {
    }

    public A(int a, int b)
    {
    }
}

[A(1, 2
    )]
[A(
    )]
class C;
```

```csharp
using System;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
class A : Attribute
{
    public A()
    {
    }

    public A(int a, int b)
    {
    }
}

[A(1, 2)]
[A()]
class C;
```

Example — a primary-constructor base type's argument list, and a parenthesis behind an object initializer, a nested multi-line argument list, and a multi-line raw string literal:

```csharp
class B(int a);

class D(int a) : B(a
    )
{
    public int X { get; set; }

    int Bar(int a, int b)
    {
        return a + b;
    }

    void M()
    {
        Foo(new D(1)
            {
                X = 1
            }
            );
        Foo(Bar(1,
                2)
            );
        Foo("""
            x
            """
            );
    }

    void Foo(object value)
    {
    }
}
```

```csharp
class B(int a);

class D(int a) : B(a)
{
    public int X { get; set; }

    int Bar(int a, int b)
    {
        return a + b;
    }

    void M()
    {
        Foo(new D(1)
            {
                X = 1
            });
        Foo(Bar(1,
                2));
        Foo("""
            x
            """);
    }

    void Foo(object value)
    {
    }
}
```

Example — the other side: the closing parenthesis of a parenthesized expression is not an argument list's and keeps its line:

```csharp
class C
{
    int M(int a, int b)
    {
        var t = (a
                 + b
            );

        return t;
    }
}
```

is left unchanged.

Example — an argument that spans lines only because of the line break in front of a nested argument list's closing parenthesis no longer spans lines once that parenthesis is joined, so the outer list stays on one line (FMT-BREAK-012):

```csharp
class C
{
    int Bar(int a)
    {
        return a;
    }

    void M()
    {
        Foo(Bar(1
            ), 2);
    }

    void Foo(params object[] values)
    {
    }
}
```

```csharp
class C
{
    int Bar(int a)
    {
        return a;
    }

    void M()
    {
        Foo(Bar(1), 2);
    }

    void Foo(params object[] values)
    {
    }
}
```

Example — the same at other depths and in the constructs around the argument list: inside an interpolation hole, in a bracketed argument list (FMT-BREAK-014), and in a conditional expression (FMT-BREAK-018) the removed line break does not count, and the construct stays on one line; a collection expression still counts it (FMT-BREAK-022) and gets one element per line:

```csharp
class C
{
    int this[int a, int b] => a + b;

    int Bar(int a)
    {
        return a;
    }

    void M(bool c)
    {
        Foo($"{Bar(1
            )}", 2);
        Baz([Bar(1
            )], 2);
        var x = this[Bar(1
            ),
            2];
        var y = c ? Bar(1
            ) : 2;
        int[] z = [Bar(1
            ), 2];
    }

    void Foo(params object[] values)
    {
    }

    void Baz(int[] a, int b)
    {
    }
}
```

```csharp
class C
{
    int this[int a, int b] => a + b;

    int Bar(int a)
    {
        return a;
    }

    void M(bool c)
    {
        Foo($"{Bar(1)}", 2);
        Baz([
                Bar(1)
            ],
            2);

        var x = this[Bar(1), 2];
        var y = c ? Bar(1) : 2;
        int[] z = [
                      Bar(1),
                      2
                  ];
    }

    void Foo(params object[] values)
    {
    }

    void Baz(int[] a, int b)
    {
    }
}
```

The blank line in front of `var x` is FMT-BLANK-001's.

### FMT-BREAK-066 — The keywords of a type, a namespace, and a using declaration, and of a `ref` or `scoped` type, join the token behind them

The formatter MUST remove the line breaks, and the blank lines with them, from each of these gaps, so that the token behind the gap stands on the line of the keyword in front of it:

- between the keyword of a type declaration — `class`, `struct`, `interface`, `enum`, `record`, or `union` — and the token behind it: the type's name, or the `class` or `struct` keyword of a record (`record⏎class R;`); and between that `class` or `struct` keyword of a record and the record's name (`record class⏎R;`);
- between the `namespace` keyword of a namespace declaration or of a file-scoped namespace declaration and the first token of its name;
- between the `using` keyword of a using declaration — a local declaration that starts with `using` or `await using` — and the first token of its type;
- behind the `ref` keyword and behind the `readonly` keyword of a `ref` type, and behind the `scoped` keyword of a `scoped` type, wherever the type stands: the token behind it is the `readonly` of the `ref` type or the first token of the type it holds (`ref⏎readonly int F;`, `ref readonly⏎int M()`, `scoped⏎ref int b`, `var f = ref⏎int () => ref s_f;`).

The conditions, each with both sides:

- **Only the gap behind the keyword.** The gaps in front of a type declaration's keyword are other requirements': an attribute list (FMT-BREAK-027) and a modifier (FMT-BREAK-041) — the `ref` of a `ref struct` and the `partial` of a `partial class` are modifiers. The gaps behind the name are decided as anywhere else: the gap in front of a type parameter list is not this requirement's, and `class⏎C⏎<T>` becomes `class C⏎<T>`, the type parameter list on its line; the gap in front of a parameter list is FMT-BREAK-011's, the gaps next to the `.` of a namespace's name are FMT-BREAK-052's, and the gap behind a using declaration's type is FMT-BREAK-056's. The gaps inside the type a `ref` or `scoped` type holds are decided as anywhere else.
- **A declaration with a name behind its keyword.** The keyword of a delegate declaration is FMT-BREAK-057's, and the gaps of an extension block's head, which has no name, are not this requirement's. A finalizer's `~` is no keyword of this requirement either: the gap between it and the finalizer's name is not joined, and `~⏎C()` keeps its line break.
- **A using declaration, not a using statement.** The `using` of a using statement stands in front of its `(`: `using⏎(var w = …)` is not this requirement's and keeps its line break. The gap between the `await` and the `using` of an `await using` declaration is FMT-BREAK-041's.
- **A `ref` or `scoped` type, not a modifier.** The `ref`, `readonly`, and `scoped` that modify a parameter, a function-pointer parameter, or a type declaration are modifiers (FMT-BREAK-015, FMT-BREAK-041), and the `ref` of a ref expression (`return ref⏎s_f;`) is not this requirement's.

A comment, a directive, or disabled text behind a type declaration's, a namespace's, or a using declaration's keyword, or behind a record's `class` or `struct`, refuses the input (FMT-UNSUP-017), on a line of its own and on one line alike, so the join never meets one there; inside a variable declaration, a comment gives FMT-UNSUP-004's reason, also behind a using declaration's `using`.

A comment, a directive, or disabled text inside a `ref` or `scoped` type refuses the input wherever the type stands (FMT-UNSUP-024), on one line as well, so the join never meets one there either: in a declaration's type (`ref // c⏎int q = ref s_f;`) and in a `ref` type that is no declaration's type, which only code the compiler rejects holds (`typeof(ref // c⏎int)`, `using R = ref⏎#if X⏎#endif⏎int;`). Without one, such a gap is joined as anywhere else (`typeof(ref⏎int)` becomes `typeof(ref int)`).

The join writes the minimal separator (FMT-BREAK-031), and the spaces of the joined gap are FMT-SPACE's, as for the same tokens written on one line (FMT-SPACE-002). This requirement is the one owner of these gaps wherever they stand: inside a list element, FMT-BREAK-015 leaves them to it.

Why: The keywords of a type declaration, a namespace, and a using declaration, and the keywords of a `ref` or `scoped` type, belong to the head of the declaration as much as its modifiers, its type, and the keywords of a delegate, an event, or an operator head do. With those gaps joined (FMT-BREAK-041, FMT-BREAK-056, FMT-BREAK-057), these gaps were left to no requirement, and the name or the type behind them stood on a continuation line that read as a line of its own. They are not the last such gaps: the gap behind a finalizer's `~` stays as written, a shape nobody writes, whose join would raise its own question for a comment there. The gaps inside a `ref` or `scoped` type that is a declaration's type are part of that type, as FMT-UNSUP-024 counts it; a `ref` type elsewhere, which only code the compiler rejects holds, is joined by the same rule, and the maintainer widened FMT-UNSUP-024 to it, so a comment or a conditional group inside it is refused as inside a declaration's type, and the join needs no refusal of its own. The gap behind a type's name belongs to the name and what follows it, not to the keyword, and the `(` of a using statement belongs to a statement; neither is part of this decision. A comment behind a type declaration's or a namespace's keyword, and a directive or disabled text behind a using declaration's `using`, were declared unsupported with the join, on the maintainer's answers, as in every other gap of a head (FMT-UNSUP-017): it is no place for a comment or a conditional group, and with it refused, the join needs no refusal of its own there.

Example:

```csharp
namespace
    N
{
    class
        C
    {
        ref int R()
        {
            using
                var w = new System.IO.MemoryStream();
            ref
                int q = ref s_f;

            return ref q;
        }

        static int s_f;
    }
}
```

```csharp
namespace N
{
    class C
    {
        ref int R()
        {
            using var w = new System.IO.MemoryStream();
            ref int q = ref s_f;

            return ref q;
        }

        static int s_f;
    }
}
```

Example — every type declaration keyword, a file-scoped namespace, both gaps of a record's keywords, and the gaps of a `ref` field's, a delegate's and a method's `ref` type, of a `scoped` local, of a lambda's `ref` return type, and behind the `using` of an `await using` declaration are joined alike:

```csharp
namespace
    N;

record
    class R1;

record class
    R2;

record
    struct R3;

struct
    S;

interface
    I;

enum
    E
{
    A
}

union
    U(int, string);

ref struct T
{
    ref
        readonly int F;
}

class
    C
{
    static int s_f;

    delegate ref
        int D();

    ref readonly
        int M()
    {
        return ref s_f;
    }

    void N()
    {
        scoped
            ref int b = ref s_f;
        var f = ref
            int () => ref s_f;
    }

    async System.Threading.Tasks.Task O()
    {
        await using
            var w = new System.IO.MemoryStream();
    }
}
```

```csharp
namespace N;

record class R1;

record class R2;

record struct R3;

struct S;

interface I;

enum E
{
    A
}

union U(int, string);

ref struct T
{
    ref readonly int F;
}

class C
{
    static int s_f;

    delegate ref int D();

    ref readonly int M()
    {
        return ref s_f;
    }

    void N()
    {
        scoped ref int b = ref s_f;
        var f = ref int () => ref s_f;
    }

    async System.Threading.Tasks.Task O()
    {
        await using var w = new System.IO.MemoryStream();
    }
}
```

Example — the other side: the gap in front of a type parameter list and the gap behind the `using` of a using statement are not joined:

```csharp
class
    C
    <T>
{
    void M()
    {
        using
            (var w = new System.IO.MemoryStream())
        {
        }
    }
}
```

```csharp
class C
    <T>
{
    void M()
    {
        using
            (var w = new System.IO.MemoryStream())
        {
        }
    }
}
```

Example — a `ref` type that is no declaration's type, in code the compiler rejects, is joined like any other; a comment, a directive, or disabled text inside it refuses the input (FMT-UNSUP-024):

```csharp
using R = ref
    int;

class C
{
    void M()
    {
        var a = typeof(ref
            int);
        var b = typeof(ref readonly
            int);
        N<ref
            int>();
    }

    void N<T>()
    {
    }
}
```

```csharp
using R = ref int;

class C
{
    void M()
    {
        var a = typeof(ref int);
        var b = typeof(ref readonly int);

        N<ref int>();
    }

    void N<T>()
    {
    }
}
```

### FMT-BREAK-067 — A designation joins the recursive or list pattern in front of it

The formatter MUST remove the line breaks, and the blank lines with them, from the gap between the last token of a recursive pattern or of a list pattern and the first token of the pattern's designation, so that the designation stands on the line of that token. A recursive pattern is a property pattern (`{ }`), a positional pattern (`(1, 2)`), or both, with or without a type (`R(1)`, `R { X: 1 }`); its last token is the `}` of its property pattern clause, or the `)` of its positional pattern clause where it has none. A list pattern's last token is its `]`.

The conditions, each with both sides:

- **A pattern that declares a designation.** The gap lies between the pattern and the designation it declares (`o is { }⏎r`). The designation of a declaration pattern and of a `var` pattern stands behind a type or a `var`, and that gap is FMT-BREAK-056's. A pattern without a designation has no such gap: a line break behind its last token, in front of a combinator, a `when`, a switch arm's `=>`, or a `case` label's `:`, is not this requirement's.
- **Wherever the pattern stands.** The gap is joined in an `is` expression, in a `case` label (`case { }⏎c:`), in a switch arm (`{ }⏎s => 1`), and inside a list element (`N(o is { }⏎r)`), where FMT-BREAK-015 leaves it to this requirement, the one owner of the gap.
- **The pattern keeps its layout.** A pattern written on one line stays on one line, and a pattern written over several lines keeps the layout FMT-BREAK-022 gives it, with the designation joined behind its closing `}`, `)`, or `]`. The removed line break lies behind that closing token, outside the braces, brackets, or parentheses FMT-BREAK-022 lays out, so it does not make the pattern span several lines: `[1, 2]⏎l` becomes `[1, 2] l`. The same holds for the `when` guard of a `case` label behind the designation: the pattern is judged on the line it becomes (FMT-BREAK-028), so `case { }⏎c when c != null:` becomes `case { } c when c != null:`, while a pattern that FMT-BREAK-022 lays out over several lines puts the `when` on a line of its own.

A comment, a directive, or disabled text in the gap refuses the input (FMT-UNSUP-017), on a line of its own and on one line alike, so the join never meets one. The join writes the minimal separator (FMT-BREAK-031), and the space between the pattern and its designation is FMT-SPACE-021's.

Why: The designation is declared by the pattern in front of it, as the designation of a declaration pattern is declared by its type, which FMT-BREAK-056 joins; with that gap joined, a designation behind any other pattern was the one place where a pattern's variable stood on a continuation line, away from what declares it. The maintainer declared a comment in the gap unsupported with the join, as between a declaration pattern's type and its designation (FMT-UNSUP-017): it is no place for a comment, and with it refused, the join needs no refusal of its own.

Example:

```csharp
class C
{
    record R(int X);

    void M(object o, R n, int[] a)
    {
        if (o is { }
            r)
        {
        }

        if (a is []
            l)
        {
        }

        if (o is R(1)
            p)
        {
        }

        if (n is
            {
                X: 1,
            }
            q)
        {
        }

        switch (o)
        {
            case { }
                c:
                break;
        }

        var x = o switch
                {
                    { }
                        s => 1,
                    _ => 0,
                };
    }
}
```

```csharp
class C
{
    record R(int X);

    void M(object o, R n, int[] a)
    {
        if (o is { } r)
        {
        }

        if (a is [] l)
        {
        }

        if (o is R(1) p)
        {
        }

        if (n is
              {
                  X: 1,
              } q)
        {
        }

        switch (o)
        {
            case { } c:
                break;
        }

        var x = o switch
                {
                    { } s => 1,
                    _ => 0,
                };
    }
}
```

Example — a pattern written on one line stays on one line, with or without a type, and the gap is joined inside an argument as well:

```csharp
class C
{
    record R(int X, int Y);

    void M(int[] a, object o)
    {
        if (a is [1, 2]
            l)
        {
        }

        if (o is R { X: 1, Y: 2 }
            q)
        {
        }

        N(o is { }
            r);
    }

    void N(bool b)
    {
    }
}
```

```csharp
class C
{
    record R(int X, int Y);

    void M(int[] a, object o)
    {
        if (a is [1, 2] l)
        {
        }

        if (o is R { X: 1, Y: 2 } q)
        {
        }

        N(o is { } r);
    }

    void N(bool b)
    {
    }
}
```

Example — a `case` label's `when` guard stays on the label's line behind a joined designation, and starts its own line behind a pattern laid out over several lines (FMT-BREAK-028):

```csharp
class C
{
    record R(object P);

    void M(R o)
    {
        switch (o)
        {
            case { }
                c when c.P != null:
                break;

            case { P: { }
                x } when x != null:
                break;
        }
    }
}
```

```csharp
class C
{
    record R(object P);

    void M(R o)
    {
        switch (o)
        {
            case { } c when c.P != null:
                break;

            case {
                     P: { } x
                 }
                when x != null:
                break;
        }
    }
}
```

### FMT-BREAK-070 — The keywords of a `yield`, a `goto`, or a directive's head join each other and what follows them

The formatter MUST remove the line breaks, and the blank lines with them, from each of these gaps, so that the token behind the gap stands on the line of the token in front of it:

- between the `yield` of a `yield return` or a `yield break` statement and its `return` or `break`;
- between the `goto` of a `goto case` or a `goto default` statement and its `case` or `default`, between the `goto` of a `goto` statement with a label and the label, and between the `case` of a `goto case` statement and the first token of its value;
- between the `extern` and the `alias` of an extern alias directive, and between the `alias` and the alias's name;
- between the `global` of a using directive and its `using`, between the `using` and the `static` or the `unsafe` behind it, and between the last keyword of a using directive's head — its `using`, `static`, or `unsafe` — and the first token of the name behind it: the name of a using alias, or the first token of the name the directive imports.

This requirement specifies the outcome only for the gaps it names.

The conditions, each with both sides:

- **The head and what it works on.** Each gap lies between two keywords that open the same statement or directive, or between the last keyword of such a head and the first token of what the head works on: the label or the value of a `goto`, the alias of an extern alias directive, the name a using directive imports or the name of its alias. The two keywords together are the statement's or the directive's keyword, and the statement or directive is not complete without what follows it. The gaps further on are not this requirement's: behind the `return` of a `yield return` statement, FMT-BREAK-041 joins the expression; behind a using alias's name, FMT-BREAK-016 joins the `=`; inside a name, FMT-BREAK-052 joins its `.` and `::`; and in front of the `;`, FMT-BREAK-051 and FMT-BREAK-009 join it. A `goto default` and a `yield break` have nothing behind their keywords but the `;`. An `if` behind an `else` is a statement of its own, not a keyword of the `else`, so `else⏎if` keeps its line break.
- **Wherever the statement stands.** A `yield` or a `goto` statement joins alike in a block, a switch section, and a local function; a directive joins alike at the top of a file and inside a namespace.
- **No comment and no directive in the gap.** A comment, a directive, or disabled text in the gap refuses the input (FMT-UNSUP-017), on a line of its own and on one line alike, so the join never meets one.

The join writes the minimal separator (FMT-BREAK-031), and the spaces of the joined gap are FMT-SPACE's.

Why: Each pair is one keyword of its statement or directive: `yield return` is not a `yield` followed by a `return` statement, and `using static` is not a `using` followed by something else. A keyword alone at the start of a line reads as the start of a statement or a directive of its own, the shape the phase removes in every other joined gap, so the maintainer chose the join for every such pair, and for a using alias's name behind its `using`. `using unsafe` is joined on the reason of that answer, a keyword pair of the directive's head, which gives exactly the join. The maintainer chose the join behind the head as well — in front of a `goto`'s label or value, an extern alias's name, and the name a using directive imports — because a `using`, a `goto`, or an `alias` alone at the end of a line is the same shape, and `using⏎X = …` was joined already. With a switch section's `goto case` on one line, the section is no longer multi-line, and the switch-case brace phase gives it no braces. The maintainer declared a comment or a directive between these keywords unsupported with the join, as in every other joined keyword gap: a comment there never decides whether a head is laid out.

Example:

```csharp
using System.Collections.Generic;

class C
{
    IEnumerable<int> M(int x)
    {
        switch (x)
        {
            case 1:
                goto
                    case 2;
            case 2:
                goto

                    default;
            default:
                break;
        }

        yield
            return 1;
        yield
            break;
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    IEnumerable<int> M(int x)
    {
        switch (x)
        {
            case 1:
                goto case 2;
            case 2:
                goto default;
            default:
                break;
        }

        yield return 1;
        yield break;
    }
}
```

Example — the label and the value behind a `goto`:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                goto case
                    2;
            case 2:
                goto
                    L;
            default:
                break;
        }

    L:
        return;
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                goto case 2;
            case 2:
                goto L;
            default:
                break;
        }

        L:
        return;
    }
}
```

Example — the keywords of a directive's head, and the name behind them:

```csharp
extern
    alias Foo;
global
    using System;
using
    static System.Math;
using
    X = System.Text;
using static
    System.Console;
using
    System.Text;

class C
{
    double _a = Abs(Math.PI);

    X.StringBuilder _b = new X.StringBuilder();
}
```

```csharp
extern alias Foo;

global using System;

using System.Text;

using static System.Console;
using static System.Math;

using X = System.Text;

class C
{
    double _a = Abs(Math.PI);
    X.StringBuilder _b = new X.StringBuilder();
}
```

Example — the other side: the `if` behind an `else` is a statement of its own, and its line break stays:

```csharp
class C
{
    int M(bool b)
    {
        if (b)
        {
            return 1;
        }
        else
            if (!b)
        {
            return 2;
        }

        return 3;
    }
}
```

```csharp
class C
{
    int M(bool b)
    {
        if (b)
        {
            return 1;
        }
        else
        if (!b)
        {
            return 2;
        }

        return 3;
    }
}
```

### FMT-BREAK-071 — A range's `..` joins its operands

The formatter MUST remove the line breaks, and the blank lines with them, from the gap between the last token of a range expression's left operand and its `..`, and from the gap between the `..` and the first token of its right operand, so that the range's `..` stands on the line of both operands' tokens next to it. A range without a left operand (`..2`) has only the gap behind the `..`, and one without a right operand (`1..`) only the gap in front of it.

The conditions, each with both sides:

- **The two gaps next to the `..`.** A line break inside an operand, behind its first token or in front of its last token, is not this requirement's: in `(a⏎+ b)..c` the line break inside the parentheses is laid out as any binary operator wrap. The `..` of a spread element and of a slice pattern is no range operator; FMT-BREAK-072 joins the gap behind it.
- **Wherever the range stands.** The gaps are joined behind an `=`, inside parentheses, in an argument, in an element access, and in any other place a range stands. Inside a list element, FMT-BREAK-015 leaves them to this requirement, the one owner of the gaps, also behind a postfix `++`, `--`, or `!` that ends the left operand (`xs[i++⏎..j]`, `i!⏎..j`).
- **No comment and no directive in the gap.** A comment, a directive, or disabled text on either side of the `..` refuses the input (FMT-UNSUP-017), on a line of its own and on one line alike, so the join never meets one.

The join writes the minimal separator (FMT-BREAK-031): none, or one space where a neighbour touches the `..` with a dot. The spacing phase then writes the range tight (FMT-SPACE-040).

Why: The range operator joins its two bounds into one value and is written without spaces, `1..2`, so it reads as one operand, not as an operator chain to wrap; a `..` alone on a line hides that the line before it continues. The maintainer chose the join on both sides in every wrapped position, as inside an argument list or an element access, where it already held, and declared a comment or a directive next to the `..` unsupported with it, as for the other joined operator gaps.

Example:

```csharp
using System;

class C
{
    void M(int[] xs, int i, int j)
    {
        var r = 1
            ..
            2;
        var a = 1
            ..2;
        var b = 1..
            2;
        var c = ..
            2;
        var d = 1
            ..;
        var e = (1
            ..
            2);
        var f = xs[i++
            ..j];
        Range g = i!
            ..j;
    }
}
```

```csharp
using System;

class C
{
    void M(int[] xs, int i, int j)
    {
        var r = 1..2;
        var a = 1..2;
        var b = 1..2;
        var c = ..2;
        var d = 1..;
        var e = (1..2);
        var f = xs[i++..j];
        Range g = i!..j;
    }
}
```

### FMT-BREAK-072 — A spread element's or a slice pattern's `..` joins what follows

The formatter MUST remove the line breaks, and the blank lines with them, from the gap between the `..` of a spread element in a collection expression and the first token of its expression, and from the gap between the `..` of a slice pattern in a list pattern and the first token of its pattern, so that the element or the pattern starts on the line of its `..`. A slice pattern without a pattern (`[1, ..]`) has no such gap.

The conditions, each with both sides:

- **The gap behind the `..`.** The gap in front of the `..` lies between two elements of the list, and the list's layout decides it (FMT-BREAK-022); the list keeps that layout, one element per line where it was written over several lines.
- **Whatever pattern follows.** The slice's pattern joins whatever its first token is, also the opening brace of a property pattern without a type and the opening parenthesis of a parenthesized pattern that span several lines, which FMT-BREAK-022 starts on a line of their own elsewhere: behind a slice's `..` they join it (FMT-BREAK-022), and FMT-BREAK-022 lays out the pattern's content below them as for any wrapped pattern. Such a brace or parenthesis is the first token of the slice's pattern also when it opens the left operand of an `and` or an `or` pattern that is the slice's pattern, or the left operand of such a left operand, and so on (`.. {⏎Length: 2⏎} or null`): FMT-BREAK-022 then leaves it on the `..`'s line as well. A brace or a parenthesis behind a `not`, in the right operand of an `and` or an `or`, or inside a parenthesized pattern or a subpattern is not the first token of the slice's pattern: FMT-BREAK-022 starts it on its own line, and only the slice's first token joins the `..` (`.. not⏎{`). Behind `is` and `not`, the same brace and parenthesis keep their own line (FMT-BREAK-041).
- **No comment and no directive in the gap.** A comment, a directive, or disabled text behind the `..` refuses the input (FMT-UNSUP-017), on a line of its own and on one line alike, so the join never meets one.

The join writes the minimal separator (FMT-BREAK-031): none, so `..⏎xs` becomes `..xs`, or one space where the expression starts with a dot (`..⏎..5` becomes `.. ..5`). The spacing phase then writes one space there as for the same tokens written on one line (FMT-SPACE-044), so the final output holds `.. xs`.

Why: The `..` and what follows it are one element of the list, and a `..` alone on its line is the shape the phase removes elsewhere. The maintainer chose the join and kept the list's own layout, and declared a comment or a directive behind the `..` unsupported with it. The maintainer chose the join for a slice's wrapped property pattern and parenthesized pattern too, rather than leaving their opening delimiter on a line of its own below the `..`, where it stood left of the list's elements.

Example:

```csharp
class C
{
    void M(int[] xs, int[] o)
    {
        int[] g = [1, ..
            xs];
        var h = o is [1, ..
            var rest];
    }
}
```

```csharp
class C
{
    void M(int[] xs, int[] o)
    {
        int[] g = [
                      1,
                      .. xs
                  ];
        var h = o is [
                         1,
                         .. var rest
                     ];
    }
}
```

Example — a slice's pattern that is a property pattern or a parenthesized pattern spanning several lines joins the `..` with its opening delimiter:

```csharp
class C
{
    void M(int[] o)
    {
        var d = o is [1, ..
            {
                Length: 2
            }];
        var e = o is [1, ..
            (
                not null)];
    }
}
```

```csharp
class C
{
    void M(int[] o)
    {
        var d = o is [
                         1,
                         .. {
                                Length: 2
                            }
                     ];
        var e = o is [
                         1,
                         .. (
                                not null
                            )
                     ];
    }
}
```

Example — the brace of a property pattern that is the left operand of the slice's `or` pattern is the first token of the slice's pattern, so it joins the `..`; the brace behind `not` is not, so it keeps its own line below the `not`:

```csharp
class C
{
    void M(int[] o)
    {
        var a = o is [1, ..
            {
                Length: 2
            } or null];
        var b = o is [1, .. not
            {
                Length: 2
            }];
    }
}
```

```csharp
class C
{
    void M(int[] o)
    {
        var a = o is [
                         1,
                         .. {
                                Length: 2
                            }
                            or null
                     ];
        var b = o is [
                         1,
                         .. not
                            {
                                Length: 2
                            }
                     ];
    }
}
```

### FMT-BREAK-076 — A nullable type's `?`, a pointer type's `*`, and a type argument list's `<` join the token in front of them

The formatter MUST remove the line breaks, and the blank lines with them, from each of these gaps, so that the token behind the gap stands on the line of the token in front of it:

- between the last token of a nullable type's element type and its `?`;
- between the last token of a pointer type's element type and its `*`;
- between the name of a generic name and the `<` of its type argument list, whether its type arguments are written or omitted.

The conditions, each with both sides:

- **The node that owns the token decides.** The `?` is that of a nullable type, the `*` that of a pointer type, and the `<` that of a type argument list. The `?` of a conditional expression (`o is int⏎? 1 : 2`, FMT-BREAK-018), the `?` of a conditional access, and the `*` of a multiplication are not. Neither are the `*` and the `<` of a function-pointer type (`delegate⏎*<int, void>`), whose gaps FMT-BREAK-102 joins, or the `<` of a type parameter list (`class G⏎<T>`): the list of the three gaps is complete, and no join of this requirement reaches another one.
- **Wherever the type or the name stands.** The type of a field, a local, a parameter, or a member, a cast, a `typeof`, a `sizeof`, a `default`, an `as`, a pattern, an object or array creation, a base type, a constraint, a type argument, an attribute's name, an explicit interface specifier, and a using directive join alike. So does the type argument list of a method's name in an invocation or a member access: `Array.Empty⏎<int>()` becomes `Array.Empty<int>()`. Inside a documentation comment none of the three gaps is joined or refused: nothing in the comment is code to this phase, so a `?`, a `*`, or a type argument list in a `cref` stays as written.
- **In front of the token.** The gap behind the `?` or the `*` and the gaps inside the type argument list are other requirements', such as FMT-BREAK-056 between a declaration's type and its name, FMT-BREAK-054 in front of an array rank specifier, and FMT-BREAK-014 inside the list. A gap on one line is not joined, and its space is FMT-SPACE's.

The join writes the minimal separator (FMT-BREAK-031) and never meets a comment, a directive, or disabled text: the formatter refuses an input that holds one in the gap (FMT-UNSUP-017, FMT-UNSUP-024), so FMT-BREAK-001 never has to refuse it. This requirement is the one owner of the three gaps, also inside a list element (FMT-BREAK-015) and inside a constraint (FMT-BREAK-037).

Why: The token belongs to the type or the name in front of it, and on a line of its own it reads as something else: a `?` as the start of a conditional expression, a `*` as an indirection or a multiplication, a `<` as a comparison. It is one type, so the line break tells the reader nothing. The maintainer chose the join for these three gaps wherever the type stands, as for an array's brackets (FMT-BREAK-054), and for the type arguments of a generic method as for those of a type, since the same call was already joined inside an argument list.

Example:

```csharp
using System;
using System.Collections.Generic;

class C : List
    <int>
{
    int
        ? _a;

    List
        <int> P { get; set; }

    unsafe void M(object o)
    {
        int
            * p = null;
        int
            *
            * q = null;
        var a = (int

            ?)o;
        var b = sizeof(int
            *);
        var c = new List
            <int>();
        var d = typeof(Dictionary
            <,>);
        var e = o as int
            ? ?? 1;
        var f = new int
            ?[3];
        var g = Array.Empty
            <int>();
    }
}
```

```csharp
using System;
using System.Collections.Generic;

class C : List<int>
{
    int? _a;

    List<int> P { get; set; }

    unsafe void M(object o)
    {
        int* p = null;
        int** q = null;
        var a = (int?)o;
        var b = sizeof(int*);
        var c = new List<int>();
        var d = typeof(Dictionary<,>);
        var e = o as int? ?? 1;
        var f = new int?[3];
        var g = Array.Empty<int>();
    }
}
```

Example — the other side: the `?` of a conditional expression behind a type test is laid out by FMT-BREAK-018, and the line break in front of a type parameter list's `<` is not joined:

```csharp
class C
    <T>
{
    void M(object o)
    {
        var a = o is int
            ? 1 : 2;
    }
}
```

```csharp
class C
    <T>
{
    void M(object o)
    {
        var a = o is int
                    ? 1
                    : 2;
    }
}
```

### FMT-BREAK-099 — The header of a `for` statement is on one line or one part per line

The header of a `for` statement — from the `for` keyword through the header's closing parenthesis — MUST stand on one line when it can and that line is within the maximum line length. Otherwise, each of its three parts — the initializers, the condition, and the incrementors — MUST start a line of its own, also when it is empty: the first part stays behind the opening parenthesis, a line break stands behind each `;`, and the later parts align under the first (FMT-INDENT-042). Which of the two layouts a header has, and what is broken inside a part, follows from its code, its comments, its length, and the line breaks that have to stay in it, never from the other line breaks an author or an earlier run of the formatter wrote there.

- **Authored line breaks.** Every line break between two tokens of the header, between the parts or inside one, MUST be removed, and the blank lines of its gap with it, apart from those the third and the last bullet name. The join takes precedence over every requirement that keeps or completes a line break the author wrote inside a construct of the header, such as FMT-BREAK-012, FMT-BREAK-017, FMT-BREAK-018, FMT-BREAK-022, and SHARED-CHAIN-005. The length is measured on the line the join gives.
- **A header that is too long.** The header is a break point (FMT-BREAK-077) that contains its parts, so the line breaks behind the `;` come first, and what stands inside a part — a chain, a list, an operator chain, a conditional expression, and every other break point — MUST be broken only when the line of that part is still longer than the maximum (FMT-BREAK-079), or when the construct itself cannot stand on one line (*A construct that cannot stand on one line*). An authored wrap inside a part whose line fits is therefore joined, also when the header as a whole does not fit on one line.
- **A header that cannot stand on one line.** Each part MUST start its own line, however short the lines are, when a line break is left in the header after the joins, one of these:
  - the line break of a gap that holds a comment, a directive, or disabled text (FMT-BREAK-001);
  - the line breaks of a construct that spans several lines also when it is written on one line, as the requirements that lay it out state: the braces and the statements of a lambda's block (FMT-BREAK-002, FMT-BREAK-006), the elements of an object initializer (FMT-BREAK-021), the arms of a switch expression (FMT-BREAK-060), the clauses of a query outside an interpolated string (FMT-BREAK-104), the branches of a nested conditional expression (FMT-BREAK-018), a tuple that cannot stand on one line (FMT-BREAK-100), and what these make of a construct around them, such as an argument list that holds one of them and a second argument (FMT-BREAK-013);
  - a line break inside the text of a string or of a comment (FMT-PIPE-002).

  The other line breaks of the header are still removed.
- **A construct that cannot stand on one line.** Every construct in the header that is a break point (FMT-BREAK-077) and holds, between the start of its first token and the start of its last one and at any depth, one of the line breaks the bullet above names MUST get its whole multi-line form, the one the wrap by width gives it, however short its lines are and whatever the maximum line length. The line breaks between the braces of a block, an initializer, or a switch expression inside the construct count. A line break inside the construct's last token does not: a plain string over several lines, verbatim or raw, is one token, so a construct that ends with it is not stacked because of it, while an interpolated string consists of several tokens, so a construct that ends with one over several lines is stacked. A conditional expression that ends with such a plain string still puts `?` and `:` on lines of their own, because FMT-BREAK-018 spreads every conditional expression that spans several lines. An operator chain therefore starts a line at every operator (FMT-BREAK-089), a member-access chain in front of every link behind its first invoked link (FMT-BREAK-082), and an array initializer at every element (FMT-BREAK-095); a pattern chain starts a line at every combinator (FMT-BREAK-092), also when the line break stands inside one of its patterns, such as in a string in front of a combinator; every other break point already gets this form from the requirement that lays it out. This holds wherever the joins of this requirement reach: in each of the three parts, in the arguments of a call, in an index, in an interpolation, where FMT-BREAK-044 allows a line break, and in a tuple (FMT-BREAK-100). It does not hold for these:
  - a construct that can stand on one line inside one that cannot, such as the operand `index < limit` of a condition, a row of an array, or an element of a list: it holds none of these line breaks and is judged by the length of its line alone. A line break in front of the construct's first token or behind its last one is not inside it;
  - a construct that is no break point, such as a comparison with a literal (FMT-BREAK-090), a construct with a single element (FMT-BREAK-094), a chain with one call (FMT-BREAK-082), and an operator directly in an index or an array size (FMT-BREAK-101). It keeps the line break that has to stay, with what the requirement that lays it out writes for such a line break, such as SHARED-CHAIN-005 for a chain with one call behind a comment, and nothing else in it is broken;
  - a construct between the braces the last bullet names, which is laid out as anywhere else.
- **A line break the wrap causes next to a comment.** When a gap of the header that holds a comment, outside the braces the last bullet names, gets a line break because of the wrap by width — the wrap breaks the gap itself, or a phase breaks it when it lays out what the wrap broke, such as the gap in front of the `{` of an array —, the line break has to stay from then on (FMT-BREAK-001), as if the author had written it, since the next run of the formatter cannot join it either. The formatter MUST then lay out the header again with that line break in it: it MUST join the other line breaks the wrap wrote in the header, and break again only what the length or the bullet above still breaks. A header therefore gets the same layout whether the author, the wrap, or a phase broke the line next to the comment.
- **Several initializers or incrementors.** The initializers are one part, and so are the incrementors, however many there are. The gaps behind the commas between them are no gaps of a break point: they are joined like every other gap of the header and MUST NOT be broken because of the length.
- **An empty part.** A header without an initializer, a condition, or an incrementor stands on one line like any other when it can and that line fits, such as `for (;;)` and `for (; isActive;)`. Otherwise its empty parts get their lines like the others: the first `;` stays behind the opening parenthesis when there is no initializer, the second `;` stands alone on its line when there is no condition, and the closing parenthesis stands alone on its line when there is no incrementor. Behind an incrementor, the closing parenthesis stays on the incrementor's line, and each `;` stays on the line of the part it ends.
- **The line breaks stay in the run.** The phases that lay out the wrapped document again (FMT-PIPE-042) MUST keep the line breaks the wrap wrote in a header, behind a `;` and inside a part, although they join the same line breaks when an author wrote them, apart from the join the bullet above asks for. Where another line break moves a header the wrap has broken to columns in which it fits, the formatter MUST join it again, apart from a line break that has to stay.
- **Code between braces.** The code between the braces of a block, of an initializer FMT-BREAK-021 always lays out over several lines, or of a switch expression inside the header is laid out as anywhere else: a wrap the author wrote there stays, and a line that is too long is wrapped.

This holds for the `for` statement only. The headers of `foreach`, `while`, `if`, `using`, and every other statement keep an authored wrap and are wrapped because of their length like any other line; so is the body of the `for` statement.

A code fix lays a header out without a maximum line length (SHARED-FIX-014), so it joins a header the formatter broke because of its length, and formatting the document breaks it again.

Why: The three parts of the header are read as one, and a line break inside one of them puts the next part far to the right behind the end of the broken one. A header on several lines is therefore read by its parts, one below the other, and a mix of one line and several is not. The maintainer decided the layouts, that a header an author wrapped is joined where it fits, that the parts break before what stands inside them, that one part that has to span several lines gives every part a line of its own, and that an empty part gets its line too: a header that is not on one line then always has its three parts one below the other. The maintainer also decided that an operator chain, a method chain, or an array initializer in a header is stacked when code between braces or a comment keeps it on several lines: a header is one line or stacked, and so is what stands in it. Because the header's line breaks are joined before it is laid out, a construct that was stacked only because a line in it was too long would come out in another layout in the next run, once that line is wrapped; the line breaks that stay are the same in every run, so they decide (FMT-PIPE-004). No rule reports a wrapped header; the formatter may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

Example — with the maximum line length 80; the first header fits, the second is joined and fits, the third one's joined line has 87 characters, and in the last two a part's line is still too long; the headers of the `foreach` and the `while` statement are wrapped like any other line:

```csharp
class C
{
    void M(dynamic text, dynamic module, dynamic access)
    {
        for (var index = 0; index < module.Count && module.IsActive; index++)
        {
            module.Add(index);
        }

        for (var index = 0; index < module.Count
                            && module.IsActive; index++)
        {
            module.Add(index);
        }

        for (var line = text.GetLine(module.Start,
                                     0);
             line.IsActive;
             line = line.Next)
        {
            module.Add(line);
        }

        for (var line = text.GetLine(module.Start, 0); line.IsActive; line = text.GetLine(line, 1))
        {
            module.Add(line);
        }

        for (var position = text.Start; position < module.EndPosition && access.Permits(module.DisplayName, position); position++)
        {
            module.Add(position);
        }

        for (var line = access.Find(module.DisplayName, module.Owner.DisplayName, module.Id); line.IsActive; line = line.Next)
        {
            module.Add(line);
        }

        foreach (var line in text.GetLines(module.Start, module.End, module.IsActive, 1))
        {
            module.Add(line);
        }

        while (text.IsAvailable(module.Start, module.End) && text.IsActive(module.Name, 1))
        {
            module.Clear();
        }
    }
}
```

```csharp
class C
{
    void M(dynamic text, dynamic module, dynamic access)
    {
        for (var index = 0; index < module.Count && module.IsActive; index++)
        {
            module.Add(index);
        }

        for (var index = 0; index < module.Count && module.IsActive; index++)
        {
            module.Add(index);
        }

        for (var line = text.GetLine(module.Start, 0);
             line.IsActive;
             line = line.Next)
        {
            module.Add(line);
        }

        for (var line = text.GetLine(module.Start, 0);
             line.IsActive;
             line = text.GetLine(line, 1))
        {
            module.Add(line);
        }

        for (var position = text.Start;
             position < module.EndPosition
             && access.Permits(module.DisplayName, position);
             position++)
        {
            module.Add(position);
        }

        for (var line = access.Find(module.DisplayName,
                                    module.Owner.DisplayName,
                                    module.Id);
             line.IsActive;
             line = line.Next)
        {
            module.Add(line);
        }

        foreach (var line in text.GetLines(module.Start,
                                           module.End,
                                           module.IsActive,
                                           1))
        {
            module.Add(line);
        }

        while (text.IsAvailable(module.Start, module.End)
               && text.IsActive(module.Name, 1))
        {
            module.Clear();
        }
    }
}
```

Example — with the maximum line length 80; several initializers and incrementors stay on the line of their part; in the third header, the author wrapped two parts, and each fits on its line; the last header has only a condition and fits on one line:

```csharp
class C
{
    void M(dynamic text, dynamic module, dynamic access)
    {
        for (int first = 0,
                 last = 9;
             first < last;
             first++,
             last--)
        {
            module.Add(first);
        }

        for (int first = text.GetStart(module.Start), last = text.GetEnd(1); first < last; first++, last--)
        {
            module.Add(first);
        }

        for (var line = text.GetLine(module.Start,
                                     0); line.IsActive; line = text.GetNextLine(line,
                                                                                module.End))
        {
            module.Add(line);
        }

        for (; module.IsActive
               && text.IsActive;)
        {
            module.Clear();
        }
    }
}
```

```csharp
class C
{
    void M(dynamic text, dynamic module, dynamic access)
    {
        for (int first = 0, last = 9; first < last; first++, last--)
        {
            module.Add(first);
        }

        for (int first = text.GetStart(module.Start), last = text.GetEnd(1);
             first < last;
             first++, last--)
        {
            module.Add(first);
        }

        for (var line = text.GetLine(module.Start, 0);
             line.IsActive;
             line = text.GetNextLine(line, module.End))
        {
            module.Add(line);
        }

        for (; module.IsActive && text.IsActive;)
        {
            module.Clear();
        }
    }
}
```

Example — with the maximum line length 80; a lambda's block, a nested conditional expression, and a comment keep a line break in their part, so every part starts its own line; the call inside the second block is wrapped as anywhere else, and the line breaks around these constructs are joined:

```csharp
using System;

class Section
{
    public bool IsActive { get; set; }

    public bool IsKnown { get; set; }

    public Section Next { get; set; }
}

class C
{
    void M(Func<Func<Section>, Section> create, dynamic access, int count)
    {
        for (var section = create(() => { return access.Find(1); }); section.IsActive; section = section.Next)
        {
        }

        for (var section = create(() =>
                                  {
                                      return access.Find(access.Name, access.Owner, access.Id);
                                  }); section.IsActive
                                      && section.IsKnown; section = section.Next)
        {
        }

        for (var section = count > 9 ? access.First : count > 5 ? access.Last : null; section != null; section = section.Next)
        {
        }

        for (var index = 0; index < count // the last one is excluded
                            && index
                               < 100; index++)
        {
        }
    }
}
```

```csharp
using System;

class Section
{
    public bool IsActive { get; set; }

    public bool IsKnown { get; set; }

    public Section Next { get; set; }
}

class C
{
    void M(Func<Func<Section>, Section> create, dynamic access, int count)
    {
        for (var section = create(() =>
                                  {
                                      return access.Find(1);
                                  });
             section.IsActive;
             section = section.Next)
        {
        }

        for (var section = create(() =>
                                  {
                                      return access.Find(access.Name,
                                                         access.Owner,
                                                         access.Id);
                                  });
             section.IsActive && section.IsKnown;
             section = section.Next)
        {
        }

        for (var section = count > 9
                               ? access.First
                               : count > 5
                                   ? access.Last
                                   : null;
             section != null;
             section = section.Next)
        {
        }

        for (var index = 0;
             index < count // the last one is excluded
             && index < 100;
             index++)
        {
        }
    }
}
```

Example — with the maximum line length 80; in the first two headers, the block of a lambda keeps the `&&` chain on several lines, and in the first one also the method chain, while `index < limit` stands on one line; the third header is too long, and so is the line of its condition, whose first operator stands behind a comment:

```csharp
using System.Collections.Generic;
using System.Linq;

class Order
{
    public string Owner { get; set; }

    public bool IsActive { get; set; }
}

class C
{
    void M(List<Order> orders, dynamic access, dynamic module, int limit)
    {
        for (var index = 0; index < limit && orders.Skip(index).Any(order => { return access.Permits(order.Owner, module.Owner, module.Name); }); index++)
        {
        }

        for (var index = 0; index < limit && orders.Any(order => { return order.IsActive; }); index++)
        {
        }

        for (var index = 0; module.IsActive /* c */ && access.Permits(module.Name) && module.IsKnown; index++)
        {
        }
    }
}
```

```csharp
using System.Collections.Generic;
using System.Linq;

class Order
{
    public string Owner { get; set; }

    public bool IsActive { get; set; }
}

class C
{
    void M(List<Order> orders, dynamic access, dynamic module, int limit)
    {
        for (var index = 0;
             index < limit
             && orders.Skip(index)
                      .Any(order =>
                           {
                               return access.Permits(order.Owner,
                                                     module.Owner,
                                                     module.Name);
                           });
             index++)
        {
        }

        for (var index = 0;
             index < limit
             && orders.Any(order =>
                           {
                               return order.IsActive;
                           });
             index++)
        {
        }

        for (var index = 0;
             module.IsActive /* c */
             && access.Permits(module.Name)
             && module.IsKnown;
             index++)
        {
        }
    }
}
```

Example — with the maximum line length 80; the method chain, the array and its second row, the condition with the string over two lines, and the chain in the tuple cannot stand on one line and are stacked; the first row and the `+` chain in front of the comment can; the comparison with `0`, the operators directly in the index, and the operator between the braces stay on their lines, and so does the `&&` chain of the `while` statement:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(List<string> names, int limit)
    {
        for (var name = names.Where(item => { return item.Length > 3; }).OrderBy(item => item.Length).First(); limit > 0; limit--)
        {
        }

        for (int[,] table = { { 1, 2 }, { 3, names.Sum(item => { return item.Length; }) } }; limit > 0; limit--)
        {
        }

        for (var index = 0; index < limit; index = Math.Max(index + limit + 1, // the next one
                                                             limit))
        {
        }
    }

    void N(List<string> names, int[] values, string text, int limit)
    {
        for (var index = 0; index < limit && text != @"first
second" && index != 9; index++)
        {
        }

        for (var index = 0; names.Count(item => { return item.Length > 3 && item != text; }) > 0; index++)
        {
        }

        for (var index = 0; index < limit; index = values[index + 1 + names.Sum(item => { return item.Length; })])
        {
        }

        for (var pair = (limit + names.Sum(item => { return item.Length; }) + 1, 2); pair.Item1 > limit; limit++)
        {
        }

        while (limit > 0 && names.Any(item => { return item.Length > limit; }) && text != null)
        {
        }
    }
}
```

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(List<string> names, int limit)
    {
        for (var name = names.Where(item =>
                                    {
                                        return item.Length > 3;
                                    })
                             .OrderBy(item => item.Length)
                             .First();
             limit > 0;
             limit--)
        {
        }

        for (int[,] table = {
                                { 1, 2 },
                                {
                                    3,
                                    names.Sum(item =>
                                              {
                                                  return item.Length;
                                              })
                                }
                            };
             limit > 0;
             limit--)
        {
        }

        for (var index = 0;
             index < limit;
             index = Math.Max(index + limit + 1, // the next one
                              limit))
        {
        }
    }

    void N(List<string> names, int[] values, string text, int limit)
    {
        for (var index = 0;
             index < limit
             && text != @"first
second"
             && index != 9;
             index++)
        {
        }

        for (var index = 0;
             names.Count(item =>
                         {
                             return item.Length > 3 && item != text;
                         }) > 0;
             index++)
        {
        }

        for (var index = 0;
             index < limit;
             index = values[index + 1 + names.Sum(item =>
                                                  {
                                                      return item.Length;
                                                  })])
        {
        }

        for (var pair = (limit
                         + names.Sum(item =>
                                     {
                                         return item.Length;
                                     })
                         + 1,
                         2);
             pair.Item1 > limit;
             limit++)
        {
        }

        while (limit > 0 && names.Any(item =>
                                      {
                                          return item.Length > limit;
                                      }) && text != null)
        {
        }
    }
}
```

Example — with the maximum line length 80; a plain string over two lines that ends the `&&` chain is its last token, so the chain stays on its line; an interpolated string ends in a token of its own on a later line, so the `&&` chain and the comparison are stacked:

```csharp
class C
{
    void M(string text, int limit, int size)
    {
        for (var index = 0; index < limit && text != @"first
second"; index++)
        {
        }

        for (var index = 0; index < limit && text != $@"first
{size}"; index++)
        {
        }
    }
}
```

```csharp
class C
{
    void M(string text, int limit, int size)
    {
        for (var index = 0;
             index < limit && text != @"first
second";
             index++)
        {
        }

        for (var index = 0;
             index < limit
             && text
                != $@"first
{size}";
             index++)
        {
        }
    }
}
```

Example — with the maximum line length 80; the wrap first breaks the pattern chain, which stands last on the line, and then the argument list, whose line break stands next to a comment; with that line break, the pattern chain fits on its line and is joined; the second header fits on one line, so nothing breaks next to its comment:

```csharp
class C
{
    void M(dynamic access, dynamic module)
    {
        for (var index = 0; access.Permits(module.DisplayName, /* the owner */ module.Owner) is 1000 or 2000 or 3; index++)
        {
        }

        for (var index = 0; index < 9 /* all */ && module.IsActive; index++)
        {
        }
    }
}
```

```csharp
class C
{
    void M(dynamic access, dynamic module)
    {
        for (var index = 0;
             access.Permits(module.DisplayName, /* the owner */
                            module.Owner) is 1000 or 2000 or 3;
             index++)
        {
        }

        for (var index = 0; index < 9 /* all */ && module.IsActive; index++)
        {
        }
    }
}
```

Example — with the maximum line length 80; the header in front fits on one line; every other one is too long or holds a lambda's block, and its empty parts get a line of their own:

```csharp
using System;

class C
{
    void M(dynamic text, dynamic module, dynamic access, int position)
    {
        for (; module.IsActive;)
        {
            module.Clear();
        }

        for (; position < module.EndPosition && access.Permits(module.DisplayName, position); position++)
        {
            module.Add(position);
        }

        for (var index = text.Start; index < module.EndPosition && access.Permits(module, index);)
        {
            module.Remove(index);
        }

        for (; position < module.EndPosition && access.Permits(module.DisplayName, position);)
        {
            module.Remove(position);
        }

        for (var line = access.Find(module.DisplayName, module.Id);; line = access.GetNext(line, 1))
        {
            module.Add(line);
        }
    }

    void N(dynamic module, dynamic access)
    {
        for (var line = access.Find(module.DisplayName, module.Owner.DisplayName, module.Id);;)
        {
            module.Add(line);
        }
    }

    void O(Func<Func<int>, int> create)
    {
        for (var index = create(() => { return 1; });;)
        {
        }
    }
}
```

```csharp
using System;

class C
{
    void M(dynamic text, dynamic module, dynamic access, int position)
    {
        for (; module.IsActive;)
        {
            module.Clear();
        }

        for (;
             position < module.EndPosition
             && access.Permits(module.DisplayName, position);
             position++)
        {
            module.Add(position);
        }

        for (var index = text.Start;
             index < module.EndPosition && access.Permits(module, index);
             )
        {
            module.Remove(index);
        }

        for (;
             position < module.EndPosition
             && access.Permits(module.DisplayName, position);
             )
        {
            module.Remove(position);
        }

        for (var line = access.Find(module.DisplayName, module.Id);
             ;
             line = access.GetNext(line, 1))
        {
            module.Add(line);
        }
    }

    void N(dynamic module, dynamic access)
    {
        for (var line = access.Find(module.DisplayName,
                                    module.Owner.DisplayName,
                                    module.Id);
             ;
             )
        {
            module.Add(line);
        }
    }

    void O(Func<Func<int>, int> create)
    {
        for (var index = create(() =>
                                {
                                    return 1;
                                });
             ;
             )
        {
        }
    }
}
```

Example — a query cannot stand on one line, so every part starts its own line; an authored line break inside a clause and a blank line between two clauses are removed, and the method chain behind the second query is stacked:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        for (var i = (from x in xs where x > 0 select x).Count(); i < 3; i++)
        {
        }

        for (var i = (from x in xs

                      where x > 0
                            && x < 9 select x).Skip(1).Count(); i < 3; i++)
        {
        }
    }
}
```

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        for (var i = (from x in xs
                      where x > 0
                      select x).Count();
             i < 3;
             i++)
        {
        }

        for (var i = (from x in xs
                      where x > 0 && x < 9
                      select x).Skip(1)
                               .Count();
             i < 3;
             i++)
        {
        }
    }
}
```


### FMT-BREAK-100 — A tuple is on one line or one element per line

A tuple expression, a tuple type, and the parenthesized names behind a `var` — in a deconstruction, a `foreach` statement, or a pattern — MUST stand on one line when it can, however long that line is, and MUST get one element per line when it cannot. From the opening through the closing parenthesis, every line break between two tokens MUST be removed, and the blank lines of its gap with it, and the formatter MUST NOT break a line there because of its length (FMT-BREAK-077), neither between two elements nor inside one, at any depth, apart from the code between braces the last bullet names. The join takes precedence over every requirement that keeps or completes a line break the author wrote inside an element, as in a `for` header (FMT-BREAK-099).

- **Wherever the tuple stands.** The tuple may be a value, an argument, an operand, or the target of a deconstruction, whether its elements are existing variables (`(first, second) = …`) or declare them (`(string first, string second) = …`). The names behind a `var` are those of `var (first, second) = …`, `foreach (var (first, second) in …)`, and `is var (first, second)`.
- **A tuple type, wherever it stands.** The type `(string First, string Second)` is joined as the type of a member, a parameter, a local, or a loop variable, as a return type, as a type argument, a base type, or a part of a constraint, in a cast, a `typeof`, a `default`, an object or array creation, or a using alias, and inside every other type, another tuple type included. A positional pattern (`is (1, 2)`) is no tuple; it is FMT-BREAK-022's and FMT-BREAK-093's.
- **A comment in a tuple type.** The line break of a gap that holds a comment, a directive, or disabled text stays (FMT-BREAK-001), as in `new List<(int A, // c⏎int B)>()`, and the type then gets one element per line, as the bullet on a tuple that cannot stand on one line states; `new List<(int A, /* c */ int B,⏎int D)>()`, whose comment stands in a gap without a line break, stands on one line. Where the tuple type is the type of a declaration or a parameter, or a part of one, the formatter refuses the input instead (FMT-UNSUP-004, FMT-UNSUP-024), as for `(int X, // c⏎int Y) A { get; set; }`.
- **A construct around the tuple.** It is a break point like any other, and it counts a line break the join removes as FMT-BREAK-063 states: an argument list, an array initializer, and a conditional expression are judged on the line the tuple becomes, and a collection expression gets one element per line.
- **A tuple that cannot stand on one line.** Every element behind the first MUST start a line of its own — under the first one in a tuple expression and in a tuple type (FMT-INDENT-012), and as a continuation line, one level deeper than the line its construct starts on, for the names behind a `var` (FMT-INDENT-034) — however the author wrote the tuple, when a line break is left between its parentheses after the joins: the line break of a gap that holds a comment, a directive, or disabled text, a line break of a construct that spans several lines also when it is written on one line, or one inside the text of a string or of a comment, as FMT-BREAK-099 names them. The other line breaks inside the elements are still removed, but in a tuple inside a `for` header, a construct that holds a line break which has to stay is stacked as FMT-BREAK-099 states. A construct around the tuple counts it as one that spans several lines (FMT-BREAK-013), and so does a tuple around it: with a line break left in `(int A, // c⏎int B)`, the elements of `((int A, // c⏎int B) X, int Y)` start lines of their own as well.
- **The other side of a deconstruction.** What stands behind the `=` of a deconstruction and is no tuple is laid out as on the right side of any other assignment: a wrap the author wrote there stays, and a break point on a line that is too long is broken. The same holds for the collection a `foreach` statement iterates.
- **Code between braces.** The code between the braces of a block, of an initializer FMT-BREAK-021 always lays out over several lines, or of a switch expression inside the tuple is laid out as anywhere else: a wrap the author wrote there stays, and a line that is too long is wrapped.

Why: The elements of a tuple are read as one value, and the names of a deconstruction as one target. The maintainer decided that a tuple and a deconstruction are not on several lines because of an authored wrap or their length, also when the line becomes too long, and that nothing inside a tuple is wrapped because of its length. The maintainer decided the same for a tuple type, wherever it stands and however long its line becomes: a type reads as one word of its declaration (FMT-BREAK-097), and tuples are not wrapped in general. A tuple that has to span lines is stacked like the arguments of a call, since a mix of one line and stacked is neither; the maintainer decided that a tuple type a comment keeps on several lines is stacked as a tuple value is. Code between braces has lines of its own, so a wrap there does not split the tuple, and what stands behind the `=` is no part of the names in front of it. No rule reports a wrapped tuple; the formatter may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

Example — with the maximum line length 80; the tuples of the first two statements and those of `entry` and `found` stay long, and every wrapped one is joined, the call inside `other` included:

```csharp
class Module
{
    public string Name { get; set; }

    public string Owner { get; set; }

    public string Repository { get; set; }

    public int Revision { get; set; }
}

class Access
{
    public (string, string, int) Load()
    {
        return default;
    }

    public (string, string, int) LoadLatestEntryOfTheModuleWithTheNumber(int number)
    {
        return default;
    }

    public string Find(string name, string owner, int number)
    {
        return name;
    }
}

class C
{
    string _repository;
    string _owner;
    int _revision;

    object M(Access access, Module module, object item)
    {
        (_repository, _owner, _revision) = access.LoadLatestEntryOfTheModuleWithTheNumber(1);
        (_repository, _owner, _revision) = (module.Repository, module.Owner, module.Revision);
        (_repository,
         _owner,
         _revision) = access.Load();

        (string repository,
         string owner,
         int revision) = access.Load();

        var (first,
             second,
             third) = access.Load();
        var entry = (module.Repository, module.Owner, module.Revision, module.Owner.Length);
        var found = (module.Owner, access.Find(module.Name, module.Owner, module.Revision), 1);
        var other = (module.Repository,
                     access.Find(module.Name,
                                 module.Owner,
                                 1));

        return item is var (name,
                            number);
    }
}
```

```csharp
class Module
{
    public string Name { get; set; }

    public string Owner { get; set; }

    public string Repository { get; set; }

    public int Revision { get; set; }
}

class Access
{
    public (string, string, int) Load()
    {
        return default;
    }

    public (string, string, int) LoadLatestEntryOfTheModuleWithTheNumber(int number)
    {
        return default;
    }

    public string Find(string name, string owner, int number)
    {
        return name;
    }
}

class C
{
    string _repository;
    string _owner;
    int _revision;

    object M(Access access, Module module, object item)
    {
        (_repository, _owner, _revision) = access.LoadLatestEntryOfTheModuleWithTheNumber(1);
        (_repository, _owner, _revision) = (module.Repository, module.Owner, module.Revision);
        (_repository, _owner, _revision) = access.Load();

        (string repository, string owner, int revision) = access.Load();

        var (first, second, third) = access.Load();
        var entry = (module.Repository, module.Owner, module.Revision, module.Owner.Length);
        var found = (module.Owner, access.Find(module.Name, module.Owner, module.Revision), 1);
        var other = (module.Repository, access.Find(module.Name, module.Owner, 1));

        return item is var (name, number);
    }
}
```

Example — constructs around a wrapped tuple, and the tuple type of a local:

```csharp
class C
{
    void M(int width, int height, bool isWide)
    {
        Register((width,
                  height), isWide);
        (int, int)[] sizes = { (width,
                                height), (height, width) };
        (int, int)[] list = [(width,
                              height), (height, width)];
        var size = isWide ? (width,
                             height) : (height, width);
        (int Width,
         int Height) box = (width, height);
    }

    void Register((int, int) size, bool isWide)
    {
    }
}
```

```csharp
class C
{
    void M(int width, int height, bool isWide)
    {
        Register((width, height), isWide);

        (int, int)[] sizes = { (width, height), (height, width) };
        (int, int)[] list = [
                                (width, height),
                                (height, width)
                            ];
        var size = isWide ? (width, height) : (height, width);
        (int Width, int Height) box = (width, height);
    }

    void Register((int, int) size, bool isWide)
    {
    }
}
```

Example — tuple types in the positions a type can take; the parameter list of `M` is judged on the line its first parameter becomes (FMT-BREAK-063), and the blank line in the type of `_first` goes with the join:

```csharp
using System;
using System.Collections.Generic;

using Pair = (int First,
              int Second);

class Base<T>
{
    protected T Value;
}

class C : Base<(int A,
                int B)>
{
    private (int X,

             int Y) _first;
    private (
        int X, int Y
        )[] _second;

    public (int X,
            int Y) A
    {
        get;
        set;
    }

    (int X,
     int Y) M((int A,
               int B) p, int q)
    {
        (int L,
         (int M,
          int N) K) t = default;
        var list = new List<(int A,
                             int B)>();
        var type = typeof((int,
                           int));

        foreach ((int A,
                  int B) item in list)
        {
        }

        return ((int A,
                 int B))p;
    }
}

delegate (int A,
          int B) Handler<T>()
    where T : Base<(int,
                    int)>;
```

```csharp
using System;
using System.Collections.Generic;

using Pair = (int First, int Second);

class Base<T>
{
    protected T Value;
}

class C : Base<(int A, int B)>
{
    private (int X, int Y) _first;
    private (int X, int Y)[] _second;

    public (int X, int Y) A { get; set; }

    (int X, int Y) M((int A, int B) p, int q)
    {
        (int L, (int M, int N) K) t = default;
        var list = new List<(int A, int B)>();
        var type = typeof((int, int));

        foreach ((int A, int B) item in list)
        {
        }

        return ((int A, int B))p;
    }
}

delegate (int A, int B) Handler<T>()
    where T : Base<(int, int)>;
```

Example — a comment keeps its line break in a tuple type inside an expression, which then gets one element per line, and so does the tuple type around it; the comment of `f` keeps no line break:

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var a = new List<(int A, // c
                          int B)>();
        var b = new List<(int A, // c
                          int B, int D)>();
        var d = new List<(int A, int B, // c
                          int D)>();
        var e = new List<((int A, // c
                           int B) X, int Y)>();
        var f = new List<(int A, /* c */ int B,
                          int D)>();
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var a = new List<(int A, // c
                          int B)>();
        var b = new List<(int A, // c
                          int B,
                          int D)>();
        var d = new List<(int A,
                          int B, // c
                          int D)>();
        var e = new List<((int A, // c
                           int B) X,
                          int Y)>();
        var f = new List<(int A, /* c */ int B, int D)>();
    }
}
```

Example — with the maximum line length 80; an initializer, a multi-line string, and a comment keep a line break in their tuple, which then gets one element per line; `area` can stand on one line, and the calls outside the braces of `other` stay on theirs:

```csharp
using System;

class Section
{
    public string Name { get; set; }

    public string Title { get; set; }
}

class C
{
    void M(dynamic access, dynamic module, int width, int height)
    {
        var entry = (new Section { Name = "configuration" }, width, height);
        var title = ("""
                     The title
                     """, width);
        var size = (width, // without the border
                    height, 1);
        var area = (width, Math.Max(width,
                                    height));
        var other = (new Section
                     {
                         Name = access.GetNameOf(module.Name, module.Owner, module.Id),
                         Title = access.GetTitleOf(module.Name,
                                                   module.Owner)
                     }, Math.Max(width,
                                 height));
    }
}
```

```csharp
using System;

class Section
{
    public string Name { get; set; }

    public string Title { get; set; }
}

class C
{
    void M(dynamic access, dynamic module, int width, int height)
    {
        var entry = (new Section
                     {
                         Name = "configuration"
                     },
                     width,
                     height);
        var title = ("""
                     The title
                     """,
                     width);
        var size = (width, // without the border
                    height,
                    1);
        var area = (width, Math.Max(width, height));
        var other = (new Section
                     {
                         Name = access.GetNameOf(module.Name,
                                                 module.Owner,
                                                 module.Id),
                         Title = access.GetTitleOf(module.Name,
                                                   module.Owner)
                     },
                     Math.Max(width, height));
    }
}
```

Example — a query cannot stand on one line, so its tuple gets one element per line; an authored line break inside a clause and a blank line between two clauses are removed:

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = (from x in xs where x > 0 select x, 1);
        var b = (from x in xs

                 where x > 0
                       && x < 9
                 select x, 1);
    }
}
```

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = (from x in xs
                 where x > 0
                 select x,
                 1);
        var b = (from x in xs
                 where x > 0 && x < 9
                 select x,
                 1);
    }
}
```

Example — with the maximum line length 80; the left side of a deconstruction stays on one line, and what stands on the right is laid out as in any other assignment:

```csharp
using System.Collections.Generic;

class Module
{
    public string Name { get; set; }

    public string Owner { get; set; }

    public int Number { get; set; }
}

class Access
{
    public (string, string) Find(string name, string owner, int number)
    {
        return default;
    }

    public List<(string, string)> FindAll(string name, string owner, int number)
    {
        return null;
    }
}

class C
{
    void M(Access access, Module module, Module parent, bool isParent)
    {
        string name;
        string owner;

        (name, owner) = access.Find(module.Name.Trim(), module.Owner.Trim(), module.Number);
        (name, owner) = isParent ? (parent.Name, parent.Owner) : (module.Name, module.Owner);
        (name, owner) = access.Find(module.Name,
                                    module.Owner,
                                    1);

        var (first, second) = access.Find(module.Name.Trim(), module.Owner, module.Number);

        foreach (var (key, value) in access.FindAll(module.Name, module.Owner, module.Number))
        {
            access.Find(name + owner, first + second + key + value, 1);
        }
    }
}
```

```csharp
using System.Collections.Generic;

class Module
{
    public string Name { get; set; }

    public string Owner { get; set; }

    public int Number { get; set; }
}

class Access
{
    public (string, string) Find(string name, string owner, int number)
    {
        return default;
    }

    public List<(string, string)> FindAll(string name, string owner, int number)
    {
        return null;
    }
}

class C
{
    void M(Access access, Module module, Module parent, bool isParent)
    {
        string name;
        string owner;

        (name, owner) = access.Find(module.Name.Trim(),
                                    module.Owner.Trim(),
                                    module.Number);
        (name, owner) = isParent
                            ? (parent.Name, parent.Owner)
                            : (module.Name, module.Owner);
        (name, owner) = access.Find(module.Name,
                                    module.Owner,
                                    1);

        var (first, second) = access.Find(module.Name.Trim(),
                                          module.Owner,
                                          module.Number);

        foreach (var (key, value) in access.FindAll(module.Name,
                                                    module.Owner,
                                                    module.Number))
        {
            access.Find(name + owner, first + second + key + value, 1);
        }
    }
}
```

### FMT-BREAK-102 — A function-pointer type and the brackets of an array type hold no line break

The formatter MUST remove the line breaks, and the blank lines with them, from each of these gaps, so that the token behind the gap stands on the line of the token in front of it:

- every gap of a function-pointer type from its `delegate` through the `<` of its parameter list: on either side of the `*`, behind `managed` or `unmanaged`, between the brackets of its calling conventions, and in front of the `<`;
- every gap between the `[` and the `]` of an array rank specifier that holds no size, such as `int[⏎]` and `int[,⏎]`.

The conditions, each with both sides:

- **Wherever the type stands.** The type of a field, a local, a parameter, or a member, a type argument, a cast, a `typeof`, a type test, and an array creation join alike.
- **Through the `<`.** The gaps behind the `<`, through the `>`, are those of the function-pointer type's parameter list, which FMT-BREAK-014 and FMT-BREAK-015 join.
- **No size.** The brackets of `new int[⏎3]` hold a size and are not this requirement's; a line break there stays, as the maintainer decided, except in a `for` header (FMT-BREAK-099) and in a tuple (FMT-BREAK-100), which are joined whatever stands in them. Each rank specifier of an array type is judged on its own: in `new int[3][⏎]`, the second one holds no size and is joined.
- **A comment in the gap.** The line break of a gap that holds a comment, a directive, or disabled text stays (FMT-BREAK-001), as in `typeof(int[ // c⏎])`, and the gaps in front of it and behind it are joined all the same. Where the type is the type of a declaration or a parameter, or a part of one, the formatter refuses the input instead (FMT-UNSUP-004, FMT-UNSUP-024), as for `int[ // c⏎] A { get; set; }`.
- **A comment in one of the two lists.** When a gap between the brackets of the calling conventions holds a comment, a directive, or disabled text, every line break between these brackets stays, and the formatter adds none there; the same holds for the line breaks between the elements of the parameter list, which FMT-BREAK-014 then does not join. The gaps of the type outside that list are joined all the same. In a `for` header (FMT-BREAK-099) and in a tuple (FMT-BREAK-100), only the line break of the comment's own gap stays.

The join writes the minimal separator (FMT-BREAK-031). This requirement is the owner of these gaps also inside a list element (FMT-BREAK-015), and a construct around the type counts a removed line break as FMT-BREAK-063 states: a type argument list and an argument list are judged on the line the type becomes, and a collection expression gets one element per line.

Why: A type reads as one word of its declaration (FMT-BREAK-097), and the formatter joins every other part of it: in front of a `?`, a `*`, a `<`, and a `[`, next to a `.`, and inside a type argument list and a tuple type. A line break left inside a function-pointer type or between the brackets of an array type was the one that kept a declaration's head on several lines, so the maintainer decided to join it wherever such a type stands. The size of an array creation is an expression with a layout of its own, not a part of the type's name, and the maintainer decided that its brackets stay as written. A comment in one of the two lists of a function-pointer type is a rare input, and only in a type inside an expression does the formatter not refuse it, so the list is left as written instead of getting a layout of its own (`sdd/policy.md`, *Code-fix coverage*).

Example:

```csharp
using System;

unsafe class C
{
    public int[
        ] A { get; set; }

    delegate*
        <int, void> B { get; set; }

    delegate* unmanaged[Cdecl,
                        SuppressGCTransition]<int, void> D { get; set; }

    Func<int[
         ],
         string> E { get; set; }

    void M(void* p)
    {
        int[,

            ] a = null;
        var b = new int[3][
            ];
        var d = (delegate
            * unmanaged
            [Cdecl]
            <int, void>)p;

        N(new int[
          ] { 1 }, 2);

        object[] e = [new int[
                          ] { 1 }, 2];
    }

    void N(int[] a, int b)
    {
    }
}
```

```csharp
using System;

unsafe class C
{
    public int[] A { get; set; }

    delegate*<int, void> B { get; set; }

    delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> D { get; set; }

    Func<int[], string> E { get; set; }

    void M(void* p)
    {
        int[,] a = null;
        var b = new int[3][];
        var d = (delegate* unmanaged[Cdecl]<int, void>)p;

        N(new int[] { 1 }, 2);

        object[] e = [
                         new int[] { 1 },
                         2
                     ];
    }

    void N(int[] a, int b)
    {
    }
}
```

Example — the other side: brackets that hold a size, and a line break behind a comment; the bare line break behind `unmanaged` is joined:

```csharp
unsafe class C
{
    void M(void* p)
    {
        var a = new int[
            3];
        var b = typeof(int[ // c
            ]);
        var d = (delegate* // c
            unmanaged
            <int, void>)p;
    }
}
```

```csharp
unsafe class C
{
    void M(void* p)
    {
        var a = new int[
            3];
        var b = typeof(int[ // c
            ]);
        var d = (delegate* // c
            unmanaged<int, void>)p;
    }
}
```

Example — a comment in the calling conventions or in the parameter list: the list stays as written, with one element per line or not, and the line breaks outside it are joined:

```csharp
unsafe class C
{
    void M(void* p)
    {
        var a = (delegate*
            unmanaged[Cdecl, // c
                      SuppressGCTransition,
                      MemberFunction]
            <int, void>)p;
        var b = (delegate* unmanaged[Cdecl, // c
                                     SuppressGCTransition, MemberFunction]<int, void>)p;
        var d = (delegate*
            <int, // c
             int,
             void>)p;
        var e = (delegate*<int, // c
                           int, void>)p;
        var f = (delegate*<int, // c
                           void>)p;
    }
}
```

```csharp
unsafe class C
{
    void M(void* p)
    {
        var a = (delegate* unmanaged[Cdecl, // c
                                     SuppressGCTransition,
                                     MemberFunction]<int, void>)p;
        var b = (delegate* unmanaged[Cdecl, // c
                                     SuppressGCTransition, MemberFunction]<int, void>)p;
        var d = (delegate*<int, // c
                           int,
                           void>)p;
        var e = (delegate*<int, // c
                           int, void>)p;
        var f = (delegate*<int, // c
                           void>)p;
    }
}
```
