# RH5124 and RH5125: analyzer rules for an opening parenthesis and a comma of an argument list that start a line; a comment in front of an attribute's parenthesis is unsupported

| | |
|---|---|
| Status | Accepted |
| Date | 2027-01 |
| Affected requirements | the new specs RH5124 and RH5125; FMT-UNSUP-014 (also the argument list of an attribute); FMT-BREAK-107 (new, writes down an existing join); FMT-SPACE-043 (its example of a comment in the gap); RH5107-003 and FMT-BREAK-015 (clarified, no output change) |

## What

Two new layout rules, both warnings that are enabled by default and both with a code fix that supports Fix All:

- **RH5124 — Opening parenthesis of an argument list must not start a line** reports the opening parenthesis of an argument list or of an attribute argument list that stands on a line below the code in front of it. Its fix moves the parenthesis and lays out the list or, when the list is part of a member-access chain or belongs to the object creation such a chain starts with, the chain.
- **RH5125 — Comma must be on same line as previous argument** reports a comma of an argument list or of an attribute argument list that stands on a line below the argument in front of it. Its fix lays out the whole list.

Where a fix lays out a list, the code of each argument stays as written. An argument that would land left of its statement when moved as one piece is formatted instead (FMT-PIPE-035, *A part that cannot keep its lines*).

The formatter refuses an input that holds a comment, a directive, or disabled text in front of the opening parenthesis of an attribute's argument list, as it refuses one in front of the argument list of a call (FMT-UNSUP-014). FMT-BREAK-107 writes down that the formatter joins that parenthesis onto the line of the attribute's name, which no requirement stated.

RH5107-003 said that the fix never puts a parameter list in parentheses on one line. For a lambda in the header of a `for` statement or in a tuple it does, as FMT-BREAK-099 and FMT-BREAK-100 demand; the requirement now says so. No output changes.

## Why

The formatter already writes both layouts (FMT-BREAK-039, FMT-BREAK-107, FMT-BREAK-012), but no rule reported code that departs from them, so code that is not run through the formatter could keep it. RH5105 and RH5107 report the same mistakes in a parameter list only; an argument list is a different construct, so it gets rules of its own ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

A comment in front of an attribute's parenthesis made the formatter keep the parenthesis on its own line, while the same comment in front of a call's parenthesis refuses the file. RH5124 would have reported the kept layout without offering a fix, and the formatter would have gone on writing it. The comment is rare there, so the shape is declared unsupported, and calls and attributes behave alike.

## Visible output changes

Before this change, neither rule exists: none of the marked places below is reported by them. Each *after* of a fix is the result of one application per diagnostic. The formatter's output changes for one shape only, which it now refuses (*`reihitsu-format` — a comment or a directive in front of an attribute's parenthesis*, below).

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
        Foo
            /* fo
            ur */ {|RH5124:(|}4);
        Foo /* fo
            ur */ (4);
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

The marked parentheses are reported in a build that does not define `X`, and no fix is offered for any of them. The parenthesis behind the comment that starts on the line of `Foo` is not reported: it belongs to the line on which the comment starts.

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

In the header of a `for` statement and in a tuple, the formatter joins every line break, so the list stands on one line there, and in every other place, such as an index, it keeps its line break. Input:

```csharp
class C
{
    void M(int[] xs)
    {
        for (var i = F
                 {|RH5124:(|}1,
                  2); i < 3; i++)
        {
        }

        var t = (F
                     {|RH5124:(|}1,
                      2), 3);
        var u = xs[F
                       {|RH5124:(|}1,
                        2)];
    }

    int F(int a, int b) => a;
}
```

After:

```csharp
class C
{
    void M(int[] xs)
    {
        for (var i = F(1, 2); i < 3; i++)
        {
        }

        var t = (F(1, 2), 3);
        var u = xs[F(1,
                     2)];
    }

    int F(int a, int b) => a;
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

The chain behind an object creation is laid out and formatted like the one behind a call, the initializer included. Input:

```csharp
class B
{
    public int X { get; set; }

    public B(int a)
    {
    }

