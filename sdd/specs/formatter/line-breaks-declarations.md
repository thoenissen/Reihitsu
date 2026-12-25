# Formatter — Line breaks: declarations

| | |
|---|---|
| ID prefix | FMT-BREAK |
| Status | Active |
| Code owners | `GenericConstraintLineBreakRewriter`, `DeclarationBraceLineBreakRewriter`, `MemberLineStartRewriter`, `PrimaryConstructorBaseListRewriter` |
| Uses | FMT-BLANK-012, FMT-DOC-001, FMT-INDENT-012, FMT-INDENT-016, FMT-INDENT-017, FMT-INDENT-032, FMT-INDENT-034, FMT-PIPE-001, FMT-PIPE-030, FMT-UNSUP-009, FMT-UNSUP-017, FMT-USING-003, FMT-USING-013, SHARED-BLANK-008 |

This spec covers the line breaks of declarations: one member per line, one enum member per line, the line starts of extern alias directives, using directives, and file attribute lists, constructor initializers, the base list behind a primary constructor, and generic constraints. It is an area spec of `LineBreakPhase`: the requirements every area relies on and the non-goals of the phase are in [line-breaks.md](line-breaks.md).

## Non-goals

- The non-goals of [line-breaks.md](line-breaks.md), which hold for every area spec of the phase.
- Blank lines between enum members — FMT-BLANK. The line break FMT-BREAK-065 inserts between two members writes no blank line; the blank line above a documentation comment moved in front of a member is FMT-BLANK-012's.

## Requirements

### FMT-BREAK-007 — One member per line

Every member of a compilation unit, a namespace, a file-scoped namespace, a type body — the body of a union declaration included —, or the body of an extension block MUST start its own line. A comment that trailed the previous member MUST stay on that member's line.

Why: As with statements, a member that shares a line with another is easily overlooked when reading or reviewing a type.

Example:

```csharp
class C
{
    int _a; /* c */ int _b;
    void M()
    {
    } void N()
    {
    }
}
```

```csharp
class C
{
    int _a; /* c */
    int _b;

    void M()
    {
    }

    void N()
    {
    }
}
```

Example — the members of a union declaration:

```csharp
union U(int, string)
{
    public int X => 1; public int Y => 2;
}
```

```csharp
union U(int, string)
{
    public int X => 1;

    public int Y => 2;
}
```

### FMT-BREAK-010 — The constructor initializer starts its own line

A constructor initializer (`: base(…)` or `: this(…)`) that shares the line of the parameter list MUST start its own line with its colon. This holds whether or not a line break follows the colon; a line break behind the colon is FMT-BREAK-055's.

Why: The initializer is a call that runs before the body; on its own line it is visibly separate from the parameters it receives.

Example:

```csharp
class C
{
    C(int a)
        : base(a)
    {
    }

    C() : this(1)
    {
    }
}
```

```csharp
class C
{
    C(int a)
        : base(a)
    {
    }

    C()
        : this(1)
    {
    }
}
```

### FMT-BREAK-087 — The base list behind a primary constructor's multi-line parameter list starts its own line

When a class, struct, or record has a primary constructor — a record's positional parameter list included — whose parameter list spans several lines, the `:` of its base list MUST start its own line, indented as a constructor initializer's is (FMT-INDENT-017). The parameter list spans several lines when its `)` stands on a later line of the text than its `(`, judged as this phase leaves the list: a line break that a join of this phase removes does not count, and any other does, whoever wrote it — the author, or the wrap by width (FMT-BREAK-077) — and whatever it stands in, a multi-line literal and the text of a comment included. What the base list holds does not matter: a base class, interfaces, or both.

- **The base types.** The first base type stands on the colon's line (FMT-BREAK-042). Base types the author wrote on one line stay together on it, and a line break the author wrote in front of a later base type stays (FMT-INDENT-016), unless one of the base list's lines is longer than the maximum line length and the wrap by width breaks the list (FMT-BREAK-096).
- **A parameter list on one line.** The base list MUST stand on the line of the `)` (FMT-BREAK-041).
- **A type without a primary constructor.** This requirement does not apply: its base list stands on the line of the code in front of it (FMT-BREAK-041).

A line break that already separates the `:` from the `)` stays, with its blank lines (FMT-BREAK-030). Where the gap holds none, the phase inserts one. A comment, a directive, or disabled text in the gap is refused (FMT-UNSUP-017).

