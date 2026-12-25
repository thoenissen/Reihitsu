# A comment on a line of code withholds the code fixes that change that line

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | SHARED-FIX-017 (new); wording or examples only: RH2001-004, RH2001-007, RH3001-005, RH3001-009, RH3002-008, RH3003-004, RH3004-003, RH3004-011, RH3004-012, RH3005-006, RH3006-003, RH3101-006, RH3103-004, RH3202-002, RH3204-003, RH3208-003, RH5101-004, RH5102-004, RH5103-003, RH5107-004, RH5108-003, RH5109-004, RH5110-003, RH5110-006, RH5111-005, RH5113-005, RH5114-003, RH5201-002, RH5301-004, RH5302-005, RH5305-004, RH5307-004, RH5308-005, RH5401-003, RH5402-003, RH5403-003, RH5404-004, RH5408-003, RH5408-005, RH5417-003, RH5419-004, RH5501-003, RH5503-003, RH5505-003, RH5507-003, RH5509-003, RH5511-003, RH5513-004, RH5515-003, RH5517-003, RH5519-003, RH5521-003, RH5523-003, RH5525-003, RH5527-003, RH5530-004, RH6002-006, RH6003-004, RH6016-004, RH6016-005, RH6021-005, RH7004-004, RH7101-004, RH7101-007, SHARED-AFTERBRACE-002, SHARED-ATTR-017, SHARED-ATTR-020, SHARED-ATTR-026, SHARED-ATTR-029, SHARED-BODY-003, SHARED-BRACE-002, SHARED-EMPTY-003, SHARED-EMPTY-005, SHARED-EMPTY-006, SHARED-EMPTY-008, SHARED-EMPTY-009, SHARED-EMPTY-010, SHARED-EMPTY-011, SHARED-EMPTY-012, SHARED-FIX-003, SHARED-FIX-007, SHARED-GAP-001, SHARED-GETONLY-003, SHARED-GETONLY-005, SHARED-GETONLY-008, SHARED-MODORDER-002, SHARED-ORDER-009, SHARED-PARENS-002, SHARED-SPACING-002, SHARED-STMT-004, SHARED-STMT-007, SHARED-TRAIL-003, SHARED-WS-001, SHARED-WS-002 |
| Depends on | [A tab in the code withholds every code fix but the one that removes it](tabs-withhold-fixes.md) |

## What

- **A comment withholds the fixes that change its line.** While a comment that RH5104 (Comments must be on their own line) reports stands on a line, no code fix is offered that would change that line. The diagnostics stay reported (SHARED-FIX-017).
- **A line that only moves is not changed.** A fix that moves the line as a whole, indents it differently, or inserts or removes a blank line next to it stays offered.
- **Every comment RH5104 reports counts**, also one it offers no fix for, and also where RH5104 is turned off. No other comment counts: not one on a line of its own, not a documentation comment that documents a declaration, not one on the line of a directive, and not one inside an interpolated string that spans lines.
- **Every fix but five.** The list of exceptions is complete: RH3201, RH5104, RH5601, RH6025, and RH8401. A rename and a fix within the line are withheld as well.
- **Only the file of the diagnostic counts**, on every line the fix changes there. A comment in another file that a fix changes withholds nothing.
- **A Fix All** leaves the diagnostics uncorrected whose own fix is withheld, and corrects the others.
- **The other requirements about comments stay.** Where one states that a comment does not withhold a fix, or where a fix keeps a comment, it states its own conditions only, and the new requirement applies in addition. Their examples now show a comment the new requirement lets through, or show that no fix is offered.

Not changed: what any rule reports, the formatter, the command-line tool, and the result of any fix that is still offered.

## Why

A comment on a line of code describes the code in front of it, the code behind it, or the whole line, and nothing in the text says which. A fix that splits, joins, or rewrites the line has to decide it, and each fix decided it on its own. RH5104 already reports such a comment. Once it stands above the line, its place is clear, and the fixes are offered.

## Visible output changes

In each entry, *before* is what `main` offers. After the RH5104 fix has moved the comment, or somebody has moved it by hand, the fix is offered.

### 1. A fix that splits, joins, or rewrites the line — withheld

```csharp
class C
{
    void M(int a)
    {
        a++; /* note */ if (a > 0) { }
    }

    void N(int a)
    {
        a++; a += 2; // sum
    }

    void O(int a)
    {
        a++; a--;
    }
}
```

