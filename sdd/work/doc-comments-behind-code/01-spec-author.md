Role: spec author
Commit: f7e8dbbd36751e2c1878a7a4cb5afe24174aeb07
Verdict: shape question

Nothing is specified yet: no requirement, change doc, or rule page is changed. The seven questions below decide the shape of `FMT-DOC-001` to `FMT-DOC-003` and of up to nine requirements that build on them, and none of them is resolved: `FMT-DOC-001` says in its text that it does not decide these positions, and #962 and #1533 name them as output questions.

*Before* blocks are real `scripts/format.sh` output on `main` (stable on a second run). For questions 1, 2, and 3, *After, A* is the real output of `main` for the same input with `/* */` and `//` in place of the comments that document nothing, with the comment delimiters written back; the option is not built. The A outputs of questions 4 and 6 and output B of question 5 are written by hand; they and output A of question 5 are left unchanged by the formatter. Every input, and those four outputs, compile (`scripts/compile-fixture.sh`).

"Documents nothing" is what `SHARED-COMMENT-001` states: the compiler reads documentation only in front of a type, a delegate, a member, or an enum member, ahead of its attribute lists and modifiers. Everywhere else the comment is a remark.

## thoenissen/Reihitsu#962

### Output questions

**1 · Formatter · a `///` or `/** */` comment behind code that documents nothing**

Every place counts: behind a statement, a using directive, or an opening brace, inside an expression, a list, or a query, and in front of an accessor, a clause, or the `=` of a property.

Input:
```csharp
using System.Text; /// a
using System.Linq;

class C
{
    int _b; /// documents _c
    int _c;

    int _d; /// documents nothing: an ordinary comment follows
    // note
    /// documents _e
    int _e;

    int P { get; } /** f */ = 1;

    int N(int a, /** g */ int b)
    { /// h
        var x = 1; /// i
        var y = 2; /** j */
        x = N(x, /** k */ y);

        return N(x, /// l
                 y);
    }

    object Q(int[] xs)
    {
        return from x in xs where (x > 0) /** m */ select x;
    }
}
```

Before (`main`):
```csharp
/// a
using System.Linq;
using System.Text;

class C
{
    int _b;

    /// documents _c
    int _c;

    int _d;

    /// documents nothing: an ordinary comment follows
    // note
    /// documents _e
    int _e;

    int P { get; }

        /** f */ = 1;

    int N(int a,

          /** g */ int b)
    {
        /// h
        var x = 1;

        /// i
        var y = 2;

        /** j */
        x = N(x,

              /** k */ y);

        return N(x,

                 /// l
                 y);
    }

    object Q(int[] xs)
    {
        return from x in xs where (x > 0)

               /** m */ select x;
    }
}
```

After, A (recommended): the comment stays where it was written, laid out like a `/* */` or `//` comment there. A comment that documents a declaration still moves.
```csharp
using System.Linq;
using System.Text; /// a

class C
{
    int _b;

    /// documents _c
    int _c;

    int _d; /// documents nothing: an ordinary comment follows

    // note
    /// documents _e
    int _e;

    int P { get; } /** f */ = 1;

    int N(int a, /** g */ int b)
    { /// h
        var x = 1; /// i
        var y = 2; /** j */
        x = N(x, /** k */ y);

        return N(x, /// l
                 y);
    }

    object Q(int[] xs)
    {
        return from x in xs where (x > 0) /** m */ select x;
    }
}
```

With A, a `///` comment that stays also keeps its text as written, so `a++; ///<summary>x</summary>` is no longer spread over three lines, and RH8301, RH8303, RH8304, RH8305, and RH8307 no longer report such a comment behind a statement, which they do today.

After, B: unchanged from *Before*.

Why A: the comment describes nothing below it, so moving it tears expressions apart and can turn a remark on one line into a remark on the next.

**2 · Formatter · the same comment, when the code behind it on its line has to start a new line**

Only a `/** */` comment can have code behind it. The question matters only with 1A; switch sections are question 3.

Input:
```csharp
using System.Text; /** a */ using System;

class C
{
    [Obsolete] /** b */ int P { get { return 1; } /** c */ set { } }

    void M(int a) { /** d */ a++; /** e */ a--; }

    void N(int a)
    {
        if (a > 0)
        {
            a++;
        } /** f */ else
        {
            a--;
        }

        while (a > 0) /** g */ a--;
    }
}
```

