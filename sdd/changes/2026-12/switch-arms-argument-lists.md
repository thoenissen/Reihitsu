# One switch-expression arm per line, and argument lists that end like parameter lists

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-059 (new), FMT-BREAK-060 (new), FMT-BREAK-008, FMT-BREAK-012, FMT-BREAK-014, FMT-BREAK-022, FMT-BREAK-038, FMT-BLANK-019, FMT-PIPE-014, RH5101-003, RH5102-001, RH5102-003, RH5206-003 |

## What

The line-break phase gains two layouts that the line-breaks spec listed as non-goals until now.

- **The closing parenthesis of an argument list joins the last argument** (FMT-BREAK-059). When a line break separates the `)` of a parenthesized argument list or of an attribute argument list from the token in front of it, the `)` joins that token's line: behind the last argument, or behind the `(` of an empty list. This covers every parenthesized argument list — invocations, object creations and implicit object creations, constructor initializers, primary-constructor base types, and the `with(…)` element of a collection expression — and attribute argument lists. It also covers a last argument that spans several lines, such as a block lambda, an object initializer, or a multi-line raw string literal: the `)` joins the line on which that argument ends. Blank lines in the gap go with the join. A comment, a directive, or disabled text in the gap keeps the line break, as every join of the phase is kept apart by one (FMT-BREAK-001). The line break the join removes counts for the construct around the argument list as the line break in front of an argument list already does (FMT-BREAK-039): an argument list, an attribute argument list, a bracketed argument list, or a conditional expression around it is judged as the line it becomes, at every depth (FMT-BREAK-012, FMT-BREAK-014, FMT-BREAK-018), and a collection expression around it still counts it and gets one element per line (FMT-BREAK-022).
- **Every switch-expression arm starts its own line** (FMT-BREAK-060). The comma behind an arm and a trailing comma behind the last arm stay at the end of the arm's line. An arm behind a multi-line arm value, such as a nested switch expression or an anonymous method, starts the line behind that value's closing brace. A comma that starts a line between two arms moves behind the arm in front of it, as it already does in initializers, collection expressions, patterns, and base lists (FMT-BREAK-038). Inside an interpolation that cannot hold a line break before C# 11, nothing changes (FMT-BREAK-044).

The analyzers report what they reported before. RH5102 does not report a `)` on its own line, and RH5206 does not report arms that share a line. The code fixes that format an argument list or a switch expression through the formatter now produce the new layout: RH5101, RH5102, and RH5206, and every other fix whose formatted node holds such an argument list or switch expression.

## Why

thoenissen/Reihitsu#956 asks for both layouts, citing the agent-written record of decisions Q4 and Q6 on thoenissen/Reihitsu#918. The maintainer confirmed them for this run, together with the answers to the sibling constructs (see *Decisions*).

A parameter list keeps its `)` on the line of the last parameter (FMT-BREAK-011), and since FMT-BREAK-012 the commas of an argument list follow the parameter list too. Only the `)` of an argument list was left behind, so an argument list and a parameter list ended differently. The braces of a switch expression already start lines of their own (FMT-BREAK-008), and every other construct laid out between braces on lines of their own gets one element per line (FMT-BREAK-021, FMT-BREAK-022); the arms were the exception.

## Visible output changes

Every *before* below is the output of `main` at e9aab57, produced with `scripts/format.sh` for the formatter and `scripts/apply-fix.sh` for the code fixes. Every *after* is derived from the requirements and is not built yet. Each *after* compiles and is left unchanged by today's formatter, run twice.

### Formatter — the closing parenthesis of an argument list joins the last argument

Input:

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

Before:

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

After:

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

### Formatter — a blank line in front of the parenthesis goes with the join; a comment or a directive keeps it

Input:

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

Before:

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

After — only the third call changes:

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

### Formatter — attribute argument lists

Input:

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

Before:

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

After:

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

### Formatter — a primary-constructor base type, and a parenthesis behind a multi-line last argument

Input:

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

Before:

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

After:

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

### Formatter — an argument that spanned lines only through a nested closing parenthesis

Input:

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
        Foo($"{Bar(1
            )}", 2);
        Baz([Bar(1
            )], 2);
    }

    void Foo(params object[] values)
    {
    }

    void Baz(int[] a, int b)
    {
    }
}
```

Before:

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
                ),
            2);
        Foo($"{Bar(1
                   )}",
            2);
        Baz([
                Bar(1
                    )
            ],
            2);
    }

    void Foo(params object[] values)
    {
    }

    void Baz(int[] a, int b)
    {
    }
}
```

After — the outer list is judged with the nested parenthesis joined, also inside an interpolation hole, so it stays on one line; a collection expression in between still counts the line break and keeps one element per line:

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
        Foo($"{Bar(1)}", 2);
        Baz([
                Bar(1)
            ],
            2);
    }

    void Foo(params object[] values)
    {
    }

    void Baz(int[] a, int b)
    {
    }
}
```

### Formatter — one switch-expression arm per line

Input:

```csharp
using System;

