# RH5124 and RH5125: analyzer rules for an opening parenthesis and a comma of an argument list that start a line

| | |
|---|---|
| Status | Draft |
| Date | 2027-01 |
| Affected requirements | the new specs RH5124 and RH5125; SHARED-DIAG-010 (one more exception); FMT-BREAK-107 (new, writes down existing behavior) |

## What

Two new layout rules, both warnings that are enabled by default and both with a code fix that supports Fix All:

- **RH5124 — Opening parenthesis of an argument list must not start a line** reports the opening parenthesis of an argument list or of an attribute argument list that stands on a line below the code in front of it. Its fix moves the parenthesis and lays out the list or, when the list is part of a member-access chain, the chain.
- **RH5125 — Comma must be on same line as previous argument** reports a comma of an argument list or of an attribute argument list that stands on a line below the argument in front of it. Its fix lays out the whole list.

Where a fix lays out a list, the code of each argument stays as written. An argument that would land left of its statement when moved as one piece is formatted instead (FMT-PIPE-035, *A part that cannot keep its lines*).

SHARED-DIAG-010 names RH5124 as an exception: the opening parenthesis of an attribute is reported also where a comment or a directive makes the formatter keep it on its line. FMT-BREAK-107 writes down what the formatter already does with the gap in front of that parenthesis, which no requirement stated.

## Why

The formatter already writes both layouts (FMT-BREAK-039, FMT-BREAK-107, FMT-BREAK-012), but no rule reported code that departs from them, so code that is not run through the formatter could keep it. RH5105 and RH5107 report the same mistakes in a parameter list only; an argument list is a different construct, so it gets rules of its own ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

## Visible output changes

Before this change, neither rule exists: none of the marked places below is reported by them. Each *after* of a fix is the result of one application per diagnostic. No formatter output changes.

### RH5124 — which parentheses are reported

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

[Obsolete
    {|RH5124:(|}"old")]
class C : B
{
    C()
        : base
            {|RH5124:(|}4)
    {
    }

    C(int a)
        : this
            {|RH5124:(|})
    {
    }

    void M(List<int> items, Func<int, int> f)
    {
        Foo
            {|RH5124:(|}4);
        var a = new List<int>

            {|RH5124:(|}4);
        List<int> b = new
            {|RH5124:(|}4);
        List<int> c = [with
            {|RH5124:(|}4)];
        var d = items.Where
            {|RH5124:(|}x => x > 0)
                     .ToList();
        var e = (f ?? f)
            {|RH5124:(|}1);
    }

    void Foo(int a)
    {
    }
}

class B(int a)
{
}

class D() : B
    {|RH5124:(|}4);
```

The list of the constructs is complete: the argument list of a call, of `new C(…)` and `new(…)`, of `: this(…)` and `: base(…)`, of the base type of a primary constructor, of `with(…)` in a collection expression, and of an attribute. The opening parenthesis of every other construct, such as a tuple, is not reported.

### RH5124 — a comment or a directive in front of the parenthesis

```csharp
using System;

class C
{
    void M()
    {
        Foo // four
            {|RH5124:(|}4);
        Foo
            /* four */ {|RH5124:(|}4);
        Foo /* fo
            ur */ {|RH5124:(|}4);
        Foo
#if X
            (1);
#else
            {|RH5124:(|}2);
#endif
        Foo /* four */ (4);
    }

    [Obsolete // old
        {|RH5124:(|}"old")]
    void Foo(int a)
    {
    }

    [Obsolete
#pragma warning disable CS0168
        {|RH5124:(|}"old")]
    void Bar()
    {
    }

    [Obsolete /* old */ ("old")]
    void Baz()
    {
    }
}
```

The marked parentheses are reported in a build that does not define `X`, and no fix is offered for any of them.

### RH5124 — what the fix writes to an argument list

Input:

```csharp
class C
{
    int N()
    {
        M
            {|RH5124:(|}1+2,
             3);
        M
            {|RH5124:(|}
            1, 2
            );
        M
            {|RH5124:(|});

        return M

            {|RH5124:(|}1)+2;
    }

    int M(params int[] values) => 0;
}
```

After:

```csharp
class C
{
    int N()
    {
        M(1+2,
          3);
        M(1, 2);
        M();

        return M(1)+2;
    }