Why: Behind a parameter list over several lines, the base list stands at the end of the last parameter's line, where it reads like a part of that parameter. A constructor's initializer has its own line for the same reason (FMT-BREAK-010), and a base type's arguments are passed in the same way. The maintainer decided the layout for primary constructors only: without a parameter list, the base list follows the type's name directly.

Example — a parameter list the author wrapped, one the phase completes to one parameter per line, a colon at the end of the line with wrapped base types, and a record with a constraint clause; a parameter list on one line and a type without a primary constructor keep the base list on their line:

```csharp
interface IOrderRepository;

interface ILogger;

class Service(IOrderRepository orders, ILogger logger)
{
    object _orders = orders;
    object _logger = logger;
}

interface IOrderService;

interface IOrderCache;

class OrderService(IOrderRepository orders,
                   ILogger logger) : Service(orders, logger), IOrderService;

class OrderCache(IOrderRepository orders, ILogger logger,
                 int size) : IOrderCache
{
    object[] _values = [orders, logger, size];
}

class CachedOrderService(IOrderRepository orders,
                         ILogger logger) :
    Service(orders, logger),
    IOrderService,
    IOrderCache;

record OrderKey<T>(T Order,
                   int Revision) : IOrderCache where T : class;

class LoggedService(ILogger logger)
    : Service(null, logger);

class PlainCache
    : IOrderCache, IOrderService;
```

```csharp
interface IOrderRepository;

interface ILogger;

class Service(IOrderRepository orders, ILogger logger)
{
    object _orders = orders;
    object _logger = logger;
}

interface IOrderService;

interface IOrderCache;

class OrderService(IOrderRepository orders,
                   ILogger logger)
    : Service(orders, logger), IOrderService;

class OrderCache(IOrderRepository orders,
                 ILogger logger,
                 int size)
    : IOrderCache
{
    object[] _values = [orders, logger, size];
}

class CachedOrderService(IOrderRepository orders,
                         ILogger logger)
    : Service(orders, logger),
      IOrderService,
      IOrderCache;

record OrderKey<T>(T Order,
                   int Revision)
    : IOrderCache
    where T : class;

class LoggedService(ILogger logger) : Service(null, logger);

class PlainCache : IOrderCache, IOrderService;
```

### FMT-BREAK-023 — Each generic constraint starts its own line

Every `where` clause of a type — a union declaration included —, extension block, method, local function, or delegate MUST start its own line, also on a member without a body and on a type declared with a semicolon.

Why: Constraints are part of the signature but not of its name or parameters; on their own lines they stay readable when there are several. RH5110 reports a `where` on the line of the token in front of it for a class, a struct, an interface, a record class, a union, an extension block, a method, a delegate, and a local function; it also reports one that starts a line in another column than one level deeper than the declaration, which is the indentation phase's to correct, not this requirement's. It does not report the clauses of a record struct, nor those of a declaration that stands directly behind comment text or behind its own label on its line; the formatter starts a line for each of them nonetheless, as it may do more than the rule ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

Example:

```csharp
class C<T> where T : class, new()
{
    void M<U, V>() where U : class where V : struct
    {
    }
}

interface I
{
    void M<T>() where T : class;
}
```

```csharp
class C<T>
    where T : class, new()
{
    void M<U, V>()
        where U : class
        where V : struct
    {
    }
}

interface I
{
    void M<T>()
        where T : class;
}
```

Example — the clauses of a union declaration:

```csharp
union U<T>(T, string)where T : class;

union V<T, S>(T, S) where T : class where S : struct
{
    public int X => 1;
}
```

```csharp
union U<T>(T, string)
    where T : class;

union V<T, S>(T, S)
    where T : class
    where S : struct
{
    public int X => 1;
}
```

Example — the clauses of an extension block, with its braces placed as FMT-BREAK-002 states:

```csharp
static class E
{
    extension<T>(T value)where T : class { public T Get => value; }

    extension<T, U>((T, U) pair) where T : class where U : struct
    {
        public T First => pair.Item1;
    }
}
```

```csharp
static class E
{
    extension<T>(T value)
        where T : class
    {
        public T Get => value;
    }

    extension<T, U>((T, U) pair)
        where T : class
        where U : struct
    {
        public T First => pair.Item1;
    }
}
```

### FMT-BREAK-037 — The constraints of a clause are on one line or one constraint per line