Before (`main`):
```csharp
/** a */ using System;
using System.Text;

class C
{
    [Obsolete]

    /** b */ int P
    {
        get => 1;

        /** c */ set
        {
        }
    }

    void M(int a)
    {
        /** d */ a++;

        /** e */ a--;
    }

    void N(int a)
    {
        if (a > 0)
        {
            a++;
        }

        /** f */ else
        {
            a--;
        }

        while (a > 0)

            /** g */ a--;
    }
}
```

After, A (recommended): the comment stays behind the code in front of it, and only the code behind it starts a new line, as with `/* */`.
```csharp
using System;
using System.Text; /** a */

class C
{
    [Obsolete] /** b */
    int P
    {
        get => 1; /** c */
        set
        {
        }
    }

    void M(int a)
    { /** d */
        a++; /** e */
        a--;
    }

    void N(int a)
    {
        if (a > 0)
        {
            a++;
        } /** f */
        else
        {
            a--;
        }

        while (a > 0) /** g */
            a--;
    }
}
```

After, B: the comment goes onto the new line with the code behind it, below a blank line: unchanged from *Before*.

Why A: together with 1A it is one rule, "a comment that documents nothing is laid out like a `/* */` comment", for every place.

**3 · Formatter · the same comment in a switch section**

You decided earlier, for the line starts of switch sections, that a `/** */` comment behind a label moves with the code behind it (`case 1: /** a */ x++;`); the same placement was then applied to a comment in front of a further label or section. 1A and 2A together would give the opposite.

Input:
```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1: /** a */ x++;
                break; /** b */ case 2: /** c */ case 3:
                break;
            case 4: /// d
                break;
        }
    }
}
```

Before (`main`):
```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                /** a */ x++;
                break;

            /** b */ case 2:
            /** c */ case 3:
                break;

            case 4:
                /// d
                break;
        }
    }
}
```

After, A (recommended): the rule of 1A and 2A holds here too; this replaces the earlier decision.
```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1: /** a */
                x++;
                break; /** b */

            case 2: /** c */
            case 3:
                break;

            case 4: /// d
                break;
        }
    }
}
```

After, B: the earlier decision stays for a comment with code behind it; a comment that ends the label's line stays there (1A).
```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                /** a */ x++;
                break;

            /** b */ case 2:
            /** c */ case 3:
                break;

            case 4: /// d
                break;
        }
    }
}
```

Why A: without it, `case 1: /** a */ x++;` and `x++; /** a */ x--;` treat the same comment in opposite ways, and the earlier decision was justified by the move that 1A removes.

## thoenissen/Reihitsu#1533

### Output questions

**4 · Formatter · a `/** */` comment that documents a declaration and ends the line of the opening brace**

This holds for the brace of a type, an enum, and a namespace. In front of a statement or an accessor the comment documents nothing, and question 1 decides.

Input:
```csharp
class C
{ /** doc */
    void M()
    {
    }
}
```

Before (`main`): unchanged. With `/// doc` in its place, the comment moves onto its own line.

After, A (recommended):
```csharp
class C
{
    /** doc */
    void M()
    {
    }
}
```

After, B: unchanged from today.

Why A: `///` in the same place already moves, and both forms document `M`.

**5 · Formatter · a `/** */` comment that documents a declaration, with the declaration behind it on its line**

Input:
```csharp
class C { /** d */ int A; /** e */ int B; }
```

Before (`main`):
```csharp
class C
{
    /** d */ int A;

    /** e */ int B;
}
```

After, A (recommended): unchanged from today; the declaration stays behind its comment, behind a brace as behind another member.

