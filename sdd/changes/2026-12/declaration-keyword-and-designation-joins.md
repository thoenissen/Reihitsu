# The keywords of a type, a namespace, a using declaration, and a `ref` type, and a pattern's designation, are joined

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-066, FMT-BREAK-067, FMT-UNSUP-017, FMT-BREAK-056 (clarified), FMT-BREAK-028 (clarified), FMT-BREAK-015 (clarified), FMT-BREAK-031 (clarified), FMT-BREAK-063 (clarified), FMT-INDENT-034 (clarified) |
| Depends on | [declaration-head-joins.md](declaration-head-joins.md), [unsupported-declaration-head-trivia.md](unsupported-declaration-head-trivia.md) |

## What

The line-break phase joins four more gaps of a declaration's head (FMT-BREAK-066):

- the gap behind the keyword of a type declaration — `class`, `struct`, `interface`, `enum`, `record`, `union` — and both gaps of `record class` and `record struct`;
- the gap behind the `namespace` keyword, block-scoped and file-scoped;
- the gap behind the `using` of a using declaration, `await using` included;
- the gaps behind the `ref`, `readonly`, and `scoped` keywords of a `ref` or `scoped` type: a `ref` field, a `ref` return type of a method, a delegate, or a lambda, a `ref` local, and a `scoped` local. The join applies wherever the type stands, also where only code the compiler rejects holds a `ref` type, such as a type argument or the type of a `typeof`; there, a comment, a directive, or disabled text in the gap keeps its line break, as on `main` (FMT-BREAK-001).

It also joins the gap between a recursive pattern (property or positional, with or without a type) or a list pattern and its designation (FMT-BREAK-067), wherever the pattern stands: an `is` expression, a `case` label, a switch arm, an argument. A pattern written over several lines keeps its layout, and the designation joins its closing token.

Before this change, the line behind each of these gaps stayed a continuation line (FMT-INDENT-034).

A comment, a directive, or disabled text behind a type declaration's or a namespace's keyword, or in front of a recursive or list pattern's designation, and a directive or disabled text behind a using declaration's `using`, are now unsupported: four new rows of FMT-UNSUP-017. The formatter refuses the input, the CLI leaves the file unchanged and reports it, and every code fix whose formatted node holds the shape is withheld (SHARED-FIX-010). A comment, a directive, or disabled text inside a `ref` or `scoped` type that is a declaration's type was already refused (FMT-UNSUP-024), and so was a comment behind a using declaration's `using` (FMT-UNSUP-004), which keeps its reason.

A `case` label's `when` guard behind a designation the formatter joins stays on the label's line, as it already did behind a declaration pattern's joined designation (FMT-BREAK-028, clarified).

A code fix that formats one of these declarations or patterns through the formatter now joins the gap; *Code-fix results* lists the fixes measured. A fix that keeps the line breaks of the code it does not lay out keeps them in these gaps too: the RH5110 fix keeps the code in front of a type's first constraint clause as written (RH5110-003), so its result does not change.

## Why

thoenissen/Reihitsu#2117 and thoenissen/Reihitsu#2118 asked whether these gaps should be joined. The formatter already joined the other gaps of a declaration's head that follow a keyword, a modifier, or a type: the modifiers (FMT-BREAK-041), the type and the name (FMT-BREAK-056), and the `delegate`, `event`, and `operator` keywords (FMT-BREAK-057). It also joined the designation of a declaration pattern onto its type (FMT-BREAK-056). In the gaps of this change, the name, type, or designation stood on a continuation line that read as a line of its own. They are not the last gaps of a head left split: the gap behind a finalizer's `~` stays as written (see *Decisions*).

Both issues are `agent-filed`. The run checked their premise on `main` (e9b2395): every gap they name keeps its line break with a continuation indent. The shapes are rare: no file of this repository's `src/` or of `thoenissen/Scruffy` holds one.

## Visible output changes

Every *before* below is the output of `main` at e9b2395, produced with `scripts/format.sh` or `scripts/apply-fix.sh`. Every *after* of the formatter is the output of `scripts/format.sh` on the built change, and is a fixed point of it. Every *after* under *Code-fix results* is the result of the built fix, and the code-fix tests of the named rules pin it.

### 1. The keywords of a type, a namespace, a using declaration, and a `ref` type are joined