This requirement applies to every `where` clause, whichever declaration owns it — a type, a method, a local function, a delegate, or an extension block.

In this requirement, a line break is one that SHARED-BLANK-008 counts: an end-of-line trivia, or the line break that ends a single-line comment, a `///` comment, or a directive. A line break inside the text of a multi-line comment (`/* … */`) is not one: two tokens that only such a comment puts on different lines of the text are not separated by a line break, for the joins, for whether the clause is wrapped, and for whether the type parameter, a constraint, or the colon starts a line. A comma behind such a comment on a later line of the text is refused (FMT-UNSUP-009).

The phase MUST first join the line breaks inside a clause that structure nothing: the line breaks between the clause's `where` keyword and its type parameter MUST be removed, and the blank lines with them, so that the type parameter stands on the `where` keyword's line, a line break between the clause's type parameter and its colon MUST be joined, so that the colon stands on the type parameter's line, and a line break between two tokens of one constraint MUST be joined — in `new()`, `class?`, or `allows ref struct`. The gaps of a type argument list, from its `<` to its `>`, are not this requirement's: FMT-BREAK-014 and FMT-BREAK-015 join them; nor are the gaps next to the `.` or `::` of a qualified or alias-qualified name, which FMT-BREAK-052 joins wherever the name stands, nor the gap in front of the `<` of a type argument list or of the `?` of a nullable type, which FMT-BREAK-076 joins. A line break that those requirements, and the requirements of a type argument's own construct, keep — for example one behind a comment inside a tuple type argument (`IEquatable<(int, // c⏎ string)>`) — stays, and the constraint then spans two lines.

The clause MUST then be judged as these joins and the other joins of this phase inside it, such as those of FMT-BREAK-014, FMT-BREAK-052, and FMT-BREAK-076, leave it (FMT-BREAK-063). It is wrapped when a line break separates its colon from its first constraint, when a line break separates its colon from its type parameter because a comment, a directive, or disabled text keeps the join from happening, or when a line break separates two tokens of its constraints, from the first token of the first constraint to the last token of the last one — in front of or behind a comma between two constraints, or inside one constraint where the joins leave it. A line break between the `where` keyword and the type parameter that a comment, a directive, or disabled text keeps does not wrap the clause: the type parameter then starts a continuation line (FMT-INDENT-034), and the clause behind it is judged by the conditions above, as if it stood on the `where` keyword's line. A wrapped clause MUST become one constraint per line: its first constraint MUST move onto the line of the colon, every later constraint MUST start a line — a line break MUST separate it from the token in front of it — that no other constraint of the clause shares, and every comma between two constraints MUST stand at the end of the line of the constraint in front of it. Where a multi-line comment stands behind a comma, the later constraint behind the comment's closing line does not start a line, and the line break goes behind the comment, which stays behind the comma (FMT-BREAK-001). In a clause that is not wrapped, this requirement changes nothing beyond the joins of the first step, also where multi-line comments put its colon or its constraints on different lines of the text.

A join MUST NOT cross a comment, a directive, or disabled text (FMT-BREAK-001). Where one stands in a gap, the line break stays: a type parameter kept off the `where` keyword's line starts its own line, a colon kept off the type parameter's line starts its own line and wraps the clause, a first constraint kept off the colon's line starts its own line, and a line break inside a constraint that one keeps wraps the clause. A comment, a directive, or disabled text between a constraint and a comma on a later line is a shape the formatter refuses (FMT-UNSUP-009), so no comma is kept off the previous line. The phase keeps the blank lines of every gap it does not join (FMT-BREAK-030).

Why: A partly wrapped clause hides constraints at the end of a line, as a partly wrapped list hides elements (FMT-BREAK-012). With the first constraint on the colon's line and the commas at the end of the line, as in a parameter list (FMT-BREAK-011), the later constraints have a constraint to align under (FMT-INDENT-032). A wrap between the `where` keyword and the type parameter, between the type parameter and the colon, or inside one constraint, splits one part of the clause over two lines without structuring anything — behind the keyword it leaves `where` alone at the end of a line, as a line break behind a base list's colon leaves the colon (FMT-BREAK-042) — as FMT-BREAK-015 reasons for wraps inside a list element, and the clause is judged after those joins as a list is. A constraint that a comment or a directive keeps over several lines breaks the clause's one-line shape as a multi-line element breaks a list's (FMT-BREAK-013). A colon that one keeps on its own line already takes the clause off the line of its `where` keyword, so its constraints follow the one-per-line layout of every other wrapped clause instead of a shape of their own. A type parameter that one keeps below `where` takes the colon and the constraints along to its own line, so no constraint is hidden at the end of a line and the clause keeps the shape it has on the keyword's line. Whether a clause is wrapped, and whether a part of it starts a line, is decided on the same line-start facts as every other list (SHARED-BLANK-008): a line break inside a multi-line comment is part of the comment's text and does not wrap a parameter list either (FMT-BREAK-012; `void N(int a, /* x⏎ y */ int b, int c)` stays on one line), and in a wrapped list a parameter behind such a comment's closing line gets a line of its own behind the comment, as a constraint does here. RH5110 reports only the position of the `where` keyword, so this layout is a formatter-only decision.