After, B (the issue's proposal): the declaration starts a line of its own, in both places.
```csharp
class C
{
    /** d */
    int A;

    /** e */
    int B;
}
```

After, C: the comment behind the brace stays on the brace's line; the one behind `int A;` is unchanged.
```csharp
class C
{ /** d */
    int A;

    /** e */ int B;
}
```

Why A: it already is one rule for both places, and the comment keeps documenting the declaration it stands in front of.

**6 · Formatter · a `/** */` comment that documents a declaration, behind an earlier comment on its line**

Input:
```csharp
class C
{
    /* a */ /** b */
    int A;

    /** c */ /** d */
    int B;

    /* e */ /** f */ int D; /** g */ /** h */ int E;
}
```

Before (`main`):
```csharp
class C
{
    /* a */ /** b */
    int A;

    /** c */ /** d */
    int B;

    /* e */ /** f */ int D;

    /** g */ /** h */ int E;
}
```

With `///` in place of the second comment, `main` already gives it a line of its own: `/* a */ /// b` becomes two lines.

After, A (recommended): each comment that documents a declaration starts its own line, as `///` does.
```csharp
class C
{
    /* a */
    /** b */
    int A;

    /** c */
    /** d */
    int B;

    /* e */
    /** f */ int D;

    /** g */
    /** h */ int E;
}
```

After, B: unchanged from *Before*.

Why A: both comment forms then behave alike.

## thoenissen/Reihitsu#2111

### Output questions

The issue's output is `/** m */` in question 1: 1A keeps the comment between the clauses on their line, as the issue proposes, and 1B keeps today's move. The issue also names a third outcome, which has to be asked:

**7 · Formatter · a `///` or `/** */` comment between two query clauses: declare it unsupported?**

Input:
```csharp
using System.Linq;

class C
{
    object Q(int[] xs) => from x in xs where (x > 0) /** c */ select x;
}
```

Before (`main`):
```csharp
using System.Linq;

class C
{
    object Q(int[] xs)
    {
        return from x in xs where (x > 0)

               /** c */ select x;
    }
}
```

After, A (recommended): not declared; question 1 decides. With 1A:
```csharp
using System.Linq;

class C
{
    object Q(int[] xs)
    {
        return from x in xs where (x > 0) /** c */ select x;
    }
}
```

After, B: the input unchanged, and the CLI reports it:
```csharp
using System.Linq;

class C
{
    object Q(int[] xs) => from x in xs where (x > 0) /** c */ select x;
}
```

`error: A.cs(5,54): unsupported syntax: a documentation comment between two query clauses. The file was left unchanged.`

Every code fix that formats code holding such a query is then no longer offered there, for example the RH3202 fix on `Q`. It would be declared in this work.

Why A: a `/* */` comment in the same place is supported and stays there. Declaring the shape would delete no special case.

## Whole run

### Changed requirements

_None yet._ Expected to change with the recommended answers: `FMT-DOC-001`, `FMT-DOC-002`, `FMT-DOC-003`, `FMT-DOC-012`, `FMT-INDENT-006` (its last example), `FMT-BREAK-003`, `FMT-BREAK-006`, and, with 3A, `FMT-BREAK-033` to `FMT-BREAK-035`; also the examples of `FMT-BREAK-044` and `FMT-BLANK-010` that show such a comment.

### Examples for the tests

_None yet._

### Examples checked

_None; the inputs and outputs of the questions were run as stated at the top._

### Facts for the lead

- **Earlier records.** Two comments on closed question issues state decisions that match 1A and 2A, and thoenissen/Reihitsu#1077 builds on the second: https://github.com/thoenissen/Reihitsu/issues/915#issuecomment-6232536716 (Q4: relocate only in front of a node that can be documented) and https://github.com/thoenissen/Reihitsu/issues/912#issuecomment-6253795346 (P6: a `/** */` comment that documents nothing is an ordinary block comment, for analyzer and formatter alike). Both carry the agent footer, and neither answer stands in a change doc's `Decisions`, so they do not resolve the questions (`squad/maintainer.md`, *Ask unless an example decides it*). They may be worth naming when you ask.
- **Question 3 touches a recorded answer.** `sdd/changes/2026-11/switch-section-line-start.md`, *Decisions*: the maintainer decided the first statement; the label case was decided under his standing instruction. 3A supersedes both, so it needs an explicit answer and is not covered by 1A or 2A.
- **#962's premise partly holds.** Its second example (behind a binary operator) and the field-type instance are now refused as unsupported (`FMT-UNSUP-011`, `FMT-UNSUP-004`); every other listed instance reproduces.
- **RH8303 on `main` contradicts its own spec.** It reports `/// d` in `a++; /// d` in front of another statement, and its fix moves the comment onto its own line, although `RH8303-001` does not cover a comment inside a method body; RH5104 reports the same comment, and its fix moves it above `a++;`. `RH8304-002`, `RH8305`, and `RH8307-002` already forbid reporting a comment the formatter keeps behind code, so 1A changes their diagnostics without a further question. Observed with `scripts/apply-fix.sh`.
- **Not in question.** A comment that already starts its own line keeps today's layout, also when it documents nothing (thoenissen/Reihitsu#1077), and the spaces around a comment that stays are left to the spacing rules.

### Internal choices

- One batch of seven numbered questions instead of one per issue, because the issues share one rule. Recommended.
- With 1A, "documents nothing" is taken from `SHARED-COMMENT-001` instead of a list of positions in `FMT-DOC-001`. This includes a comment detached by a later ordinary comment (`_d` in question 1).

### Follow-up candidates

_None._
