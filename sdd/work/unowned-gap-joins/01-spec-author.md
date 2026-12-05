Role: spec author
Commit: 7f33ec6
Verdict: #1927: shape question; #1905: shape question; #1875: shape question; #1876: shape question

Every issue of the run asks whether the line-break phase joins a gap that no requirement owns. Whether each gap joins at all, which sibling gaps a join covers, and what a comment in a new gap does decide which requirements exist and what they say, and each changes visible output, so they are written here as the run's first batch, before the full draft (`squad/roles/spec-author.md`, *Before the full draft*). No spec, change doc, or ledger line is written yet.

The lead note frames the run as "following the scheme of FMT-BREAK-041"; I treated that as a hypothesis, not a decision: the comment handling it implies (declaring the new gaps unsupported) is escalation 10 and is question 9 below.

Every *Before* is the output of `scripts/format.sh` on the current tree (7f33ec6, `main` c9a7d5d plus work files) on a fixture under `/tmp/ug/q/in`, copied to `/tmp/ug/q/out` before formatting. Every *After* that shows formatted code was checked to be a fixed point of today's formatter (`scripts/format.sh` on a copy under `/tmp/ug/q/after2`, no diff), so the parts a join does not touch match today's output. The issues' own *Before* blocks are outdated, as the coordinator notes say: every gap below is kept today, its second line at the continuation column (FMT-INDENT-034), except the gaps the notes in each question name.

## thoenissen/Reihitsu#1927

### Changed requirements

None yet; waits for questions 1 to 5 and 9.

### Examples for the tests

None yet.

### Examples checked

- Inputs `q1a.cs` to `q1e.cs`: `scripts/compile-fixture.sh /tmp/ug/q/in` — all compile except `q1d.cs`, which is parsed only: `CS0227: Unsafe code may only appear if compiling with /unsafe` (the `&` and `*` lines need an unsafe context).
- Afters `q1a_A`, `q1b_A`, `q1b_B`, `q1c_A`, `q1d_A`, `q1e_A`, `q1e_B`: fixed points of today's formatter.

### Output questions

**1 · Formatter · the `in` of a `foreach` written on the next line**

Input:
```csharp
class C
{
    void M(int[] xs)
    {
        foreach (var x
            in xs)
        {
        }

        foreach (var
            y in xs)
        {
        }
    }
}
```

Before: unchanged — the input as written.

After, A (recommended): the `in` joins the loop variable's line; the line break between the variable's type and its name stays, as it does in `int⏎x = 1;` (see the follow-up candidates).
```csharp
class C
{
    void M(int[] xs)
    {
        foreach (var x in xs)
        {
        }

        foreach (var
            y in xs)
        {
        }
    }
}
```

After, B: unchanged — the input as written.

Why A: the line break behind `in` is already joined (`foreach (var x in⏎xs)` becomes one line), so the loop header reads as one line from both sides of the `in`.

Lead notes: touches FMT-BREAK-041 (its list names "in front of the `in` of a `foreach` statement" as not joined), FMT-INDENT-034.

**2 · Formatter · a query clause written over several lines**

Input:
```csharp
using System.Linq;

class C
{
    void M(int[] arr, int[] brr)
    {
        var q = from x in
            arr
            join b in brr on x
                equals b
            select x;
        var r = from y
            in arr
            where
                y > 0
            orderby y
                descending
            select y;
    }
}
```

Before:
```csharp
using System.Linq;

class C
{
    void M(int[] arr, int[] brr)
    {
        var q = from x in
            arr
                join b in brr on x
                    equals b
                select x;
        var r = from y
            in arr
                where
                    y > 0
                orderby y
                    descending
                select y;
    }
}
```

After, A: only the two gaps the issue names join — behind a `from` clause's `in`, and in front of a `join` clause's `equals`; `r` is as before.
```csharp
using System.Linq;

class C
{
    void M(int[] arr, int[] brr)
    {
        var q = from x in arr
                join b in brr on x equals b
                select x;
        var r = from y
            in arr
                where
                    y > 0
                orderby y
                    descending
                select y;
    }
}
```

