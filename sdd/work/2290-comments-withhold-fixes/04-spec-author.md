Role: spec author
Commit: 95fbaa8 (production code as on `main`)
Verdict: open question

Change doc: `sdd/changes/2026-12/comments-withhold-fixes.md`, still Draft, because questions 14 to 17 below are open. Answers 8 to 13 and decisions 2 to 4 are carried out. The tests for SHARED-FIX-017 need none of the open answers; RH5104-006 and RH5104-010 cannot be implemented as a whole without them.

"Prototype" is a throwaway copy outside the repository that carries the drafted requirements. It is never evidence for what `main` does.

## Changed requirements

- **RH5104-010 — A comment behind the end of code that spans lines goes above that code** — added (8C).
- **RH5104-011 — A comment behind a documented member goes above the documentation** — added (9A). Attributes need no rule of their own: they belong to the member, so RH5104-010 covers them.
- **RH5104-004** — changed: introduces the *target line*, which RH5104-010 and RH5104-011 can name.
- **RH5104-006** — changed: also withheld when the target line begins inside a literal or a comment. A comment whose own line begins there stays without a fix, as today (question 17).
- **RH5104-007** — changed: any other comment or directive between the start of the target line and the comment withholds the fix, not only one on the comment's line.
- **RH5104-008** — changed: judged at the target line.
- **RH5104-005** — wording: "target line".
- **SHARED-FIX-017** — a line is judged by what happens to that line itself; the line break does not belong to it (10A); a line that holds only comment text is unchanged as long as the comment is (decision 2). Three new examples.
- **Change doc** — entries 10 to 13 and the decisions are new, entry 9 has the 12A text, and the two sentences that promised the fixes after the RH5104 fix are restricted.
- **Documentation** — `general-notes.md` has the 12A text. The pages RH5409 to RH5411 already had their examples. The page RH5104 is unchanged: it already says to place the comment above the statement.

## Cases that follow an answer

Each has one output under the answer and its reason. "Today" is `main`.

| Follows | Input | Today | Now |
|---|---|---|---|
| 8C | `using Text =` / `System.String; // alias` | above `System.String;`, file refused | above `using Text =` |
| 8C | enum member `A =` / `1, // first` | above `1,`, file refused | above `A =` |
| 8C | `int _b =` / `1; /* two */ int _c;` (code behind the comment) | above `1;`, file refused | above `int _b =` |
| 8C | `void M()` / `{ _b = 1; } // c` | above `{` | above `void M()` |
| 8C | `});` or `}; // body` at the end of a statement | above that line | the same: the line starts with a closing brace |
| 9A | documented enum member `A, // first` | between documentation and `A` | above the documentation |
| 9A | documented type, `class D` / `: B // base` | above `: B`, file refused | above the documentation |
| 9A | attributed local function, `void L() { } // l` | between attribute and function | above the attribute |
| 9A with RH5104-008 | `[Obsolete]` / `void M() { } /// tail` | offered, below the attribute | no fix: it would document `M` |
| 8C with RH5104-008 | `int _x = 1,` / `_y = 2; /// declarator` | offered, above `_y` | no fix, for the same reason |

Withheld as a rare class (`sdd/policy.md`, *Code-fix coverage*; SHARED-FIX-003), all listed in the change doc's entry 12:

- `M(a, // first` / `b); // second`: `// second` waits until `// first` has moved. Then both stand above `M` in their order.
- `M(a,` / `// about b` / `b); // end`: no fix for `// end`.
- A directive between the target line and the comment, such as `#if` inside the statement or `#pragma` between an attribute and its member.
- `int _a; /// Number of items.` / `int _b; // items`: the documentation of `_b` stands behind `_a`, so "above it" would be above `_a`.

## Examples for the tests

- RH5104-004, RH5104-006, RH5104-007, RH5104-008, RH5104-010, RH5104-011, and SHARED-FIX-017, including the three new examples.
- RH5604 (10A): a line that ends in `// c` with another line break; `apply-fix.sh` cannot show it. `RH5604CodeMustNotContainMixedLineEndingsAnalyzerTests` already pins a case.
- Decision 3: the RH4001 fix for `class Other // note` in `A.cs` is offered. No requirement text was added.
- Two existing tests in the RH5104 comment-kind class pin outputs that 8C and 9A change: `CommentsAreMovedWhereTheirLineDoesNotStartADeclaration` and `CommentsOnALaterLineOfADeclarationAreMoved`, each in the modes `Parse` and `Diagnose`. The other 152 RH5104 tests pass on the prototype.

## Examples checked

- **RH5104, every before/after pair** (`apply-fix.sh RH5104`, LF and CRLF, prototype): the result equals the spec's second block. The two steps of RH5104-007 were run with `--max-iterations 1`. The blocks that say no fix is offered end in `no-fix-offered` unchanged.
- **SHARED-FIX-017**: the RH3202 example with equal lines gives no fix; the RH5023 and RH5603 examples give the second block.
- **Change doc, entries 10 to 12**: *before* equals `main`, *after* equals the prototype. Entry 13 was not run for RH5604, because the runner normalizes line endings.
- **`format.sh`** refuses none of the results of RH5104-010 and RH5104-011.
- **`compile-fixture.sh`**: every block of `RH5104.md` and every new block compiles, except the two blocks with top-level statements in RH5104-008 (CS8805, they need an executable; unchanged by this run).
- **`scripts/test.sh --project architecture`**: 367 of 368 pass. `EveryRequirementOfAnEnforcedSpecIsCovered` fails for RH5104-010, RH5104-011, and SHARED-FIX-017 until tests cover them.
- **`RuleDocumentation` tests**: 7 of 7 pass.