    public B Add(int a)
    {
        return this;
    }

    public void M()
    {
        var x = new B
            {|RH5124:(|}1+2).Add(3+4)
                 .Add(5);
        var y = new B
            {|RH5124:(|}1+2) { X = 1+2 }.Add(3+4)
                 .Add(5);
    }
}
```

After:

```csharp
class B
{
    public int X { get; set; }

    public B(int a)
    {
    }

    public B Add(int a)
    {
        return this;
    }

    public void M()
    {
        var x = new B(1 + 2).Add(3 + 4)
                            .Add(5);
        var y = new B(1 + 2)
                {
                    X = 1 + 2
                }.Add(3 + 4)
                 .Add(5);
    }
}
```

A list in a parenthesized root of a chain, in an argument of one of its calls, or in an argument of the object creation it starts with is laid out alone, and the chain keeps its lines, as behind the RH5115 fix. Input:

```csharp
class C
{
    void M(C c)
    {
        (Make
            {|RH5124:(|}1+2)).Foo(3+4)
                 .Foo(2);
        c.Foo(Get
                  {|RH5124:(|}3)).Foo(1)
         .Foo(2);
        new D(Get
                  {|RH5124:(|}3)).Foo(1)
              .Foo(2);
    }

    C Make(int a) => this;

    int Get(int a) => a;

    C Foo(int a) => this;
}

class D(int a) : C
{
}
```

After:

```csharp
class C
{
    void M(C c)
    {
        (Make(1+2)).Foo(3+4)
                 .Foo(2);
        c.Foo(Get(3)).Foo(1)
         .Foo(2);
        new D(Get(3)).Foo(1)
              .Foo(2);
    }

    C Make(int a) => this;

    int Get(int a) => a;

    C Foo(int a) => this;
}

class D(int a) : C
{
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
        Foo(1
            /* o
            ne */ {|RH5125:,|} 2);
        Foo(1 /* o
            ne */ , 2);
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

The marked commas are reported in a build that does not define `X`, and no fix is offered for any of them. The comma behind the comment that starts on the line of its argument is not reported.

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

In the header of a `for` statement and in a tuple, the list stands on one line, as behind the RH5118 fix; in an index, it gets one argument per line. Input:

```csharp
class C
{
    void M(int[] xs)
    {
        for (var i = F(1
                       {|RH5125:,|} 2); i < 3; i++)
        {
        }

        var t = (F(1
                   {|RH5125:,|} 2), 3);
        var u = xs[F(1
                     {|RH5125:,|} 2)];
    }

    int F(int a, int b) => a;
}
```

After:

```csharp
class C
{
    void M(int[] xs)
    {
        for (var i = F(1, 2); i < 3; i++)
        {
        }

        var t = (F(1, 2), 3);
        var u = xs[F(1,
                     2)];
    }

    int F(int a, int b) => a;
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

One behind the name does not, because the fix leaves that line alone. Input:

```csharp
class C
{
    void N()
    {
        M // note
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
        M // note
            (1,
             2);
    }

    void M(params int[] values)
    {
    }
}
```

One inside an argument does not either. Input:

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

### `reihitsu-format` — a comment or a directive in front of an attribute's parenthesis

Input, `C.cs`:

```csharp
using System;

class C
{
    [Obsolete // old
        ("old")]
    int Foo() => 1;

    [Obsolete /* old */ ("old")]
    void Bar()
    {
    }
}
```

Before, the file is formatted, and the parenthesis of the first attribute stays on its own line:

```csharp
using System;

class C
{
    [Obsolete // old
     ("old")]
    int Foo()
    {
        return 1;
    }

