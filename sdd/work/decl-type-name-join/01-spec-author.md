Role: spec author
Commit: 5662d19
Verdict: #1829: shape question; #2102: shape question

Both issues ask the same question about one gap, so the shape questions below are shared by both. They are written once, under thoenissen/Reihitsu#1829, and the section for thoenissen/Reihitsu#2102 points to them. Per `squad/roles/spec-author.md`, *Before the full draft*, no spec diff, change doc, or ledger entry is written yet. The full draft follows the answers.

## thoenissen/Reihitsu#1829

### What today's output is (measured)

`scripts/format.sh` on `main` at 5662d19, input fixtures under `/tmp/sa/` (outside the repository):

- **The type and the name stay on two lines** for every declaration kind I tried. The name stays on a continuation line one level deeper (FMT-INDENT-034). This covers fields, `const` fields, event fields, events with accessors, properties, indexers (`int⏎this[...]`), methods, local functions, locals, `using` declarations and `using` statements, `for` initializers, `fixed` statements, `foreach` loop variables (also `var⏎(p, q)`), `catch` declarations, declaration patterns (`o is int⏎i2`), deconstructions (`var⏎(a, b) = t;`), and generic, nullable, array, and tuple types.
- **These gaps are already joined today:**
  - the gap behind a modifier (FMT-BREAK-041): `public⏎static void N()` becomes `public static void N()`. The issue's own *Before* shows this gap kept. That observation predates the FMT-BREAK-041 modifier join, so the issue's modifier-gap case is already settled and is not asked again.
  - the gap between a parameter's type and name (FMT-BREAK-015).
  - the gap between the type and name of a tuple element (`(int⏎a, int b) _t;` becomes `(int a, int b) _t;`, FMT-BREAK-015).
- **The coordinator comment's claim holds.** On thoenissen/Reihitsu#1829, it says option A (keep) is today's output with a continuation indent. The run confirms this.
- **Other gaps of a declaration head are also kept today.** These are the gap behind `event` (`public event⏎Action E;`), behind `delegate` (`delegate⏎int D();`), between `implicit`/`explicit` and `operator`, between `operator` and the operator token or the conversion type, and between an operator's return type and `operator`.
- **A comment in the gap.** For a variable declaration (field, event field, local, `using`, `for`, `fixed`), the input is already refused today by FMT-UNSUP-004: `int // count⏎x = 1;` and `int /* count */ y = 2;` are both skipped with "a comment between a variable declaration's own tokens". For every other declaration kind I tried — method, property, `foreach` variable, `catch` declaration — the comment and the line break are kept as written.
- **The property in the issue's input.** It is expanded over several lines today. That is thoenissen/Reihitsu#1830's question. A join under Q1 A would make the head one line, so FMT-BREAK-024 would apply as written. This needs checking once Q1 is answered, and it is noted here only so the lead can see the overlap with thoenissen/Reihitsu#1830. It is left out of the questions below.

### Output questions

The two issues recommend opposite options: #1829 recommends keeping the line break, #2102 recommends joining. Both issues are agent-filed, so neither recommendation is binding.

**1 · Formatter · a line break between a declaration's type and its name**

Input:
```csharp
using System;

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

    void M(int[] xs)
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
    }
}
```

Before (`main`): the line breaks are kept. The name stays on its own line, one level deeper. The only changes are the blank lines in front of `foreach` and `try`, which come from other rules:
```csharp
using System;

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

    void M(int[] xs)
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
    }
}
```

After, A (recommended): the name joins its type's line on every declaration. That covers fields, events, properties, indexers, methods, operators (`C⏎operator +`), local functions, locals, `using`/`for`/`fixed` variables, `foreach` loop variables, `catch` variables, declaration patterns, and deconstructions. The list is meant as complete: these are all the places where C# writes a type directly in front of the name it declares. Parameters and tuple elements are already joined today.
```csharp
using System;

class C
{
    private int _f;

    public event Action E;

    public int Get()
    {
        return 1;
    }

    void M(int[] xs)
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
    }
}
```

After, B: keep as written. The output is the same as Before, and the spec records it as intended.

Boundary under A: only the gap between the type and the first name is joined. A later declarator keeps the line it was written on:
```csharp
class C
{
    void M()
    {
        int
            x1 = 1,
            x2 = 2;
    }
}
```
becomes, under A:
```csharp
class C
{
    void M()
    {
        int x1 = 1,
            x2 = 2;
    }
}
```

Why A: the formatter already joins this same gap for parameters and tuple elements, and joins every modifier gap in front of it. The type-to-name gap is the last part of a declaration head still left on a continuation line, and that line reads like a separate statement. #1829 objects that authors break here because the line is long. The same objection applies to parameters, and they are joined anyway.

**2 · Formatter · the other line breaks inside a declaration head (asked only if 1 is answered A)**