class C
{
    int M(int a, int v)
    {
        var s = a switch { 1 => 2, _ => 3 };
        var t = a switch { 1 when v > 0 => 2, _ => 3, };
        var u = a switch { 1 => a switch { 2 => 3, _ => 4 }, _ => 5 };

        return s + t + u;
    }

    object N(int v)
    {
        return P(v switch { 1 => delegate { return 1; }, _ => null });
    }

    object P(Func<int> f)
    {
        return f;
    }
}
```

Before:

```csharp
using System;

class C
{
    int M(int a, int v)
    {
        var s = a switch
                {
                    1 => 2, _ => 3
                };
        var t = a switch
                {
                    1 when v > 0 => 2, _ => 3,
                };
        var u = a switch
                {
                    1 => a switch
                         {
                             2 => 3, _ => 4
                         }, _ => 5
                };

        return s + t + u;
    }

    object N(int v)
    {
        return P(v switch
                 {
                     1 => delegate
                          {
                              return 1;
                          }, _ => null
                 });
    }

    object P(Func<int> f)
    {
        return f;
    }
}
```

After:

```csharp
using System;

class C
{
    int M(int a, int v)
    {
        var s = a switch
                {
                    1 => 2,
                    _ => 3
                };
        var t = a switch
                {
                    1 when v > 0 => 2,
                    _ => 3,
                };
        var u = a switch
                {
                    1 => a switch
                         {
                             2 => 3,
                             _ => 4
                         },
                    _ => 5
                };

        return s + t + u;
    }

    object N(int v)
    {
        return P(v switch
                 {
                     1 => delegate
                          {
                              return 1;
                          },
                     _ => null
                 });
    }

    object P(Func<int> f)
    {
        return f;
    }
}
```

### Formatter — comments between switch-expression arms

Input:

```csharp
class C
{
    int M(int x)
    {
        var s = x switch
        {
            1 => 2, /* c */ 2 => 3,
            3 => 4 /* d */, _ => 5, // e
        };

        return s;
    }
}
```

Before:

```csharp
class C
{
    int M(int x)
    {
        var s = x switch
                {
                    1 => 2, /* c */ 2 => 3,
                    3 => 4 /* d */, _ => 5, // e
                };

        return s;
    }
}
```

After:

```csharp
class C
{
    int M(int x)
    {
        var s = x switch
                {
                    1 => 2, /* c */
                    2 => 3,
                    3 => 4 /* d */,
                    _ => 5, // e
                };

        return s;
    }
}
```

### Formatter — a comma that starts a line between switch-expression arms

Input:

```csharp
class C
{
    int M(int x)
    {
        var s = x switch
        {
            1 => 2
            , 2 => 3
            , /* c */ _ => 4
        };

        return s;
    }
}
```

Before — the commas fall to the statement's column:

```csharp
class C
{
    int M(int x)
    {
        var s = x switch
                {
                    1 => 2
            , 2 => 3
            , /* c */ _ => 4
                };

        return s;
    }
}
```

After:

```csharp
class C
{
    int M(int x)
    {
        var s = x switch
                {
                    1 => 2,
                    2 => 3, /* c */
                    _ => 4
                };

        return s;
    }
}
```

### Code fix — RH5101

Input:

```csharp
class C
{
    void N()
    {
        M(
            1, 2
            );
    }

    void M(params int[] values)
    {
    }
}
```

Fix result before:

```csharp
class C
{
    void N()
    {
        M(1, 2
          );
    }

    void M(params int[] values)
    {
    }
}
```

Fix result after:

```csharp
class C
{
    void N()
    {
        M(1, 2);
    }

    void M(params int[] values)
    {
    }
}
```

### Code fix — RH5102

Input:

```csharp
class C
{
    void N()
    {
        M(1, 2,
          3
          );
    }

    void M(params int[] values)
    {
    }
}
```

Fix result before:

```csharp
class C
{
    void N()
    {
        M(1,
          2,
          3
          );
    }

    void M(params int[] values)
    {
    }
}
```

Fix result after:

```csharp
class C
{
    void N()
    {
        M(1,
          2,
          3);
    }

