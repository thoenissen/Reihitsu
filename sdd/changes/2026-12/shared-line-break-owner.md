# A member that shares its line: one rule for the separation, a comment in the gap included

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-FIX-007, SHARED-ATTR-026 (new), SHARED-GETONLY-008, RH3202-002 (clarified), RH5417-003 (clarified), RH5110-006 (reference only) |

## What

Two changes to how a code fix separates the member it changes from another member on its line (SHARED-FIX-007, *Shared line*):

- **The attribute-placement fixes** (RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5525) give every line they start between the fixed member and a member on its line the indentation of the declaration's nesting depth, in spaces — in front of the member and behind it, whatever whitespace the line started with and whatever the line begins with (SHARED-ATTR-026). Until now, the member behind the declaration repeated the whitespace of the list's line, a tab included, and was not separated at all on a line that begins with a type's header; the member in front already got the depth.
- **A comment in the gap** between the changed member and a member on its line, on one line of the text, no longer keeps them on one line, for every fix that separates members. The line break goes where the trivia of the token in front of the gap ends and the trivia of the token behind it begins: an ordinary comment stays behind the code in front of it, and a documentation comment, where the document is parsed with documentation comments, goes to the next line with the member it documents. The RH3209 and RH3210 fixes, withheld for such a gap until now, are offered (SHARED-GETONLY-008).

The conditions under which a member fix separates members — when two members share a line, that the line has to begin with a member, where the separated code starts, and where a comment in the gap goes — are stated once, in SHARED-FIX-007. RH3202-002, RH5417-003, SHARED-GETONLY-008, and RH5110-006 refer to it instead of restating the condition.

A gap whose only line break lies inside the text of a multi-line comment is not changed: SHARED-GETONLY-008 still withholds the RH3209 and RH3210 fixes for it, and SHARED-FIX-007 leaves it unspecified for the other fixes. Whether the members across such a comment share a line is the subject of thoenissen/Reihitsu#2074.

## Why

