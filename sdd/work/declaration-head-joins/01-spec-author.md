Role: spec author
Commit: f7ba515
Verdict: #2117: shape question; #2118: shape question

No spec diff and no change doc are written yet. Whether any requirement is written at all, how far it reaches, and whether a comment in the new gaps is refused (a new FMT-UNSUP row) or kept (a guard in the join) all decide the shape of the draft. So this handover holds only the questions and their inputs, as `squad/roles/spec-author.md`, *Before the full draft*, asks. The prompt carried no intended fix. Both issues are `agent-filed`. Their recommendation, and the line in #2117 that "a comment or directive in a gap stays kept under FMT-BREAK-001", are treated as proposals, not as decisions.

How the outputs were measured: every *Before* is `scripts/format.sh` on `main` (e9b2395, unchanged on this branch). For every *After A*, the gap was joined by hand and the result was formatted twice with `scripts/format.sh`. Both runs changed nothing but the final newline, which the cleanup phase removes in every file. So all layout outside the joined gap is real output. The fixtures are under `/tmp/sa-dhj/` (outside the repository).

## thoenissen/Reihitsu#2117

### Changed requirements

_None yet._ This waits for the shape questions.

### Examples for the tests

_None yet._

### Examples checked

- The issue's input (`intake-2117-a.cs.txt`): Before is unchanged on `main`. The issue's *After A* text is a fixed point of `scripts/format.sh`.
- The neighbours below: Before and After A were measured as stated above. Each is a fixed point of `scripts/format.sh`, and both compile (`scripts/compile-fixture.sh`). The question 1 input and the question 3 input compile as well.

### Output questions

**1 · Formatter · a line break inside a declaration's head (the issue's three cases)**

Input:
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

Before (`main`): unchanged. Each name and type stays on a continuation line.

After, A (recommended):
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