    int M(params int[] values) => 0;
}
```

### RH5124 — what the fix writes to an argument that spans lines

Input:

```csharp
using System;

class C
{
    void M()
    {
        Run
            {|RH5124:(|}x =>
             {
                 int  y = x;
                 Console.WriteLine(y);
             });
        Run
                {|RH5124:(|}x =>
            {
                int  y = x;
                Console.WriteLine(y);
            });
    }

    void Run(Action<int> action)
    {
    }
}
```

After — the lambda of the second call would land left of `Run` when moved as one piece, so its code is formatted:

```csharp
using System;

class C
{
    void M()
    {
        Run(x =>
            {
                int  y = x;
                Console.WriteLine(y);
            });
        Run(x =>
            {
                int y = x;

                Console.WriteLine(y);
            });
    }

    void Run(Action<int> action)
    {
    }
}
```

### RH5124 — what the fix writes to a chain

Input:

```csharp
class C
{
    void M(C c)
    {
        c.Foo
            {|RH5124:(|}1, 2)
            .Foo(3+4, 5)
            .Foo(6, 7);
        Make
            {|RH5124:(|}4).Foo(1, 2)
            .Foo(3, 4);
        c.Make
            {|RH5124:(|}1+2);
    }

    C Make(int a) => this;

    C Foo(int a, int b) => this;
}
```

After — the arguments are formatted with the chain:

```csharp
class C
{
    void M(C c)
    {
        c.Foo(1, 2)
         .Foo(3 + 4, 5)
         .Foo(6, 7);
        Make(4).Foo(1, 2)
               .Foo(3, 4);
        c.Make(1 + 2);
    }

    C Make(int a) => this;

    C Foo(int a, int b) => this;
}
```

A list in a parenthesized root of a chain, or in an argument of one of its calls, is laid out alone, and the chain keeps its lines, as behind the RH5115 fix. Input:

```csharp
class C
{
    void M(C c)
    {
        (Make
            {|RH5124:(|}4)).Foo(1)
                 .Foo(2);
        c.Foo(Get
                  {|RH5124:(|}3)).Foo(1)
         .Foo(2);
    }

    C Make(int a) => this;

    int Get(int a) => a;

    C Foo(int a) => this;
}
```

After:

```csharp
class C
{
    void M(C c)
    {
        (Make(4)).Foo(1)
                 .Foo(2);
        c.Foo(Get(3)).Foo(1)
         .Foo(2);
    }

    C Make(int a) => this;

    int Get(int a) => a;

    C Foo(int a) => this;
}
```

### RH5124 — a comment in the list

Outside a chain, a comment or a directive between the arguments withholds the fix. Each of these is reported, before and after:

```csharp
class C
{
    void N()
    {
        M
            {|RH5124:(|}1, // one
             2);
        M
            {|RH5124:(|}1, /* two */ 2);
        M
            {|RH5124:(|}1,
#pragma warning disable CS0168
             2);
        M
            {|RH5124:(|}1, 2 // two
            );
    }

    void M(params int[] values)
    {
    }
}
```

One inside an argument does not, and neither does one between the arguments of a call in a chain. Input:

```csharp
using System;

class C
{
    void M(C c)
    {
        Run
            {|RH5124:(|}() =>
             {
                 // note
                 Console.WriteLine();
             });
        c.Foo
            {|RH5124:(|}1,
             // two
             2)
            .Foo(3, 4);
    }

    void Run(Action action)
    {
    }

    C Foo(int a, int b) => this;
}
```

After:

```csharp
using System;

class C
{
    void M(C c)
    {
        Run(() =>
            {
                // note
                Console.WriteLine();
            });
        c.Foo(1,

              // two
              2)
         .Foo(3, 4);
    }

    void Run(Action action)
    {
    }

    C Foo(int a, int b) => this;
}
```

### RH5125 — which commas are reported

```csharp
using System;
using System.Collections.Generic;

[AttributeUsage(AttributeTargets.All
                {|RH5125:,|} AllowMultiple = true)]
class C : Attribute
{
    C(int a, int b)
    {
    }

    C()
        : this(1
               {|RH5125:,|} 2)
    {
    }