```csharp
namespace
    N
{
    class
        C
    {
        ref int R()
        {
            using
                var w = new System.IO.MemoryStream();
            ref
                int q = ref s_f;

            return ref q;
        }

        static int s_f;
    }
}
```

Before: unchanged.

After:

```csharp
namespace N
{
    class C
    {
        ref int R()
        {
            using var w = new System.IO.MemoryStream();
            ref int q = ref s_f;

            return ref q;
        }

        static int s_f;
    }
}
```

### 2. The other type keywords, a file-scoped namespace, and the other `ref` and `scoped` types

```csharp
namespace
    N;

record
    class R1;

record class
    R2;

record
    struct R3;

struct
    S;

interface
    I;

enum
    E
{
    A
}

union
    U(int, string);

ref struct T
{
    ref
        readonly int F;
}

class
    C
{
    static int s_f;

    delegate ref
        int D();

    ref readonly
        int M()
    {
        return ref s_f;
    }

    void N()
    {
        scoped
            ref int b = ref s_f;
        var f = ref
            int () => ref s_f;
    }

    async System.Threading.Tasks.Task O()
    {
        await using
            var w = new System.IO.MemoryStream();
    }
}
```

Before: unchanged.

After:

```csharp
namespace N;

record class R1;

record class R2;

record struct R3;

struct S;

interface I;

enum E
{
    A
}

union U(int, string);

ref struct T
{
    ref readonly int F;
}

class C
{
    static int s_f;

    delegate ref int D();

    ref readonly int M()
    {
        return ref s_f;
    }

    void N()
    {
        scoped ref int b = ref s_f;
        var f = ref int () => ref s_f;
    }

    async System.Threading.Tasks.Task O()
    {
        await using var w = new System.IO.MemoryStream();
    }
}
```

### 3. The gaps next to the joined ones

The gap in front of a type parameter list and the gap behind the `using` of a using statement keep their line breaks. Only the type's keyword gap changes:

```csharp
class
    C
    <T>
{
    void M()
    {
        using
            (var w = new System.IO.MemoryStream())
        {
        }
    }
}
```

Before: unchanged.

After:

```csharp
class C
    <T>
{
    void M()
    {
        using
            (var w = new System.IO.MemoryStream())
        {
        }
    }
}
```

### 4. A `ref` type in front of a tuple type

```csharp
class C
{
    static (int, int) s_t;

    void M()
    {
        ref
            (int, int) r = ref s_t;
    }
}
```

Before: unchanged.

After: the join writes no space between `ref` and `(`, as for `ref(int, int) r` written on one line, which the formatter keeps today:

```csharp
class C
{
    static (int, int) s_t;

    void M()
    {
        ref(int, int) r = ref s_t;
    }
}
```

### 5. A designation joins its recursive or list pattern

```csharp
class C
{
    record R(int X);

    void M(object o, R n, int[] a)
    {
        if (o is { }
            r)
        {
        }

        if (a is []
            l)
        {
        }

        if (o is R(1)
            p)
        {
        }

        if (n is
            {
                X: 1,
            }
            q)
        {
        }

        switch (o)
        {
            case { }
                c:
                break;
        }

        var x = o switch
                {
                    { }
                        s => 1,
                    _ => 0,
                };
    }
}
```

Before: unchanged except for the multi-line property pattern, which the indentation phase already re-indents:

```csharp
        if (n is
              {
                  X: 1,
              }
                  q)
```

After:

```csharp
class C
{
    record R(int X);

    void M(object o, R n, int[] a)
    {
        if (o is { } r)
        {
        }

        if (a is [] l)
        {
        }

        if (o is R(1) p)
        {
        }

        if (n is
              {
                  X: 1,
              } q)
        {
        }

        switch (o)
        {
            case { } c:
                break;
        }

        var x = o switch
                {
                    { } s => 1,
                    _ => 0,
                };
    }
}
```

### 6. A comment or directive in the new gaps refuses the file

```csharp
namespace N
{
    class /* c */
        C
    {
    }
}
```

Before: formatted, and the comment and the line break are kept; exit code 0.

After: unchanged, and the CLI reports:

```text
error: <path>(3,11): unsupported syntax: a comment or directive between a type declaration's keyword and its name. The file was left unchanged.
```

exit code 2. The same holds behind `record`, `record class`, `record struct`, `struct`, `interface`, `enum`, and `union`.

```csharp
namespace // c
    N
{
    class C;
}
```

