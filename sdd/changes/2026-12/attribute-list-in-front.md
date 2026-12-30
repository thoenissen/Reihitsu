# The own-line attribute rules report a list behind code on its line

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | SHARED-ATTR-005, SHARED-ATTR-024, SHARED-ATTR-026, SHARED-ATTR-031, SHARED-ATTR-032 and, of RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5525, RH5527, and RH5530, the requirement on what is reported (`-001`) and the one on what the fix writes (RH5513-004, RH5530-004, otherwise `-003`) (changed); RH5513-005, RH5527-004 (changed); SHARED-ATTR-033 (added); clarified: SHARED-ATTR-008, SHARED-ATTR-029, FMT-BREAK-027, FMT-BREAK-069 |
| Depends on | [RH5114, RH5501, and RH5503 report a header element behind another one on its line](header-element-diagnostics.md) |

## What

The twelve rules that require the attribute list of a declaration on its own line — RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5525, RH5527, and RH5530 — compared the list only with the code behind it. They now also report the first list of a declaration that shares its line with the code in front of it:

- behind the element in front: a using or extern alias directive, the head of a file-scoped namespace, a type, a member, an accessor, or an enum member with its comma;
- behind the opening brace of a type, an enum, an extension block, an accessor list, or a block;
- for a local function, behind a statement and behind a `case` or `default` label.

The fix starts the list on its own line, at the indentation of its declaration, and where the declaration shares the line of the list as well, starts it on the next line in the same application.

As for RH5501 and RH5503, a comment between the code in front and the list does not hide the diagnostic, and the fix is withheld until the comment is moved (SHARED-FIX-017).

Inside an initializer or an anonymous object, the list is reported, and no fix is offered (SHARED-ATTR-033).

The formatter's output does not change. RH5523, which asks for the attribute list of a parameter on the parameter's line, does not change.

## Why

The rules ask for a line of the list's own, and a list behind other code does not have one. The formatter already starts every such list on its own line (FMT-BREAK-027), so the silence was the rules' own gap ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). RH5501 and RH5503 already compare both sides, and the maintainer asked for the same in the other rules. The issue is thoenissen/Reihitsu#2542.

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

### 4. The fix for a list that shares its line on both sides

Before and after, each list is reported once.

```csharp
// input
enum E
{
    V, [A] W
}

class F { [A] int _b; }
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
```

### 5. A comment on the line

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

Where a list behind an opening brace, an enum member's comma, an accessor, a statement, or a `case` label spans lines, has its declaration behind its closing bracket, and shares the line of its opening bracket with a comment, the fix is no longer offered, because it would now split the comment's line.

### 6. No fix inside an initializer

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

### 7. The rule pages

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

The maintainer answered three output questions, each with its recommended option.

### A list behind the element in front of it is reported (maintainer, question 1)

The outputs of visible output change 1, and of change 4 for the enum member.

### The first list behind an opening brace is reported (maintainer, question 2)

The outputs of visible output change 2, and of change 4 for the type on one line. The question of where the brace belongs stays with the rules that report it, such as RH5404: the fix moves the list and leaves the brace.

### The list of a local function is reported behind a statement and a `case` label (maintainer, question 3)

The outputs of visible output change 3. A local function behind a statement gets two diagnostics, RH5103 and that of the attribute rule, because the attribute rule must not depend on RH5103 being turned on.

### A comment on the line is reported without a fix

Visible output change 5 follows the maintainer's answer for RH5501 and RH5503 in [the change before this one](header-element-diagnostics.md#a-comment-on-the-line-is-reported-without-a-fix-maintainer-question-3). The fix lost for a list that spans lines is withheld for a rare input class, as decided there.

### The gap between two attribute lists stays with the list in front

In `int _a; [A] [B]`, only the first list is compared with the code in front, as for RH5501 and RH5503.

### The fix is withheld inside an initializer

Visible output change 6 was decided without asking the maintainer: an initializer is aligned to its anchor, so no nesting depth gives the declaration's column, and the list's own column is only the end of the code in front of it. Such a declaration is rare, and withholding a fix for a rare input class puts no output in question (`sdd/policy.md`, *Code-fix coverage*).

### The fix separates the member behind the declaration as before

SHARED-ATTR-026 already separates a member whose list is fixed from the members on its lines. It holds for the newly reported lists too: in `int _x; [A]⏎int M() { return 1; } int _y;`, `_y` also gets a line of its own.

## Alternatives considered

- **Leave the rules silent behind the element in front** — rejected by the maintainer (question 1): no other rule reports these lines, and the list has no line of its own.
- **Leave a list behind an opening brace to the brace rules**, as RH5114 does for a using directive behind a namespace's brace — rejected by the maintainer (question 2): the fix for a declaration on one line would leave the list behind the brace.
- **Report the list of a local function only behind a `case` label**, because RH5103 reports the statement line — rejected by the maintainer (question 3): the outcome would depend on another rule being turned on.
- **Report a list behind a `goto` label** — rejected: the formatter keeps the labeled statement on the label's line, so its output would be reported (SHARED-DIAG-010).
- **Compute the declaration's column inside an initializer** — rejected: it repeats the formatter's alignment in the fix, for a rare input (`sdd/policy.md`, *Special cases do not grow the source*).
- **Keep the fix inside an initializer that breaks only behind the list** — rejected: the list would stay reported for the code in front of it after its own fix (SHARED-FIX-001).