    void M(Action<int, Action> run)
    {
        Foo(1
            {|RH5125:,|} 2
            {|RH5125:,|}3);
        run(1,
            () =>
            {
            });
        Bar(() =>
            {
            }
            {|RH5125:,|} 1);

        var a = new Version(1
                            {|RH5125:,|}
                            2);
        Version b = new(1
                        {|RH5125:,|} 2);
        Dictionary<string, int> c = [with(4
                                          {|RH5125:,|} null)];
    }

    void Foo(int a, int b, int c)
    {
    }

    void Bar(Action a, int b)
    {
    }
}

class B(int a, int b)
{
}

class D() : B(1
              {|RH5125:,|} 2);
```

The list of the constructs is complete: the argument lists in parentheses that RH5124 names, and that of an attribute. The commas of a tuple, an initializer, and an index are not reported by this rule.

### RH5125 — a comment or a directive in front of the comma

```csharp
using System;

[AttributeUsage(AttributeTargets.All // all
                {|RH5125:,|} AllowMultiple = true)]
class C : Attribute
{
    void M()
    {
        Foo(1 // one
            {|RH5125:,|} 2);
        Foo(1
            /* one */ {|RH5125:,|} 2);
        Foo(1 /* o
               ne */ {|RH5125:,|} 2);
        Foo(1
#if X
            , 3);
#else
            {|RH5125:,|} 2);
#endif
        Foo(1 /* one */, 2);
    }

    void Foo(int a, int b)
    {
    }
}
```

The marked commas are reported in a build that does not define `X`, and no fix is offered for any of them.

### RH5125 — what the fix writes

Input:

```csharp
class C
{
    void N()
    {
        M(1+2
            {|RH5125:,|} 3, 4);
        M(
            1
            {|RH5125:,|}2
            {|RH5125:,|}
                3
        );
        M
            (1
             {|RH5125:,|} 2);
    }

    void M(params int[] values)
    {
    }
}
```

After:

```csharp
class C
{
    void N()
    {
        M(1+2,
          3,
          4);
        M(1,
          2,
          3);
        M
            (1,
             2);
    }

    void M(params int[] values)
    {
    }
}
```

### RH5125 — what the fix writes to an argument that spans lines

Input:

```csharp
using System;

class C
{
    void M()
    {
        Do(x =>
           {
               int  y = x;
               Console.WriteLine(y);
           }
           {|RH5125:,|} 1);
        Run(1
            {|RH5125:,|} x =>
              {
                  int  y = x;
                  Console.WriteLine(y);
              });
        Run(1
            {|RH5125:,|} x =>
        {
            int  y = x;
            Console.WriteLine(y);
        });
    }

    void Do(Action<int> a, int b)
    {
    }

    void Run(int a, Action<int> b)
    {
    }
}
```

After:

```csharp
using System;

class C
{
    void M()
    {
        Do(x =>
           {
               int  y = x;
               Console.WriteLine(y);
           },
           1);
        Run(1,
            x =>
            {
                int  y = x;
                Console.WriteLine(y);
            });
        Run(1,
            x =>
            {
                int y = x;

                Console.WriteLine(y);
            });
    }

    void Do(Action<int> a, int b)
    {
    }

    void Run(int a, Action<int> b)
    {
    }
}
```

The code of an argument moves with its first token, so a lambda whose brace was not aligned under its first token keeps that offset, as behind the RH5118 fix. Input:

```csharp
using System;

class C
{
    void M()
    {
        Run(1
            {|RH5125:,|} x =>
            {
                int  y = x;
                Console.WriteLine(y);
            });
    }

    void Run(int a, Action<int> b)
    {
    }
}
```

After:

```csharp
using System;

class C
{
    void M()
    {
        Run(1,
            x =>
          {
              int  y = x;
              Console.WriteLine(y);
          });
    }

    void Run(int a, Action<int> b)
    {
    }
}
```

### RH5125 — a comment in the list

A comment or a directive between the arguments withholds the fix. Each of these is reported, before and after:

```csharp
class C
{
    void N()
    {
        M(1
          {|RH5125:,|} /* two */ 2, 3);
        M(1
          {|RH5125:,|} 2, // two
          3);
        M(1
          {|RH5125:,|} 2
#pragma warning disable CS0168
          {|RH5125:,|} 3);
        M(1
          {|RH5125:,|} 2 // two
          );
        M
            // note
            (1
             {|RH5125:,|} 2);
    }

