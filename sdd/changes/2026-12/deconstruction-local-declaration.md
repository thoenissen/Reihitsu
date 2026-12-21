# A deconstruction that holds a declaration is a local declaration for the blank-line rules

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-BLANK-009 (new), RH5029-001, RH5029-002, RH5021-001, RH5021-002, FMT-BLANK-002, FMT-BREAK-006 (example), FMT-BREAK-056 (example), FMT-SPACE-024 (example) |

## What

RH5029, RH5021, and the formatter's blank-line phase (FMT-BLANK-002) decide their blank lines by whether a statement is a local declaration. Until now only a local declaration statement counted. A deconstruction such as `var (b, c) = t;` is an expression statement that holds an assignment, so it was handled as an assignment: RH5029 did not report it, RH5021 exempted it when it followed a declaration, and the statement after it was decided as if it followed an action.

Now a deconstruction declaration counts as a local declaration too (SHARED-BLANK-009). This is an expression statement whose simple assignment has, on its left side, a declaration expression (`var (b, c)`, `var (_, _)`) or a tuple expression that holds a declaration expression, directly or nested (`(int e, int g)`, `(var h, f)`, `(f, (var i, _))`). So:

- RH5029 reports a deconstruction declaration that follows a statement other than a local declaration, on its first token, which is `var`, the declared type, or the `(` of the tuple (RH5029-001, RH5029-002);
- a local declaration that follows a deconstruction declaration is not reported by RH5029 (RH5029-001);
- RH5021 reports an expression statement that follows a deconstruction declaration, unless the expression statement is an assignment (RH5021-001, RH5021-002);
- RH5021 no longer checks a deconstruction declaration itself. When one follows a local declaration it was exempt as an assignment, and now it is a declaration that follows a declaration, so the output stays the same (RH5021-002);
- the formatter inserts and keeps blank lines by the same rule (FMT-BLANK-002).

A deconstructing assignment whose left side holds no declaration expression, such as `(a, f) = t;` or `(_, _) = t;`, stays an assignment.

A deconstruction behind a label, such as `L: var (b, c) = t;`, is a labeled statement, not an expression statement, so it is not a local declaration either; a label hides the statement it holds from every statement-kind rule, as it does for a labeled `if` or `return`.

The line-break phase reads the same rule: an empty statement and the statement next to it, and a statement behind the closing line of a multi-line comment that starts on the previous statement's line, are split where a blank-line requirement separates the two (FMT-BREAK-006). A deconstruction declaration is now such a statement, so these lines are split too.

The rule pages of RH5029 and RH5021 each gain one sentence saying that a deconstruction which declares variables counts as a declaration.

## Why

