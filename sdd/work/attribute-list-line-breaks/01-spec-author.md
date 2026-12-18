Role: spec author
Commit: 621eedf
Verdict: #1549: shape question; #2237: shape question

The four questions below decide the shape of the whole spec diff, so no change doc or spec diff is written yet. Q1 and Q2 come from both issues, and Q3 and Q4 from #1549 alone. Q2 matters only if Q1 is answered A or B. The formatter part of Q4 follows from Q3.

The prompt carried no intended fix or verdict. The issues' recommendations (#1549: A for the lambda; #2237: B) are agent text and are treated as proposals.

All outputs under "Before" were measured on `main` at 621eedf (equal to 6500e32 for `src/`). The commands were `scripts/format.sh` (run twice, idempotent), `scripts/apply-fix.sh` and `scripts/apply-fix.sh --diagnostics-only` (LF and CRLF give the same result), and `scripts/compile-fixture.sh`, on fixtures under `/tmp/sa3` and `/tmp/sa4`. Every input compiles. The "After" outputs are written by hand from the requirements that stay unchanged, such as the column of a lambda's block (FMT-INDENT-028), measured on the same lambdas without an attribute.

## thoenissen/Reihitsu#1549

### Premise facts

- **The issue's "Today's output" is out of date.** The second line of a declaration's wrapped list is now indented by the continuation indent: `[return⏎        : Obsolete]`. It is no longer placed at the member's column. The colon's spacing was settled by an earlier change, as the agent comment says.
- **The issue says a parameter's list joins the same wrap (FMT-BREAK-015). That is false.** `void P([⏎A] int a, int b)` keeps the wrap, and the list gets one parameter per line. A wrap behind `[`, behind a specifier's colon, or in front of `]` is kept on every owner: a declaration, a parameter, an accessor, and a lambda's `param:` list (Q3 rows). FMT-BREAK-062, third bullet, already names "behind the `[` or in front of the `]`" as a line break the phase keeps.
- **The addendum says the maintainer decided the join for `[method:⏎A, B]`. No record of that answer exists.** I searched `sdd/changes/` and `sdd/specs/` and found none. SHARED-ATTR-023, first bullet, withholds the split fix for a line break in the target specifier. That was lead decision 19 of `sdd/changes/2026-11/brace-fix-layout-line-endings.md`, not a maintainer answer. So it is asked again as Q4.

### Changed requirements
_None yet (shape question)._

### Examples for the tests
_None yet._

### Examples checked
- Q3 and Q4 inputs (`/tmp/sa3/q3`, `/tmp/sa3/q4`, `/tmp/sa4/o`): `compile-fixture.sh` says they compile. Their `format.sh` and `apply-fix.sh RH5514` outputs are the "Before" outputs quoted below.

### Output questions

**Q3 · Formatter · a line break inside an attribute list's brackets or target specifier**

Input:
```csharp
using System;

class A : Attribute;
class B : Attribute;

class C
{
    [return
        : A]
    int M() => 1;

    [return:
        A]
    int N() => 1;

    [A
    ]
    void K()
    {
    }

    [
        A]
    void L()
    {
    }

    [method: // c
        A]
    void O()
    {
    }

    void P([
        A] int a, int b)
    {
    }

    void Q([A,
        B] int a, int b)
    {
    }

    int S { [return:
        A] get; set; }

    void T()
    {
        Func<int, int> f = [param:
            A] (int x) => x;
    }
}
```

Before (`main`):
```csharp
class C
{
    [return
        : A]
    int M()
    {
        return 1;
    }

    [return:
        A]
    int N()
    {
        return 1;
    }

    [A
     ]
    void K()
    {
    }

    [
        A]
    void L()
    {
    }

    [method: // c
        A]
    void O()
    {
    }

    void P([
           A] int a,
           int b)
    {
    }

    void Q([A,
            B] int a,
           int b)
    {
    }

    int S
    {
        [return:
            A]
        get;
        set;
    }

    void T()
    {
        Func<int, int> f = [param:
            A] (int x) => x;
    }
}
```