    void M(params int[] values)
    {
    }
}
```

One inside an argument does not. Input:

```csharp
using System;

class C
{
    void M()
    {
        Run(() =>
            {
                // note
                int  a = 1;
#if DEBUG
                Console.Write(a);
#endif
                Console.WriteLine(a); // done
            }
            {|RH5125:,|} 1);
    }

    void Run(Action action, int a)
    {
    }
}
```

After:

```csharp
using System;

class C
{
    void M()
    {
        Run(() =>
            {
                // note
                int  a = 1;
#if DEBUG
                Console.Write(a);
#endif
                Console.WriteLine(a); // done
            },
            1);
    }

    void Run(Action action, int a)
    {
    }
}
```

### RH5124 and RH5125 — a file with a syntax error

Neither rule reports anything while the file holds a syntax error, wherever the error is:

```csharp
class C
{
    int _broken = ;

    void M()
    {
        Foo
            (1
             , 2);
    }

    void Foo(int a, int b)
    {
    }
}
```

Once the error is corrected, both are reported:

```csharp
class C
{
    int _broken = 0;

    void M()
    {
        Foo
            {|RH5124:(|}1
             {|RH5125:,|} 2);
    }

    void Foo(int a, int b)
    {
    }
}
```

### Texts

| Text | Before | After |
|---|---|---|
| RH5124 title and message | none | `Opening parenthesis of an argument list must not start a line` |
| RH5124 code fix | none | `Move opening parenthesis` |
| RH5125 title and message | none | `Comma must be on same line as previous argument` |
| RH5125 code fix | none | `Move comma` |

Both rules get a rule page and a row in the package's rule table.

## Decisions

### RH5124 covers every argument list, an attribute's included

The maintainer decided that RH5124 reports the opening parenthesis of every argument list and of an attribute's, in a chain as elsewhere: the formatter joins all of them, the mistake and the correction are the same, and RH5118 covers the same constructs for the closing parenthesis.

### A comment or a directive in front of the token does not silence the rules

The maintainer decided that the parenthesis and the comma are reported without a fix when a comment or a directive stands in front of them. For the parenthesis this covers the attribute as well, although the formatter keeps the parenthesis on its line there: to a user it is the same mistake, and RH5111 is the precedent for a rule that reports a gap the formatter keeps because of a comment.

### The RH5124 fix lays out the list, and in a chain the chain

The maintainer decided that one application gives the final layout, as for RH5105, RH5115, and RH5118: outside a chain, the list is laid out and the code inside each argument stays as written; a chain is laid out and formatted as the RH5115 fix does.

### RH5125 covers argument lists in parentheses and attributes only

The maintainer decided it: this is the scope RH5118 has, a tuple and an initializer are different constructs, and RH5307 already reports a wrapped index.

### A comment between the arguments withholds a fix that lays out the list

The maintainer decided that a comment or a directive between the arguments withholds the fix and that one inside an argument does not matter, as for RH5118: a comment in the body of a lambda is common code and stays with its argument.

### Neither rule reports in a file with a syntax error

The maintainer decided it, as for RH5105, RH5115, and RH5118: the error can make the parser end a list at the wrong token.

### Two rules, one change

Each rule names one mistake, so a project can turn one of them off alone; they share their cause and most decisions, so one change doc covers both.

### Overlapping diagnostics stay

A list with a misplaced comma whose arguments also share a line is reported by RH5125 and RH5102, as RH5107 and RH5109 do for parameters. Either fix corrects both.

## Alternatives considered

- **Widen RH5105 and RH5107 to argument lists** — rejected: an argument list is a different construct from the one these rules name (P11), and a project could not turn one of them off alone.
- **Leave the attribute out** — rejected: the same mistake would be reported for a call and not for an attribute.
- **Stay silent in front of a comment, for the attribute alone or for every construct** — rejected: the diagnostic is what tells the user to move the comment.
- **Move only the parenthesis** — rejected: the arguments and the links of a chain would keep columns that RH5203 and RH5201 then report.
- **Report the commas of a tuple as well** — rejected: a tuple is a different construct.
- **Withhold the fix for a comment anywhere in the list, as RH5101 and RH5102 do** — rejected: a lambda with a comment in its body is common code.
- **Report in a file with a syntax error without a fix, as RH5107 does** — rejected: the list may end at the wrong token.
