Role: spec author
Commit: a3156dad55cb1160c704a0d86d36710bf81ef4ec
Verdict: shape question

No spec, change doc, or rule page is written yet: the questions below decide the shape of the whole draft (which carriers the line rule covers, and whether it is one shared principle in SHARED-FIX-007 or a case of RH7004 alone). The full draft follows on the answer.

## Changed requirements

_None yet._ Requirements the draft will touch, depending on the answers: RH7004-007 (changed), SHARED-FIX-007 *Moved code* (changed — it states today that a line inside a spanning string or comment cannot move and the fix is withheld), RH3004-006 and RH3004-008 (changed if Q2 is not C), SHARED-ORDER-010 (changed if Q3 is A). A change doc is required: the fix becomes offered where accepted requirements withhold it.

## Examples for the tests

_None yet._

## Examples checked

All fixtures under `/tmp/sa/`, outside the repository.

- RH7004 inputs (raw, raw aligned, interpolated raw, verbatim, interpolated verbatim with `{x}` at column 0, `/* */` over two lines): `scripts/apply-fix.sh RH7004` — `no-fix-offered` on LF and CRLF for each; `scripts/compile-fixture.sh` — all compile.
- RH7004 outputs of every reading below: `scripts/compile-fixture.sh` — all compile. `scripts/format.sh` on a copy: the comment outputs (both readings) and the aligned raw output change nothing but the final line break; the formatter re-aligns an unaligned raw string under its opening quotes (FMT-RAW-001) and inserts a blank line behind a statement that ends in a multi-line literal — neither is code the fix lays out (moved code keeps its layout, SHARED-FIX-007), so the examples use an aligned raw string.
- Raw-string value under a uniform shift: a file-based `dotnet run` program compared literals. Moving every line of a raw literal, whitespace-only content lines included, by the same number of columns keeps its value (`True`), also for `$"""` with a hole spanning lines; leaving a whitespace-only content line unshifted (or writing it empty) changes the value when that line held more whitespace than the closing quotes (`False`). So every line of a raw literal has to move, none is written empty.
- RH3004 block body with a raw-string local: `scripts/apply-fix.sh RH3004` — `no-fix-offered`; the same block with `"a"` gets the fix, braces at column 25, statements shifted +17; the reading-A output below compiles.
- RH7109, a field indented four columns deeper than its slot holding a raw string: `no-fix-offered`; the one-line twin moves (shift −4); the reading-A output compiles.

## Output questions

Facts for the lead, not for the maintainer's message: the maintainer's earlier answer (change doc `sdd/changes/2026-11/moved-code-keeps-its-lines.md`, *Decisions*, batch 1 Q3 C) withheld RH7004 for every spanning carrier and noted that shifting a raw string's lines with its closing quotes would have been acceptable at no additional cost. The issue's "regular" string cannot span lines (CS1010) except as an interpolated `$"…"` whose hole spans lines, which the interpolated case covers. The issue comment's RH3004 input (`delegate` without a parameter list) is not reported (RH3004 non-goal), and with `()` and a single `return` it is already fixed through the expression body (RH3004-007); the case that remains is a block body that holds a multi-line raw string. The formatter already classifies such lines this way for the parts of the layout-only mode (FMT-PIPE-035): raw-string lines move with the literal, lines inside any other spanning string or comment keep their column; FMT-INDENT-007 keeps the later lines of a `/* */` comment. Reading B below is that rule.

**1 · RH7004 · Using declarations should not be used — moved statements that hold a string or a comment over several lines**

Input (raw string):
```csharp
using System.IO;

class C
{
    string M()
    {
        using var s = new MemoryStream();
        var t = """
                a
                  b
                """;

        return t;
    }
}
```

Input (verbatim string):
```csharp
using System.IO;

class C
{
    string M()
    {
        using var s = new MemoryStream();
        var t = @"a
b";
        return t;
    }
}
```

Input (comment over two lines):
```csharp
using System.IO;

class C
{
    void M()
    {
        using var s = new MemoryStream();
        /* one
           two */
        s.Flush();
    }
}
```

Before (`main`): no fix offered for any of the three; the same for an interpolated raw string `$"""…"""` and an interpolated verbatim string `$@"a⏎{x}"`.

