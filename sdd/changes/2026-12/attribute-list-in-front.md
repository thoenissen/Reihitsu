# The own-line attribute rules report a list behind code on its line, and code behind an empty statement starts its own line

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-ATTR-005, SHARED-ATTR-024, SHARED-ATTR-026, SHARED-ATTR-031, SHARED-ATTR-032 and, of RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5525, RH5527, and RH5530, the requirement on what is reported (`-001`) and the one on what the fix writes (RH5513-004, RH5530-004, otherwise `-003`) (changed); RH5513-005, RH5527-004 (changed); FMT-BREAK-006, FMT-BREAK-007, FMT-BREAK-035, SHARED-DIAG-010 (changed); SHARED-ATTR-033 (added); clarified: SHARED-ATTR-008, SHARED-ATTR-029, SHARED-FIX-007, FMT-BREAK-027, FMT-BREAK-069, FMT-SPACE-042, RH5103-001, RH5103-004 |
| Depends on | [RH5114, RH5501, and RH5503 report a header element behind another one on its line](header-element-diagnostics.md) |

## What

The twelve rules that require the attribute list of a declaration on its own line — RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5525, RH5527, and RH5530 — compared the list only with the code behind it. They now also report the first list of a declaration that shares its line with the code in front of it, whatever that code is: a directive, a namespace's head, brace, or end, a type, a member, an accessor, an enum member with its comma, an opening brace, a statement, an empty statement (`;`) included, or a `case` or `default` label. The list of a local function behind a `goto` label and the lists of an auto-property on one line are not reported.

The fix starts the list on its own line, at the indentation of its declaration, and where the declaration shares the line of the list as well, starts it on the next line in the same application.

As for RH5501 and RH5503, a comment between the code in front and the list does not hide the diagnostic, and the fix is withheld until the comment is moved (SHARED-FIX-017).

Inside an initializer or an anonymous object, the list is reported, and no fix is offered for any list of a declaration that stands behind code on its line (SHARED-ATTR-033).

The formatter now starts a new line behind an empty statement: in a block, in a switch section, and in top-level code, there also for a type, a delegate, and a namespace. An empty statement behind another statement stays on that statement's line, as before, also behind an empty one: empty statements in a row stay together (`;;`), and only other code behind them starts a new line. The formatter thus no longer keeps a line on which RH5103 reports a statement behind an empty one, so RH5103 is no exception of SHARED-DIAG-010 any more; what RH5103 reports and fixes does not change.

RH5523, which asks for the attribute list of a parameter on the parameter's line, does not change.

## Why

The rules ask for a line of the list's own, and a list behind other code does not have one. The formatter already starts every such list on its own line (FMT-BREAK-027), except behind an empty statement, so the silence was the rules' own gap ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). Behind an empty statement, the formatter left whatever followed on the line. The maintainer wants the list reported there too, so the formatter has to write what the rules ask for (SHARED-DIAG-010). RH5501 and RH5503 already compare both sides, and the maintainer asked for the same in the other rules. The issue is thoenissen/Reihitsu#2542.

## Visible output changes

A diagnostic is shown as the reported span; `A` is an attribute class. Every output before was checked on `main`.

### 1. A list behind the element in front of it is reported

```csharp
// input
using System; [A]
class B
{
} [A]
class D
{
    int _a; [A]
    int _b;

    int P
    {
        get => 1; [A]
        set
        {
        }
    }
}

enum E
{
    V, [A]
    W
}
```

Before: not reported.

```csharp
// after: reported
using System; {|RH5505:[A]|}
class B
{
} {|RH5505:[A]|}
class D
{
    int _a; {|RH5517:[A]|}
    int _b;

    int P
    {
        get => 1; {|RH5530:[A]|}
        set
        {
        }
    }
}

enum E
{
    V, {|RH5517:[A]|}
    W
}
```

```csharp
// after: the code fixes
using System;
[A]
class B
{
}
[A]
class D
{
    int _a;
    [A]
    int _b;

    int P
    {
        get => 1;
        [A]
        set
        {
        }
    }
}

enum E
{
    V,
    [A]
    W
}
```