Before: formatted, unchanged; exit code 0.

After: unchanged, and the CLI reports `error: <path>(1,11): unsupported syntax: a comment or directive between namespace and its name. The file was left unchanged.`; exit code 2.

```csharp
class C
{
    void M(object o)
    {
        if (o is { } // c
            r)
        {
        }
    }
}
```

Before: formatted, unchanged; exit code 0.

After: unchanged, and the CLI reports `error: <path>(5,22): unsupported syntax: a comment or directive in front of the designation of a pattern. The file was left unchanged.`; exit code 2. The same holds behind a list pattern's `]` and a positional pattern's `)`, in a `case` label and a switch arm, and on one line (`o is { } /* c */ r`).

```csharp
class C
{
    void M()
    {
        using
#if X
#endif
            var w = new System.IO.MemoryStream();
    }
}
```

Before: formatted, unchanged; exit code 0.

After: unchanged, and the CLI reports `error: <path>(6,1): unsupported syntax: a comment or directive between using and its declaration's type. The file was left unchanged.`; exit code 2. The same holds behind the `using` of an `await using` declaration. A comment there keeps the reason it has on `main`, `a comment between a variable declaration's own tokens` (FMT-UNSUP-004).

No code fix whose formatted node holds one of these shapes is offered on that code any more. For example, RH5412 offers `class /* c */ C;` on `main` for `class /* c */ C⏎{⏎}`, and offers no fix after this change.

### 7. A `when` guard behind a joined designation stays on the label's line

```csharp
class C
{
    record R(object P);

    void M(R o)
    {
        switch (o)
        {
            case { }
                c when c.P != null:
                break;
        }
    }
}
```

Before:

```csharp
            case { }
                c
                when c.P != null:
                break;
```

After:

```csharp
            case { } c when c.P != null:
                break;
```

A pattern that FMT-BREAK-022 lays out over several lines still puts the `when` on a line of its own, as on `main`.

### 8. A region directive in the new gaps gets the new reason

```csharp
namespace N
{
#region R
    class
#endregion
        C
    {
        int _f;
    }
}
```

Before: unchanged, and the CLI reports `error: <path>(5,1): unsupported syntax: a region directive inside a member. The file was left unchanged.`

After: unchanged, and the CLI reports `error: <path>(5,1): unsupported syntax: a comment or directive between a type declaration's keyword and its name. The file was left unchanged.` The region shape is listed after every other shape, so the new row's reason wins (FMT-UNSUP-001).

### 9. A `ref` type that is no declaration's type

A `ref` type stands outside a declaration's type only in code the compiler rejects (CS1073, CS9130), which the formatter formats:

```csharp
using R = ref // c
    int;

class C
{
    void M()
    {
        var a = typeof(ref // c
            int);
        var b = typeof(ref readonly
#if X
            bogus
#endif
            int);
        N<ref // c
            int>();
        var d = typeof(ref
            int);
    }

    void N<T>()
    {
    }
}
```

Before: the last statement keeps `ref` and `int` on two lines, `var d = typeof(ref⏎            int);`.

After:

```csharp
using R = ref // c
    int;

class C
{
    void M()
    {
        var a = typeof(ref // c
            int);
        var b = typeof(ref readonly
#if X
            bogus
#endif
            int);

        N<ref // c
          int>();

        var d = typeof(ref int);
    }

    void N<T>()
    {
    }
}
```

Only the last statement changes: `typeof(ref int)` is joined. The gaps that hold a comment, a directive, or disabled text keep their line breaks, the comment and the directive their lines, and the token behind them its line, as on `main`; FMT-UNSUP-024 does not refuse them, because the type is no declaration's type.

### Code-fix results

These fixes format a node that holds a joined gap. The list is the fixes measured, not a complete list.

- **RH5412** (and RH5413 to RH5418, which share its fix) formats the whole type declaration. On `class⏎C⏎{⏎}` inside a namespace, the result is `class⏎    C;` on `main` and `class C;` after.
- **RH7101** formats each field it splits. On `ref⏎readonly int F, G;` in a `ref struct`, the result is two fields `ref⏎readonly int F;` and `ref⏎readonly int G;` on `main`, and `ref readonly int F;` and `ref readonly int G;` after.
- **RH5417** formats the whole method. On `ref readonly⏎int M() { return ref s_f; }`, the result is the method with its head on two lines on `main`, and `ref readonly int M()` followed by its block after.
- **RH5302** formats the `&&`/`||` chain. On `return o is { }⏎r && b⏎|| b;`, the result on `main` keeps `r && b` on a continuation line, and after it is:

  ```csharp
          return o is { } r && b
                 || b;
  ```