The line break in front of a member that shares its line was written by two owners, which disagreed (thoenissen/Reihitsu#1775): a shared helper, which repeats the whitespace of the member's line and separates only across whitespace on a line that begins with a member, and a branch of the attribute-placement fixes, which separates the member in front on any line and indents with the declaration's depth. The attribute fixes then used the helper for the member behind, so one fix wrote the depth on one side of the member and the line's whitespace on the other, and left a tab-indented or misindented sibling four columns off the declaration it follows.

A comment between the two members kept them on one line for most fixes, which contradicts SHARED-FIX-007, while the formatter separates them; the RH3209 and RH3210 fixes were withheld for the same input. Formatting the document already decides where such a comment goes — it stays with the token whose trivia holds it — so the fix's result can follow it and stay final, without giving up the fix.

## Visible output changes

Every *before* below is the output of `main` (09320fb), produced with `scripts/apply-fix.sh`, the same under LF and CRLF. Every *after* agrees with `scripts/format.sh` on the input in the lines the fix writes; formatting also expands the `{ }` bodies and inserts blank lines in front of a documentation comment, which the fixes do not (SHARED-FIX-006).

### An attribute-placement fix and the member behind the declaration, on a line off its depth

The same holds for every attribute-placement fix named under *What*. In the second input, `→` stands for a tab.

```csharp
class C
{
        int _x; [A] C() { }
}

class D
{
        [A] D() { } int _y;
}
```

```text
class C
{
→int _x; [A] C() { }
}

class D
{
→[A] D() { } int _y;
}
```

Before:

```csharp
class C
{
        int _x;
    [A]
    C() { }
}

class D
{
        [A]
    D() { }
        int _y;
}
```

```text
class C
{
→int _x;
    [A]
    C() { }
}

class D
{
→[A]
    D() { }
→int _y;
}
```

After — `_y` starts at the depth of the class body, as the declaration does; the class `C` side is unchanged:

```csharp
class C
{
        int _x;
    [A]
    C() { }
}

class D
{
        [A]
    D() { }
    int _y;
}
```

```text
class C
{
→int _x;
    [A]
    C() { }
}

class D
{
→[A]
    D() { }
    int _y;
}
```

### An attribute-placement fix on a type written on one line

```csharp
namespace N
{
    class C { int _x; [A] C() { } }

    class D { [A] D() { } int _y; }
}
```

Before:

```csharp
namespace N
{
    class C { int _x;
        [A]
        C() { } }

    class D { [A]
        D() { } int _y; }
}
```

After — the member behind the declaration is separated as the member in front of the list already was:

```csharp
namespace N
{
    class C { int _x;
        [A]
        C() { } }

    class D { [A]
        D() { }
        int _y; }
}
```

### A comment in the gap

The same holds for every fix that separates the member it changes from a member on its line: RH2001, RH3202, RH3203, RH3205, RH3206, RH3207, RH3209, RH3210, RH5110, RH5111, RH5113, RH5401, RH5404, RH5408, RH5412, RH5413, RH5414, RH5415, RH5416, RH5417, RH5418, RH5419, and the attribute-placement fixes.

RH3202:

```csharp
class C
{
    int _a; int M() => 1; /* c */ int _b;

    int _c; /* d */ int N() => 2;
}
```

Before:

```csharp
class C
{
    int _a;
    int M()
    {
        return 1;
    } /* c */ int _b;

    int _c; /* d */ int N()
                    {
                        return 2;
                    }
}
```

After:

```csharp
class C
{
    int _a;
    int M()
    {
        return 1;
    } /* c */
    int _b;

    int _c; /* d */
    int N()
    {
        return 2;
    }
}
```

RH5417:

```csharp
class C
{
    void M() { } /* c */ int _x;

    int _y; /* d */ void P() { }
}
```

Before:

```csharp
class C
{
    void M()
    {
    } /* c */ int _x;

    int _y; /* d */ void P()
                    {
                    }
}
```

After:

```csharp
class C
{
    void M()
    {
    } /* c */
    int _x;

    int _y; /* d */
    void P()
    {
    }
}
```

RH5110:

```csharp
class C
{
    int _a; class D<T> where T : class { int _x; } /* c */ int _b;
}
```

Before:

```csharp
class C
{
    int _a;
    class D<T>
        where T : class
    {
        int _x;
    } /* c */ int _b;
}
```

After:

```csharp
class C
{
    int _a;
    class D<T>
        where T : class
    {
        int _x;
    } /* c */
    int _b;
}
```

RH5511:

```csharp
class C
{
    int _x; /* c */ [A] C() { } /* d */ int _y;
}
```

Before:

```csharp
class C
{
    int _x; /* c */ [A]
    C() { } /* d */ int _y;
}
```

After:

```csharp
class C
{
    int _x; /* c */
    [A]
    C() { } /* d */
    int _y;
}
```

RH3209 (and RH3210 for an indexer) — before, no code fix is offered:

```csharp
class C
{
    public int A { get => 1; } /* c */ public int B => 2;

    public int D => 3; /* c */ public int E { get => 4; }
}
```

After:

```csharp
class C
{
    public int A => 1; /* c */
    public int B => 2;

    public int D => 3; /* c */
    public int E => 4;
}
```

### A documentation comment in the gap

Where the document is parsed with documentation comments, `/** c */` belongs to the member behind it and goes to the next line with it. RH3202:

```csharp
class C
{
    int _a; int M() => 1; /** c */ int _b;

    int _c; /** d */ int N() => 2;
}
```

Before:

```csharp
class C
{
    int _a;
    int M()
    {
        return 1;
    } /** c */ int _b;

    int _c; /** d */ int N()
            {
                return 2;
            }
}
```

After:

```csharp
class C
{
    int _a;
    int M()
    {
        return 1;
    }
    /** c */ int _b;

    int _c;
    /** d */ int N()
    {
        return 2;
    }
}
```

RH3209 — before, no code fix is offered:

```csharp
class C
{
    public int A { get => 1; } /** c */ public int B => 2;

    public int D => 3; /** c */ public int E { get => 4; }
}
```

After:

```csharp
class C
{
    public int A => 1;
    /** c */ public int B => 2;

    public int D => 3;
    /** c */ public int E => 4;
}
```

The same holds for the attribute-placement fixes, on both sides of the member. RH5511:

```csharp
class C
{
    int _x; /** c */ [A] C() { } /** d */ int _y;
}
```

Before:

```csharp
class C
{
    int _x; /** c */ [A]
    C() { } /** d */ int _y;
}
```

After:

```csharp
class C
{
    int _x;
    /** c */ [A]
    C() { }
    /** d */ int _y;
}
```

An ordinary comment and a documentation comment in one gap are separated between them. RH3202:

```csharp
class C
{
    int M() => 1; /* c */ /** d */ int _b;
}
```

Before:

```csharp
class C
{
    int M()
    {
        return 1;
    } /* c */ /** d */ int _b;
}
```

After:

```csharp
class C
{
    int M()
    {
        return 1;
    } /* c */
    /** d */ int _b;
}
```

Where the document is parsed without documentation comments, `/** c */` is an ordinary comment and stays behind the code in front of it, as `/* c */` does above.

### RH3209 and RH3210 with a comment in the gap on a line that does not begin with a member

Before, no code fix is offered:

```csharp
namespace N
{
    class C { private int _value; /* c */ public int A { get => _value; } }
}
```

After — the fix is offered, and the members stay on their line, as they do without the comment:

```csharp
namespace N
{
    class C { private int _value; /* c */ public int A => _value; }
}
```

No rule page changes: each case is a corner case of a fix that the pages do not describe.

## Decisions

### The attribute-placement fixes indent the separated member by depth (maintainer, this run)

Asked which column a member gets that an attribute-placement fix separates from a member on its line, the maintainer chose the recommended option (1B): every line the fix starts gets the declaration's nesting depth in spaces, in front of the member and behind it, on every line. The member behind the declaration changes; the member in front keeps the output of `main`. Rejected were repeating the whitespace of the line, as the other member fixes do, which would also change the member in front and leave nothing separated on a line that begins with a type's header (1A), and keeping `main`'s output (1C).

### A comment in the gap does not keep the members on one line (maintainer, this run)

Asked what a fix does with a comment between the member it changes and a member on its line, the maintainer chose the recommended option (2A): the members are separated, the comment stays behind the code in front of it, as formatting the document writes, for every fix that separates members, and the RH3209 and RH3210 fixes are offered. Rejected were withholding every such fix (2B) and keeping the members on one line (2C).

### A documentation comment goes with the member it documents (maintainer, this run)

Asked where a documentation comment `/** c */` in the gap goes, where the document is parsed with documentation comments, the maintainer chose the recommended option (3A): it goes onto the next line with the member it documents, as formatting the document puts it, for every fix that separates members, the attribute-placement fixes included, on both sides of the member (RH5511: `int _x; /** c */ [A] C() { } /** d */ int _y;` gives `int _x;` / `/** c */ [A]` / `C() { }` / `/** d */ int _y;`). Rejected was keeping the comment behind the code in front of it, as an ordinary comment stays (3B), which formatting the document then changes again. The rule is stated by its cause — the line break goes where the trivia of the token in front ends and the trivia of the token behind begins — so an ordinary comment and a documentation comment each stay with the token that owns them, also in one gap.

### A comment in the gap on a line that does not begin with a member (follows from 2A)

Answer 2A treats a comment in the gap as a gap like whitespace, and gives up no fix for it. On a line that does not begin with a member, a whitespace gap keeps the members where they are, so a comment there does the same, and the RH3209 and RH3210 fixes are offered for it as for the whitespace gap. Withholding the fix there was rejected: it is the only other output, and it gives up the fix that answer 2A keeps.

### A multi-line comment in the gap is left as it is (maintainer, this run)

Asked whether two members joined only across a multi-line comment — the only line break in the gap lies inside the comment's text — are declared unsupported, the maintainer chose not to declare it (4B). Such a gap keeps the behavior of `main`: the RH3209 and RH3210 fixes stay withheld (SHARED-GETONLY-008), and SHARED-FIX-007 does not decide it for the other fixes. Whether the members across such a comment share a line is decided in thoenissen/Reihitsu#2074, where the formatter's side of the same question is open. Rejected was refusing the shape in the formatter and in every fix that formats it (4A).

### Where the requirements live

The conditions of a shared line are stated once, in SHARED-FIX-007; RH3202-002, RH5417-003, SHARED-GETONLY-008, and RH5110-006 refer to it. The attribute-placement fixes, which differ in the column and in not requiring a member at the start of the line, get SHARED-ATTR-026 in the shared spec of those rules.

## Alternatives considered

- **Repeat the line's whitespace in the attribute-placement fixes too (1A)** — rejected by the maintainer: the attribute or the separated member would stay four columns off its declaration in a line indented off its depth.
- **Withhold every fix for a comment in the gap (2B)** — rejected by the maintainer: it gives up a fix whose result formatting the document already decides.
- **Keep the members on one line across a comment (2C)** — rejected by the maintainer: it leaves the shape SHARED-FIX-007 forbids, which formatting the document then changes.
- **Keep a documentation comment behind the code in front of it (3B)** — rejected by the maintainer: formatting the document moves it onto the line of the member it documents, so the fix's result would not be final.
- **Declare two members joined only across a multi-line comment unsupported (4A)** — rejected by the maintainer: the shape stays as on `main`, and thoenissen/Reihitsu#2074 decides it.
- **Keep the condition restated in each rule's spec** — rejected: four restatements of one rule drift apart, as the disagreement this change resolves shows.