    [Obsolete /* old */("old")]
    void Bar()
    {
    }
}
```

After, the file is unchanged, and the CLI reports it:

```text
error: C.cs(5,15): unsupported syntax: a comment or directive in front of an argument list, an element access, or a null-forgiving operator. The file was left unchanged.
```

The same holds for a comment on one line with the name and the parenthesis, as in front of `Bar`, for every kind of comment, for a preprocessor directive, and for disabled text, whatever the attribute stands on. A comment inside the parentheses, such as `[Obsolete(/* old */ "old")]`, and one elsewhere in the attribute list do not refuse the file by this shape.

Some of these files were refused before, with another reason:

| In front of the parenthesis | Reason before | Reason after |
|---|---|---|
| a comment that spans lines, with the parenthesis behind its `*/` | `code behind the closing line of a comment that spans several lines` | `a comment or directive in front of an argument list, an element access, or a null-forgiving operator` |
| `#region` or `#endregion`, on a member | `a region directive inside a member` | `a comment or directive in front of an argument list, an element access, or a null-forgiving operator` |
| a comment, on a field | `a comment between a variable declaration's own tokens` | unchanged |
| a directive, on a field with several declarators | `a directive inside a field declaration with several declarators` | unchanged |

### Code fixes that are no longer offered

A code fix that formats its result is withheld when the code it formats holds such an attribute; the diagnostic stays. This holds for every such fix; those checked are RH3202, RH3203, and RH3208 on a member or a local function with the attribute, and RH5201 on a chain with the attribute on a lambda inside it. RH7101 on a field and RH5506 on the attribute list offered no fix on such code before either.

Input:

```csharp
using System;

class C
{
    [Obsolete // old
        ("old")]
    int {|RH3202:Foo|}() => 1;
}
```

Before:

```csharp
using System;

class C
{
    [Obsolete // old
        ("old")]
    int Foo()
    {
        return 1;
    }
}
```

After: reported, no fix offered.

### Texts

| Text | Before | After |
|---|---|---|
| RH5124 title and message | none | `Opening parenthesis of an argument list must not start a line` |
| RH5124 code fix | none | `Move opening parenthesis` |
| RH5125 title and message | none | `Comma must be on same line as previous argument` |
| RH5125 code fix | none | `Move comma` |

Both rules get a rule page and a row in the package's rule table.

## Special cases

The declaration adds the argument list of an attribute to the shape of FMT-UNSUP-014.

### Deleted

- The join's exception for a comment: without the declaration, FMT-BREAK-107 has to state that a comment, a directive, or disabled text in front of an attribute's parenthesis keeps the line break and leaves the parenthesis at the start of its line. With it, the join has no exception.
- The exception of RH5124 from SHARED-DIAG-010: without the declaration, the rule reports a layout that the formatter deliberately keeps, for an attribute only, and both specs have to say so. With it, the formatter keeps no such layout.
- FMT-UNSUP-014's exclusion of the attribute's parenthesis from its shape, and the attribute in its example of comments that do not refuse the input.
- FMT-SPACE-043's treatment of a comment in front of an attribute's parenthesis, `[Obsolete /* c */("x")]`, with its example.

No production code served this gap alone, so no code is deleted.

### Checked and kept

- `ListElementInteriorJoinRewriter.CanJoin` and its refusal to join across a comment or a directive: they serve every other wrap inside a list element (FMT-BREAK-015).
- `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` and FMT-BREAK-001: other joins whose gaps the precheck does not refuse use them.
- The attribute's branch of `ArgumentAlignmentContributor`: it aligns the arguments to the parenthesis, which a comment in front of it does not concern.
- FMT-INDENT-034's continuation indent: it places every other line that a comment keeps.
- FMT-SPACE-043's rule for a comment in the gap: it still decides the gap in front of a calling-convention list in a cast, `delegate* unmanaged /* c */[Cdecl]<int, void>`.
- The guard that keeps an attribute list with a comment between its brackets whole: it serves every position of a comment in the list.
- FMT-UNSUP-004, FMT-UNSUP-010, FMT-UNSUP-023, and FMT-UNSUP-026: each covers many other places, and the first two keep their reason where they refuse the same comment or directive.
- The conditions RH5118-004 and RH5125-005 put on a comment in front of the opening parenthesis: their fixes format the argument list alone, which does not hold the token in front of the gap, so the formatter does not refuse what they format.
- RH5124-006, which withholds the fix for a comment in front of the parenthesis: a fix that lays out the list alone formats an input that does not hold the whole gap either.

## Decisions

### RH5124 covers every argument list, an attribute's included

The maintainer decided that RH5124 reports the opening parenthesis of every argument list and of an attribute's, in a chain as elsewhere: the formatter joins all of them, the mistake and the correction are the same, and RH5118 covers the same constructs for the closing parenthesis.

### A comment or a directive in front of the token does not silence the rules

The maintainer decided that the parenthesis and the comma are reported without a fix when a comment or a directive stands in front of them. For the parenthesis this covers the attribute as well: to a user it is the same mistake.

### The RH5124 fix lays out the list, and in a chain the chain

The maintainer decided that one application gives the final layout, as for RH5105, RH5115, and RH5118: outside a chain, the list is laid out and the code inside each argument stays as written; a chain is laid out and formatted as the RH5115 fix does.

### The chain behind an object creation is laid out with it

The maintainer decided that the fix lays out and formats the chain behind `new B⏎(1)` as it does the one behind `Make⏎(1)`, the initializer included: one application gives the final layout. A list in a parenthesized root, or nested deeper in the root, is laid out alone, which is the boundary the RH5115 fix has.

### A comment or a directive in front of an attribute's parenthesis is unsupported

The maintainer decided that the formatter refuses it, with the reason it gives for a call: calls and attributes then behave alike, and a comment there is rare. RH5124 still reports such a parenthesis when it starts a line, without a fix.

### A comment that spans lines belongs to the line it starts on

A parenthesis or a comma directly behind a comment that spans lines is reported only when the comment starts on a later line than the code in front of it. SHARED-COMMENT-012 demands it, and RH5305 judges a comma of a collection expression the same way.

### RH5125 covers argument lists in parentheses and attributes only

The maintainer decided it: this is the scope RH5118 has, a tuple and an initializer are different constructs, and RH5307 already reports a wrapped index.

### A comment between the arguments withholds a fix that lays out the list

The maintainer decided that a comment or a directive between the arguments withholds the fix and that one inside an argument does not matter, as for RH5118: a comment in the body of a lambda is common code and stays with its argument.

### Neither rule reports in a file with a syntax error

The maintainer decided it, as for RH5105, RH5115, and RH5118: the error can make the parser end a list at the wrong token.

### The titles, messages, and code-fix titles

The maintainer accepted the texts of both rules as *Texts* lists them, shown together with the question which parentheses and which commas the rules report.

### Two rules, one change

Each rule names one mistake, so a project can turn one of them off alone; they share their cause and most decisions, so one change doc covers both.

### Overlapping diagnostics stay

A list with a misplaced comma whose arguments also share a line is reported by RH5125 and RH5102, as RH5107 and RH5109 do for parameters. Either fix corrects both.

## Alternatives considered

- **Widen RH5105 and RH5107 to argument lists** — rejected: an argument list is a different construct from the one these rules name (P11), and a project could not turn one of them off alone.
- **Leave the attribute out** — rejected: the same mistake would be reported for a call and not for an attribute.
- **Stay silent in front of a comment, for the attribute alone or for every construct** — rejected: the diagnostic is what tells the user to move the comment.
- **Report every parenthesis and comma behind a comment that spans lines** — rejected: where the comment starts on the line of the code in front of it, the token does not start a line (SHARED-COMMENT-012).
- **Let the formatter keep the line break behind a comment in front of an attribute's parenthesis** — rejected: the formatter would keep a layout that RH5124 reports, and a call and an attribute would behave differently.
- **Lay out only the argument list of an object creation in front of a chain** — rejected: RH5201 then reports the chain behind it, which needs a second fix.
- **Move only the parenthesis** — rejected: the arguments and the links of a chain would keep columns that RH5203 and RH5201 then report.
- **Report the commas of a tuple as well** — rejected: a tuple is a different construct.
- **Withhold the fix for a comment anywhere in the list, as RH5101 and RH5102 do** — rejected: a lambda with a comment in its body is common code.
- **Report in a file with a syntax error without a fix, as RH5107 does** — rejected: the list may end at the wrong token.