Unchanged: the lists of an auto-property on one line, `int R { [A] get; [A] set; }`, and the list of a local function behind a `goto` label, `x: [A]`, are not reported.

### 2. A list behind an opening brace is reported

```csharp
// input
class D { [A]
    int _a;

    int Q { [A]
        get => 1;
    }
}
```

Before: not reported by the attribute rules.

```csharp
// after: reported
class D { {|RH5517:[A]|}
    int _a;

    int Q { {|RH5530:[A]|}
        get => 1;
    }
}
```

```csharp
// after: the code fixes
class D {
    [A]
    int _a;

    int Q {
        [A]
        get => 1;
    }
}
```

### 3. The list of a local function behind a statement or a `case` label is reported

```csharp
// input
class C
{
    void M(int i)
    {
        i++; [A]
        void K()
        {
        }

        switch (i)
        {
            case 1: [A]
                void L()
                {
                }

                break;
        }
    }
}
```

Before: not reported by the attribute rules; RH5103 reports `K`.

```csharp
// after: reported by RH5513; RH5103 still reports `K`
class C
{
    void M(int i)
    {
        i++; {|RH5513:[A]|}
        void K()
        {
        }

        switch (i)
        {
            case 1: {|RH5513:[A]|}
                void L()
                {
                }

                break;
        }
    }
}
```

```csharp
// after: the code fix, applied to both
class C
{
    void M(int i)
    {
        i++;
        [A]
        void K()
        {
        }

        switch (i)
        {
            case 1:
                [A]
                void L()
                {
                }

                break;
        }
    }
}
```

RH5527 gives the same outputs for a `return:` list.

### 4. A list behind a namespace's brace and behind a top-level statement is reported

```csharp
// input
namespace N { [A]
    class C
    {
    }
}

namespace M
{
} [A]
class D
{
}
```

```csharp
// input: another file
int i = 0;
i++; [A]
class C
{
}
```

Before: not reported.

```csharp
// after: reported
namespace N { {|RH5505:[A]|}
    class C
    {
    }
}

namespace M
{
} {|RH5505:[A]|}
class D
{
}
```

```csharp
// after: reported
int i = 0;
i++; {|RH5505:[A]|}
class C
{
}
```

```csharp
// after: the code fix
namespace N {
    [A]
    class C
    {
    }
}

namespace M
{
}
[A]
class D
{
}
```

```csharp
// after: the code fix
int i = 0;
i++;
[A]
class C
{
}
```

### 5. A list behind an empty statement is reported

```csharp
// input
class C
{
    void M(int i)
    {
        ; [A]
        void L()
        {
        }

        i++; ; [A]
        void N()
        {
        }

        while (i > 9) ; [A]
        void O()
        {
        }

        switch (i)
        {
            case 1: ; [A]
                void P()
                {
                }

                break;
        }
    }
}
```

Before: not reported by the attribute rules.

```csharp
// after: reported
class C
{
    void M(int i)
    {
        ; {|RH5513:[A]|}
        void L()
        {
        }

        i++; ; {|RH5513:[A]|}
        void N()
        {
        }

        while (i > 9) ; {|RH5513:[A]|}
        void O()
        {
        }

        switch (i)
        {
            case 1: ; {|RH5513:[A]|}
                void P()
                {
                }

                break;
        }
    }
}
```

```csharp
// after: the code fix, applied to every diagnostic
class C
{
    void M(int i)
    {
        ;
        [A]
        void L()
        {
        }

        i++; ;
        [A]
        void N()
        {
        }

        while (i > 9) ;
        [A]
        void O()
        {
        }

        switch (i)
        {
            case 1: ;
                [A]
                void P()
                {
                }

                break;
        }
    }
}
```

The same holds in top-level code, there also in front of a type: `; [A]` above `class C` is reported by RH5505.

### 6. The fix for a list that shares its line on both sides

This applies to lists that were reported before already, because the declaration stands behind them on their line. Before and after, each list is reported once. Before, the fix broke the line only behind such a list, whatever stood in front of it; now it also starts the list on its own line, wherever change 1 to 5 reports the list for the code in front of it. Two kinds of lists got both line breaks before already and keep their result: a list behind another member of the same type, namespace, or file, such as `int _a; [A] int _b;`, and a list of the file behind a directive (RH5501, RH5503). The list behind a `goto` label keeps its place behind the label.

