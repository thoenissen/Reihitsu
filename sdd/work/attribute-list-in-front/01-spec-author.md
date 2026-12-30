Role: spec author
Commit: ba011e8a (production code as on `b670827`)
Verdict: shape question

No spec, change doc, or rule page is written yet. The answers decide which token in front of a list counts, and with it the wording and the examples of every requirement of the draft.

## Changed requirements

_None yet._ Expected after the answers: SHARED-ATTR-004, 007, 008, 021, 026, 029, 031, 032 and the `-001` and `-003` requirements of the twelve rules, with one change doc.

## Examples for the tests

_None yet._

## Examples checked

Fixtures were run outside the repository. "Today" is the output of the code at the commit above.

- Every block under *Output questions*, markers removed and `class A : System.Attribute;` added: `scripts/compile-fixture.sh` compiles all of them. The *After* blocks are written by hand, because the change is not built.
- *Before*, nothing reported: `scripts/apply-fix.sh --diagnostics-only` for all twelve rules (RH5505, 5507, 5509, 5511, 5513, 5515, 5517, 5519, 5521, 5525, 5527, 5530), LF and CRLF, with a list of each rule's own construct behind code on its line. The issue ran only RH5505 and RH5517.
- *Before*, code fixes: `scripts/apply-fix.sh` for RH5513, RH5517, and RH5530 on lists that share their line on both sides.
- `scripts/format.sh` starts the list on its own line in every shape the three questions ask about. It wraps the statements of the `case` section in question 3 in braces as well.

## Output questions

The attribute class is `A`. Rules covered, a complete list: RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5525, RH5527, RH5530. RH5523 (parameters) does not change.

**1 · RH5505 · Class attributes must be on their own line, and the other eleven own-line rules — a list behind the element in front of it**

Input:
```csharp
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

Before (`main`): not reported.

After, A (recommended): each list is reported by the rule of its declaration.
```csharp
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

The code fixes give:
```csharp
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

A list that also has its declaration behind it on the line is reported once, as today, and the fix now breaks the line on both sides. For `V, [A] W` in the enum:
```csharp
// before: the code fix
enum E
{
    V, [A]
    W
}
```
```csharp
// after, A: the code fix
enum E
{
    V,
    [A]
    W
}
```

After, B: unchanged from today; not reported, and the fix for `V, [A] W` stays as it is.

The elements in front that count under A, a complete list: a using or extern alias directive, the head of a file-scoped namespace (`namespace N; [A]`), a type, a member, an accessor, and an enum member with its comma. Not reported under A or B:
```csharp
class C
{
    int R { [A] get; [A] set; }

    void M()
    {
        goto x;
        x: [A]
        void L()
        {
        }
    }
}
```

Why A: the rules ask for a line of the list's own, and no other rule reports these shared lines.

**2 · RH5517 · Field attributes must be on their own line, and the other own-line rules — the first list behind an opening brace**

Input:
```csharp
class D { [A]
    int _a;

    int Q { [A]
        get => 1;
    }
}
```

Before (`main`): the attribute rules report nothing. RH5404 (Element must not be on a single line) reports `D` for its opening brace; no rule that was run reports the brace of `Q`.

After, A (recommended): both lists are reported.
```csharp
class D { {|RH5517:[A]|}
    int _a;

    int Q { {|RH5530:[A]|}
        get => 1;
    }
}
```

The code fixes give:
```csharp
class D {
    [A]
    int _a;

    int Q {
        [A]
        get => 1;
    }
}
```

After, B: not reported, as today.

The answer also decides the fix for a declaration written on one line, which is reported today:
```csharp
class F { {|RH5517:[A]|} int _b; }
```
```csharp
// before, and after under B: the code fix
class F { [A]
    int _b; }
```
```csharp
// after, A: the code fix
class F {
    [A]
    int _b; }
```

The braces that count under A, a complete list: those of a type, an enum, an extension block, an accessor list, and a block. The one-line auto-property `int R { [A] get; set; }` stays unreported under both.

Why A: the list does not stand on its own line, and under B the fix for a one-line declaration still leaves it behind the brace.

**3 · RH5513 · Method attributes must be on their own line, and RH5527 · Return value attributes must be on their own line — the list of a local function behind a statement or a `case` label**

Input:
```csharp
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

Before (`main`): the attribute rules report nothing. RH5103 (Code must not contain multiple statements on one line) reports `K` behind `i++;`; it does not report `L`.

After, A (recommended): both lists are reported; `K` then has two diagnostics, RH5103 and RH5513.
```csharp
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

The code fixes give:
```csharp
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

After, B: the attribute rules report neither; `K` keeps its RH5103 diagnostic.

After, C: only the list of `L` is reported, because RH5103 already reports `K`.

A list behind a `goto` label (`x: [A]`) is not reported under any option.

Why A: the rule then gives one answer for every declaration and does not depend on RH5103 being turned on.

## Notes for the lead

**Recommendations are argued, not settled.** Two earlier answers point the other way:

- Question 2: the maintainer kept RH5114 silent on a using directive behind a namespace's opening brace, and RH5114-001 gives as the reason that this is a question of the brace's placement. I recommend A all the same: RH5114 is about directives that share a line with each other, while these rules ask for a line of the list's own.
- Question 3: the header-element change doc says the directive comparison applies where "no other diagnostic reports for that line". RH5103 does report `K`'s line.

**The issue's two points "to settle with it":**

- Which tokens in front count: `;`, `}`, and the enum comma are question 1, `{` is question 2, a statement or `case` label is question 3. A preceding attribute list is settled, below.
- Accessor attributes: the issue names RH5527, but the accessor rule is RH5530; RH5527 checks `return:` lists, on accessors too. The one-line `int P { [A] get; }` is settled by the unchanged SHARED-ATTR-006, whose example shows it unreported, and FMT-BREAK-024 keeps it. Question 1 shows it as the boundary.

**Settled, not asked:**

| Case | Outcome | Decided by |
|---|---|---|
| `[A] [B]` with the second list behind the first | only the first list is reported | header-element-diagnostics, *The gap between two attribute lists stays with the list in front* |
| a comment between the element in front and the list | reported, no fix until the comment is moved | same doc, maintainer question 3; RH5104 reports the comment in `int _a; /* c */ [A]` (run) |
| the later lines of a list that spans lines | stay as written | same doc, maintainer question 4 |
| a list behind a `goto` label | not reported | SHARED-DIAG-010; the formatter keeps it there (run, and a non-goal of `line-breaks-statements.md`) |
| a list inside a non-verbatim interpolation before C# 11 | not reported | SHARED-ATTR-024: the line break cannot be written there |

**Still to come with the change doc:** the new *How to fix it* text of the twelve rule pages. Maintainer question 5 of the header-element doc decided that the pages name both sides of the list, but not the wording for members.

## Internal choices

- The requirement will be stated by its cause: the first list of a declaration whose `[` is on the line of the token in front of it, with the exclusions the answers and the table above give. Alternative: a list of token kinds, which would miss members.
- For a list inside an initializer (SHARED-ATTR-009), where the declaration's column comes from the list's own column, I intend to withhold the fix when the line in front of the list has to break: no column is known there, and the class is rare. This also withdraws the fix offered today for `{ [A] void L()` on one line in such a place. Alternative: computing the formatter's column, which `sdd/policy.md` rules out.

## Follow-up candidates

_None._