A run of declarations reads as one unit, and a local declaration is separated from the actions around it (RH5029-001, RH5021-001). When a deconstruction counted as an action, a run of two declarations was split, and the first declaration after an action stayed unseparated. In `a++; var (b, c) = t; var d = b + c;`, for example, the blank line went between the two declarations, not between `a++;` and the run. The maintainer decided that a deconstruction declaration is a local declaration (thoenissen/Reihitsu#1001, Q1; thoenissen/Reihitsu#1095). This matches the decision that RH4117 owns every variable a deconstruction declares, whether it is spelled as `var (…)` or as a tuple of declarations (thoenissen/Reihitsu#1087).

## Visible output changes

RH5029, RH5021, and the formatter, for the input of thoenissen/Reihitsu#1001 Q1:

```csharp
class C
{
    void M(int a, (int, int) t)
    {
        a++;
        var (b, c) = t;
        var d = b + c;
        M(d, t);
    }
}
```

Before: RH5029 reports `var d`, and RH5021 reports `M`. Formatted:

```csharp
        a++;
        var (b, c) = t;

        var d = b + c;

        M(d, t);
```

After: RH5029 reports `var (b, c)`, not `var d`; RH5021 reports `M`. Formatted:

```csharp
        a++;

        var (b, c) = t;
        var d = b + c;

        M(d, t);
```

A tuple of declarations, a mixed left side, a left side of discards in the `var (…)` form, and the two deconstructing assignments that hold no declaration:

```csharp
class C
{
    void M(int a, int f, (int, int) t)
    {
        a++;
        (int e, int g) = t;
        M(e + g, f, t);
        a++;
        (var h, f) = t;
        M(h + f, f, t);
        a++;
        var (_, _) = t;
        M(a, f, t);
        (a, f) = t;
        M(a, f, t);
        (_, _) = t;
        M(a, f, t);
    }
}
```

Before: not reported, and left unchanged by the formatter.

After: RH5029 reports `(int e, int g)` at `(`, `(var h, f)` at `(`, and `var (_, _)` at `var`. RH5021 reports the `M` behind each of the three. Formatted:

```csharp
        a++;

        (int e, int g) = t;

        M(e + g, f, t);
        a++;

        (var h, f) = t;

        M(h + f, f, t);
        a++;

        var (_, _) = t;

        M(a, f, t);
        (a, f) = t;
        M(a, f, t);
        (_, _) = t;
        M(a, f, t);
```

A deconstruction declaration that directly follows a local declaration gets no blank line, before and after the change: before, it was an assignment exempt from RH5021; after, it is a declaration that follows a declaration.

The RH5029 and RH5021 code fixes insert their blank line in front of the newly reported statements as SHARED-STMT-004 specifies. No other code fix changes. The fixes that lay out a block through the formatter were checked with the RH5417 and RH5403 fixes on a block that holds a declaration followed by a call. They insert no blank line between the block's statements, for a local declaration statement as for a deconstruction declaration.

An empty statement in front of a deconstruction declaration, and a multi-line comment that starts on the line of the statement in front of a deconstruction declaration, or on the line of a deconstruction declaration in front of an expression statement. FMT-BREAK-006 splits such a pair where a blank-line requirement separates the two, and FMT-BLANK-002 now separates these pairs:

```csharp
class C
{
    void M(int a, (int, int) t)
    {
        a++;
        ; var (b, c) = t;
        a++; /* x
        */ var (d, e) = t;
        var (f, g) = t; /* y
        */ M(a + b + c + d + e + f + g, t);
    }
}
```

Before: not reported, and left unchanged by the formatter.

After: RH5029 reports `var (b, c)` and `var (d, e)`, at `var`; RH5021 reports `a++` behind `var (b, c) = t;` and `M` behind `var (f, g) = t;`. Their code fixes break the line behind the `;` and behind the comment's `*/` and insert the blank line, as they do today for a local declaration statement in the same place. Formatted:

```csharp
        a++;
        ;

        var (b, c) = t;

        a++; /* x
        */

        var (d, e) = t;
        var (f, g) = t; /* y
        */

        M(a + b + c + d + e + f + g, t);
```

An empty statement behind a deconstruction declaration, as in `var (d, e) = t; ;`, gets no line break and no blank line, before and after the change: no blank-line requirement applies to an empty statement behind a declaration. A comment that starts on a line of its own leaves the statement behind its `*/` in every case (FMT-BREAK-006); the blank line goes above the comment.

A deconstruction declaration behind a label is unchanged:

```csharp
class C
{
    void M(int a, (int, int) t)
    {
        a++;
        L: var (b, c) = t;
        var d = b + c;
        M(d, t);
    }
}
```

Before and after: RH5029 reports `var d`, and RH5021 reports `M`. Formatted:

```csharp
        a++;
        L: var (b, c) = t;

        var d = b + c;

        M(d, t);
```

Rule pages: the description of RH5029 and that of RH5021 each gain the sentence "A deconstruction that declares variables, such as `var (x, y) = pair;` or `(var x, y) = pair;`, counts as a declaration."

## Decisions

### A deconstruction declaration is a local declaration

The maintainer chose reading B of thoenissen/Reihitsu#1001 Q1: `var (b, c) = t;` and `(int e, int f) = t;` count as local declarations for RH5029, RH5021, and the formatter.

### A mixed left side counts

The maintainer decided that `(var h, f) = t;` counts as a local declaration, although it also assigns the existing `f`. The reason: declarations are meant to stand out, so this statement is separated as well.

### The declaration form counts, not the number of declared variables

The maintainer decided that `var (_, _) = t;` counts as a local declaration because of its `var (…)` form, although it declares no variable. The left side's syntax decides: a statement counts when its left side holds a declaration expression. `(var _, f) = t;` therefore counts as well.

### Other expression statements that declare a variable stay expression statements

An expression statement that declares a variable through an `out var` argument or a pattern variable, such as `int.TryParse(s, out var n);` or `_ = o is int n;`, is not a local declaration. The specs of RH5029 and RH5021 list it as a non-goal. The issues ask only about deconstructions, and the output for these statements is unchanged.

### One definition for all three rules

What counts as a local declaration is stated once, in SHARED-BLANK-009, and decided once, by `BlankLineSpacingPolicy` from the statement itself. RH5029, RH5021, and the formatter's blank-line and line-break phases (FMT-BLANK-002, FMT-BREAK-006) read that one decision, so the analyzers and the formatter cannot drift apart.

### A labeled deconstruction is not a local declaration

`L: var (b, c) = t;` is a labeled statement. A label hides the statement it holds from every rule that decides by the statement's kind, so a labeled deconstruction is placed as any other labeled statement, and its output is unchanged. The maintainer confirmed that its output stays as it is.

### The line-break phase splits lines in front of and behind a deconstruction declaration

The maintainer decided that a deconstruction declaration behind an empty statement, or next to a multi-line comment that starts on the previous statement's line, is treated like a local declaration statement in the same place: the line is broken behind the `;` or the comment's `*/`, and the blank line is inserted (FMT-BREAK-006).

### The rule pages say that a deconstruction counts

The maintainer decided that the rule pages of RH5029 and RH5021 each gain the sentence quoted under `Visible output changes`.

## Alternatives considered

- **Keep a deconstruction as an assignment (reading A of thoenissen/Reihitsu#1001 Q1)** — rejected by the maintainer. It splits a run of declarations and leaves the first declaration after an action unseparated.
- **Count only a deconstruction whose every element declares or discards** — rejected by the maintainer. A mixed left side declares variables too, and declarations are meant to stand out.
- **Count only a deconstruction that declares at least one variable** — rejected by the maintainer. `var (_, _) = t;` is written in the declaration form and reads as a declaration.
- **Count every statement that declares a variable, including `out var` and pattern variables** — rejected. Such a statement is a call or a test that happens to declare a variable, and nothing in the issues asks for it.