A directive, an accessor, an accessor list's brace, a statement, a `case` or `default` label, and a block's brace in front of the list:

```csharp
// input
using System; [A] class B
{
    int P
    {
        get => 1; [A] set { }
    }

    int Q { [A] get => 1;
    }

    void M(int i)
    {
        i++; [A] void K() { }

        switch (i)
        {
            case 1: [A] void L() { }
                break;
            default: [A] void N() { }
                break;
        }

        { [A] void O() { }
        }
    }
}
```

```csharp
// before: the code fixes
using System; [A]
class B
{
    int P
    {
        get => 1; [A]
        set { }
    }

    int Q { [A]
        get => 1;
    }

    void M(int i)
    {
        i++; [A]
        void K() { }

        switch (i)
        {
            case 1: [A]
                void L() { }
                break;
            default: [A]
                void N() { }
                break;
        }

        { [A]
            void O() { }
        }
    }
}
```

```csharp
// after: the code fixes
using System;
[A]
class B
{
    int P
    {
        get => 1;
        [A]
        set { }
    }

    int Q {
        [A]
        get => 1;
    }

    void M(int i)
    {
        i++;
        [A]
        void K() { }

        switch (i)
        {
            case 1:
                [A]
                void L() { }
                break;
            default:
                [A]
                void N() { }
                break;
        }

        {
            [A]
            void O() { }
        }
    }
}
```

The head of a file-scoped namespace in front of the list:

```csharp
// input
namespace N; [A] class C
{
}
```

```csharp
// before: the code fix
namespace N; [A]
class C
{
}
```

```csharp
// after: the code fix
namespace N;
[A]
class C
{
}
```

A top-level statement in front of the list of a local function:

```csharp
// input
int i = 0;
i++; [A] void K() { }
```

```csharp
// before: the code fix
int i = 0;
i++; [A]
void K() { }
```

```csharp
// after: the code fix
int i = 0;
i++;
[A]
void K() { }
```

The comma of an enum member, and the brace of a type and of a namespace:

```csharp
// input
enum E
{
    V, [A] W
}

class F { [A] int _b; }

namespace N { [A] class G
    {
    }
}
```

```csharp
// before: the code fix
enum E
{
    V, [A]
    W
}

class F { [A]
    int _b; }

namespace N { [A]
    class G
    {
    }
}
```

```csharp
// after: the code fix
enum E
{
    V,
    [A]
    W
}

class F {
    [A]
    int _b; }

namespace N {
    [A]
    class G
    {
    }
}
```

RH5527 gives the same outputs for a `return:` list. Behind an empty statement, `; [A] void P()` gave `; [A]` above `void P()` and now gives `;`, `[A]`, and `void P()`, each on its own line.

### 7. A comment or skipped text on the line

```csharp
// input
class C
{
    int _a; /* c */ [A]
    int _b;

    int _c; [A] // d
    int _d;
}
```

Before: not reported.

After: both lists are reported by RH5517, and no code fix is offered until RH5104's fix or the user has moved the comment.

A documentation comment that documents the declaration does not withhold the fix and moves with the list:

```csharp
// input
enum E
{
    V, /** <summary>W</summary> */ [A]
    W
}
```

```csharp
// after: the code fix
enum E
{
    V,
    /** <summary>W</summary> */ [A]
    W
}
```

The same comment moves with the list where the declaration stands behind the list on its line; before, the fix of `V, /** <summary>W</summary> */ [A] W` left the comment and the list behind `V,`.

Where a list spans lines, has its declaration behind its closing bracket, and shares the line of its opening bracket with a comment, the fix is no longer offered if it would now break the line in front of the list as well (change 6), because that would split the comment's line:

```csharp
// input
using System; [A( // c
    1)] class C
{
}
```

```csharp
// before: the code fix
using System; [A( // c
    1)]
class C
{
}
```

After: RH5505 reports the list as before, and no code fix is offered.

