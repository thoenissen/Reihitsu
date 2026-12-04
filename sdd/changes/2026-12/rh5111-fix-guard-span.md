# The RH5111 fix is withheld only for a comment or directive around the `=`

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH5111-005 |

## What

The RH5111 code fix is withheld when a comment, a preprocessor directive, or code such a directive excludes stands in one of the two gaps it joins: between the target's last token and the `=`, and between the `=` and the value's first token. Up to now it was also withheld for a comment or directive anywhere else in the reported assignment, property, parameter, or enum member, and anywhere in the trivia of a reported variable declarator.

A comment, a directive, or excluded code elsewhere — inside the target, inside the value behind its first token, in a property's accessor list — no longer withholds the fix by itself, for every construct kind RH5111 reports. The fix is then offered wherever the formatter formats the node the fix formats. Where the formatter refuses that node as unsupported, such as a comment between a variable declaration's own tokens outside its value (FMT-UNSUP-004), the fix stays withheld (SHARED-FIX-010).

What RH5111 reports does not change, and neither does what the fix writes when it is offered.

## Why

The fix lays the construct out as formatting the document does (RH5111-004). Only the two gaps around the `=` are joined, and joining across a comment or directive there would move it between target and value or comment out code. Everywhere else, the formatter's layout keeps each comment and directive with its code, so the wider guard withheld fixes whose result is exactly the formatter's. In the IDE, RH5111 then showed without a fix on code that formatting the document corrects. The case became visible once RH5111 reported an initializer set below its `=` that holds a comment (thoenissen/Reihitsu#2050).

`sdd/policy.md`, *Code-fix coverage*, calls a guard that refuses inputs the fix rewrites safely worth narrowing while the narrowing stays a cheap check. The narrowed guard is a check of the trivia between two tokens.

## Visible output changes

Every case below was reported with no fix before. After the change, the fix is offered and gives the shown result, which is also what formatting the document gives the construct.

A comment inside an initializer that is the value (the issue's case):

```csharp
class C
{
    C Inner { get; set; }
    int X { get; set; }

    void M()
    {
        var c = new C
        {
            Inner =
            { // c
                X = 1
            }
        };
    }
}
```

Before: no fix offered. After:

```csharp
class C
{
    C Inner { get; set; }
    int X { get; set; }

    void M()
    {
        var c = new C
        {
            Inner = { // c
                        X = 1
                    }
        };
    }
}
```

A directive inside the value, behind its first token:

```csharp
class C
{
    void M()
    {
        var other
            = N(1,
#if DEBUG
#endif
                2);
    }

    int N(int a, int b) => a + b;
}
```

Before: no fix offered. After:

```csharp
class C
{
    void M()
    {
        var other = N(1,
#if DEBUG
#endif
                      2);
    }

    int N(int a, int b) => a + b;
}
```

Code an `#if` excludes, inside the value:

```csharp
class C
{
    void M()
    {
        var x =
            N(1,
#if NEVER
              3,
#endif
              2);
    }

    int N(int a, int b) => a + b;
}
```

Before: no fix offered. After (the excluded `3,` stays as written):

```csharp
class C
{
    void M()
    {
        var x = N(1,
#if NEVER
              3,
#endif
                  2);
    }

    int N(int a, int b) => a + b;
}
```

A comment in a lambda that is the value:

```csharp
using System;

class C
{
    void M()
    {
        Action a;
        a =
            () =>
            {
                // c
                M();
            };
    }
}
```

Before: no fix offered. After:

```csharp
using System;

class C
{
    void M()
    {
        Action a;
        a = () =>
            {
                // c
                M();
            };
    }
}
```

A comment inside the target:

```csharp
class C
{
    int[] A = new int[2];

    void M()
    {
        A[/* i */ 0]
            = 1;
    }
}
```

Before: no fix offered. After:

```csharp
class C
{
    int[] A = new int[2];

    void M()
    {
        A[/* i */0] = 1;
    }
}
```

A comment in a property's accessor list (the fix formats the whole property, as formatting the document does):

```csharp
class C
{
    int P { get; /* c */ set; }
        = 5;
}
```

Before: no fix offered. After:

```csharp
class C
{
    int P
    {
        get; /* c */
        set;
    } = 5;
}
```

A directive between a declaration's type and the declarator's name:

```csharp
class C
{
    void M()
    {
        int
#pragma warning disable CS0219
            x
            = 1;
    }
}
```

Before: no fix offered. After:

```csharp
class C
{
    void M()
    {
        int
#pragma warning disable CS0219
            x = 1;
    }
}
```

Unchanged, and kept as the boundary on both sides:

- A comment, directive, or excluded code in a gap around the `=` still withholds the fix, such as `z = /* c */⏎2;` or a `#pragma` between `z` and `=`.
- A comment the formatter refuses in the declaration the fix formats still withholds it through SHARED-FIX-010: `int /* t */ x⏎= 1;` gets no fix.
- A comment behind the `;` was already outside the guard and keeps its fix: `x =⏎1; // c` gives `x = 1; // c`.

The rule page `documentation/rules/RH5111.md` does not change: it does not describe when the fix is withheld.

## Decisions

### Withhold the fix only for the two gaps around the `=`, for every construct kind

The maintainer chose this option (B) in answer to the shape question of this change, over keeping today's guard (A) and over narrowing it for comments only (C). The guard covers comments, directives of every kind, and excluded code alike, and it applies to assignments, variable declarators, properties, parameters, and enum members the same way. It is stated as the trivia from the end of the target's last token through the start of the value's first token, the two gaps the fix joins, not as a list of positions in the construct.

### The formatter's refusal decides the rest

A comment or directive outside the two gaps is left to SHARED-FIX-010: the fix asks the formatter about the node it formats and is withheld when the formatter refuses it. That makes RH5111-005's former sentence about the declarator's leading and trailing trivia unnecessary. A comment there is a comment between the declaration's own tokens, which FMT-UNSUP-004 refuses, and a directive there is carried by the formatter like a directive anywhere else.

## Alternatives considered

- **Keep the guard over the whole construct (A)** — rejected by the maintainer: it withholds fixes whose result is the formatter's own layout.
- **Narrow the guard for comments only (C)** — rejected by the maintainer: a directive or excluded code outside the joined gaps is laid out by the formatter as safely as a comment, and keeping it in the guard would keep two boundaries for one decision.
- **Keep a second, local guard for a variable declarator's own trivia** — rejected: every comment in that trivia is one FMT-UNSUP-004 already refuses, so the local guard would decide nothing SHARED-FIX-010 does not.