Example — a clause wrapped between constraints, behind its colon, or in front of a comma becomes one constraint per line; a clause on one line stays:

```csharp
using System;

class C
{
    void M<T>()
        where T : class, IComparable<T>,
            IEquatable<T>, new()
    {
    }

    void N<T>()
        where T :
            IDisposable
    {
    }

    void O<T>()
        where T :
            class,
            new()
    {
    }

    void P<T>()
        where T : class
            , new()
    {
    }

    void Q<T>()
        where T : class, new()
    {
    }
}
```

```csharp
using System;

class C
{
    void M<T>()
        where T : class,
                  IComparable<T>,
                  IEquatable<T>,
                  new()
    {
    }

    void N<T>()
        where T : IDisposable
    {
    }

    void O<T>()
        where T : class,
                  new()
    {
    }

    void P<T>()
        where T : class,
                  new()
    {
    }

    void Q<T>()
        where T : class, new()
    {
    }
}
```

Example — the colon joins the type parameter's line, and a wrap inside a constraint that nothing holds is joined before the clause is judged — the one inside `System.IDisposable` by FMT-BREAK-052 —, so these clauses end on one line:

```csharp
using System.Collections.Generic;

class C
{
    void M<T>()
        where T
            : class, new()
    {
    }

    void N<T>()
        where T : class, IDictionary<int,
            string>, new()
    {
    }

    void O<T>()
        where T : class, System.
            IDisposable, new()
    {
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    void M<T>()
        where T : class, new()
    {
    }

    void N<T>()
        where T : class, IDictionary<int, string>, new()
    {
    }

    void O<T>()
        where T : class, System.IDisposable, new()
    {
    }
}
```

Example — a constraint that a comment keeps over two lines wraps its clause; the constraint's inner line follows the constraint:

```csharp
using System.Collections.Generic;

class C
{
    void M<T>()
        where T : class, IDictionary<int, // c
            string>, new()
    {
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    void M<T>()
        where T : class,
                  IDictionary<int, // c
                              string>,
                  new()
    {
    }
}
```

Example — a colon that a comment keeps on its own line wraps its clause, also when its constraints are written on one line; a clause whose colon is joined is judged as usual:

```csharp
class C
{
    void M<T>()
        where T // c
            : class, new()
    {
    }

    void N<T>()
        where T
            : class, new()
    {
    }
}
```

```csharp
class C
{
    void M<T>()
        where T // c
            : class,
              new()
    {
    }

    void N<T>()
        where T : class, new()
    {
    }
}
```

Example — comments and directives block a join but not a split: a comment behind the type parameter keeps the colon on the next line, a comment or a directive behind the colon keeps the first constraint on the next line, and a comment behind a comma stays behind it:

```csharp
using System;

class C
{
    void M<T>()
        where T // c
            : class,
            new()
    {
    }

    void N<T>()
        where T : // c
            class,
            new()
    {
    }

    void O<T>()
        where T :
#if !X
            class,
#endif
            new()
    {
    }

    void R<T>()
        where T : class, /* c */ new(),
            IDisposable
    {
    }
}
```

```csharp
using System;

class C
{
    void M<T>()
        where T // c
            : class,
              new()
    {
    }

    void N<T>()
        where T : // c
                  class,
                  new()
    {
    }

    void O<T>()
        where T :
#if !X
                  class,
#endif
                  new()
    {
    }

    void R<T>()
        where T : class, /* c */
                  new(),
                  IDisposable
    {
    }
}
```