Text the parser skipped because of a syntax error withholds the fix as well when it stands in a gap in which the fix would break the line in front of a list:

```csharp
// input
class C
{
    int _b; ) [return: A]
    [B] int N() => 0;

    int _c; ) [B] int O() => 0;
}
```

```csharp
// before: the code fix of RH5513
class C
{
    int _b; )
    [return: A]
    [B]
    int N() => 0;

    int _c; )
    [B]
    int O() => 0;
}
```

After: RH5513 reports both `[B]` as before, and no code fix is offered.

### 8. No fix inside an initializer

```csharp
// input
class C
{
    System.Action[] _a =
    {
        () =>
        { [A] void L()
            {
            }
        }
    };
}
```

Before and after, RH5513 reports the list.

```csharp
// before: the code fix
class C
{
    System.Action[] _a =
    {
        () =>
        { [A]
          void L()
            {
            }
        }
    };
}
```

After: no code fix is offered. With the declaration on the next line, the list was not reported before; it is now reported, without a fix.

The fix is also withheld for a second list of such a declaration and behind a `goto` label:

```csharp
// input
class C
{
    System.Action[] _a =
    {
        () =>
        { [A]
          [B] void L()
            {
            }
        },
        () =>
        {
            goto x;
            x: [A] void L()
            {
            }
        }
    };
}
```

Before, RH5513 reported `[B]` and the list behind `x:`; after, it also reports the first `[A]`.

```csharp
// before: the code fix
class C
{
    System.Action[] _a =
    {
        () =>
        { [A]
          [B]
          void L()
            {
            }
        },
        () =>
        {
            goto x;
            x: [A]
               void L()
            {
            }
        }
    };
}
```

After: no code fix is offered.

### 9. The formatter starts a new line behind an empty statement

```csharp
// input
class C
{
    void M(int i)
    {
        ; [A]
        void L()
        {
        }

        ; void Q()
        {
        }

        ; i++;
        i++; ;
        i++; ; i--;
        ; /* c */ i++;
        ; { if (i == 1) { i--; } }

        switch (i)
        {
            case 1: ; break;
        }
    }
}
```

```csharp
// before
class C
{
    void M(int i)
    {
        ; [A]
        void L()
        {
        }

        ; void Q()
        {
        }

        ; i++;
        i++;;
        i++;; i--;
        ; /* c */ i++;
        ; {
            if (i == 1)
            {
                i--;
            }
        }

        switch (i)
        {
            case 1: ; break;
        }
    }
}
```

```csharp
// after
class C
{
    void M(int i)
    {
        ;
        [A]
        void L()
        {
        }

        ;
        void Q()
        {
        }

        ;
        i++;
        i++;;
        i++;;
        i--;
        ; /* c */
        i++;
        ;
        {
            if (i == 1)
            {
                i--;
            }
        }

        switch (i)
        {
            case 1: ;
                break;
        }
    }
}
```

A comment behind the `;` stays on that line, also a documentation comment in front of a local function, `; /** d */ void Q()`, which documents nothing there.

The `{` of a block behind an empty statement started its own line before only for some contents, and for others only in a second run; it now always does.

In top-level code, every statement behind an empty one starts its own line, also one that a block separated before already, such as a declaration, an `if`, or a `return`; there, no blank line is added:

```csharp
// input
int i = 0;
; i++;
; int j = 1;
; if (i > j)
{
    i--;
}
; return;
```

Before: unchanged from the input.

```csharp
// after
int i = 0;
;
i++;
;
int j = 1;
;
if (i > j)
{
    i--;
}
;
return;
```

A type, a delegate, or a namespace behind an empty top-level statement also gets the blank line that every declaration behind the top-level statements gets (FMT-BLANK-021):

```csharp
// input
using System;

Console.WriteLine("a"); ; class C { int _a; }
```

```csharp
// before
using System;

Console.WriteLine("a");; class C
{
    int _a;
}
```

```csharp
// after
using System;

Console.WriteLine("a");;

class C
{
    int _a;
}
```

Empty statements in a row stay together, in a block, in a switch section, and in top-level code:

```csharp
// input
class C
{
    void M(int i)
    {
        ; ;
        i++; ; ;
        i--; ; ; i++;
    }
}
```