After, B (recommended): every gap next to a query keyword joins — behind each clause's keyword (`from`, `join`, `where`, `orderby`, `select`, `group`, `into`), and on both sides of `in`, `on`, `equals`, `by`, `ascending`, and `descending`. The list is complete for query keywords; `let` and its `=` are joined today already. A wrap inside a clause's expression (`where y > 0⏎&& y < 9`), a line break behind an ordering's comma (`orderby y,⏎-y`), and a query continuation's `into` that starts its own line under `from` (`select x⏎into z`) stay as today in every option.
```csharp
using System.Linq;

class C
{
    void M(int[] arr, int[] brr)
    {
        var q = from x in arr
                join b in brr on x equals b
                select x;
        var r = from y in arr
                where y > 0
                orderby y descending
                select y;
    }
}
```

After, C: as before.

Why B: each clause already starts its own line under `from`, so a line break inside a clause's keywords leaves a line that reads as part of no clause; joining all of them gives one rule for one construct instead of two gaps out of fourteen.

Lead notes: touches FMT-BREAK-041 (or a new requirement), FMT-INDENT-034, FMT-INDENT query alignment (unchanged). The `from x⏎in arr` line today sits at the statement's continuation column while the clauses below align under `from`.

**3 · Formatter · a relational pattern's value written below its operator**

Input:
```csharp
class C
{
    int M(object o, int i)
    {
        var k = o is >
            1;
        var m = o is <=
            1;

        return i switch
        {
            <
                0 => -1,
            _ => 0,
        };
    }
}
```

Before:
```csharp
class C
{
    int M(object o, int i)
    {
        var k = o is >
            1;
        var m = o is <=
            1;

        return i switch
               {
                   <
                       0 => -1,
                   _ => 0,
               };
    }
}
```

After, A (recommended): the value joins its operator, for `<`, `<=`, `>`, and `>=` (the complete list of relational pattern operators), wherever the pattern stands.
```csharp
class C
{
    int M(object o, int i)
    {
        var k = o is > 1;
        var m = o is <= 1;

        return i switch
               {
                   < 0 => -1,
                   _ => 0,
               };
    }
}
```

After, B: as before.

Why A: the operator and its value are one pattern, and the gap in front of the operator (`o is⏎> 1`) is already joined.

Lead notes: touches FMT-BREAK-041, FMT-INDENT-034.

**4 · Formatter · a prefix operator and its operand on two lines**

Input:
```csharp
unsafe class C
{
    void M(int a, bool b, int[] r, int* p)
    {
        var n = -
            a;
        var t = !
            b;
        var u = ~
            a;
        ++
            a;
        int* q = &
            a;
        var v = *
            p;
        var w = r[^
            1];
    }
}
```

Before (the operand inside the brackets is joined today; nothing else is):
```csharp
unsafe class C
{
    void M(int a, bool b, int[] r, int* p)
    {
        var n = -
            a;
        var t = !
            b;
        var u = ~
            a;

        ++
            a;

        int* q = &
            a;
        var v = *
            p;
        var w = r[^1];
    }
}
```

After, A (recommended): the operand joins its operator for every prefix operator — `+`, `-`, `!`, `~`, `++`, `--`, `^`, `&`, `*` (the complete list) — wherever it stands. The blank lines around `++a;` are today's: the formatter writes them around that expression statement between declarations also when it is written on one line.
```csharp
unsafe class C
{
    void M(int a, bool b, int[] r, int* p)
    {
        var n = -a;
        var t = !b;
        var u = ~a;

        ++a;

        int* q = &a;
        var v = *p;
        var w = r[^1];
    }
}
```

After, B: as before.

Why A: a prefix operator and its operand are one expression, and the join already happens inside an argument or index; A makes it the same everywhere.