- **RH5306** formats the list pattern. On `a is [1,⏎2]⏎l`, the result on `main` is:

  ```csharp
          if (a is [
                       1,
                       2
                   ]
              l)
  ```

  After:

  ```csharp
          if (a is [
                       1,
                       2
                   ] l)
  ```

- **RH5401** and **RH5419** go from withheld to offered. On a property `ref⏎int P =>⏎ref s_f;` and an indexer `ref readonly⏎int this[int i] =>⏎ref s_f;`, the diagnostics are reported on `main`, but no fix is offered: formatted, the declaration keeps `ref⏎int` on two lines (RH5401-004, RH5419-004). After this change, the formatter puts each on one line, and the fixes are offered (RH5401-003, RH5419-003), with the results `ref int P => ref s_f;` and `ref readonly int this[int i] => ref s_f;`.
- **RH5111** is unchanged. It formats a declarator, and the `using` of `using⏎var w =⏎new …;` lies outside that node, so its result keeps `using⏎var w = new …;` as on `main`.

## Special cases

### Deleted

None. No phase had a special case for a comment, a directive, or disabled text in the gaps the four new rows of FMT-UNSUP-017 declare. A search of the formatter found no code that reads the trivia between a type declaration's or a namespace's keyword and its name, between a using declaration's `using` and its type, or between a pattern and its designation. The only code that reads the designation of a recursive or list pattern is `DeclaredNameSpacingRule`, which reads no trivia. Declaring the gaps keeps the new joins free of a refusal of their own, the `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` check they would otherwise need, the join behind a using declaration's `using` included. The gaps inside a `ref` or `scoped` type are not declared: FMT-UNSUP-024 refuses a comment, a directive, or disabled text there only where the type is a declaration's type, so the precheck does not cover every such gap, and their join keeps that check (*Checked and kept*). The maintainer chose to declare the shapes knowing that nothing existing is deleted.

### Checked and kept

- **`LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` in the `JoinedGap.StatementSemicolon` arm of `ContinuationJoinRewriter.IsJoinedGap`.** A directive or disabled text in front of a statement's `;` stays supported (FMT-UNSUP-017). The gap behind a using declaration's `using` does not use it: a directive there is declared.
- **The same check, now also in the `JoinedGap.RefTypeKeyword` arm.** The join behind the `ref`, `readonly`, or `scoped` of a `ref` or `scoped` type uses it, because the precheck refuses trivia in that gap only inside a declaration's type (FMT-UNSUP-024). A `ref` type elsewhere — a type argument, a `typeof`, a `default`, a `sizeof`, a cast, an `as`, a `stackalloc`, a using alias, a base type, a constraint, a `catch` without a name — parses with only compiler errors, and without the check the join would put the code behind a `//` comment into it or move a directive off the start of its line. With it, such a gap keeps its line breaks, as on `main`. No new code: the existing check guards one more arm.
- **FMT-UNSUP-023's refusal of a region directive in the header of a type or a namespace and inside a member.** It serves every other place of a header and a member. In the new gaps, the new rows give the reason, because the region shape is listed after every other.
- **`DeclaredNameSpacingRule`.** It writes the space between a pattern and its designation and reads no trivia.

## Decisions

### Join the gaps of thoenissen/Reihitsu#2117 (lead, rare shape)

The type and namespace keyword gaps, the `using` of a using declaration, and the `ref` type gaps are joined. That was option A of the run's question, as the raising role recommended. No corpus file holds the shape.

### Join the neighbours, and the list is complete (lead, rare shape)

The file-scoped namespace, `record⏎class`, `record class⏎R`, `ref⏎readonly`, `delegate ref⏎int`, `ref readonly⏎int`, `scoped⏎ref`, and a lambda's `ref⏎int ()` are joined. The gap in front of a type's type parameter list (`class C⏎<T>`) and the `(` of a using statement (`using⏎(`) keep their line breaks: the gap behind a type's name belongs to the name, and the `(` belongs to a statement.

### `union` and `await using` follow the answered pattern (lead, answered pattern)