Example — a line break inside a multi-line comment wraps nothing: the comment's closing line does not put the colon (`M`), the first constraint (`N`), or a later constraint (`P`) on a line of its own, so these clauses stay as written. In `S`, the line break in front of `IDisposable` wraps the clause; `new()` behind the comment's closing line does not start a line, so a line break goes behind the comment, which stays behind its comma:

```csharp
using System;

class C
{
    void M<T>()
        where T /* a
            b */ : class, new()
    {
    }

    void N<T>()
        where T : /* a
            b */ class, new()
    {
    }

    void P<T>()
        where T : class, /* a
            b */ new(), IDisposable
    {
    }

    void S<T>()
        where T : class, /* a
            b */ new(),
            IDisposable
    {
    }
}
```

```csharp
using System;

class C
{
    void M<T>()
        where T /* a
            b */ : class, new()
    {
    }

    void N<T>()
        where T : /* a
            b */ class, new()
    {
    }

    void P<T>()
        where T : class, /* a
            b */ new(), IDisposable
    {
    }

    void S<T>()
        where T : class, /* a
            b */
                  new(),
                  IDisposable
    {
    }
}
```

Example — a type parameter wrapped below `where` joins the keyword's line, also across a blank line and in the clause of a type or a delegate; a clause wrapped between its constraints is then laid out as every other wrapped clause:

```csharp
class C
{
    void M<T>()
        where
            T : class, new()
    {
    }

    void N<T>()
        where

        T : class,
            new()
    {
    }
}

class D<T> where
    T : class
{
    int _a;
}

delegate void E<T>()
    where
    T : struct;
```

```csharp
class C
{
    void M<T>()
        where T : class, new()
    {
    }

    void N<T>()
        where T : class,
                  new()
    {
    }
}

class D<T>
    where T : class
{
    int _a;
}

delegate void E<T>()
    where T : struct;
```

Example — a comment behind `where` keeps the type parameter on its own line, at the continuation indent, and does not wrap the clause; a line break inside a multi-line comment is no line break, so the type parameter behind the comment's closing line stays there:

```csharp
class C
{
    void M<T>()
        where // c
            T : class, new()
    {
    }

    void N<T>()
        where /* a
            b */ T : class, new()
    {
    }
}
```

is left unchanged.

### FMT-BREAK-055 — A constructor initializer wrapped behind its colon joins the colon's line

The formatter MUST remove the line breaks, and the blank lines with them, between the `:` of a constructor initializer and its `this` or `base` keyword, so that the keyword stands on the colon's line. This holds whether the colon ended the parameter list's line, which FMT-BREAK-010 then moves to a line of its own, or already stood on a line of its own. The gap in front of the colon is not this requirement's: the colon starts its own line by FMT-BREAK-010, and a line break that already separates it from the parameter list stays, with a comment behind the parameter list or without. The gap between the keyword and its argument list is FMT-BREAK-039's.

A comment, a directive, or disabled text in the gap behind the colon blocks the join (FMT-BREAK-001): the keyword then keeps its own line, a continuation line (FMT-INDENT-034).

In this requirement, a line break is one that SHARED-BLANK-008 counts: an end-of-line trivia, or the line break that ends a single-line comment, a `///` comment, or a directive. A line break inside the text of a multi-line comment (`/* … */`) is not one: a keyword that only such a comment puts on a later line of the text than the colon stands on the colon's line, so nothing is joined and the comment and the keyword stay as written. In `C(int a) : /* x⏎ y */ base(a)` the colon starts its own line (FMT-BREAK-010), and `base` stays behind the comment's closing line.

Why: A line break behind the colon leaves the colon with nothing behind it, and the `this` or `base` below it reads as a new line of the declaration rather than as the call the colon introduces. The line break structures nothing, as the one behind a base list's colon (FMT-BREAK-042) and the one behind a constraint clause's colon (FMT-BREAK-037), which are joined in the same way. A comment behind the colon cannot be crossed (FMT-BREAK-001); it is rare, so the keyword it keeps below the colon takes the continuation indent rather than a column of its own. No analyzer rule reports the wrap; the join is a formatter-only decision.

Example — a colon that ends the parameter list's line, a colon on its own line, and a blank line behind the colon:

```csharp
class C
{
    C(string s) :
        this(1)
    {
    }

    C(int a)
        :
        base()
    {
    }

    C(long a) :

        this(1)
    {
    }
}
```

