Role: spec author
Commit: 158911b
Verdict: shape question

The full draft is not written yet. The questions below decide how far the new shape reaches. The full spec diff and change doc follow once they are answered (role file, *Before the full draft*). My prompt carried no intended fix or verdict.

## Facts the questions rest on

- The maintainer's answer recorded in `sdd/changes/2026-12/accessor-list-wrapped-declaration.md` (*The RH5111 fix result keeps the one-line list; the comment's position is declared unsupported separately*) covers a comment between a declaration's type and its name, shown on a property (`public int // c⏎Q`). It does not say whether a directive or disabled text there is covered, and it does not name the other declaration kinds.
- An earlier maintainer answer, in `sdd/changes/2026-12/declaration-head-joins.md` (*A comment in these gaps keeps the line break*, option A), kept comments, directives, and disabled text supported in both gaps of a declaration's head: type to name (FMT-BREAK-056), and behind `delegate`/`event`/`implicit`/`explicit`/`operator`/`checked` (FMT-BREAK-057). The later answer overrides it for comments in the type–name gap only.
- Special cases that exist today for this gap, in the code at 158911b:
  - `ContinuationJoinRewriter.IsJoinedGap` joins `JoinedGap.DeclarationTypeName` only when `WouldJoinAcrossUnjoinableTrivia(previousToken, token) == false`. This is the one guard for this gap. The same arm serves `StatementSemicolon` and `DeclarationHeadKeyword`, so the shared helper stays in any case.
  - Spec text: FMT-BREAK-056's paragraph "A comment, a directive, or disabled text in the gap keeps its line breaks …", the FMT-BREAK-024 example that shows `public int // c⏎P { get; set; }`, and the `JoinedGap` and `JoinedGapUtilities` comments that call the head gaps "not refused".
  - If only comments are refused, a directive or disabled text in the gap still needs the guard, so the formatter deletes nothing (`sdd/policy.md`: "A shape that deletes nothing is not declared"). If comments, directives, and disabled text are all refused, the `DeclarationTypeName` gap joins without the guard.
- The issue proposes deleting FMT-BREAK-024's qualifier "a declaration that stays over several lines". That qualifier is not deletable: it also serves indexers whose parameter list a comment keeps wrapped (`int this[int a, // a⏎int b] { get; }`), and multi-line literals and comments. Only its comment-in-the-gap example changes. This is a fact for the draft, not a question.
- Variable declarations already refuse a comment in this gap (FMT-UNSUP-004). Fields with several declarators also refuse a directive or disabled text there (FMT-UNSUP-010). A directive in the gap of a local, or of a field with one declarator, is formatted today.
- The CLI line for a refused file, measured on an FMT-UNSUP-004 input: `Error: <path>(5,13): unsupported syntax: a comment between a variable declaration's own tokens. The file was left unchanged.`
- RH5111 on the issue's input is offered today (`scripts/apply-fix.sh RH5111`, measured: fixed, result `Q { get; set; } = 5;`). Once the shape is declared it is withheld (SHARED-FIX-010). No other fix was measured yet.

All *Before* blocks below are `scripts/format.sh` output at 158911b (fixtures under `/tmp/sa2122/`, outside the repository).

## Output questions

**1 · Formatter, CLI — a directive or disabled text between a declaration's type and its name**

Input:
```csharp
class C
{
    public int
#if X
        // x
#endif
        P { get; set; }

    void M()
    {
        int
#if X
#endif
            x = 1;
    }
}
```

Before (`main`): formatted. The output is identical to the input, because the line breaks around the directives are kept.

After, A (recommended): the input unchanged, and the CLI reports:
`Error: <path>(4,1): unsupported syntax: a comment or directive between a declaration's type and its name. The file was left unchanged.`
Code fixes that format such a declaration, for example RH5111 on a property initializer, are no longer offered there. Declared in this change.

After, B: formatted as today (output identical to the input). Only comments in this place are refused.

Why A: refusing comments alone keeps the formatter's guard for this place, because directives still need it, so it would refuse files without removing any special case.
Special cases A deletes: the line-break phase's refusal to join a declaration's type and name across a comment, a directive, or disabled text.

**2 · Formatter, CLI — a comment between the type and the name on one line**

Input:
```csharp
class C
{
    public int /* c */ P { get; set; }
}
```

Before (`main`): formatted, unchanged.

After, A (recommended): the input unchanged, and the CLI reports `Error: <path>(3,16): unsupported syntax: a comment or directive between a declaration's type and its name. The file was left unchanged.` Code fixes that format the property are no longer offered there. Declared in this change.

After, B: formatted as today. Only a comment that is followed by a line break before the name is refused.

Why A: the place in the code is the same whether or not a line break follows, which is how every other declared place works. Refusing only by line break would need a text rule.
Note for the lead: the maintainer's earlier answer says "not supported at that position", without a line condition. This case may already follow that answered pattern. Your call whether to ask.

