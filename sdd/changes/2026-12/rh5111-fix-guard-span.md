# The RH5111 fix is withheld only for a comment or directive around the `=`

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5111-005 |

## What

The RH5111 code fix is withheld when a comment, a preprocessor directive, or code such a directive excludes stands in one of the two gaps it joins: between the target's last token and the `=`, and between the `=` and the value's first token. The fix's own guard covers the gap in front of the `=`; in the gap behind it, the formatter already refuses the same trivia (FMT-UNSUP-020), so the fix is withheld there through SHARED-FIX-010. Up to now it was also withheld for a comment or directive anywhere else in the reported assignment, property, parameter, or enum member, and anywhere in the trivia of a reported variable declarator.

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

A comment line inside the target of an assignment behind a conditional access:

```csharp
class A
{
    public A B;
    public A this[int i] => null;
    public int C;
    public A N()
    {
        return null;
    }
}

class D
{
    void M(A a)
    {
        a?.B
          // c
          .C =
            5;
    }
}
```

Before: no fix offered. After (`.C` and the comment start in the column of the `?`, as RH5111-006 states, and the fix also inserts the blank line above the comment that formatting the document inserts, FMT-BLANK-011):

```csharp
class A
{
    public A B;
    public A this[int i] => null;
    public int C;
    public A N()
    {
        return null;
    }
}

class D
{
    void M(A a)
    {
        a?.B

         // c
         .C = 5;
    }
}
```

The same holds for a comment at the end of the binding's line and for a `#pragma` in front of the wrapped member; neither gets a blank line:

```csharp
class A
{
    public A B;
    public A this[int i] => null;
    public int C;
    public A N()
    {
        return null;
    }
}

class D
{
    void M(A a)
    {
        a?.B // c
          .C =
            5;
        a?.B
#pragma warning disable CS0168
          .C =
            5;
    }
}
```

Before: no fix offered. After:

```csharp
class A
{
    public A B;
    public A this[int i] => null;
    public int C;
    public A N()
    {
        return null;
    }
}

class D
{
    void M(A a)
    {
        a?.B // c
         .C = 5;
        a?.B
#pragma warning disable CS0168
         .C = 5;
    }
}
```

Unchanged, and kept as the boundary on both sides:

- A comment, directive, or excluded code in a gap around the `=` still withholds the fix: in front of the `=` through the fix's own guard, such as a `#pragma` between `z` and `=`, and behind it through SHARED-FIX-010, because the formatter refuses it (FMT-UNSUP-020), such as `z = /* c */⏎2;`.
- A comment or directive in front of the `=` stays supported syntax: the CLI keeps formatting such a file and leaves the comment where it stands, as before.
- A comment the formatter refuses in the declaration the fix formats still withholds it through SHARED-FIX-010: `int /* t */ x⏎= 1;` gets no fix.
- A comment behind the `;` was already outside the guard and keeps its fix: `x =⏎1; // c` gives `x = 1; // c`.

The rule page `documentation/rules/RH5111.md` does not change: it does not describe when the fix is withheld.

## Decisions

### Withhold the fix only for the two gaps around the `=`, for every construct kind

The maintainer chose this option (B) in answer to the shape question of this change, over keeping today's guard (A) and over narrowing it for comments only (C). The guard covers comments, directives of every kind, and excluded code alike, and it applies to assignments, variable declarators, properties, parameters, and enum members the same way. It is stated as the trivia from the end of the target's last token through the start of the value's first token, the two gaps the fix joins, not as a list of positions in the construct.

### The formatter's refusal decides the rest

A comment or directive outside the two gaps is left to SHARED-FIX-010: the fix asks the formatter about the node it formats and is withheld when the formatter refuses it. That makes RH5111-005's former sentence about the declarator's leading and trailing trivia unnecessary. A comment there is a comment between the declaration's own tokens, which FMT-UNSUP-004 refuses, and a directive there is carried by the formatter like a directive anywhere else.

### The fix's own guard covers only the gap in front of the `=`

The gap behind the `=` is one the formatter refuses (FMT-UNSUP-020), and the node the fix asks the formatter about holds that whole gap for every construct kind, so SHARED-FIX-010 already withholds the fix there. RH5111-005 states that gap by reference to FMT-UNSUP-020 and SHARED-FIX-010 and adds no guard of its own for it, so one decision has one owner. The withheld results are the same as with a guard over both gaps.

### Outside the two gaps is a principle, not a list

RH5111-005 states the boundary as the two gaps around the `=`. The positions it names outside them — inside the target, inside the value, in a property's accessor list, in an attribute list or the type in front of the target — are examples; an attribute on a property, a parameter, or an enum member falls outside the gaps like every other position not named.

### An assignment behind a conditional access gets the fix like any other

The maintainer chose that a comment or directive inside the target of an assignment behind a conditional access does not withhold the fix, also where the fix then inserts the blank line formatting the document inserts above a comment line (FMT-BLANK-011). The comment is inside the node the fix formats, so the inserted line is the formatter's layout of that node.

### A comment or directive in front of the `=` stays supported

The maintainer chose not to declare a comment, directive, or excluded code in front of an assignment operator or the `=` of a declaration unsupported. Declaring it would let SHARED-FIX-010 decide both gaps and delete the fix's own guard, but it would make the CLI refuse whole files that hold the shape — among them an initializer selected by `#if`, with one `= value` per branch — and a one-line `x /* c */ = 2;`, which the formatter leaves as written today. The fix keeps its own guard for that gap.

## Alternatives considered

- **Keep the guard over the whole construct (A)** — rejected by the maintainer: it withholds fixes whose result is the formatter's own layout.
- **Narrow the guard for comments only (C)** — rejected by the maintainer: a directive or excluded code outside the joined gaps is laid out by the formatter as safely as a comment, and keeping it in the guard would keep two boundaries for one decision.
- **Keep a second, local guard for a variable declarator's own trivia** — rejected: every comment in that trivia is one FMT-UNSUP-004 already refuses, so the local guard would decide nothing SHARED-FIX-010 does not.
- **Keep the fix's own guard over the gap behind the `=` as well** — rejected: the formatter refuses that gap (FMT-UNSUP-020), so the guard would state a second time what SHARED-FIX-010 already decides.
- **Declare a comment or directive in front of the `=` unsupported** — rejected by the maintainer: it would refuse whole files the CLI formats today to delete one small guard.
- **Withhold the fix for an assignment behind a conditional access whose target holds a comment line** — rejected by the maintainer: the blank line the fix inserts above the comment is the formatter's own layout of the node.