```csharp
class C
{
    C(string s)
        : this(1)
    {
    }

    C(int a)
        : base()
    {
    }

    C(long a)
        : this(1)
    {
    }
}
```

Example — the join moves the initializer's argument list with it; its later arguments align under the first (FMT-INDENT-012):

```csharp
class B
{
    protected B(int a, int b)
    {
    }
}

class C : B
{
    C(int a) :
        base(a,
             2)
    {
    }
}
```

```csharp
class B
{
    protected B(int a, int b)
    {
    }
}

class C : B
{
    C(int a)
        : base(a,
               2)
    {
    }
}
```

Example — a comment behind the colon keeps the keyword on its own line, at the continuation indent; a comment in front of the colon is not in the gap, and the colon below it keeps its line:

```csharp
class B
{
    protected B(int a, int b)
    {
    }
}

class C : B
{
    C(int a) : // c
        base(a, 2)
    {
    }

    C(string s) // d
        : base(1, 2)
    {
    }
}
```

```csharp
class B
{
    protected B(int a, int b)
    {
    }
}

class C : B
{
    C(int a)
        : // c
            base(a, 2)
    {
    }

    C(string s) // d
        : base(1, 2)
    {
    }
}
```

### FMT-BREAK-064 — Every extern alias, using directive, and file attribute list starts its own line

An extern alias directive, a using directive, or an attribute list of the compilation unit (`assembly:` or `module:`) MUST start its own line when it shares a line with the token in front of it, in a compilation unit, a namespace, and a file-scoped namespace. That token is the `;` that ends an extern alias directive, a using directive, or a file-scoped namespace's head, or the `]` of a file attribute list. A comment behind that token stays on its line, and the line break comes after the comment (FMT-BREAK-001). An element that already starts its line is not changed. The gap between two using directives is FMT-USING-003's, and the element behind a namespace's opening brace starts its line under FMT-BREAK-002.

These are all the elements of a header: a compilation unit holds its extern alias directives, its using directives, its attribute lists, and then its members; a namespace and a file-scoped namespace hold the same without attribute lists. The members start their lines under FMT-BREAK-007.

This requirement belongs to this phase, not to the using phase. The RH7201–RH7207 code fixes run the using phase alone (FMT-PIPE-030), so their output keeps the gap in front of the block and the gap behind it as written, for the reasons FMT-USING-003 states. The one line break they write in front of the block is FMT-USING-013's, in front of a comment that leads the directive taking the first position, with the blank line that requirement keeps above the comment.

Why: Every other element of a header already starts its own line — a member, a using directive behind another, and the attribute list behind an attribute list — so the header reads as a list with one element per line. The code fixes that organize a using block change only the block they fix, so the decision is made where the whole document's line breaks are made.

Example:

```csharp
extern alias X;extern alias Y;using System;[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

```csharp
extern alias X;
extern alias Y;
using System;