After, A — raw strings only: the raw string (also `$"""` and `u8`) moves with the statements, every line of it; the verbatim string and the comment stay without a fix.
```csharp
using System.IO;

class C
{
    string M()
    {
        using (var s = new MemoryStream())
        {
            var t = """
                    a
                      b
                    """;

            return t;
        }
    }
}
```

After, B (recommended) — A, plus: the later lines of a verbatim or interpolated string and of a `/* */` comment keep their columns, as the formatter keeps them:
```csharp
using System.IO;

class C
{
    string M()
    {
        using (var s = new MemoryStream())
        {
            var t = @"a
b";
            return t;
        }
    }
}
```
```csharp
using System.IO;

class C
{
    void M()
    {
        using (var s = new MemoryStream())
        {
            /* one
           two */
            s.Flush();
        }
    }
}
```
The interpolated verbatim string keeps `{x}";` in column 0, so its value does not change.

After, C — like B, but the later lines of a `/* */` comment move with the statements (strings as in B):
```csharp
            /* one
               two */
            s.Flush();
```

After, D: unchanged — no fix offered for any of them; the diagnostic stays.

Why B: a verbatim string after a using declaration is common code (SQL text after `using var command`), keeping its lines changes no value, and the result is exactly what formatting the document gives, so no layout rule or second format pass changes it.

**2 · RH3004 · Use lambda syntax — a block body that holds a raw string over several lines**

Input:
```csharp
using System;

class C
{
    void M()
    {
        Func<string> f = delegate ()
        {
            var t = """
                a
                """;
            return t;
        };
    }
}
```

Before (`main`): no fix offered.

After, A (recommended) — the same rule as the answer to question 1 (with B: verbatim strings and comments keep their later lines here too):
```csharp
using System;

class C
{
    void M()
    {
        Func<string> f = () =>
                         {
                             var t = """
                                 a
                                 """;
                             return t;
                         };
    }
}
```

After, B — raw strings as in A, but verbatim and interpolated strings and comments over several lines keep withholding the fix here, whatever question 1 answers.

After, C: unchanged — no fix offered; the diagnostic stays.

Why A: both fixes move a block's lines by one shared line rule today, so one answer for both keeps their results alike.

**3 · Member and accessor ordering (RH7102, RH7103, RH7107, RH7108, RH7109) — a member that moves to another column and holds a string or comment over several lines**

Input (RH7109, the field is indented four columns deeper than its slot):
```csharp
class C
{
    private int _a;
        private readonly string _b = """
            x
            """;
}
```

Before (`main`): no fix offered.

After, A (recommended) — the same rule as the answer to question 1:
```csharp
class C
{
    private readonly string _b = """
        x
        """;
    private int _a;
}
```

After, B: unchanged — no fix offered; the diagnostic stays.

Why A: every fix that moves lines uses one line rule today, so stating the answer once for all of them keeps it from splitting into per-rule exceptions; the case is rare, because the member has to be indented differently from its slot.

## Internal choices

- Recommend stating the answer as one line rule in SHARED-FIX-007 (*Moved code*) that RH7004-007, RH3004-006/-008, and SHARED-ORDER-010 reference, rather than per rule — this is why question 3 exists; alternative: an RH7004-only requirement, with question 3 answered B and question 2 written into RH3004 on its own.
- Under every reading, a tab in front of a raw-string line that moves withholds the fix, as a tab in front of any moving line does today (RH7004-007, RH3004-006); a rare class, withheld by the existing cheap check. Alternative: prepend spaces regardless, which also keeps the value.
- Under B, a line that starts in a hole of a non-raw interpolated string keeps its column, as FMT-PIPE-035 classifies it; a verbatim string over several lines nested in a hole of a raw string keeps its lines too. Alternative: withhold for the nested case (rare).
- RH3004-008 condition 1 (a carrier with a `#` line withholds on both paths) stays unchanged under every reading; only condition 2 narrows.
- RH7004's rule page is expected to stay unchanged (the normal-case fix is the same; the change only narrows a withheld class), to be confirmed in the full draft.

## Follow-up candidates

_None._