    void M(params int[] values)
    {
    }
}
```

### Code fix — RH5206

Input:

```csharp
class C
{
    string M(int status)
    {
        var a = status switch { 0 => "Idle", _ => "Other" };

        return a;
    }
}
```

Fix result before:

```csharp
class C
{
    string M(int status)
    {
        var a = status switch
                {
                    0 => "Idle", _ => "Other"
                };

        return a;
    }
}
```

Fix result after:

```csharp
class C
{
    string M(int status)
    {
        var a = status switch
                {
                    0 => "Idle",
                    _ => "Other"
                };

        return a;
    }
}
```

Every other code fix that formats a node holding an argument list with its `)` on its own line, or a switch expression whose arms share a line, changes the same way. No diagnostic changes.

### Rule page — RH5206, *How to fix it*

Before:

> Align the opening brace, closing brace, and each arm that starts its own line under the start of the governing expression. Arms that share a line with a previous arm are not required to align — the rule never asks you to split arms apart. The code fix applies this layout automatically.

After:

> Align the opening brace, closing brace, and each arm that starts its own line under the start of the governing expression. Arms that share a line with a previous arm are not required to align — the rule never asks you to split arms apart. The code fix applies this layout automatically, and it also puts each arm on a line of its own.

No other rule page changes.

## Decisions

### The closing parenthesis of an argument list joins the last argument

The maintainer answered option A: the `)` joins the end of the last argument, or the `(` of an empty list, for calls, object creations, and constructor initializers alike, also behind a multi-line last argument such as a block lambda. A `//` comment in front of the `)` keeps it on its own line. "Argument list" means every parenthesized argument list, the one syntax node kind these constructs share, which FMT-BREAK-012 already treats alike; the bracketed argument list of an element access is already joined (FMT-BREAK-014).

### Attribute argument lists join too

The maintainer answered option A: an attribute argument list ends like an argument list. The formatter already lays out attribute argument lists like argument lists (FMT-BREAK-012).

### Every switch-expression arm starts its own line

The maintainer answered option A: every arm starts its own line, a comma and a trailing comma stay behind their arm, and an arm behind a multi-line arm value starts its own line too.

### A comma that starts a line between arms moves behind the arm in front of it

The maintainer answered option A: FMT-BREAK-038 covers the arms of a switch expression like the elements of an initializer. A comment or a directive in front of such a comma is already refused (FMT-UNSUP-009), so the move needs no guard.

### The line break the closing-parenthesis join removes counts like the one in front of an argument list

The maintainer answered option A: the line break the join of FMT-BREAK-059 removes counts for the construct around the argument list as the line break in front of an argument list does (FMT-BREAK-039), at every depth. `Foo(Bar(1⏎), 2)` becomes `Foo(Bar(1), 2)` and `Foo($"{Bar(1⏎)}", 2)` becomes `Foo($"{Bar(1)}", 2)`, as `Foo(Bar⏎(1), 2)` and `Foo($"{Bar⏎(1)}", 2)` already do; a collection expression in between still counts it and keeps one element per line (FMT-BREAK-022). FMT-BREAK-059 states this once, in the form FMT-BREAK-040 uses, so it also decides a bracketed argument list (FMT-BREAK-014, which now names the join) and a conditional expression (FMT-BREAK-018), whose unchanged requirements already give the same outcome for the `(` join. Judging the argument as written would split the outer list over a line break the same run removes, and would make a bracketed argument list take two passes to reach its layout.

### The RH5206 rule page says that the fix splits arms

The maintainer answered option A: the rule page's *How to fix it* says that the code fix also puts each arm on a line of its own, because a reader told that the rule never asks to split arms, who then sees the fix split them, takes the fix for a bug. The answer's sentence read "The code fix lays the switch expression out as the formatter does, which also puts each arm on a line of its own." A rule page never mentions the formatter (`create-rule-doc`; `RuleDocumentationConventionTests` fails on it), so the page carries the same statement without it: "The code fix applies this layout automatically, and it also puts each arm on a line of its own." The maintainer confirmed that wording with option A of the seventh question.

### No analyzer change

The analyzers report what they reported before; the formatter may do more than the rules (P11). RH5102 keeps its non-goal on the position of the `)`. Its reasoning no longer rests on SHARED-DIAG-010, because the formatter now changes that shape. RH5206 keeps its non-goal on arms that share a line, and its fix, which lays the switch expression out as the formatter does, now also splits those arms; its rule page says so (see above). No other rule page changes: for RH5101 and RH5102, neither what is reported nor how to fix it changes in the normal case.

## Alternatives considered

- **Keep the `)` of an argument list on its own line and keep the non-goal** (option B of the first question) — rejected by the maintainer's answer. RH5102 already does not report the shape, so this option would have changed nothing.
- **Join only the argument lists of calls, object creations, and constructor initializers, not attribute argument lists** (option B of the second question) — rejected: it brings back for attributes the asymmetry the change removes.
- **Keep the arms of a switch expression as the author wrote them** (option B of the third question) — rejected by the maintainer's answer.
- **Keep a comma that starts a line between arms at the start of its line, in the arms' column** (option B of the fourth question) — rejected: every other list moves such a comma behind the element in front of it, and the column it would need is a layout of its own.
- **List the argument-list kinds one by one** — rejected: they are one syntax node kind, and a list misses the next kind.
- **Judge an argument as written, so a nested closing parenthesis on its own line still wraps the list around it** (option B of the fifth question) — rejected by the maintainer's answer: the outer list would be split over a line break the same run removes, unlike the line break in front of the opening parenthesis.
- **Leave the RH5206 rule page unchanged** (option B of the sixth question) — rejected by the maintainer's answer: the page would say the rule never asks to split arms while its fix splits them.
- **Put the answered sentence, which mentions the formatter, on the RH5206 rule page and change `create-rule-doc` and the convention test to allow it** (option B of the seventh question) — rejected by the maintainer's answer: rule pages never mention the formatter, because users run the analyzer without it.
- **Leave the collection-expression and conditional cases of the closing-parenthesis join unspecified** — rejected: FMT-BREAK-022 and FMT-BREAK-018 already decide them, and leaving them open would let the join land on either side of the rewriters that judge those constructs.
