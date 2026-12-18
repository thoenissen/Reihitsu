# The keywords of a type, a namespace, a using declaration, and a `ref` type, and a pattern's designation, are joined

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-066, FMT-BREAK-067, FMT-UNSUP-017, FMT-BREAK-056 (clarified), FMT-BREAK-028 (clarified), FMT-BREAK-015 (clarified), FMT-BREAK-031 (clarified), FMT-BREAK-063 (clarified), FMT-INDENT-034 (clarified), FMT-UNSUP-024 (widened to every `ref` or `scoped` type) |
| Depends on | [declaration-head-joins.md](declaration-head-joins.md), [unsupported-declaration-head-trivia.md](unsupported-declaration-head-trivia.md) |

## What

The line-break phase joins four more gaps of a declaration's head (FMT-BREAK-066):

- the gap behind the keyword of a type declaration — `class`, `struct`, `interface`, `enum`, `record`, `union` — and both gaps of `record class` and `record struct`;
- the gap behind the `namespace` keyword, block-scoped and file-scoped;
- the gap behind the `using` of a using declaration, `await using` included;
- the gaps behind the `ref`, `readonly`, and `scoped` keywords of a `ref` or `scoped` type: a `ref` field, a `ref` return type of a method, a delegate, or a lambda, a `ref` local, and a `scoped` local. The join applies wherever the type stands, also where only code the compiler rejects holds a `ref` type, such as a type argument, the type of a `typeof`, or the type of a using alias.

It also joins the gap between a recursive pattern (property or positional, with or without a type) or a list pattern and its designation (FMT-BREAK-067), wherever the pattern stands: an `is` expression, a `case` label, a switch arm, an argument. A pattern written over several lines keeps its layout, and the designation joins its closing token.

Before this change, the line behind each of these gaps stayed a continuation line (FMT-INDENT-034).

A comment, a directive, or disabled text behind a type declaration's or a namespace's keyword, or in front of a recursive or list pattern's designation, and a directive or disabled text behind a using declaration's `using`, are now unsupported: four new rows of FMT-UNSUP-017. The formatter refuses the input, the CLI leaves the file unchanged and reports it, and every code fix whose formatted node holds the shape is withheld (SHARED-FIX-010). A comment, a directive, or disabled text inside a `ref` or `scoped` type that is a declaration's type was already refused (FMT-UNSUP-024), and so was a comment behind a using declaration's `using` (FMT-UNSUP-004), which keeps its reason. FMT-UNSUP-024 now also refuses one inside a `ref` type that is no declaration's type, with the same reason, `a comment or directive inside a declaration's type`; only code the compiler rejects holds such a type.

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

A `ref` type stands outside a declaration's type only in code the compiler rejects (CS1073, CS9130), which the formatter formats. Without a comment or a directive inside it, its gaps are joined:

```csharp
using R = ref
    int;

class C
{
    void M()
    {
        var a = typeof(ref
            int);
        var b = typeof(ref readonly
            int);
        N<ref
            int>();
    }

    void N<T>()
    {
    }
}
```

Before:

```csharp
using R = ref
    int;

class C
{
    void M()
    {
        var a = typeof(ref
            int);
        var b = typeof(ref readonly
            int);

        N<ref int>();
    }

    void N<T>()
    {
    }
}
```

After:

```csharp
using R = ref int;

class C
{
    void M()
    {
        var a = typeof(ref int);
        var b = typeof(ref readonly int);

        N<ref int>();
    }

    void N<T>()
    {
    }
}
```

The type argument was already joined on `main` (FMT-BREAK-015); the using alias and the two `typeof`s are joined now.

With a comment, a directive, or disabled text inside it, on a line of its own or on one line:

```csharp
using R = ref // c
    int;

class C
{
    void M()
    {
        var a = typeof(ref readonly
#if X
            bogus
#endif
            int);
        var b = typeof(ref /* c */ int);
        N<ref // c
            int>();
    }

    void N<T>()
    {
    }
}
```

Before: formatted; exit code 0. The comments, the directives, and the disabled text keep their lines and the line breaks behind them, and the formatter only puts a blank line in front of `N<ref // c` and indents its `int>();` two columns right of `N`.

After: unchanged, and the CLI reports:

```text
error: <path>(1,15): unsupported syntax: a comment or directive inside a declaration's type. The file was left unchanged.
```

exit code 2. The same holds in every other place a `ref` type parses: a `default`, a `sizeof`, a cast, an `as`, a `stackalloc`, a base type, a constraint's type, and the type of a `catch` declaration without a name. A comment in front of the `ref` (`typeof(/* c */ ref int)`) and behind the type's last token is not inside the type and stays supported.

No code fix whose formatted node holds such a type with a comment or directive inside it is offered any more (SHARED-FIX-010). For example, RH5302 formats the `&&`/`||` chain of `typeof(ref // c⏎int) == null && …`; its fix is withheld after this change. That path was traced, not run.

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