Lead notes: touches FMT-BREAK-015 (prefix-operator wraps inside a list element are its joins today), FMT-INDENT-034. The range operator `..` is not a prefix operator in the syntax tree and is left out (follow-up candidate 3). Checked: the After-A body written on one line without blank lines gets the two blank lines around `++a;` from today's formatter (`/tmp/ug/bl`).

**5 · Formatter · a statement's `;` on a line of its own**

Input:
```csharp
class C
{
    void M(int x)
    {
        try
        {
        }
        catch
        {
            throw
                ;
        }

        while (x > 0)
        {
            break
                ;
        }

        M(1)
            ;
        x = 1
            ;

        return
            ;
    }
}
```

Before: unchanged — the input as written.

After, A: only the `;` of `return;` and `throw;` (the two the issue names) joins.
```csharp
class C
{
    void M(int x)
    {
        try
        {
        }
        catch
        {
            throw;
        }

        while (x > 0)
        {
            break
                ;
        }

        M(1)
            ;
        x = 1
            ;

        return;
    }
}
```

After, B (recommended): the terminating `;` of every statement joins the line of the code in front of it — `return`, `throw`, `break`, `continue`, `yield break`, `goto`, an expression statement, a local declaration, `do … while (…)`, and every other statement that ends in `;`. An empty statement (`;` alone) is not joined: its `;` is the whole statement.
```csharp
class C
{
    void M(int x)
    {
        try
        {
        }
        catch
        {
            throw;
        }

        while (x > 0)
        {
            break;
        }

        M(1);
        x = 1;

        return;
    }
}
```

After, C: as before.

Why B: a `;` alone on a line reads as an empty statement wherever it stands, which is why the formatter already keeps a field's and a delegate's `;` on its declaration's line; the cause is the same for every statement.

Lead notes: touches FMT-BREAK-041 (names `return⏎;` and `throw⏎;` as not joined), FMT-BREAK-009 (the declaration `;` sibling), FMT-INDENT-034. The `;` of a `for` header is not a statement terminator and is out of every option.

### Internal choices

- Hand over these questions before the full draft, rather than drafting on the recommended options: each answer adds, widens, or removes a requirement and its change-doc section. Alternative: draft on the recommendations and trim later.

### Follow-up candidates

Each stays as today in every option above; the form is that of an output question, recommendation included.

1. **A declaration's type and its name on two lines.** Input `int⏎x = 1;`, `var⏎y = 2;`, a field `int⏎_f;`, `foreach (var⏎y in xs)`. Today: kept, the name at the continuation column. A: join the name onto its type's line (recommended: the type and the name are one declaration). B: keep.
2. **`yield` and `return` or `break` on two lines.** Input `yield⏎return 1;`, `yield break` written as `yield⏎break;`. Today: kept. A: join (recommended: one keyword pair). B: keep.
3. **A range operator on its own line outside a list.** Input `var r = 1⏎..⏎2;`. Today: kept as written (inside an index, `r[..⏎1]` and `r[1⏎..]` are joined today). A: join both sides of `..` (recommended). B: treat `..` like a binary operator and start the continuation line with it. C: keep.
4. **The orderings of an `orderby` clause after a comma.** Input `orderby y,⏎-y`. Today: kept, the second ordering at the continuation column, not aligned with the first. Options: join, or align with the first ordering. Recommendation: join, as for any other short list.

## thoenissen/Reihitsu#1905

### Changed requirements

None yet; waits for questions 6 and 9.

### Examples for the tests

None yet.

### Examples checked

- Input `q2.cs`: compiles. Afters `q2_A`, `q2_B`: fixed points of today's formatter.
- Observed, not part of the question: today a qualified name wrapped behind its `.` is already joined inside a constraint (`where T : System.⏎IDisposable`), an attribute name (`[System.⏎Obsolete]`), a type argument (`List<System.⏎Int32>`), and `nameof(System.⏎String)`; a member-access expression `System⏎.Console.WriteLine();` is joined as a chain. Not joined: a using, using static, or using alias target (also behind `global::`), a namespace name (block and file-scoped), a base type, a member's or a local's type, an explicit interface specifier, `typeof`, a cast, `default`, an object or array creation's type, and a pattern's type (`o is System.⏎String s`). In a base list the continuation aligns under the first base type's first token; elsewhere it sits at the continuation column.

