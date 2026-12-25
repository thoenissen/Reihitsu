Role: spec author
Commit: 8224e9dd09f7efe4401120847dee28e173e1a0a0
Verdict: shape question

"A comment that documents nothing" below is a `///` or `/** */` comment that the compiler reads as no declaration's documentation (SHARED-COMMENT-001). "On its own line" means that nothing but white space stands in front of it on its line; code may stand behind a `/** */`.

## What differs on `main`

Fixtures: documents with the comment in the positions below, in the `///` and the `/** */` form, each next to a twin with `//` or `/* */`. 18 of them went through the formatter and 13 through every rule of RH5xxx, RH7xxx, and RH8xxx, plus RH3201 and RH6025 (245 IDs). The other RH3xxx, RH6xxx, and the RH0xxx, RH1xxx, RH2xxx, and RH4xxx rules were not run here.

Positions run: in front of a statement, a local function, a closing brace, an opening brace of a block, an `else`, an accessor, a parameter, an argument, a query clause, a chain link, an initializer element, a `case` label, the first statement of a section, a using directive, a namespace, and the end of the file; behind an attribute list; detached from the documentation of a member by an ordinary comment or a directive; next to a directive.

**Formatter.** Only three things differ, in the same way in every position run:

1. The blank line below the comment is removed; below the twin it stays, collapsed to one (question 1).
2. A blank line is inserted above a `/** */` that shares its line with the code behind it; above the twin none is, and in front of a closing brace or an `else` the author's is removed (question 2).
3. The text of a `///` comment is rewritten; the twin's is not (question 3).

The same as the twin: the column of the comment, the blank line above a comment that is alone on its line, none behind an opening token or a `case` label, the removed blank line in front of a closing brace, the blank line in front of a region directive, the kept blank line in front of another directive, and the kept one below `/* b */ /// x`.

**Rules.** Different: RH3201 (question 5), RH5020 and RH8303 (question 4), RH8301, RH8304, RH8305, and RH8307 (question 3), RH8302 (question 1), and RH8401, which has no twin and stays as it is: it reports a `///` without XML wherever it stands (RH8401-001). Every other rule run gave the same lines for both. RH8205 and RH8309 already state that they do not report a comment that documents nothing (RH8205-007, RH8309-008).

**Where the specs state it.**

- FMT-DOC-004 to FMT-DOC-011, FMT-DOC-013, and the last non-goal of the FMT-DOC spec: the text of a comment on its own line.
- FMT-BLANK-010: the blank line below. FMT-BLANK-011, FMT-BLANK-018, FMT-BLANK-020: the blank line above, and what is glued to a token.
- RH8301-001, RH8302-001, RH8303-001, RH8304-001, RH8305-001, and RH8307-001 say that a comment on its own line that documents nothing is "not covered", so today's reports there are unspecified. RH5020 leaves documentation comments to RH8303, and RH3201 leaves them to the documentation rules, both as non-goals.
- RH5114-003 states the missing fix already; see *Internal choices*.

## Changed requirements

None yet; the draft waits for the answers.

## Examples for the tests

None yet.

## Examples checked

The five inputs compile (`scripts/compile-fixture.sh`), as does the second input of question 3. Every *Before* is the output of `scripts/format.sh` or `scripts/apply-fix.sh`. Every *After* of the recommended option is the real output for the twin with the comment delimiters put back, except the second one of question 3, where the twin behaves differently by design (a `//` never becomes documentation), and which is *Before* with the comment's text as written. The *After* of 1B is composed from *Before* and 1A. The formatter's results for the inputs are stable in a second run.

## Output questions