```csharp
// before
class C
{
    void M(int i)
    {
        ;;
        i++;;;
        i--;;; i++;
    }
}
```

```csharp
// after
class C
{
    void M(int i)
    {
        ;;
        i++;;;
        i--;;;
        i++;
    }
}
```

Unchanged: a pair for which a requirement of FMT-BLANK asks for a blank line, such as `; return 1;` in a block or a switch section, was already split, and the empty first statement of a switch section stays on the label's line (FMT-BREAK-035).

### 10. The code fixes that format code around an empty statement

Every code fix that lays out a node through the formatter writes the new line for each empty statement between the tokens it lays out. The fixes of RH5417 and RH5403 lay out the statements of a body:

```csharp
// input
class C
{
    void M(int i) { ; i++; }

    void N(int i)
    {
        if (i > 0) { ; i++; }
    }
}
```

```csharp
// before: the code fixes
class C
{
    void M(int i)
    {
        ; i++;
    }

    void N(int i)
    {
        if (i > 0)
        {
            ; i++;
        }
    }
}
```

```csharp
// after: the code fixes
class C
{
    void M(int i)
    {
        ;
        i++;
    }

    void N(int i)
    {
        if (i > 0)
        {
            ;
            i++;
        }
    }
}
```

A fix that keeps the code inside a construct as written, such as that of RH5404 for the members of a type, keeps the line there.

### 11. The rule pages

*How to fix it* on the pages of the twelve rules names both sides of the list. RH5505, before:

```text
Move the class declaration onto the line after the attribute list, leaving the attribute alone on its own line. A code fix is offered and performs that edit for you.
```

After:

```text
Put the attribute list on a line of its own: move the class declaration onto the line after it, and if other code stands in front of the list on its line, move the list onto the line after that code. A code fix is offered and performs these edits for you.
```

The other eleven pages differ only in what moves: "the struct declaration", "the enum declaration", "the constructor declaration", "the method declaration" (RH5513 and RH5527), "the property declaration", "the field declaration", "the event declaration", "the interface declaration", "the delegate declaration", and "the accessor keyword" (RH5530).

## Decisions

The maintainer answered eight output questions, in three rounds. Every answer is the recommended option, except the one about a list behind an empty statement.

### A list behind the element in front of it is reported (maintainer, question 1)

The outputs of visible output change 1, and of change 6 for a directive, the head of a file-scoped namespace, an accessor, and an enum member: the fix breaks the line on both sides where the list shares it on both. A directive in front of a top-level local function counts as well.

### The first list behind an opening brace is reported (maintainer, question 2)

The outputs of visible output change 2, and of change 6 for the brace of a type, an accessor list, and a block. The question of where the brace belongs stays with the rules that report it, such as RH5404: the fix moves the list and leaves the brace.

### The list of a local function is reported behind a statement and a `case` label (maintainer, question 3)

The outputs of visible output change 3, and of change 6 for a statement and a `case` or `default` label. A local function behind a statement gets two diagnostics, RH5103 and that of the attribute rule, because the attribute rule must not depend on RH5103 being turned on.

### A list behind a namespace's brace and a top-level statement is reported (maintainer)

The outputs of visible output change 4, and of change 6 for the namespace on one line. Every place in front of a declaration then gets the same answer.

### A list behind an empty statement is reported, and the formatter follows (maintainer)

The outputs of visible output change 5. The recommendation was to leave these lists unreported, because the formatter kept them on the line. The maintainer decided that all these lists are reported and that the formatter is adjusted. The list behind a `goto` label stays unreported.

### Everything behind an empty statement starts its own line (maintainer)

The outputs of visible output change 9, in a block, in a switch section, and in top-level code, there also for a type. An empty statement behind another statement stays on that statement's line, as in `i++;;`. The answer covers every statement and every declaration behind the `;`, not only one with an attribute list, so the changed code-fix results of change 10 follow from it. The line break itself carries no blank line; where an unchanged requirement asks for one, as FMT-BLANK-021 does above a type, it is added.

### Empty statements in a row stay together (maintainer)