**3 · Formatter, CLI — which declarations the shape covers**

Input:
```csharp
using System;
using System.Linq;

class C
{
    public int // c
        Get()
    {
        return 1;
    }

    int // c
        this[int i] => i;

    void M(int[] xs, object o)
    {
        foreach (var // c
            z in xs)
        {
        }

        try
        {
        }
        catch (Exception // c
            e)
        {
        }

        if (o is int // c
            i)
        {
        }

        N(out int /* c */ w);
        var q = from int // c
                    y in xs
                select y;
    }

    void N(out int a) => a = 1;
}
```

Before (`main`):
```csharp
using System;
using System.Linq;

class C
{
    public int // c
        Get()
    {
        return 1;
    }

    int // c
        this[int i] => i;

    void M(int[] xs, object o)
    {
        foreach (var // c
            z in xs)
        {
        }

        try
        {
        }
        catch (Exception // c
            e)
        {
        }

        if (o is int // c
            i)
        {
        }

        N(out int /* c */ w);

        var q = from int // c
            y in xs
                select y;
    }

    void N(out int a)
    {
        a = 1;
    }
}
```

After, A (recommended): the input unchanged, with the CLI line as in question 1, located at the first comment (6,16). Each of these places is refused on its own. This is the complete list of what A covers: every place where the formatter joins a declaration's type and the name it declares. That is a property, an indexer, an event with accessors, a method, a local function, a delegate, an operator, a variable declaration, a `foreach` loop variable, a `catch` variable, an `out`/deconstruction declaration, a type or `var` pattern with a name (`o is int i`, `o is var v`), and a typed `from`/`join` variable. Declared in this change.

After, B: only member and local-function declarations are refused: property, indexer, event, method, local function, delegate, operator. The `foreach`, `catch`, `out`, pattern, and `from` cases are formatted as in *Before*.

Why A: it is the same place in every declaration, and the formatter treats every one of them alike today.
Special cases A deletes beyond B: under B, the guard from question 1 has to stay for the statement-level kinds, so B deletes nothing.
Note for the lead: this case too may follow the answered pattern ("not supported at that position"). Your call whether to ask.

**4 · Formatter, CLI — neighbours the issue names: a comment inside the type, and between `this` and `[`**

Input:
```csharp
using System.Collections.Generic;

class C
{
    public List<int // c
        > T { get; set; }

    public (int, // c
        int) U { get; set; }

    int this /* c */
        [byte a] => a;
}
```

Before (`main`):
```csharp
using System.Collections.Generic;

class C
{
    public List<int // c
                > T { get; set; }

    public (int, // c
            int) U { get; set; }

    int this /* c */
        [byte a] => a;
}
```

After, A (recommended): formatted as today. None of these is declared.

After, B: the input unchanged, with a CLI line for each place: a comment inside a declaration's type, and a comment between an indexer's `this` and its `[`. Declared in this change.

Why A: these comments are not between the type and the name. Each is a different place with its own layout rules. A comment behind a tuple element's comma is written like one in any list.
Special cases B would delete: none found yet for the type's inside. For `this`/`[`, only if the same place in front of a method's `(` were declared too.

**5 · Formatter, CLI — a comment behind the `operator` or `delegate` keyword of a declaration head**

Input:
```csharp
class C
{
    public static C operator // c
        -(C a) => a;
}

delegate // c
    int D();
```

Before (`main`):
```csharp
class C
{
    public static C operator // c
        -(C a)
    {
        return a;
    }
}

delegate // c
    int D();
```

After, A (recommended): formatted as today. Not declared in this change.

After, B: the input unchanged, and the CLI reports `Error: <path>(3,30): unsupported syntax: a comment or directive behind the keyword of a declaration head. The file was left unchanged.` Declared in this change, together with the type–name place.

Why A: the issue and the maintainer's answer are about the type–name place only. Policy declares a shape the work's issue is not about in a change of its own.
Special cases B would delete: the line-break phase's refusal to join behind `delegate`, `event`, `implicit`, `explicit`, `operator`, or `checked` across a comment, a directive, or disabled text.

## Changed requirements

_None yet._

## Examples for the tests

_None yet._

## Examples checked

- Before blocks of questions 1 to 5: `scripts/format.sh` on copies of the fixtures under `/tmp/sa2122/` at 158911b; outputs as quoted.
- Issue input with RH5111: `scripts/apply-fix.sh RH5111 /tmp/sa2122/fix`, fixed, LF and CRLF.

## Internal choices

- The reason text in the *After* lines (`a comment or directive between a declaration's type and its name`) is a placeholder for the question. The full draft fixes it.
- Whether the shape becomes a new FMT-UNSUP requirement or a row of FMT-UNSUP-017's table is decided in the full draft. My leaning is a row of FMT-UNSUP-017, because the gap is one the line-break phase joins (FMT-BREAK-056). The alternative is a requirement of its own, as the issue suggests.

## Follow-up candidates

_None._