After, A (recommended): every attribute list, wherever it stands, is joined behind `[`, around the specifier's colon, and in front of `]`. A comment keeps its line break (`O`). A line break between two attributes is kept as today (`Q`).
```csharp
class C
{
    [return: A]
    int M()
    {
        return 1;
    }

    [return: A]
    int N()
    {
        return 1;
    }

    [A]
    void K()
    {
    }

    [A]
    void L()
    {
    }

    [method: // c
        A]
    void O()
    {
    }

    void P([A] int a, int b)
    {
    }

    void Q([A,
            B] int a,
           int b)
    {
    }

    int S { [return: A] get; set; }

    void T()
    {
        Func<int, int> f = [param: A] (int x) => x;
    }
}
```

After, B: only the lists of declarations (`M`, `N`, `K`, `L`) are joined, as in A. `O`, `P`, `Q`, `S`, and `T` stay as today.

After, C: unchanged from today.

Why A: the list reads the same whatever owns it, and the wrap separates nothing; under C, `K`'s `]` stays one column right of its `[`.

The rows above cover every owner of an attribute list that the formatter handles (declaration, parameter, accessor, lambda). The gaps in A's list are complete: behind `[`, around the colon, and in front of `]`. A line break between two attributes and a line break inside an attribute's argument list are not part of this question. A `[A,⏎B]` on a declaration is split anyway.

Run facts (not for the maintainer):
- Requirements touched: FMT-BREAK-027 (new sentence or new requirement), FMT-BREAK-062 third bullet (the `[`/`]` line breaks no longer count), FMT-BREAK-024 second sentence (`S` under A is joined before the layout is judged; that is my reading, and it is the outcome A shows), FMT-INDENT-034 (the lines kept inside a bracket list), RH5044 (unchanged).
- Follow-up filter: no user code is damaged. There is no corpus hit: `rg` over `src/` and `thoenissen/Scruffy` found no attribute list wrapped behind `[` or behind a specifier's colon. Rare shape.

**Q4 · RH5502 to RH5531 · attribute lists must use one attribute per list (split fix) — a line break behind the target specifier**

Shown with RH5514 · Method attribute lists must use one attribute per list. The same shared split serves every list-shape rule from RH5502 to RH5531.

Input:
```csharp
using System;

class A : Attribute;
class B : Attribute;

class C
{
    [method:
        A, B]
    void M()
    {
    }

    [method: // c
        A, B]
    void N()
    {
    }

    [method:A, B]
    void O()
    {
    }
}
```

Before (`main`):
- `M`: reported, no fix offered. The formatter writes `[method:⏎        A]⏎    [method:⏎        B]`, so the line break is copied into both lists.
- `N`: reported, no fix offered. The formatter keeps the list as written.
- `O`: the fix writes `[method:A]⏎    [method:B]`.

After, A (recommended): `M` gets the fix. A line break in the specifier, wherever it stands from `[` through the colon, becomes one space behind the colon:
```csharp
    [method: A]
    [method: B]
    void M()
    {
    }
```
`N` and `O` stay as today. The formatter writes the same as the fix for `M` when Q3 is answered A or B. Under Q3 C, it writes today's output.

After, B: unchanged from today. `M` is reported and gets no fix.

Why A: the fix then writes what the formatter writes, and the line break it used to copy carries nothing.