The outputs for `; ;` and `i--; ; ; i++;` in visible output change 9, in a block, in a switch section, and in top-level code. A line that holds nothing but a `;` helps nobody, and RH3102 already asks for each of them to be removed.

### The rule pages name both sides of the list (maintainer)

The texts of visible output change 11.

### RH5103 is no exception of SHARED-DIAG-010 any more

The exception existed because the formatter kept `M(); ; M();` on its line, which RH5103 reports. The formatter now splits it, so the statement about the exception is removed. RH5103 reports the same statements as before, and its fix stays withheld behind an empty statement (RH5103-004), because RH3102 asks for the `;` to be removed.

### RH5501 and RH5503 stay as they are

They compare only a list of the file with the directive in front of it, as before. An `assembly:` list on a type, which does not compile, is not reported for the code in front of it.

### One requirement owns each gap

SHARED-ATTR-032 states the line break in front of a declaration's first list, also behind another member, and SHARED-ATTR-026 the one behind the member. Before, both would have decided the gap between two members. SHARED-FIX-007 alone says on which side of a line break a comment stays.

### A comment on the line is reported without a fix

Visible output change 7 follows the maintainer's answer for RH5501 and RH5503 in [the change before this one](header-element-diagnostics.md#a-comment-on-the-line-is-reported-without-a-fix-maintainer-question-3). The fix lost for a list that spans lines is withheld for a rare input class, as decided there.

### Skipped text in a gap the fix breaks withholds the fix

Decided without asking the maintainer: the code has a syntax error, and nothing tells on which side of the line break the skipped text belongs. It is a rare input class (`sdd/policy.md`, *Code-fix coverage*). The refusal covers the gap in front of the reported list and, for a later list, the gap in front of the member's first list where the fix breaks it.

### The gap between two attribute lists stays with the list in front

In `int _a; [A] [B]`, only the first list is compared with the code in front, as for RH5501 and RH5503.

### The fix is withheld inside an initializer

Visible output change 8 was decided without asking the maintainer: an initializer is aligned to its anchor, so no nesting depth gives the declaration's column, and the column of its first token is only the end of the code in front of it. That holds for every list of the declaration, not only for the first. Such a declaration is rare, and withholding a fix for a rare input class puts no output in question (`sdd/policy.md`, *Code-fix coverage*).

### The fix separates the member behind the declaration as before

SHARED-ATTR-026 already separates a member whose list is fixed from the members on its lines. It holds for the newly reported lists too: in `int _x; [A]⏎int M() { return 1; } int _y;`, `_y` also gets a line of its own.

## Alternatives considered

- **Leave the rules silent behind the element in front** — rejected by the maintainer (question 1): no other rule reports these lines, and the list has no line of its own.
- **Leave a list behind an opening brace to the brace rules**, as RH5114 does for a using directive behind a namespace's brace — rejected by the maintainer (question 2): the fix for a declaration on one line would leave the list behind the brace.
- **Report the list of a local function only behind a `case` label**, because RH5103 reports the statement line — rejected by the maintainer (question 3): the outcome would depend on another rule being turned on.
- **Leave a list behind an empty statement unreported**, as the formatter kept it on the line — rejected by the maintainer: every such list is reported, and the formatter is changed.
- **Keep the new-line rule to attribute lists behind an empty statement** and leave other statements on the line — not taken: by the maintainer's answer, everything behind an empty statement starts its own line.
- **Start a new line for an empty statement behind an empty statement too** — rejected by the maintainer: it only spreads stray semicolons over lines of their own.
- **Offer the RH5103 fix behind an empty statement**, now that the formatter splits the line — not taken: nothing asks for it, and removing the `;` clears the way for the fix (RH5103-004).
- **Report a list behind a `goto` label** — rejected: the formatter keeps the labeled statement on the label's line, so its output would be reported (SHARED-DIAG-010).
- **Compute the declaration's column inside an initializer** — rejected: it repeats the formatter's alignment in the fix, for a rare input (`sdd/policy.md`, *Special cases do not grow the source*).
- **Keep the fix inside an initializer that breaks only behind the list** — rejected: the list would stay reported for the code in front of it after its own fix (SHARED-FIX-001).
