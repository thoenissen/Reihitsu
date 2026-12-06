Role: spec author
Commit: fac82a4
Verdict: shape question

Nothing is drafted yet: no change doc, no spec diff. The four questions below decide which requirements the draft holds (`sdd/specs/formatter/line-breaks.md`, the two non-goals that name thoenissen/Reihitsu#956) and which sibling constructs they cover. The full draft is written once, on the answers.

Context for the lead:

- The issue's goals rest on decisions Q4 and Q6 recorded in thoenissen/Reihitsu#918 (comment 6232668152). That comment carries the agent footer, so under *Issue intake* (`sdd/policy.md`) it is agent text, not a maintainer clarification. The non-goals of `line-breaks.md` call both changes "decided" on the strength of it. Questions 1 and 3 therefore still offer "keep as written". If the lead counts that record as the maintainer's answer, questions 1 and 3 are settled as their option A, and only 2 and 4 remain.
- Today RH5102 already does not report `Foo(a, b⏎)` (RH5102-001, SHARED-DIAG-010). So the issue's alternative "keep the shape and RH5102 stops reporting it" is already in place, and option B of question 1 changes nothing visible.
- My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to set aside.
- Every input and output below was written as its own file under `/tmp/fx956/s/` (`in/`, `a/`). *Before* is the real output of `scripts/format.sh` at fac82a4. Every input and every option-A output compiles (`scripts/compile-fixture.sh`: 5 of 5 each). Formatting each option-A output with today's formatter changes nothing that the questions are not about: it adds only the blank lines around `var c` (FMT-BLANK, shown below) and the semicolon body of an empty `class C`, both already present in the outputs below.

## Output questions

**1 · Formatter — the closing parenthesis of an argument list on its own line**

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
        Foo(a, b // c
            );
    }

    void Foo(params object[] values)
    {
    }
}
```

Before (`main`):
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
        Foo(a, b // c
            );
    }

    void Foo(params object[] values)
    {
    }
}
```

After, A (recommended): the closing parenthesis joins the end of the last argument, or the opening parenthesis in an empty list, as in a parameter list. This applies to calls, object creations, and constructor initializers alike, and also behind a multi-line last argument such as a block lambda. A `//` comment in front of the parenthesis keeps it on its own line, as it does in a parameter list:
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
        Foo(a, b // c
            );
    }

    void Foo(params object[] values)
    {
    }
}
```

After, B: unchanged from *Before*. The parenthesis keeps its own line, and the two non-goals become a deliberate exclusion.

Why A: it is the layout the formatter already gives a parameter list (FMT-BREAK-011), and the commas of an argument list already follow it (FMT-BREAK-012); a `)` alone on a line carries nothing.

**2 · Formatter — the same for attribute argument lists**

This question applies only if question 1 is answered A.

Input:
```csharp
using System;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true
    )]
class A : Attribute
{
    public A(int a, int b)
    {
    }
}

[A(1, 2
    )]
class C
{
}
```

Before (`main`):
```csharp
using System;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true
                )]
class A : Attribute
{
    public A(int a, int b)
    {
    }
}

[A(1, 2
   )]
class C;
```

After, A (recommended):
```csharp
using System;

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
class A : Attribute
{
    public A(int a, int b)
    {
    }
}

[A(1, 2)]
class C;
```

After, B: unchanged from *Before*. Only the argument lists of question 1 change.

Why A: the formatter already lays out attribute argument lists like argument lists, one element per line with commas at the line ends (FMT-BREAK-012), so leaving only their `)` behind would bring back the asymmetry the issue removes.

**3 · Formatter — one switch-expression arm per line**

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

Before (`main`):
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

After, A (recommended): every arm starts its own line. Each comma stays behind its arm, and a trailing comma stays behind the last arm. An arm behind a multi-line arm value (a nested switch expression, an anonymous method, a block lambda) starts its own line too:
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

After, B: unchanged from *Before*. The arms keep the line breaks the author wrote, and the non-goal becomes a deliberate exclusion.

Why A: the braces of a switch expression always get their own lines (FMT-BREAK-008), and every other construct laid out between braces on their own lines (object initializers, wrapped collection expressions and patterns) gets one element per line.

**4 · Formatter — a comma that starts a line between switch-expression arms**

Input:
```csharp
class C
{
    int M(int x)
    {
        var s = x switch
        {
            1 => 2
            , _ => 3
        };

        return s;
    }
}
```

Before (`main`): the comma falls to the statement's column:
```csharp
class C
{
    int M(int x)
    {
        var s = x switch
                {
                    1 => 2
            , _ => 3
                };

        return s;
    }
}
```

After, A (recommended): the comma moves behind the arm in front of it, and the next arm starts its own line:
```csharp
class C
{
    int M(int x)
    {
        var s = x switch
                {
                    1 => 2,
                    _ => 3
                };

        return s;
    }
}
```

After, B: the comma stays at the start of its line, in the arms' column:
```csharp
class C
{
    int M(int x)
    {
        var s = x switch
                {
                    1 => 2
                    , _ => 3
                };

        return s;
    }
}
```

Why A: a comma that starts a line already moves behind the element in front of it in initializers, collection expressions, patterns, base lists, and argument lists (FMT-BREAK-012, FMT-BREAK-038). A comment or directive in front of such a comma is already refused (FMT-UNSUP-009 lists switch-expression arms), so the move needs no guard.

## Internal choices

- Scope of question 1 (not asked separately): "argument list" means every parenthesized argument list, including invocations, object creations, constructor initializers, a primary constructor's base-type arguments, and a collection expression's `with(…)` element. All of these are one syntax node kind and FMT-BREAK-012 already treats them alike. Bracketed argument lists are FMT-BREAK-014's and are already joined. The alternative is to list the kinds one by one.
- The `//` comment in front of `)` (last case of question 1) is not an option: FMT-BREAK-001 already keeps it, and it stays on its own line under both options.

## Follow-up candidates

- The issue's "no analyzer rule is added" is already settled: the comma rule was split to thoenissen/Reihitsu#1739. No rule is proposed for a `)` on its own line in an argument list or for arms that share a line. Under P11 the formatter may do more than the rules. Nothing to file.