## Output questions

All four are about where the RH5104 fix (Comments must be on their own line) puts a comment. Every *Before* is `main`, run with `apply-fix.sh`; every *After* block was written by hand unless noted and run through `format.sh`.

**14 · RH5104 · Comments must be on their own line — a comment behind an accessor or an element of a list that spans lines**

Input:
```csharp
class C
{
    int _a;

    public int X { get; set; }

    int P
    {
        get
            => _a; // getter
        set { _a = value; }
    }

    C M()
    {
        return new C
               {
                   X =
                       1, // value
               };
    }
}
```

Before (`main`): the fix gives the following, and `reihitsu-format` then refuses the file.
```csharp
        get
            // getter
            => _a;
```
```csharp
                   X =
                       // value
                       1,
```

After, A (recommended) — above the line on which the accessor or the element starts; the formatter accepts the file:
```csharp
        // getter
        get
            => _a;
```
```csharp
                   // value
                   X =
                       1,
```

After, B: as before.

A holds for every accessor and every element of a comma-separated list, such as an argument, a parameter, or an initializer member; the list is complete. On the other side of the boundary, unchanged under both: `N(a, // inside`, whose element starts on that line, goes above the line, and so does a comment in front of the last token, such as `1 /* one */;`.

Why A: it is the reason of 8C, the way back to the other fixes, for the same shape one level deeper. 8C itself said that a comment behind a line in the middle stays with its line, so the answer does not decide it.

**15 · RH5104 · Comments must be on their own line — a comment behind the first line of a member with attributes or documentation**

Input:
```csharp
using System;

/// <summary>
/// Items
/// </summary>
class C // type
{
    /// <summary>
    /// Runs
    /// </summary>
    [Obsolete]
    void M(int a, // first
           int b)
    {
    }

    [Obsolete]
    void N() // header
    {
    }
}
```

Before (`main`): the comment goes between the documentation or the attribute and the member, where RH5034 (`// type`) or RH5033 (`// first`, `// header`) reports it without a fix:
```csharp
/// <summary>
/// Items
/// </summary>
// type
class C
```
```csharp
    [Obsolete]
    // header
    void N()
```

After, A (recommended) — above both, as for a comment behind the whole member:
```csharp
using System;

// type
/// <summary>
/// Items
/// </summary>
class C
{
    // first
    /// <summary>
    /// Runs
    /// </summary>
    [Obsolete]
    void M(int a,
           int b)
    {
    }

    // header
    [Obsolete]
    void N()
    {
    }
}
```

After, B: as before.

A also holds for a comment behind an attribute list, `[Obsolete] // m`, below documentation or another attribute list. On the other side, unchanged under both: `int b) // second` on a later line of the header goes above that line.

Why A: neither RH5033 nor RH5034 reports the result, the reason of 9A, and such comments behind a documented type or method are common. 8C and 9A point to different places here.

**16 · RH5104 · Comments must be on their own line — a comment behind a statement without braces under `if` or `else`**

Input:
```csharp
class C
{
    void M(int a, int b)
    {
        if (a > 0)
            b = 1; // one

        if (a > 1)
            b = 2;
        else
            b =
                3; // two
    }
}
```

Before (`main`): `// one` goes above `b = 1;`; `// two` goes above `3;`, and `reihitsu-format` then refuses the file.

After, A (recommended) — above the inner statement, for `// one` as before:
```csharp
        if (a > 0)
            // one
            b = 1;

        if (a > 1)
            b = 2;
        else
            // two
            b =
                3;
```

After, B — above the whole `if` statement, which ends there as well:
```csharp
        // one
        if (a > 0)
            b = 1;

        // two
        if (a > 1)
            b = 2;
        else
            b =
                3;
```

The same holds for the body of a loop, `using`, `lock`, and `fixed`, and for the statement behind a label; the list is complete. A block on one line, `{ b = 1; } // c` below `if (a > 0)`, goes above the `{` under A, as today, and above the `if` under B.

Why A: the comment stays with the branch it was written in. The formatter accepts both results, and the RH5405 fix takes the comment into the braces. The cost is that RH5036 reports a comment below `if (…)`, as it does today.

**17 · RH5104 · Comments must be on their own line — a comment behind a statement that ends with a string over several lines**

Input:
```csharp
class C
{
    string M()
    {
        var s = """
                a
                """; // text

        return s;
    }
}
```

Before (`main`): no fix offered, because the comment's line begins inside the string.

After, A (recommended):
```csharp
        // text
        var s = """
                a
                """;
```

After, B: no fix offered, as before.

A holds for every string and interpolated string that spans lines, behind the last token of the statement or member. On the other side, unchanged under both: a comment in front of that token, `""" /* c */;`, gets no fix.

Why A: 8C puts the comment above the statement, so it no longer lands inside the string, which is the only reason the fix was withheld. The earlier answer that a comment behind such a string gets no fix was given for a comment directly behind the string, so neither answer decides it.

## Internal choices

- **One term, "target line"**, carries the place of the comment in RH5104-004 to RH5104-008. Alternative: repeat the place in each requirement.
- **Two new requirements** instead of a longer RH5104-004, because the two places have different reasons.
- **Until the answers come, the draft keeps today's wording for questions 14, 15, and 17.** For question 16, RH5104-010 does not say which statement counts when several end at the same token; the answer adds one sentence there.
- **The code behind a multi-line comment** that holds the only line break, `1; /* a` / `b */ M();`, keeps the indentation of the comment's line, as today; no requirement states it.
- **Skeptic, *Internal choices*, 2 and 4** are carried out as recommended.

## Follow-up candidates

_None._