- **The `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` check in the `JoinedGap.RefTypeKeyword` arm of `ContinuationJoinRewriter.IsJoinedGap`.** The audit found the join behind a `ref` type's `ref`, `readonly`, or `scoped` crossing a comment or directive in a `ref` type that is no declaration's type, and the repair would have guarded that arm with the check. With FMT-UNSUP-024 widened to every `ref` or `scoped` type, the precheck refuses every such trivia before the phase runs, so the arm joins without the check, as the arms of the other new gaps do.

No phase had a special case for a comment, a directive, or disabled text in the gaps the four new rows of FMT-UNSUP-017 declare. A search of the formatter found no code that reads the trivia between a type declaration's or a namespace's keyword and its name, between a using declaration's `using` and its type, or between a pattern and its designation. The only code that reads the designation of a recursive or list pattern is `DeclaredNameSpacingRule`, which reads no trivia. Declaring the gaps keeps the new joins free of a refusal of their own, the `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` check they would otherwise need, the join behind a using declaration's `using` included. The maintainer chose to declare the shapes knowing that nothing existing on `main` is deleted.

### Checked and kept

- **`LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` in the `JoinedGap.StatementSemicolon` arm of `ContinuationJoinRewriter.IsJoinedGap`.** A directive or disabled text in front of a statement's `;` stays supported (FMT-UNSUP-017). The gap behind a using declaration's `using` does not use it: a directive there is declared.
- **The guard of `ListElementInteriorJoinRewriter` that keeps a comment's line inside a type argument list (FMT-BREAK-015).** On `main` it also kept `N<ref // c⏎int>()` as written. That gap is now FMT-BREAK-066's, and FMT-UNSUP-024 refuses the comment, but the guard serves every other element of a type argument list and of the other lists, and stays.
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

### Declare a comment or directive inside a `ref` type that is no declaration's type (maintainer, answer A)

The audit found a `ref` type outside FMT-UNSUP-024's types — a using alias, a type argument, a `typeof`, a `default`, a `sizeof`, a cast, an `as`, a `stackalloc`, a base type, a constraint, a `catch` without a name — whose gaps the join reaches with a comment or directive inside. Asked whether such a comment or directive is declared unsupported in this change, widening the refusal FMT-UNSUP-024 makes for a declaration's `ref` type, the maintainer answered "A yes, unsupported". FMT-UNSUP-024 now refuses a comment, a directive, or disabled text between two tokens of every `ref` or `scoped` type, wherever it stands, with its reason `a comment or directive inside a declaration's type`, and the join behind the type's keywords needs no refusal of its own. This replaces keeping the line break across the trivia, as on `main`, which an earlier draft of this change chose. Only code the compiler rejects holds such a type, and no corpus file does.

### A `ref` type that is no declaration's type joins like any other (lead, rare shape)

`typeof(ref⏎int)` becomes `typeof(ref int)`, and `using R = ref⏎int;` becomes `using R = ref int;`; `main` keeps both on two lines. The join applies wherever the type stands, by the reason of the decision that joins the neighbours. Only code the compiler rejects holds such a type, and no corpus file does.

### A `when` guard behind a joined designation stays on the label's line (lead, rare shape)

`case { }⏎c when c.P != null:` becomes `case { } c when c.P != null:`. FMT-BREAK-028 judges the pattern on the line it becomes once the designation is joined, as it already does on `main` for `case int⏎i when i > 0:`, which FMT-BREAK-056 joins. Judging the pattern as written would put the `when` on its own line behind one join and not behind the other.

### Two new requirements

Each issue gets one new requirement in `formatter/line-breaks-joins.md`. FMT-BREAK-056 and FMT-BREAK-057 each keep the one decision they record, and their boundary sentences point at the new requirements.

## Alternatives considered

- **Keep the gaps as written** (option B of each question) — rejected: the name, type, or designation would stay on a continuation line, away from the keyword or pattern that declares it, while the neighbouring gaps of a head and a declaration pattern's designation are joined.
- **Keep a comment in the type, namespace, and designation gaps, and skip the join across it** — rejected by the maintainer (1a, 2a).
- **Keep a directive behind a using declaration's `using`, and skip the join across it** — rejected by the maintainer (answer a).
- **Keep a comment or directive inside a `ref` type that is no declaration's type, and skip the join across it** — rejected by the maintainer (answer A).
- **Also join the gap behind a finalizer's `~`** — rejected: no corpus file holds it, and a comment there would need a decision of its own.
- **Judge a `case` pattern as written for its `when` guard** — rejected: it would treat a designation joined onto a type and one joined onto a recursive pattern differently.
- **Also join the gap behind a type's name (`class C⏎<T>`)** — rejected: that gap is not the keyword's.
- **Widen FMT-BREAK-056 and FMT-BREAK-057** instead of adding requirements — rejected: each already records one decision with its own reason.