After, B: unchanged (today's output).

Why A: the formatter already joins every other gap of a declaration's head: modifiers, the type and the name, and the `delegate`, `event`, and `operator` keywords. These would be the only head gaps left split.

**2 · Formatter · the neighbours of question 1 (shape)**

This asks whether the answer to 1 is a principle ("every gap from a declaration's first keyword through its name joins") or holds only for the three cases. The input is one file. Each row shows one gap.

| Input (gap marked ⏎) | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `namespace⏎N;` (file-scoped) | kept, `N;` on a continuation line | `namespace N;` | kept |
| `record⏎class R1;` | kept | `record class R1;` | kept |
| `record class⏎R2;` | kept | `record class R2;` | kept |
| `ref⏎readonly int F;` (ref field) | kept | `ref readonly int F;` | kept |
| `delegate ref⏎int D();` | kept | `delegate ref int D();` | kept |
| `ref readonly⏎int M()` | kept | `ref readonly int M()` | kept |
| `scoped⏎ref int b = ref s_f;` | kept | `scoped ref int b = ref s_f;` | kept |
| `var f = ref⏎int () => ref s_f;` (lambda return type) | kept | `var f = ref int () => ref s_f;` | kept |
| `using⏎(var w = …)` (using **statement**) | kept | kept, on both sides of this boundary | kept |
| `class E⏎<T>` (behind the name) | kept, `<T>` on a continuation line | kept, on both sides of this boundary | kept |

The joined rows of A make up the whole list. They are the head gaps that no requirement owns today: the keyword(s) of a type declaration and of a namespace, and the gaps inside a `ref`, `ref readonly`, or `scoped` type of a declaration's type, which is the set of types FMT-UNSUP-024 names. The two kept rows are the other side of the boundary. The `using` statement's `(` belongs to a statement, as in `lock⏎(`, and the gap behind a type's name is not part of the head keyword. A `ref` in a tuple element is thoenissen/Reihitsu#1550's and is not in this list. An extension block (`extension⏎(int i)`) and `readonly ref⏎struct` are already joined on `main`.

Full formatted file, Before:
```csharp
namespace
    N;

record
    class R1;

record class
    R2;

ref struct S
{
    ref
        readonly int F;
}

class
    C<T>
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

        using
            (var w = new System.IO.MemoryStream())
        {
        }
    }
}
```

After, A:
```csharp
namespace N;

record class R1;

record class R2;

ref struct S
{
    ref readonly int F;
}

class C<T>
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

        using
            (var w = new System.IO.MemoryStream())
        {
        }
    }
}
```

After, B: the Before text.

Why A: one rule ("a declaration's head stands on one line") is easier to predict than a list of keywords. These neighbours split the head just as the issue's cases do.

**3 · Formatter · a comment in a type declaration's keyword gap (escalation 10: declare the shape unsupported)**

This is asked only if 1 or 2 is answered A. On `main`, a comment is already refused in the `using` gap (FMT-UNSUP-004, `using // c⏎var w = …;`). It is also refused inside a `ref` or `scoped` type (FMT-UNSUP-024, `ref // c⏎int P => …`). Only the gaps of a type declaration's or a namespace's keyword(s) still accept a comment.

Input:
```csharp
namespace N
{
    class /* c */
        C
    {
    }
}
```

Before (`main`): unchanged. The comment and the break are kept.

After, A (recommended): unchanged, and the file is refused:
```text
error: <path>(3,11): unsupported syntax: a comment or directive between a type declaration's keyword and its name. The file was left unchanged.
```
No code fix whose formatted node holds this class declaration is then offered on that code. The shape is declared in this work, as a new row of the gaps table that FMT-UNSUP-017 already has.

After, B: unchanged. The comment keeps the line break, and the name stays on a continuation line. The join is skipped across it.

Why A: this matches every other head gap, where the maintainer first kept a comment and later declared it unsupported. With the gap refused, the join needs no refusal of its own. Under B, the join needs a guard that skips it across a comment. That guard is a cheap check that already exists for the `;` of a statement. Declaring deletes no existing special case. It only avoids adding that guard.

### Internal choices

- Neither issue writes a separate spec of its own. I recommend that the draft extend `formatter/line-breaks-joins.md` (FMT-BREAK) with one new requirement per issue. FMT-BREAK-056 and FMT-BREAK-057 are left as they are, except for their boundary sentences ("a type declaration's keyword and its name (`class⏎C`) are not this requirement's", "a designation behind a pattern that is no type … is not this requirement's"). Those sentences are changed to point at the new requirements. The other option is to widen FMT-BREAK-057 and FMT-BREAK-056 themselves. I rejected it because each already holds one decision with its own `Why:`.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2118

### Changed requirements

_None yet._ This waits for the shape questions.

### Examples for the tests

_None yet._

### Examples checked

- The issue's input and the list-pattern case (`intake-2118.cs.txt`): Before is unchanged on `main`. The After A below is a fixed point of `scripts/format.sh`.
- Question 4: the input, Before, and After A were measured as stated above. The input and After A compile (`scripts/compile-fixture.sh`), and After A is a fixed point. The question 5 input compiles.

### Output questions

**4 · Formatter · a designation on the line after a recursive or list pattern (with its neighbours)**

Input:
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

Before (`main`): every designation stays on a continuation line. The multi-line property pattern is indented by FMT-INDENT, which already happens today:
```csharp
        if (n is
              {
                  X: 1,
              }
                  q)
```

After, A (recommended):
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

After, B: unchanged (today's output).

The list of cases is complete. Only a declaration pattern, a `var` pattern (already joined, FMT-BREAK-056), a recursive pattern (property, positional, or typed), and a list pattern can carry a designation. A recursive or list pattern written over several lines keeps its own layout, and the designation joins its closing `}`, `)`, or `]`. That is the multi-line row above, the other side of a single-line pattern.

Why A: the designation is declared by the pattern in front of it, just as `int i` is declared by its type, which FMT-BREAK-056 already joins.

**5 · Formatter · a comment between a recursive or list pattern and its designation (escalation 10: declare the shape unsupported)**

This is asked only if 4 is answered A.

Input:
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

Before (`main`): unchanged. The comment and the break are kept.

After, A (recommended): unchanged, and the file is refused:
```text
error: <path>(5,22): unsupported syntax: a comment or directive in front of the designation of a pattern. The file was left unchanged.
```
No code fix whose formatted node holds this pattern is then offered on that code. The shape is declared in this work, as a new row of FMT-UNSUP-017's gaps table.

After, B: unchanged. The comment keeps the line break, and the designation stays on a continuation line.

Why A: a comment between a declaration pattern's type and its designation is already refused (FMT-UNSUP-017). The same gap behind any other pattern should behave alike. Declaring deletes no existing special case. It only avoids adding a guard to the join.

### Internal choices

- See #2117: one new FMT-BREAK requirement in `formatter/line-breaks-joins.md`, and FMT-BREAK-056's boundary sentence pointing at it.

### Follow-up candidates

_None._

## Whole run

Facts the follow-up filter reads, for every question above:

- **Damage:** none. On `main`, every case keeps its line break with a continuation indent. No code, comment, or directive is dropped or moved, and the output compiles.
- **Corpus:** no corpus hit. `rg` over this repository's `src/` and over a shallow clone of `thoenissen/Scruffy` found no type or namespace keyword, `using`, `ref`, or `scoped` ending a line before a declaration's head continues. It also found no designation on the line after a `}` or `]` of a pattern.
- So every question here is about a rare shape in the sense of `squad/maintainer.md`, *What reaches the maintainer*. Questions 3 and 5 are escalation 10, which is asked for any shape.

Once the questions are answered, the full draft has two parts. One is the change doc (Visible output changes and Decisions, plus `Special cases` if 3 or 5 is A). The other is the FMT-BREAK requirements (and the FMT-UNSUP-017 rows) with their examples, the stale examples, and the code fixes that format a type declaration, a local declaration, or a pattern. The draft names those fixes once the reach is known.