Run facts: requirements touched are SHARED-ATTR-023 first bullet (lifted for a line break with no comment, directive, or disabled text beside it), SHARED-ATTR-017 (what a created list holds when the specifier held a line break), and FMT-STRUCT-028 (the created lists' specifier). The rule specs RH5502-004 to RH5531-006 each point to SHARED-ATTR-023. Follow-up filter: no damage, no corpus hit. Rare shape.

### Internal choices
_None yet._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2237

### Premise facts

- **#2237's "Before" for a declaration is out of date.** It shows `(int x) => x;` aligned under the `[`. On `main` the lambda gets the continuation indent, four columns right of the statement: `Func<int, int> a = [A]⏎            (int x) => x;`.
- **The RH5513 fix and the formatter place the lambda in different columns today.** The fix writes the lambda at the statement's column (`        (int x) => x;`), even inside an argument list (`P([A]⏎        (int x) => x, 1);`). The formatter writes it four columns deeper, or under the first argument. Only Q1's option C leaves this disagreement in place.
- **The issue says the maintainer deferred the question ("D later") while answering an earlier one.** That claim is agent text, and I could not check it from the repository.

### Changed requirements
_None yet (shape question)._

### Examples for the tests
_None yet._

### Examples checked
- Q1 and Q2 inputs (`/tmp/sa3/q1`, `/tmp/sa3/q2`), plus the same lambdas without an attribute (`/tmp/sa3/q1noattr`), which give the column of a block-bodied lambda's braces: all compile. The "Before" outputs come from `format.sh`, and the diagnostics from `apply-fix.sh --diagnostics-only RH5513|RH5514|RH5527|RH5528` and `apply-fix.sh RH5513|RH5514`.

### Output questions

**Q1 · Formatter, RH5513 · Method attributes must be on their own line, and RH5527 · Return value attributes must be on their own line — a lambda's own attribute list**

Input:
```csharp
using System;

class A : Attribute;

class C
{
    void P(Func<int, int> f, int i)
    {
    }

    void M()
    {
        Func<int, int> a = [A] (int x) => x;
        Func<int, int> b = [A] (int x) => { return x; };
        Func<int, int> r = [return: A] (int x) => x;
        Func<int, int> s = [method: A] static (int x) => x;
        P([A] (int x) => x, 1);
        Func<int, int> w = [A]
            (int x) => x;
        Func<int, int> k = [A] // k
            (int x) => x;
    }
}
```

Before (`main`), formatter:
```csharp
    void M()
    {
        Func<int, int> a = [A]
            (int x) => x;
        Func<int, int> b = [A]
            (int x) =>
            {
                return x;
            };
        Func<int, int> r = [return: A]
            (int x) => x;
        Func<int, int> s = [method: A]
            static (int x) => x;

        P([A]
          (int x) => x,
          1);

        Func<int, int> w = [A]
            (int x) => x;
        Func<int, int> k = [A] // k
            (int x) => x;
    }
```
Before (`main`), diagnostics: RH5513 on `[A]` of `a`, `b`, and `P(...)`, and on `[method: A]` of `s`. RH5527 on `[return: A]` of `r`. `w` and `k` are not reported. The RH5513 fix puts the lambda at the statement's column, for example `Func<int, int> a = [A]⏎        (int x) => x;`.

After, A (recommended): every lambda keeps its own attribute lists on its line, whatever its body. A line break the author wrote behind the list is joined (`w`), and a comment keeps it (`k`). RH5513 and RH5527 no longer report a lambda's list.
```csharp
    void M()
    {
        Func<int, int> a = [A] (int x) => x;
        Func<int, int> b = [A] (int x) =>
                           {
                               return x;
                           };
        Func<int, int> r = [return: A] (int x) => x;
        Func<int, int> s = [method: A] static (int x) => x;

        P([A] (int x) => x, 1);

        Func<int, int> w = [A] (int x) => x;
        Func<int, int> k = [A] // k
            (int x) => x;
    }
```

After, B: as A for the expression-bodied lambdas (`a`, `r`, `s`, `P(...)`, `w`). The block-bodied `b` keeps today's layout, and RH5513 still reports `b`'s `[A]`.

After, C: unchanged from today, with the fix and the formatter still writing the lambda in different columns.

Why A: the list is part of the lambda, as a `param:` list already is, which today stays on the lambda's line. A also removes the three exceptions the line-break layout keeps for this one line break: the one that wraps an argument list, the one an index list ignores, and the one the parameter-list join leaves undecided.

The rows are complete for the lambda's own lists: no target, `return:`, `method:`, a modifier behind the list, a list in an argument, an author-written line break, and a comment. A list of several attributes is Q2. The `[param: A]` lists of a lambda already stay on its line and are unchanged.

Run facts: requirements touched are FMT-BREAK-027 (the lambda sentence and the closing "leaves unspecified" sentence), FMT-BREAK-013 (the lambda sentence goes), FMT-BREAK-014 (the lambda exception paragraphs and the Why go, under A and B), FMT-BREAK-062 (second bullet), RH5513-00x and RH5527-00x (lambda scope), SHARED-ATTR-001 and SHARED-ATTR-002 if the lambda leaves the method target there, and the rule pages RH5513 and RH5527 if they show a lambda. Follow-up filter: no damage. There is no corpus hit: `rg` over `src/` and Scruffy found no attributed lambda. Rare shape, so the lead may decide it (`squad/maintainer.md`, *Rare shapes are the lead's*). The issue reports that the maintainer deferred the question to a later answer.

**Q2 · Formatter, RH5514 · Method attribute lists must use one attribute per list, and RH5528 · Return value attribute lists must use one attribute per list — several attributes on a lambda that keeps its lists on its line (only under Q1 A or B)**

Input:
```csharp
using System;

class A : Attribute;
class B : Attribute;

class C
{
    void M()
    {
        Func<int, int> g = [A, B] (int x) => x;
        Func<int, int> h = [A] [B] (int x) => x;
        Func<int, int> t = [return: A] [B] (int x) => x;
        Func<int, int> u = [return: A, B] (int x) => x;
    }
}
```

Before (`main`), formatter: every attribute gets a list on its own line.
```csharp
        Func<int, int> g = [A]
            [B]
            (int x) => x;
        Func<int, int> h = [A]
            [B]
            (int x) => x;
        Func<int, int> t = [return: A]
            [B]
            (int x) => x;
        Func<int, int> u = [return: A]
            [return: B]
            (int x) => x;
```
Before (`main`), diagnostics: RH5514 on `[A, B]` of `g`, and its fix writes `Func<int, int> g = [A]⏎        [B] (int x) => x;`. RH5528 on `[return: A, B]` of `u`. RH5513 and RH5527 on every list that has code behind it on its line.

After, A (recommended): the lists of one target are merged into one, as on a parameter. RH5514 and RH5528 no longer report a lambda's list.
```csharp
        Func<int, int> g = [A, B] (int x) => x;
        Func<int, int> h = [A, B] (int x) => x;
        Func<int, int> t = [return: A] [B] (int x) => x;
        Func<int, int> u = [return: A, B] (int x) => x;
```

After, B: one list per attribute, all on the lambda's line. RH5514 and RH5528 still report `g` and `u`, and their fixes write the split lists on that line.
```csharp
        Func<int, int> g = [A] [B] (int x) => x;
        Func<int, int> h = [A] [B] (int x) => x;
        Func<int, int> t = [return: A] [B] (int x) => x;
        Func<int, int> u = [return: A] [return: B] (int x) => x;
```

After, C: the lists stay as written. RH5514 and RH5528 no longer report a lambda's list.

Why A: on one line a second list only repeats the brackets. A parameter's lists and the lists of an accessor that stays on its property's line are merged for the same reason.

Run facts: requirements touched are FMT-STRUCT-028 and FMT-STRUCT-029 (both now leave the lists of a lambda unspecified, and A specifies them), SHARED-ATTR-013 and SHARED-ATTR-014 (a lambda exception like the inline-accessor one), RH5514, RH5528, and SHARED-ATTR-018 if the merge fixes cover lambdas. Follow-up filter: no damage, no corpus hit. Rare shape.

### Internal choices
_None yet._

### Follow-up candidates
_None._
