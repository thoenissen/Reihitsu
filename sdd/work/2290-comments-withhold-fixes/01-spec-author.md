Role: spec author
Commit: 1481be2 (production code as on `main` at c0c1e29)
Verdict: shape question

No spec, change doc, or documentation is written yet. The answers below decide the shape of the shared requirement (which comment, which lines, which fixes) and which conditions of the single fixes go.

## Changed requirements

_None yet._ Planned once the answers are in: a new requirement in `shared/code-fixes.md` next to SHARED-FIX-015, and the comment conditions of the single fixes it makes unnecessary, such as those in SHARED-STMT-004, RH5103-004, RH5011-006, and RH5011-007.

## Examples for the tests

_None yet._

## Examples checked

Every *Before* below was produced on this commit with `scripts/apply-fix.sh`, with the same result under LF and CRLF, except the second file of question 7, which that script cannot show (one document per project): its *Before* follows from the two-document rename SHARED-FIX-015 specifies. In question 6, each line was run without the tab, and the tab on its own. Every input that was run compiles (`scripts/compile-fixture.sh`: 0 errors). The *After* blocks are not built; "offered" means the result of today.

## Output questions

Questions 2, 3, and 7 matter only when 1A is chosen. A comment on a line of its own never counts under any option.

**1 · Every code fix — which comments that share a line with code withhold a fix**

Input 1:
```csharp
class C
{
    int _count; // number of items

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

Input 2 — RH5104 (Comments must be on their own line) reports `/* c */`, but offers no fix for it:
```csharp
class C
{
    void M(int a)
    {
        var s = @"x
            y" + /* c */ a;
    }

    void N(int a)
    {
        a++; a--;
    }
}
```

Before (`main`): every one of these fixes is offered, except the fix of RH5103 (Code must not contain multiple statements on one line) in `M` of input 1. The RH5002 fix (If statements should be preceded by a blank line) in `M` gives
```csharp
        a++; /* note */

        if (a > 0) { }
```
and the RH5103 fix in `N` of input 1 gives
```csharp
        a++;
        a += 2; // sum
```

After, A (recommended) — a comment on a line the fix changes withholds that fix:

- Input 1, `M`: no RH5002 fix and no RH5103 fix offered.
- Input 1, `N`: no RH5103 fix offered.
- Input 1, `O`: the RH5103 fix is offered and gives
```csharp
        a++;
        a--;
```
- Input 2, `N`: the RH5103 fix is offered and gives the same two lines.

After, B — a comment anywhere in the file withholds every fix in it:

- Input 1: no RH5002 and no RH5103 fix offered anywhere, also not in `O`, until the RH5104 fix has moved all three comments.
- Input 2: no RH5103 fix offered in `N`, until somebody moves `/* c */` by hand.

Under both, once the RH5104 fix has moved a comment, it withholds nothing.

Why A: under B, one comment that RH5104 cannot move takes every fix from the file, and one remark behind a field takes them until it is moved. For the tabs of RH5601 (Tab characters must not be used), the choice was B, because otherwise each fix has to know the lines it changes; that cost also applies to A here, but the RH5601 fix replaces every tab it reports, while RH5104 cannot move every comment.

**2 · Every code fix — also a rename or a spacing fix, which leaves the comment where it is?**

Input:
```csharp
class C
{
    public int _count; // number of items

    int M()
    {
        int Local=1; // one

        return Local;
    }

    void N(int a)
    {
        a++; a--; // both
    }
}
```

Before (`main`): offered are the fixes of RH2005 (Fields must be private), RH4115 (Local variable casing), RH6023 (Assignment operators must be spaced correctly), and RH5103. The first three give
```csharp
    private int _count; // number of items
        int local=1; // one
        return local;
        int Local = 1; // one