`union⏎U` and `await using⏎var` were not named in the question. Both are covered by its reason, which gives one output for each: a type declaration's keyword, and the `using` of a using declaration, are joined, and a comment behind `union` is refused with the type declaration row's reason.

### Join a designation behind a recursive or list pattern (lead, rare shape)

The designation joins in an `is` expression, a `case` label, and a switch arm. A pattern written over several lines keeps its layout, and the designation joins its closing token.

### Declare a comment or directive between a type declaration's or a namespace's keyword and its name (maintainer, answer 1a)

The maintainer chose to declare the shape unsupported in this change, as a new row of FMT-UNSUP-017, rather than keep the comment and skip the join across it. The reason text `a comment or directive between a type declaration's keyword and its name` is the one shown with the question.

### Declare a comment or directive in front of a recursive or list pattern's designation (maintainer, answer 2a)

The maintainer chose to declare the shape unsupported in this change, as a new row of FMT-UNSUP-017, as between a declaration pattern's type and its designation. The reason text `a comment or directive in front of the designation of a pattern` is the one shown with the question.

### The namespace's reason text (lead, rare shape)

A namespace is not a type declaration, so its gap is a row of its own with the reason `a comment or directive between namespace and its name`.

### Declare a directive or disabled text behind a using declaration's `using` (maintainer, answer a)

The maintainer chose to declare the shape unsupported in this change, as a new row of FMT-UNSUP-017 with the reason `a comment or directive between using and its declaration's type`, rather than keep the conditional group and skip the join across it. A comment there keeps FMT-UNSUP-004's reason, as it does on `main`.

### A `ref` in front of a tuple type joins like any other (lead, rare shape)

`ref⏎(int, int) r` becomes `ref(int, int) r`: the join writes the minimal separator, and the space behind a `ref` in front of a tuple type in a declaration is not decided by this change. A later decision on that space applies to the joined line as to one written so. This delivers the wrapped-`ref` part of thoenissen/Reihitsu#1550; its spacing question stays open.

### A finalizer's `~` keeps its line break (lead, rare shape)

`~⏎C()` stays as written: the `~` is no keyword this change joins, and joining it would raise its own question for a comment between `~` and the name. The neighbours' list of the decision above stays complete for keywords; the finalizer is outside it.

### A `ref` type that is no declaration's type keeps its line break across a comment or directive (lead, rare shape)

`typeof(ref // c⏎int)`, `M<ref // c⏎int>()`, and `using R = ref⏎#if X⏎#endif⏎int;` stay as written, as on `main`. Joining across the trivia would take the code behind a `//` comment into it or move a directive off the start of its line, so FMT-BREAK-001 refuses the join there, as for every join; the check this needs already exists. Only code the compiler rejects holds such a type, and no corpus file does.

### A `when` guard behind a joined designation stays on the label's line (lead, rare shape)

`case { }⏎c when c.P != null:` becomes `case { } c when c.P != null:`. FMT-BREAK-028 judges the pattern on the line it becomes once the designation is joined, as it already does on `main` for `case int⏎i when i > 0:`, which FMT-BREAK-056 joins. Judging the pattern as written would put the `when` on its own line behind one join and not behind the other.

### Two new requirements

Each issue gets one new requirement in `formatter/line-breaks-joins.md`. FMT-BREAK-056 and FMT-BREAK-057 each keep the one decision they record, and their boundary sentences point at the new requirements.

## Alternatives considered

- **Keep the gaps as written** (option B of each question) — rejected: the name, type, or designation would stay on a continuation line, away from the keyword or pattern that declares it, while the neighbouring gaps of a head and a declaration pattern's designation are joined.
- **Keep a comment in the type, namespace, and designation gaps, and skip the join across it** — rejected by the maintainer (1a, 2a).
- **Keep a directive behind a using declaration's `using`, and skip the join across it** — rejected by the maintainer (answer a).
- **Also join the gap behind a finalizer's `~`** — rejected: no corpus file holds it, and a comment there would need a decision of its own.
- **Judge a `case` pattern as written for its `when` guard** — rejected: it would treat a designation joined onto a type and one joined onto a recursive pattern differently.
- **Also join the gap behind a type's name (`class C⏎<T>`)** — rejected: that gap is not the keyword's.
- **Widen FMT-BREAK-056 and FMT-BREAK-057** instead of adding requirements — rejected: each already records one decision with its own reason.