Before: the RH5002 fix (If statements should be preceded by a blank line) in `M` and the RH5103 fix (Code must not contain multiple statements on one line) in `N` and `O` are offered and give

```csharp
class C
{
    void M(int a)
    {
        a++; /* note */

        if (a > 0) { }
    }

    void N(int a)
    {
        a++;
        a += 2; // sum
    }

    void O(int a)
    {
        a++;
        a--;
    }
}
```

After: no code fix is offered in `M` and `N`. In `O`, the fix is offered with the same result.

### 2. A rename or a fix within the line — withheld

```csharp
class C
{
    public int _count; // number of items

    int M()
    {
        int Local=1; // one

        return Local;
    }
}
```

Before: the fixes of RH2005 (Fields must be private), RH4115 (Local variable casing), and RH6023 (Assignment operators must be spaced correctly) are offered and give

```csharp
class C
{
    private int _count; // number of items

    int M()
    {
        int local = 1; // one

        return local;
    }
}
```

After: none of them is offered.

### 3. A line that only moves or is indented — unchanged, and a rewritten line — withheld

```csharp
using System;

class C
{
    int _a;
    static int _b; // shared

    void M(int b)
    {
        Action a = delegate ()
        {
            b++; // one
        };

        b++; // two
        if (b > 0)
        {
        }
    }

    int N(int a, // first
          int b) => a;

    int O(int a) => a; // whole
}
```

The fixes of RH7103 (Static elements must appear before instance elements) for `_b`, RH3004 (Use lambda syntax) for `a`, RH5002 for the `if`, and RH3202 (Expression style methods should not be used) for `N` are offered before and after, with the same results. For `O`, the RH3202 fix is offered before and gives

```csharp
    int O(int a)
    {
        return a;
    } // whole
```

After: no code fix is offered for `O`.

### 4. Comments RH5104 reports without a fix — withheld; comments it does not report — unchanged

```csharp
using System;

class C
{
    static int F(Action f) => 1;

    void M(int a)
    {
        /* c */ /* d
           e */ a++; a--;
    }

    string N(int x) => $"""
        {F(() => { x++; /* f */ if (x > 0) { } })}
        """;

    int A() => 1; /// <summary>B</summary>
    int B() => 2; /// last
}
```

| Fix | Before | After |
|---|---|---|
| RH5103 in `M` (`/* d … e */`) | offered | no code fix |
| RH3202 for `B` (`/// last`) | offered | no code fix |
| RH5002 in `N` (`/* f */`) | offered | offered, with the same result |
| RH3202 for `A` (`/// <summary>B</summary>`) | offered | offered, with the same result |

### 5. RH5104 turned off — withheld as well

```csharp
#pragma warning disable RH5104
class C
{
    void M(int a)
    {
        a++; a--; // both
    }
}
```

Before: the RH5103 fix is offered and gives `a++;` and `a--; // both` on two lines. After: no code fix is offered.

### 6. The five excepted fixes — unchanged

On `a++;// touches` (RH6025), `a++; /// slashes` (RH8401), `a++; //` (RH3201), `a++;→a--; // tab` (RH5601, `→` marks a tab), and every comment RH5104 has a fix for, the fix of the rule is offered before and after, with the same result.

### 7. A rename and the comments of each file

```csharp
class A
{
    public int count;

    int Get()
    {
        return count; // current
    }
}
```

```csharp
class B
{
    int M(A a)
    {
        return a.count; // read
    }
}
```

Before: the RH4109 fix (Public field casing) is offered in the first file and renames the field to `Count` in both. After: no code fix is offered, because of `// current`. Without `// current`, the fix is offered with the result of today; `// read` does not matter.

### 8. Commonly written code that loses its fix

Each of these fixes is offered on `main` and keeps the comment on its line, or behind the code the fix writes. After, none is offered until the comment is moved.

| Rule | Code | Before, the fix gives |
|---|---|---|
| RH5409 to RH5411 (trailing commas) | `Completed, // final value` | `Completed // final value` |
| RH2001 (private auto-properties) | `private int Count { get; set; } // counter` | `private int _count; // counter` |
| RH7004 (using declarations) | `using var s = new MemoryStream(); // resource` | `using (var s = new MemoryStream()) // resource` and a block |
| RH7101 (combined field declarations) | `private int _x, _y; // vertical` | `private int _x;` and `private int _y; // vertical` |
| RH5412 to RH5416 and RH5418 (empty type declarations) | `class B { } // note` | `class B; // note` |
| RH8402 (copyright header) | `/* old copyright */ namespace N;` as the first line | the configured header in place of the comment, and `namespace N;` below it |