Principle P6 (thoenissen/Reihitsu#912) says that a `/** */` that documents nothing is an ordinary block comment. It does not name `///`, and the later decision that treats both forms alike covered comments written behind code only. So these are open. Each option holds for every position in which a comment documents nothing; the inputs show examples, not a complete list.

### 1 · Formatter, and RH8302 · Element documentation headers must not be followed by blank line — the blank line below a comment that documents nothing

Input:

```csharp
using System;

class C
{
    void M(int a)
    {
        a++;

        /** x */

        a--;

        /// y

        a++;

        /// first

        /// second
        a--;
    }

    [Obsolete]

    /** z */

    void A()
    {
    }

    int N(int a,

          /** v */

          int b)
    {
        return a + b;
    }

    /** documents _b */

    int _b;
}
```

Before (`main`): the blank line goes below every comment, and RH8302 reports all six.

```csharp
using System;

class C
{
    void M(int a)
    {
        a++;

        /** x */
        a--;

        /// y
        a++;

        /// first
        /// second
        a--;
    }

    [Obsolete]

    /** z */
    void A()
    {
    }

    int N(int a,

          /** v */
          int b)
    {
        return a + b;
    }

    /** documents _b */
    int _b;
}
```

After, 1A (recommended): the blank line stays, for `///` and `/** */` alike, collapsed to one where there are several. RH8302 reports only the one below `/** documents _b */`.

```csharp
using System;

class C
{
    void M(int a)
    {
        a++;

        /** x */

        a--;

        /// y

        a++;

        /// first

        /// second
        a--;
    }

    [Obsolete]

    /** z */

    void A()
    {
    }

    int N(int a,

          /** v */

          int b)
    {
        return a + b;
    }

    /** documents _b */
    int _b;
}
```

After, 1B: only the `/** */` form changes; the blank line below a `///` comment still goes, and RH8302 reports it.

```csharp
using System;

class C
{
    void M(int a)
    {
        a++;

        /** x */

        a--;

        /// y
        a++;

        /// first
        /// second
        a--;
    }

    [Obsolete]

    /** z */

    void A()
    {
    }

    int N(int a,

          /** v */

          int b)
    {
        return a + b;
    }

    /** documents _b */
    int _b;
}
```

After, 1C: unchanged from today, for the formatter and RH8302.

In every option, a blank line directly in front of a closing brace goes, as below a `//` comment.

Why 1A: the blank line detaches no documentation, and the formatter already keeps it below such a comment written behind code, in both forms.

### 2 · Formatter — the blank line above a `/** */` comment that documents nothing and shares its line with the code behind it

A `///` comment cannot stand there, because it ends its line.

Input:

```csharp
using System;

class C
{
    [Obsolete]
    /** x */ void M(int a)
    {
        a++;
        /** y */ a--;
        N(a,
          /** z */ 2);

        if (a > 0)
        {
            a++;

        /** b */ }

        /** e */ else
        {
            a--;
        }
    }

    void N(int a, int b)
    {
    }

    int _a;
    /** documents _b */ int _b;
}
```

Before (`main`): a blank line is inserted above, or kept.

```csharp
using System;

class C
{
    [Obsolete]

    /** x */ void M(int a)
    {
        a++;

        /** y */ a--;
        N(a,

          /** z */ 2);

        if (a > 0)
        {
            a++;

        /** b */ }

        /** e */ else
        {
            a--;
        }
    }

    void N(int a, int b)
    {
    }

    int _a;

    /** documents _b */ int _b;
}
```

After, 2A (recommended): the blank line above is decided as if the comment were not there, as for `/* */`: none is inserted, the author's stays above a statement, and it goes in front of a closing brace and an `else`. `/** documents _b */` still gets one.

```csharp
using System;

class C
{
    [Obsolete]
    /** x */ void M(int a)
    {
        a++;
        /** y */ a--;
        N(a,
          /** z */ 2);

        if (a > 0)
        {
            a++;
        /** b */ }
        /** e */ else
        {
            a--;
        }
    }

    void N(int a, int b)
    {
    }

    int _a;

    /** documents _b */ int _b;
}
```

After, 2B: unchanged from today.

Why 2A: this is what the formatter writes for `/* y */ a--;`, and P6 asks for the same.

### 3 · Formatter, and RH8301, RH8304, RH8305, RH8307 (the layout of `///` text) — the text of a `///` comment on its own line that documents nothing

- RH8301 · Documentation lines must begin with single space
- RH8304 · XML documentation elements must be on separate lines
- RH8305 · Summary element must span at least three lines
- RH8307 · Content after opening XML tag must be on same line as closing tag

Input:

```csharp
using System;

class C
{
    void M(int a)
    {
        a++;

        ///w
        a--;

        ///<summary>Local.</summary>
        a++;

        /// <summary>One.</summary><remarks>Two
        /// three</remarks>
        a--;
    }

    [Obsolete]

    /// <summary>Behind the attribute list.</summary>
    void A()
    {
    }

    ///<summary>Documents _b.</summary>
    int _b;
}
```

Before (`main`):

```csharp
using System;

class C
{
    void M(int a)
    {
        a++;

        /// w
        a--;

        /// <summary>
        /// Local.
        /// </summary>
        a++;

        /// <summary>
        /// One.
        /// </summary><remarks>
        /// Two
        /// three
        /// </remarks>
        a--;
    }

    [Obsolete]

    /// <summary>
    /// Behind the attribute list.
    /// </summary>
    void A()
    {
    }

    /// <summary>
    /// Documents _b.
    /// </summary>
    int _b;
}
```

RH8301 reports `///w` and both `///<summary>` lines, RH8305 all four summaries, and RH8304 and RH8307 the `<remarks>` element.

After, 3A (recommended): the text stays as written. The four rules report only the comment that documents `_b` (RH8301 and RH8305). RH8401 still reports `///w`.

```csharp
using System;

class C
{
    void M(int a)
    {
        a++;

        ///w
        a--;

        ///<summary>Local.</summary>
        a++;

        /// <summary>One.</summary><remarks>Two
        /// three</remarks>
        a--;
    }

    [Obsolete]

    /// <summary>Behind the attribute list.</summary>
    void A()
    {
    }

    /// <summary>
    /// Documents _b.
    /// </summary>
    int _b;
}
```

After, 3B: unchanged from today, for the formatter and the four rules.

The other side of the boundary, a comment that sorting puts on its own line above its using directive, so that it does not become the documentation of the class. Input:

```csharp
using System.Text; ///<summary>a</summary>
using System.Linq;

class C
{
    int _a;
}
```

Before (`main`), and after 3B:

```csharp
using System.Linq;

/// <summary>
/// a
/// </summary>
using System.Text;

class C
{
    int _a;
}
```

After, 3A: it moves as today, and its text stays as written.

```csharp
using System.Linq;

///<summary>a</summary>
using System.Text;

class C
{
    int _a;
}
```

Why 3A: the text is no documentation, and the formatter already leaves it as written behind code; a `//` comment with the same text stays as written too.

### 4 · RH8303 · Element documentation header must be preceded by blank line, and RH5020 · Comments should be preceded by a blank line — which rule asks for the blank line above a comment that documents nothing

Input, with today's reports (`main`); RH5020 reports nothing:

```csharp
class C
{
    void M(int a)
    {
        a++;
        {|RH8303:///|} <c>x</c>
        /// more
        a--;
        {|RH8303:/**|} y */
        a++;
        {|RH8303:/**|} z */ a--;

        switch (a)
        {
            case 1:
                {|RH8303:/**|} first */
                a++;
                break;
        }
    }

    int _a;
    {|RH8303:/**|} documents _b */
    int _b;
}
```

After, 4A (recommended): RH5020 reports the comment, on its first line, exactly where it reports a `//` or `/* */` comment. RH8303 reports only a comment that documents a declaration. The first comment behind a `case` label is no longer reported; the formatter writes no blank line there.

```csharp
class C
{
    void M(int a)
    {
        a++;
        {|RH5020:/// <c>x</c>|}
        /// more
        a--;
        {|RH5020:/** y */|}
        a++;
        {|RH5020:/** z */|} a--;

        switch (a)
        {
            case 1:
                /** first */
                a++;
                break;
        }
    }

    int _a;
    {|RH8303:/**|} documents _b */
    int _b;
}
```

After, 4B: unchanged from today: RH8303 reports all five. With 2A, it no longer reports `/** z */ a--;`, because the formatter then writes no blank line there.

After, 4C: only `/** documents _b */` is reported, by RH8303. The formatter still inserts the blank line above the other comments, and no rule asks for it.

In 4A and 4B the fix inserts one blank line above the reported comment, as today.

Why 4A: the comment is an ordinary one, and RH5020 is the rule for ordinary comments; it already reports `/* z */ a--;`.

### 5 · RH3201 · Comments must contain text — an empty `///` or `/** */` comment that documents nothing

This holds behind code as well as on a line of its own.

Input:

```csharp
class C
{
    void M(int a)
    {
        a++; ///
        a--;

        ///
        a++;

        /** */
        a--;
    }

    /** */
    int _a;
}
```

Before (`main`): RH3201 reports nothing. RH8401 (Single-line comments must not use documentation style slashes) reports both `///`; its fix writes `//`, which RH3201 then reports. No rule reports the empty `/** */`.

After, 5A (recommended): RH3201 reports the three comments in `M`, as it reports `//` and `/* */` there. RH8401 still reports both `///`. The empty `/** */` that documents `_a` is not reported.

```csharp
class C
{
    void M(int a)
    {
        a++; {|RH3201:///|}
        a--;

        {|RH3201:///|}
        a++;

        {|RH3201:/** */|}
        a--;
    }

    /** */
    int _a;
}
```

The RH3201 fix removes them:

```csharp
class C
{
    void M(int a)
    {
        a++;
        a--;

        a++;

        a--;
    }

    /** */
    int _a;
}
```

After, 5B: unchanged from today.

Why 5A: an empty comment says nothing, whatever its delimiters, and an empty `/** */` in a body is reported by no rule today.

## Internal choices

- **RH5114 needs no question.** `using System; /** first */ using System.Linq;` is reported and gets no fix. RH5114-003 states the fix without an exception and keeps a comment behind the previous directive on that directive's line, so it demands exactly one output: `using System; /** first */`, line break, `using System.Linq;`. That is a bug against an unchanged requirement, and P6 decides it too (thoenissen/Reihitsu#1122). The comment stays behind the first directive, so it can never become the documentation of a type. I would add the `/** */` case to the example of RH5114-003 as a clarification. Alternative: ask it as a sixth question.
- **One change doc** for questions 1 to 5, since they share one cause. Issue #1077 asks for none, but it is agent-filed, and the answers change stated requirements. Alternative: none for a pure "all as today".
- **FMT-DOC-003, FMT-DOC-014, and FMT-BLANK-018 become statements about the comment, not about its place.** On 1A, 2A, and 3A, "documents nothing" alone decides text and blank lines, and "behind other source text" only decides the line the comment stands on. Alternative: a second set of requirements for comments on their own line.
- **A `///` run on its own line keeps its columns rule:** each line goes to the column of the code, as today and as for `//` lines. No output changes, so it is not asked.

## Follow-up candidates

_None._

## Notes

- `sdd/work/undocumenting-comment-own-line/00-lead.md` lists `///w` as becoming `/// w` and the blank line below `///w` as removed; both reproduce. Its item 2 names RH8302 and RH8305 only; RH8301, RH8303, RH8304, RH8307, RH5020, and RH3201 differ too.
- The prompt and `00-lead.md` carry no intended fix or hoped-for verdict that I had to set aside.
- With 3A and 4A, no Reihitsu layout rule judges the text of a `/// <summary>` in a body any more. Whether such a comment should be reported at all is a new rule and is not proposed here.
- Not run: the documentation mode `None`, which the scripts do not offer. By reading the code, RH5020 reports by trivia kind, so in that mode it already reports a `///` or `/** */` on its own line; 4A would make the verdict the same in every mode, as SHARED-COMMENT-001 asks.