[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

Example — the output above is left unchanged, because each element already starts its line.

Example — a comment behind the directive stays on the directive's line:

```csharp
using System; /* c */[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

```csharp
using System; /* c */

[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

Example — the using directive behind a file-scoped namespace's head:

```csharp
namespace N;using System;
class C
{
    int x;
}
```

```csharp
namespace N;

using System;

class C
{
    int x;
}
```

Example — the using directive behind an extern alias in a namespace:

```csharp
namespace N
{
    extern alias X;using System;
    class C
    {
        int x;
    }
}
```

```csharp
namespace N
{
    extern alias X;
    using System;

    class C
    {
        int x;
    }
}
```

Example — the attribute list behind the directive that the using phase makes the block's last:

```csharp
using System.Text;using System;[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

```csharp
using System;
using System.Text;

[assembly: CLSCompliant(true)]
class C
{
    int x;
}
```

### FMT-BREAK-065 — Every enum member starts its own line

Every member of an enum MUST start its own line: the gap between the first token of each enum member and the token in front of it MUST hold a line break outside the text of a comment, counted as SHARED-BLANK-008 counts line breaks. The first token of a member is the `[` of its first attribute list, or its name when it has none. The token in front of it is the comma behind the member in front of it, and for the first member the enum's opening brace, whose gap FMT-BREAK-002 already breaks. This holds however short the members are, also when the member in front ends on a later line than it starts, such as a value wrapped at a binary operator: the next member starts the line behind the one on which that member ends.

The comma behind a member that stands on the line on which the member ends MUST stay there, and the line break goes behind the comma and behind every comment that trails the comma on its line (FMT-BREAK-001): `A, /* c */ B` becomes `A, /* c */⏎B`. A comment in front of the comma on the member's line stays in front of it: `A /* c */, B` becomes `A /* c */,⏎B`. A line break inside the text of a multi-line comment does not count. A multi-line comment that starts on the line of the comma in front of the member trails that comma, so the gap holds no line break outside comment text, and the member behind its `*/` gets a line break behind that comment: `A, /* x⏎y */ B` becomes `A, /* x⏎y */⏎B`. A multi-line comment that starts its own line stands behind the line break that ends the comma's line, so the member behind its `*/` already starts behind a line break and keeps its line: `A,⏎/* x⏎y */ B` stays as written. A comma that starts a line between two members is moved behind the member in front of it by FMT-BREAK-038.

A member whose gap already holds such a line break keeps its line, also behind a single-line or multi-line comment that starts the line in front of it (`/* c */ B`, `/* x⏎y */ B`). The line breaks inside a member are not this requirement's: an attribute list's own line is FMT-BREAK-027's, and the value behind `=` is FMT-BREAK-016's. The line break this requirement inserts writes no blank line, and the blank lines between members stay as written (FMT-BREAK-030). A blank line another phase writes between members is not this requirement's: a documentation comment written behind the comma in front of a member is a documentation comment written behind code, which the documentation-comment phase moves onto a new line before this phase runs (FMT-PIPE-001, FMT-DOC-001), and the blank line above it is FMT-BLANK-012's. The member behind that comment on its line then already starts behind a line break and keeps its line. The text of an inactive conditional branch is disabled text, not members, and stays as written; only the members of the code the input is parsed into are laid out.

Why: The braces of an enum already start their own lines (FMT-BREAK-002), and the other lists laid out between braces on lines of their own — the members of a type (FMT-BREAK-007) and the arms of a switch expression (FMT-BREAK-060) — get one element per line. A member behind another one is hidden at the end of a line, and adding, removing, or documenting one member rewrites a line that holds others. The formatter decides the gap itself instead of keeping what the author wrote, so code written without line breaks, such as `enum E{A,B,C}`, is formatted completely ([*Formatter completeness*](../../policy.md#formatter-completeness)). No rule reports enum members that share a line; the formatter may do more than the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

Example — members on one line, and members that share a line in an enum nested in a type, where the blank line the author wrote stays:

```csharp
enum E{A,B,C}

class C
{
    enum F { A, B,

        C }
}
```

```csharp
enum E
{
    A,
    B,
    C
}

class C
{
    enum F
    {
        A,
        B,

        C
    }
}
```

Example — members with values and attribute lists, comments behind and in front of a comma, and a member behind a value wrapped at a binary operator (FMT-BREAK-017); the attribute list of `B` and `B` itself start their own lines (FMT-BREAK-027):

```csharp
using System;

enum E
{
    A = 1, [Obsolete] B = 2, /* c */ C = 4, // d
    D = A
        | B, F /* e */, G
}
```

```csharp
using System;

enum E
{
    A = 1,
    [Obsolete]
    B = 2, /* c */
    C = 4, // d
    D = A
        | B,
    F /* e */,
    G
}
```

Example — a line break inside a multi-line comment does not count, so `B`, behind a comment that starts on the line of the comma in front of it, starts a new line behind the comment; on the other side, `C` and `D` already start their lines behind the line break in front of `/* c */` and of the multi-line `/* u`, and keep them:

```csharp
enum E
{
    A, /* x
    y */ B,
    /* c */ C,
    /* u
    v */ D
}
```

```csharp
enum E
{
    A, /* x
    y */
    B,
    /* c */ C,
    /* u
    v */ D
}
```

Example — the other side: the documentation comment behind the comma is moved onto a line of its own with a blank line above it (FMT-DOC-001, FMT-BLANK-012), and `B` behind it keeps its line:

```csharp
enum E
{
    A, /** d */ B
}
```

```csharp
enum E
{
    A,

    /** d */ B
}
```

Example — the other side: the members in the inactive branch are disabled text and stay on their line, shown as parsed in a build that does not define `X`; the members of the code start their own lines:

```csharp
enum E
{
    A, B,
#if X
    C, D,
#endif
    F
}
```

```csharp
enum E
{
    A,
    B,
#if X
    C, D,
#endif
    F
}
```