### 9. Documentation — a new section and three examples

`documentation/rules/general-notes.md` gets this section in front of *Files with tab characters*:

> **Comments that share a line with code**
>
> While an ordinary comment shares a line with code, no code fix that changes that line is offered, except those of RH3201, RH5104, RH5601, RH6025, and RH8401. Apply the fix of RH5104 first, which moves the comment above the line, or move the comment by hand where that rule offers no fix; the other code fixes are then offered. A code fix that only moves the line as a whole or changes its indentation stays offered. This also applies when RH5104 is turned off.

The examples of `RH5409.md`, `RH5410.md`, and `RH5411.md` show a comment behind the last element, for which no fix is offered any more. For RH5409, before:

```csharp
internal enum Status
{
    Ready,
    Completed, // final value
}
```

After:

```csharp
internal enum Status
{
    Ready,
    // final value
    Completed,
}
```

The corrected example has the comment at the same place and no comma. The examples of RH5410 and RH5411 change in the same way.

## Decisions

The maintainer decided all of the following, each as recommended.

### The comment withholds the fixes that change its line, not every fix in the file

Under a rule for the whole file, as for tabs, one comment that RH5104 cannot move would take every fix from the file, and one remark behind a field would take them until it is moved. The cost is that the lines a fix changes have to be known before it is offered.

### Every kind of fix is withheld

One behavior for every fix needs no boundary between kinds of fixes. The cost is that correct fixes, such as a rename on a line with a remark, wait until the comment is moved.

### A line that is only moved or indented is not changed

The comment travels on its line with its code. Otherwise a single remark in a method's body would keep the whole method from being moved.

### The comments are those RH5104 reports

The user sees the diagnostic that explains why the fix is missing. A comment that RH5104 cannot move is moved by hand. Where RH5104 is turned off, the comments count as well, because a fix that has to work there would still need its own handling of comments.

### Five fixes stay offered

RH3201, RH6025, and RH8401 correct the comment itself, and RH5104 moves it. RH5601 has to stay, because RH5104 offers no fix while the file holds a tab.

### Only the file of the diagnostic counts

It is the file the user sees, as for tabs.

### Earlier decisions this replaces

- [A comment does not touch code](comment-touches-code.md) lets a fix leave a comment glued behind the code it changes, as in `}// d`, for the RH6025 fix to correct. For a comment that RH5104 reports, such a fix is no longer offered. The decision stays in force for the other comments and for the RH6025 fix itself.
- [Code fixes are withheld where they would separate comments and directives from their code or change the program](../2026-10/withhold-unsafe-fixes.md) keeps a comment behind a using declaration behind the header of the `using` statement. The RH7004 fix is no longer offered there.
- [A comment or directive behind a binary operator is unsupported](../2026-11/binary-operator-comment-unsupported.md), [An element access or a null-forgiving operator written below its element joins the element's line](../2026-11/attached-part-below-element.md), [Expression-bodied indexers are single lined](../2026-11/rh5419-indexer-arrow-single-line.md), and [Get-only properties and indexers are reported for an expression body](../2026-11/get-only-expression-body-rules.md) name comments that do not withhold a fix. They still hold for the conditions those documents introduced; on a line the fix changes, the new requirement withholds it.

## Alternatives considered

- **Withhold every fix in a file that holds such a comment** — rejected: see the first decision.
- **Withhold only the fixes that add or remove a line break** — rejected: it needs a boundary between kinds of fixes.
- **Count a line that moves or is indented as changed** — rejected: one remark would block every move and every new indentation of the code around it.
- **Count only the comments RH5104 can move** — rejected: whether a fix is offered would depend on why RH5104 has none.
- **Count every comment on a line with code** — rejected: no diagnostic would explain the missing fix, and nothing would tell the user what to do.
- **Ignore the comments where RH5104 is turned off** — rejected: the fixes would keep their own handling of comments.
- **Except only RH5104 and RH5601** — rejected: the RH6025 fix would almost never be offered, and at a `///` comment behind the last member RH8401 is the only fix that leads on.
- **Count the comments of every file a fix changes, or only the line of the diagnostic** — rejected: the user does not see the other files, and does see the other lines.