### Output questions

**6 · Formatter · a qualified name split across lines**

Input:
```csharp
using static System.
    Math;
using System
    .Text;
using X = global::
    System.IO;

namespace A.
    B
{
    class C : System.
        IDisposable
    {
        System.
            String P { get; set; }

        void System.IDisposable.
            Dispose()
        {
        }

        void M(object o)
        {
            var t = typeof(System.
                String);
            var n = new System.
                Text.StringBuilder();
            var c = (System
                .Int32)o;
            System
                .Console.WriteLine();
        }
    }
}
```

Before:
```csharp
using System
    .Text;

using static System.
    Math;

using X = global::
    System.IO;

namespace A.
    B
{
    class C : System.
              IDisposable
    {
        System.
            String P
        {
            get;
            set;
        }

        void System.IDisposable.
            Dispose()
        {
        }

        void M(object o)
        {
            var t = typeof(System.
                String);
            var n = new System.
                Text.StringBuilder();
            var c = (System
                .Int32)o;

            System.Console.WriteLine();
        }
    }
}
```

After, A (recommended): a line break on either side of a `.` or a `::` inside a name joins, wherever the name stands — every qualified name, every alias-qualified name, and the dots of an explicit interface specifier; the property's accessor list then stays on one line, as it does for a property written on one line.
```csharp
using System.Text;

using static System.Math;

using X = global::System.IO;

namespace A.B
{
    class C : System.IDisposable
    {
        System.String P { get; set; }

        void System.IDisposable.Dispose()
        {
        }

        void M(object o)
        {
            var t = typeof(System.String);
            var n = new System.Text.StringBuilder();
            var c = (System.Int32)o;

            System.Console.WriteLine();
        }
    }
}
```

