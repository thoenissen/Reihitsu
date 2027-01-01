Role: spec author
Commit: fb039b43 (the run's start on 80f77a3)
Verdict: shape question

No spec or change doc is written yet: the answers below decide which constructs, which gaps, and which fix layout the two new specs state. IDs used here are the next free ones on `main`: RH5124 (thoenissen/Reihitsu#1827) and RH5125 (thoenissen/Reihitsu#1739).

## Changed requirements

_None yet._ Planned on the answers: the new specs RH5124 and RH5125, one change doc for both (they share the cause: a token of an argument list that starts a line), the two rule pages, and the sentences that say no rule reports the shape (the `Why:` of FMT-BREAK-039, and the non-goals of RH5105, RH5107, RH5115, and RH5118 that leave it to a rule of its own).

## Examples for the tests

_None yet._

## Examples checked

Every input below was compiled (`scripts/compile-fixture.sh`: every block compiles but the one of question 7, which holds the syntax error it asks about) and formatted (`scripts/format.sh`).

- Questions 1 and 3: the formatter joins every `(` shown, the attribute's included. The results of 3A are the formatter's, apart from the code inside the arguments (`1+2`, `int  a`), which the RH5118 fix keeps in the same way.
- Question 2: the formatter refuses the file with the call and keeps the attribute as written, apart from the column of the `(`.
- Question 3, the chain: `scripts/apply-fix.sh RH5115` on `x.A()⏎[0]⏎.C(3+4)⏎.D()` gives the chain layout of A today, `3 + 4` included, for an index instead of an argument list.
- Question 4: RH5107 and RH5102 report none of the commas; RH5307 reports `grid[1⏎, 2]`.
- Question 5: the formatter refuses the file.
- Question 6: `scripts/apply-fix.sh RH5118` on the same lists, each with its `)` on a line of its own, gives the layouts of A, and no fix for the two lists with a comment between the arguments.
- Question 7: that RH5107 reports in a file with a syntax error is read from its analyzer, which has no check for one, not run (`apply-fix.sh` refuses such a fixture).

## Output questions

Both rules are new: a warning, on by default, with a code fix that supports Fix All, like RH5105, RH5107, and RH5118. "Before (`main`)" is therefore always: neither rule exists.

**1 · RH5124 (new) · Opening parenthesis of an argument list must not start a line — which parentheses are reported**

Input, with the marks of A:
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

    void M(List<int> items)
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
        var e =
            (1, 2);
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

Before (`main`): not reported; `reihitsu-format` joins every marked `(`.

After, A (recommended): reported as marked, on the `(`. The list is complete: calls, also in a member-access chain, `new C(…)`, `new(…)`, `: base(…)` and `: this(…)`, the base type of a primary constructor, `with(…)`, and an attribute. Every other `(`, such as that of the tuple `e`, is not reported.

After, B: as A, without the attribute (`[Obsolete⏎("old")]` is not reported).

After, C: no such rule; nothing is reported.

Texts under A and B: title and message `Opening parenthesis of an argument list must not start a line`, code fix `Move opening parenthesis`.

Why A: the formatter already joins all of them, the mistake and the correction are the same, and RH5118 covers the same constructs for the closing parenthesis.

**2 · RH5124 (new) · Opening parenthesis of an argument list must not start a line — a comment or a directive in front of the parenthesis**

Input:
```csharp
using System;

class C
{
    void M()
    {
        Foo // four
            (4);
    }

    [Obsolete // old
        ("old")]
    void Foo(int a)
    {
    }
}
```

Before (`main`): not reported. `reihitsu-format` refuses a file with the call (`unsupported syntax: a comment or directive in front of an argument list, an element access, or a null-forgiving operator`) and leaves the parenthesis of the attribute on its line.

After, A (recommended): the `(` of `(4)` is reported, and no fix is offered. The `(` of the attribute is not reported.

After, B: neither is reported.

Why A: RH5115 and RH5116 report an index and a `!` behind such a comment in the same way; the attribute's parenthesis is a layout the formatter accepts, so a report there could not be cleared by formatting.

**3 · RH5124 (new) · Opening parenthesis of an argument list must not start a line — what the fix writes**

Input:
```csharp
using System;

class C
{
    void M(C c)
    {
        Foo
            {|RH5124:(|}1+2,
             3);
        Run
            {|RH5124:(|}() =>
             {
                 int  a = 1;
                 Foo(a, 2);
             });
        c.Foo
            {|RH5124:(|}1, 2)
            .Foo(3+4, 5)
            .Foo(6, 7);
    }

    C Foo(int a, int b) => this;

    void Run(Action action)
    {
    }
}
```

Before (`main`): not reported, no fix.

After, A (recommended): the fix lays out the argument list; the code inside each argument stays as written. In a member-access chain it lays out and formats the chain, as the RH5115 fix does:
```csharp
using System;

class C
{
    void M(C c)
    {
        Foo(1+2,
            3);
        Run(() =>
            {
                int  a = 1;
                Foo(a, 2);
            });
        c.Foo(1, 2)
         .Foo(3 + 4, 5)
         .Foo(6, 7);
    }

    C Foo(int a, int b) => this;

    void Run(Action action)
    {
    }
}
```

After, B: only the parenthesis moves, and every later line keeps its column:
```csharp
using System;

class C
{
    void M(C c)
    {
        Foo(1+2,
             3);
        Run(() =>
             {
                 int  a = 1;
                 Foo(a, 2);
             });
        c.Foo(1, 2)
            .Foo(3+4, 5)
            .Foo(6, 7);
    }

    C Foo(int a, int b) => this;

    void Run(Action action)
    {
    }
}
```
RH5203 then reports `3`, and RH5201 reports the chain.

Why A: one application gives the final layout, as for RH5105, RH5115, and RH5118; under B the fix creates new diagnostics.

**4 · RH5125 (new) · Comma must be on same line as previous argument — which commas are reported**

Input, with the marks of A:
```csharp
using System;

[AttributeUsage(AttributeTargets.All
                {|RH5125:,|} AllowMultiple = true)]
class C : Attribute
{
    void M(int[,] grid)
    {
        Foo(1
            {|RH5125:,|} 2);
        var a = new Version(1
                            {|RH5125:,|} 2);
        var b = (1
                 , 2);
        int[] c = {
                      1
                      , 2
                  };
        var d = grid[1
                     , 2];
    }

    void Foo(int a, int b)
    {
    }
}
```

Before (`main`): no comma is reported; RH5307 reports `grid[1⏎, 2]` as a whole. `reihitsu-format` moves every comma shown.

After, A (recommended): reported as marked, on the comma. The list is complete: the argument lists in parentheses of question 1 and an attribute's argument list. The commas of a tuple, an initializer, and an index are not reported by this rule.

After, B: as A, without the attribute.

After, C: as A, and the comma of the tuple `b` is reported too.

Texts: title and message `Comma must be on same line as previous argument`, code fix `Move comma`.

Why A: it is the scope the issue names and the one RH5118 has; a tuple and an initializer are different constructs, and RH5307 already reports the index.

**5 · RH5125 (new) · Comma must be on same line as previous argument — a comment or a directive between the argument and the comma**

Input:
```csharp
class C
{
    void M()
    {
        Foo(1 // one
            , 2);
    }

    void Foo(int a, int b)
    {
    }
}
```

Before (`main`): not reported. `reihitsu-format` refuses the file (`unsupported syntax: a comment or directive between a list element and the comma behind it`), also when the list is an attribute's.

After, A (recommended): the comma is reported, and no fix is offered.

After, B: the comma is not reported, as RH5107 does not report the same comma of a parameter list.

Why A: the formatter does not accept this layout, so the diagnostic is what tells the user to move the comment; the answer then matches 2A and RH5305, which reports such a comma in a collection expression.

**6 · RH5125 (new) · Comma must be on same line as previous argument — what the fix writes, and a comment in the list (both new rules)**

Input:
```csharp
using System;

class C
{
    void M()
    {
        Foo(1+2
            {|RH5125:,|} 3, 4);
        Run(() =>
            {
                // note
                int  a = 1;
                Foo(a, 2, 3);
            }
            {|RH5125:,|} 1);
        Foo(1
            {|RH5125:,|} /* two */ 2, 3);
        Foo(1
            {|RH5125:,|} 2, // two
            3);
    }

    void Foo(int a, int b, int c)
    {
    }

    void Run(Action action, int a)
    {
    }
}
```

Before (`main`): not reported, no fix.

After, A (recommended): the fix lays out the list and keeps the code inside each argument. A comment or a directive inside an argument does not matter; one between the arguments withholds the fix, so the last two calls are reported without one:
```csharp
using System;

class C
{
    void M()
    {
        Foo(1+2,
            3,
            4);
        Run(() =>
            {
                // note
                int  a = 1;
                Foo(a, 2, 3);
            },
            1);
        Foo(1
            {|RH5125:,|} /* two */ 2, 3);
        Foo(1
            {|RH5125:,|} 2, // two
            3);
    }

    void Foo(int a, int b, int c)
    {
    }

    void Run(Action action, int a)
    {
    }
}
```

After, B: as A, but a comment or a directive anywhere in the list withholds the fix, so the call of `Run` keeps its layout and its diagnostic too. RH5101 and RH5102 do this today.

Under either option, the RH5124 fix of question 3 treats a comment in the list in the same way where it lays out a list outside a chain.

Why A: it is what the RH5118 fix does for the same lists; a comment in the body of a lambda is common code and stays with its argument.

**7 · RH5124 and RH5125 (new) · a file with a syntax error**

Input:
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

Before (`main`): not reported.

After, A (recommended): neither rule reports anything until the syntax error is gone.

After, B: the `(` and the comma are reported, without a fix.

Why A: RH5105, RH5115, and RH5118 stay silent in such a file, because the error can make the parser end a list at the wrong token. RH5107, the counterpart for parameters, does report there.

## Internal choices

- Two rules, not one that covers both tokens: each issue names its own construct, and a project can turn one off alone. Alternative: one rule for both.
- One change doc for both rules, because they share the cause and most answers. Alternative: one per issue.
- RH5124 reports a chain member's `(` as well. thoenissen/Reihitsu#892 is closed, and RH5115's non-goals leave the `(` to a rule of its own "whether or not the argument list belongs to a member-access chain", so no rule overlaps it. Shown in question 1.
- Where both apply, RH5125 and RH5102 (arguments that share a line) both report the same list, as RH5107 and RH5109 do for parameters; either fix corrects both. Alternative: RH5125 stays silent there.
- If 1A is chosen, the draft adds a clarification to the formatter spec: the formatter joins the `(` of an attribute argument list and keeps it behind a comment or a directive, which no requirement states today (FMT-BREAK-039 explicitly leaves that gap undecided). No output changes. Alternative: the RH5124 spec alone states it.

## Follow-up candidates

_None._ The comma of an array initializer is already in the deferred register (`comma-starting-a-line-in-array-initializer.md`).