Input:
```csharp
using System;

delegate
    int D();

class C
{
    public event
        Action E;

    public static C
        operator +(C a, C b)
    {
        return a;
    }

    public static implicit
        operator int(C c)
    {
        return 0;
    }
}
```

Before (`main`): unchanged. Every line break is kept, and the continuation is one level deeper.

After, A (recommended): the head is joined at `delegate`, `event`, `implicit`/`explicit`, and `operator`, as at the type:
```csharp
using System;

delegate int D();

class C
{
    public event Action E;

    public static C operator +(C a, C b)
    {
        return a;
    }

    public static implicit operator int(C c)
    {
        return 0;
    }
}
```

After, B: only the gap behind the type is joined, as in question 1. Here that is only the operator's return type and `operator`, so `public static C operator +(C a, C b)` joins. Every other break of this input is kept as in Before.

Why A: these keywords belong to the declaration head as much as the type and the modifiers do. Joining only the type would leave the head split at a keyword for no reason the reader can see.

**3 · Formatter · a comment between a declaration's type and its name (asked only if 1 is answered A)**

Fields, event fields, locals, and `using`/`for`/`fixed` declarations are already refused today when a comment stands between their own tokens. This question is about every other declaration kind.

Input:
```csharp
class C
{
    public int // c
        Get()
    {
        return 1;
    }

    void M(int[] xs)
    {
        foreach (var // c
            z in xs)
        {
        }
    }
}
```

Before (`main`): unchanged. The comment and the line break stay.

After, A (recommended): unchanged. The join is not made across the comment, and the name stays on its own line, one level deeper.

After, B: the input unchanged, and the file is not formatted at all.
`error: <file>(3,16): unsupported syntax: a comment between a declaration's type and its name. The file was left unchanged.`
Every code fix that formats a node holding this shape is no longer offered on that code. The shape would be declared in this run.

Why A: the formatter already refuses joins across a comment in every gap, and keeping the line break needs nothing beyond that. Refusing whole files would only pay off if it let some existing special case go, and I found none for this gap. A shape that deletes nothing is not declared (`sdd/policy.md`, *Special cases do not grow the source*). Special cases B would delete: none found.

### Internal choices

- The requirement lands in `sdd/specs/formatter/line-breaks.md` as a new FMT-BREAK requirement, as both issues ask, not as a new row of FMT-BREAK-041. The alternative is to extend FMT-BREAK-041's list. If question 2 is answered A, extending FMT-BREAK-041 may fit better, because its rows are already keyword-to-token gaps. I will decide this in the full draft, and the lead may overrule.
- The FMT-BREAK-041 `Why:` sentence "a line break between the loop variable's type and its name is not in the list and stays" becomes stale under Q1 A and is changed in the draft. Under Q1 B, a requirement that writes down today's output is a clarification, and no change doc is needed.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2102

This issue shares the questions written under thoenissen/Reihitsu#1829. Its fields, locals, `var` locals, and `foreach` loop variables are in question 1's input, and its "comment or directive in the gap" item is question 3. Today's output matches the issue's description: the name stays on its own line at the continuation column. For locals and fields, a comment in the gap is already refused by FMT-UNSUP-004. A directive there is outside that rule. Its handling is part of the full draft once question 3 is answered.

### Output questions

See questions 1 and 3 under thoenissen/Reihitsu#1829.

### Internal choices

_None beyond those under thoenissen/Reihitsu#1829._

### Follow-up candidates

_None._

## Whole run

### Examples checked

- **Q1 input** (`/tmp/sa/q1`): `scripts/compile-fixture.sh` compiles. `scripts/format.sh` output is the Before block above. A second run gave "Formatted 0 of 1", so the result is stable.
- **Q1 After A** (`/tmp/sa/a1`): compiles. Today's formatter leaves it unchanged, so the parts the join does not touch already agree with every unchanged requirement.
- **Q1 boundary** (`/tmp/sa/b1` and `/tmp/sa/b2`): both compile. Today's formatter leaves the input as written, and leaves the A output (`int x1 = 1,⏎    x2 = 2;`) unchanged.
- **Q2 input** (`/tmp/sa/q2`): compiles, and today's formatter leaves it unchanged. Q2 After A (`/tmp/sa/a2`) compiles and is also left unchanged.
- **Q3 input** (`/tmp/sa/q5`, which has the method and `foreach` from Q3 plus a property and a `catch` with comments): compiles, and the formatter keeps the comments and the line breaks. `/tmp/sa/q3` (local with `// count` and `/* count */`) compiles and is refused today with FMT-UNSUP-004's reason.
- **Sibling sweep** (`/tmp/sa/sib`, every declaration kind listed above): compiles except CS0227, because the `unsafe`/`fixed` method needs `/unsafe`. The parse is fine. The format diff confirmed which gaps are kept and which are joined, as stated above.
- No requirement ID was added, so the architecture tests were not run.