```
(the second and third line are the RH4115 fix, the fourth the RH6023 fix).

After, A (recommended) — every fix, without a list: none of the four is offered until the comments are moved.

After, B — only a fix that adds or removes a line break, or moves code to another line:

- RH2005, RH4115, RH6023: offered, with the results above. So are all other fixes that change text within a line, such as those that sort modifiers or remove spaces at the end of a line.
- RH5103 in `N`: no fix offered.

Why A: it is one rule for every fix, as it is for tabs, where a boundary between fixes was rejected; the cost is that correct fixes such as these three wait for the RH5104 fix. If that cost weighs more than the single rule, B is the pick.

**3 · Every code fix — a line the fix only moves or indents**

Input:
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

Before (`main`): every fix is offered. The fixes of RH7103 (Static elements must appear before instance elements), RH3004 (Use lambda syntax), RH5002, and RH3202 (Expression style methods should not be used) give, for `_b`, `a`, the `if`, `N`, and `O`:
```csharp
    static int _b; // shared
    int _a;
```
```csharp
        Action a = () =>
                   {
                       b++; // one
                   };
```
```csharp
        b++; // two

        if (b > 0)
        {
        }
```
```csharp
    int N(int a, // first
          int b)
    {
        return a;
    }

    int O(int a)
    {
        return a;
    } // whole
```

After, A (recommended) — a line that only moves or gets another indentation does not count as changed:

- `_b`, `a`, the `if`, `N`: offered, with the results above.
- `O`: no fix offered, because the line with `// whole` is rewritten.

After, B — such a line counts as changed too:

- `_b`, `a`: no fix offered.
- the `if`, `N`: offered, with the results above; no line with a comment is changed or moved.
- `O`: no fix offered.

Why A: the comment travels on its line with its code, and under B a single remark in a method's body would keep the whole method from being moved.

**4 · Every code fix — which comments count at the edges of RH5104**

Input:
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

RH5104 reports `/* d … e */` and `/// last`, but offers no fix for either. It does not report `/* f */`, which stands inside a string that spans lines, nor `/// <summary>B</summary>`, which documents `B`.

Before (`main`): the fixes of RH5103 in `M`, RH5002 in `N`, and RH3202 for `A` and `B` are offered. They give
```csharp
        /* c */ /* d
           e */ a++;
        a--;
```
```csharp
        {F(() => { x++; /* f */

            if (x > 0) { } })}
```
```csharp
    int A()
    {
        return 1;
    } /// <summary>B</summary>
    int B()
    {
        return 2;
    } /// last
```

| Fix | A (recommended): every comment RH5104 reports | B: only a comment RH5104 can move | C: every comment on a line with code |
|---|---|---|---|
| RH5103 in `M` (`/* d … e */`) | no fix offered | offered | no fix offered |
| RH3202 for `B` (`/// last`) | no fix offered | offered | no fix offered |
| RH5002 in `N` (`/* f */`) | offered | offered | no fix offered |
| RH3202 for `A` (`/// <summary>B</summary>`) | offered | offered | no fix offered |

"Offered" gives the result shown above. The rows are complete for the comments in question. A comment behind a directive, such as `#endregion // Fields`, is on no line with code and withholds nothing under any option.

Why A: the user sees the RH5104 diagnostic that explains why the fix is missing; under C nothing explains it. Where RH5104 has no fix, the comment is moved by hand.

**5 · Every code fix — RH5104 turned off**

Input:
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

Before (`main`): the RH5103 fix is offered and gives
```csharp
        a++;
        a--; // both
```

After, A (recommended): no fix offered. The same holds when the project turns RH5104 off.

After, B: the fix is offered, with the result of today.

Why A: a fix that has to work where RH5104 is off would still need its own handling of comments, the reason the same was chosen for tabs; the cost is that a project that allows such comments on purpose has to move them by hand to get these fixes.

**6 · RH5104, RH5601, RH6025, RH8401, RH3201 — the fixes that stay offered on such a line**

Input (`→` marks a tab):
```csharp
class C
{
    void M(int a)
    {
        a++;→a--; // tab
        a++;// touches
        a++; /// slashes
        a++; //
    }

    void N() { } /// last
}
```

Each row is looked at as if it stood alone in the file, since the tab withholds every fix but RH5601's.