After, B: only a line break behind the `.` of a qualified name joins (the issue's case); a line break in front of a `.`, around `::`, and inside an explicit interface specifier stays.
```csharp
using System
    .Text;

using static System.Math;

using X = global::
    System.IO;

namespace A.B
{
    class C : System.IDisposable
    {
        System.String P { get; set; }

        void System.IDisposable.
            Dispose()
        {
        }

        void M(object o)
        {
            var t = typeof(System.String);
            var n = new System.Text.StringBuilder();
            var c = (System
                .Int32)o;

            System.Console.WriteLine();
        }
    }
}
```

After, C: as before.

Why A: a name is one token sequence with no reading for a line break inside it, the formatter already joins it in a constraint, an attribute, a type argument, and a member-access expression, and A makes that the same in every position and on both sides of the separator.

Lead notes: touches FMT-BREAK-015 and the constraint join (today's partial owners), FMT-BREAK-020 (member-access dot, the expression sibling), FMT-INDENT-013 (the base-list alignment the join makes unused), FMT-INDENT-034, FMT-BREAK-024 (the accessor list). Using ordering follows the joined text in every option (FMT-USING, unchanged).

### Internal choices

_None._

### Follow-up candidates

See thoenissen/Reihitsu#1876, follow-up candidate 5 (other gaps inside a type).

## thoenissen/Reihitsu#1875

### Changed requirements

None yet; waits for questions 7 and 9.

### Examples for the tests

None yet.

### Examples checked

- Input `q3.cs`: compiles. After `q3_A`: fixed point of today's formatter.

### Output questions

**7 · Formatter · a postfix `++` or `--` below its operand**

Input:
```csharp
class C
{
    void M(int i)
    {
        i
            ++;
        Baz(i
            --, 2);
    }

    void Baz(int a, int b)
    {
    }
}
```

Before (the argument list is split one argument per line because of it):
```csharp
class C
{
    void M(int i)
    {
        i
            ++;
        Baz(i
            --,
            2);
    }

    void Baz(int a, int b)
    {
    }
}
```

After, A (recommended): the operator joins its operand's line, wherever it stands; a list that spanned several lines only because of it is laid out as the one-line list it becomes, as for a null-forgiving `!` below its operand today.
```csharp
class C
{
    void M(int i)
    {
        i++;
        Baz(i--, 2);
    }

    void Baz(int a, int b)
    {
    }
}
```

After, B: as before.

Why A: the operator belongs to its operand, the trailing `!` is already joined the same way, and today's output splits an argument list for it.

Lead notes: touches FMT-BREAK-015 (excludes postfix wraps), FMT-BREAK-040 (the `!` sibling), FMT-BREAK-012, FMT-INDENT-034.

### Internal choices

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1876

### Changed requirements

None yet; waits for questions 8 and 9.

### Examples for the tests

None yet.

### Examples checked

- Input `q4.cs`: compiles. Afters `q4_A`, `q4_B`: fixed points of today's formatter. A first After written as `stackalloc[] { 1 }` (the issue's desired output) was not a fixed point: today's spacing gives `stackalloc [] { 1 }` on one line, so the Afters show the space; the issue's `stackalloc[]` would be a spacing change, which no question here proposes.
- `new⏎[] { 1, 2 }` is joined today (FMT-BREAK-041), as the coordinator note says.

### Output questions

**8 · Formatter · array brackets and `stackalloc` written on the next line**

Input:
```csharp
using System;

class C
{
    int
        [] _a;

    void M()
    {
        var e = new
            [] { 1, 2 };
        var f = new int
            [3];
        var g = new int[3]
            [];
        var t = default(int
            []);
        Span<int> y = stackalloc
            [] { 1 };
        Span<int> z = stackalloc int
            [3];
        Span<int> w = stackalloc
            int[3];
        int
            ? n = null;
    }
}
```

Before (only `new⏎[]` is joined today):
```csharp
using System;

class C
{
    int
        [] _a;

    void M()
    {
        var e = new[] { 1, 2 };
        var f = new int
            [3];
        var g = new int[3]
            [];
        var t = default(int
            []);
        Span<int> y = stackalloc
            [] { 1 };
        Span<int> z = stackalloc int
            [3];
        Span<int> w = stackalloc
            int[3];
        int
            ? n = null;
    }
}
```

After, A (recommended): every array rank specifier joins the token in front of it, wherever the array type stands (a creation, a field, a local, `default`, `typeof`, a cast, a second rank of a jagged array), and so do the `[` of `stackalloc⏎[]` and the type behind `stackalloc`, as behind `new` today. `int⏎?` stays in every option (follow-up candidate 5).
```csharp
using System;

class C
{
    int[] _a;

    void M()
    {
        var e = new[] { 1, 2 };
        var f = new int[3];
        var g = new int[3][];
        var t = default(int[]);
        Span<int> y = stackalloc [] { 1 };
        Span<int> z = stackalloc int[3];
        Span<int> w = stackalloc int[3];
        int
            ? n = null;
    }
}
```

After, B: only the cases the issue names join — the first rank specifier of an array creation (`new int⏎[3]`, `stackalloc int⏎[3]`) and `stackalloc⏎[]`.
```csharp
using System;

class C
{
    int
        [] _a;

    void M()
    {
        var e = new[] { 1, 2 };
        var f = new int[3];
        var g = new int[3]
            [];
        var t = default(int
            []);
        Span<int> y = stackalloc [] { 1 };
        Span<int> z = stackalloc int
            [3];
        Span<int> w = stackalloc
            int[3];
        int
            ? n = null;
    }
}
```

After, C: as before.

Why A: the brackets are part of the array type wherever it is written, and `stackalloc` is the `new` of a stack array, whose gaps already join behind `new`.

Lead notes: touches FMT-BREAK-040 (its example and its list of `[` it does not join name `new int[3]` and `stackalloc []`), FMT-BREAK-041 (the `new` gap list), FMT-INDENT-034. B as worded leaves `stackalloc int⏎[3]` out although `new int⏎[3]` joins; if the maintainer picks B, the lead may want to confirm that boundary — I wrote B literally from the issue's list, which names `stackalloc⏎[]` and `new int⏎[3]` only, and put `stackalloc int⏎[3]` on the kept side; adjust B to join it as well if you read the issue's "array creation" as covering it.

### Internal choices

_None._

### Follow-up candidates

5. **Other gaps inside a type.** Input `int⏎? n = null;`, a pointer `int⏎* p;`, and a generic name's type argument list on the next line `List⏎<int> l;` / `new List⏎<int>()`. Today: kept, the second line at the continuation column. A: join each onto the token in front of it (recommended: one type, no reading for the break). B: keep.

## Whole run

### Output questions

**9 · Formatter · a comment in one of the gaps questions 1 to 8 join**

This question is asked for every gap the answers above join; the maintainer may answer per gap.

Input:
```csharp
using System. // c1
    Text;

class C
{
    void M(int[] xs, int i)
    {
        foreach (var x // c2
            in xs)
        {
        }

        var n = - // c3
            i;
        i // c4
            ++;
        var f = new int // c5
            [3];

        return // c6
            ;
    }
}
```

Before (formatted; every comment keeps its place and the line behind it sits at the continuation column):
```csharp
using System. // c1
    Text;

class C
{
    void M(int[] xs, int i)
    {
        foreach (var x // c2
            in xs)
        {
        }

        var n = - // c3
            i;

        i // c4
            ++;

        var f = new int // c5
            [3];

        return // c6
            ;
    }
}
```

After, A (recommended): the input unchanged. The CLI reports, for the first such comment, `error: <file>(1,15): unsupported syntax: a comment or directive between the parts of a qualified name. The file was left unchanged.` (one reason per gap, such as `a comment or directive in front of the in of a foreach statement`), and exits with code 2. A directive or disabled text in the gap is refused the same way, also on one line (`- /* c */ i`). Every code fix whose formatted node holds such a gap is no longer offered there, for example RH5404 and RH5417 on a type or member that holds it; its diagnostic stays. Declared in this work. A comment above the statement or at the end of a joined line stays supported.

After, B: as before — the join is not made across the comment, and the line behind it stays a continuation line.

Why A: every gap the formatter joins today refuses a comment, a directive, or disabled text in it, as the maintainer chose for those gaps, so a new gap behaves like its neighbours, and no line kept behind a comment needs a column of its own.
Special cases this deletes: the check each new join would otherwise need for a comment in its gap, which the joins that refuse through the precheck do not carry.

Lead notes: escalation 10 (declaring a shape unsupported). Touches FMT-UNSUP-017 (the gaps the line-break phase joins), FMT-UNSUP-014 (the `!` sibling of question 7), FMT-UNSUP-016 (a comment behind a member access's `.` is refused today; a qualified name's `.` is not), FMT-BREAK-001, FMT-INDENT-034, SHARED-FIX-010. The comment cases of a qualified name are reported by RH5044, RH5046, and RH5104 (agent note on thoenissen/Reihitsu#1905, not re-checked here). Option A's CLI reason texts are illustrative; the full draft fixes one per gap.

### Commands

- `scripts/format.sh /tmp/ug/q/out` — the Befores above (inputs in `/tmp/ug/q/in`).
- `scripts/format.sh /tmp/ug/q/after2` against `/tmp/ug/q/after` — every After a fixed point once `stackalloc []` carries its space.
- `scripts/compile-fixture.sh /tmp/ug/q/in` — 8 of 9 compile; `q1d.cs` needs `/unsafe` (CS0227).
- Sibling probes in `/tmp/ug/sib`, `/tmp/ug/qn`, `/tmp/ug/ty`, `/tmp/ug/cm`, `/tmp/ug/loc`, `/tmp/ug/q1b2`, formatted with `scripts/format.sh`; none of the comment fixtures in `/tmp/ug/cm` was refused.