| Line | Rule | Before (`main`), the fix gives | After, A (recommended) | After, B |
|---|---|---|---|---|
| `a++;→a--; // tab` | RH5601 (Tab characters must not be used) | `a++;    a--; // tab` | offered | offered |
| `a++;// touches` | RH6025 (Comments must not touch code) | `a++; // touches` | offered | no fix offered |
| `a++; /// slashes` | RH8401 (Single-line comments must not use documentation style slashes) | `a++; // slashes` | offered | no fix offered |
| `void N() { } /// last` | RH8401 | `void N() { } // last` | offered | no fix offered; RH5104 offers none here either |
| `a++; //` | RH3201 (Comments must contain text) | `a++;` | offered | no fix offered |

A: the fixes of RH5104, RH5601, RH6025, RH8401, and RH3201 stay offered. B: only those of RH5104 and RH5601. Both lists are complete.

RH5601 is on both lists, because RH5104 offers no fix while the file holds a tab: without RH5601, neither fix would be offered on the first line.

Why A: the last three correct the comment itself, so the comment is no obstacle to them, and at `/// last` RH8401 is the only fix that leads on, since RH5104 can move the comment once it is written with `//`. Under B, the RH6025 fix would almost never be offered.

**7 · Renaming fixes — a comment on another line that uses the name**

Input — the file with the diagnostic of RH4109 (Public field casing):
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

A second file:
```csharp
class B
{
    int M(A a)
    {
        return a.count; // read
    }
}
```

Before (`main`): the fix is offered and renames the field to `Count` in both files.

After, A (recommended) — a comment in the file of the diagnostic counts, one in another file does not: no fix offered, because of `// current`. Without `// current`, the fix is offered and gives in the second file
```csharp
        return a.Count; // read
```

After, B — a comment in any file the fix changes counts: no fix offered, because of `// current` or `// read`.

After, C — only the line of the diagnostic counts: the fix is offered with both comments, and gives
```csharp
        return Count; // current
```
```csharp
        return a.Count; // read
```

With 2B, this question does not apply: a rename is then offered in every case.

Why A: the user sees only the file of the diagnostic, as was chosen for tabs, and the line with `// current` is a line the fix changes.

## Internal choices

- **Place of the rule** — one shared requirement in `shared/code-fixes.md` that every code fix obeys. Alternative: one condition in each rule's spec.
- **Definition of a counted comment** — taken from RH5104's own requirements by ID, one definition shared by the analyzer and the check. Alternative: a definition of its own in the shared spec, which could drift apart from RH5104.
- **Blank lines between lines** — inserting or removing a blank line changes no line, so a comment at the end of the line above does not count (checked: `a++; // sum` above an `if` for RH5002, `var x = 1; // one` for RH5021, `a++; // sum` above two blank lines for RH5023). This follows from the wording of 1A; the `if` in question 3 shows it to the maintainer.

## Facts for the lead

- **The issue's claim that the comment cases of the statement fixes can be deleted holds only in part.** Under 4A, a comment on its own line, a comment behind the statement on the line above, and a comment inside a multi-line interpolated string stay unreported or unchanged, so the placement of the blank line above own-line comments stays. The statement fixes' handling of a comment between two statements on one line is still reached inside a multi-line interpolated string (question 4, `N`); the draft can refuse that rare class.
- **1A needs the lines a fix changes before the fix is offered.** Today the shared base decides every general refusal from the document alone. How the lines are determined is not specified here; under 1B the document alone decides.
- **The claim "end-of-line comments are common" is not supported by the corpus.** `scripts/apply-fix.sh --diagnostics-only RH5104` reports nothing in this repository's `src/` (1050 tracked C# files) and nothing in the 1062 C# files of `thoenissen/Scruffy`. Both treat RH5104 as a warning or an error, so this says nothing about projects that adopt the rules.
- **An accepted decision is affected.** `sdd/changes/2026-12/comment-touches-code.md` records the maintainer's choice that the RH3202 fix leaves a comment glued behind the code it changes (`}// d`). Under 1A such a fix is no longer offered, and under 6B the RH6025 fix that document introduced is almost always withheld. The change doc has to name what it replaces.
- **RH5104 and RH5601 would block each other** if RH5601 were not excepted: on `a++;→a--; // both`, RH5104 offers no fix today because of the tab.
- The issue is `agent-filed` and attributes the general rule to the maintainer. No record of that decision was found in the change docs read; the answer to question 1 confirms it.

## Follow-up candidates

_None._
