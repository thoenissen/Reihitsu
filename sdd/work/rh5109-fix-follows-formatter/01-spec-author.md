Role: spec author
Commit: 6c899438426fceb8a19305b81ffba3e349c26468
Verdict: shape question

## Changed requirements

_None yet._ The full draft waits for the answer below (*Before the full draft*). The requirement in question is RH5109-003 (`sdd/specs/analyzer/RH5109.md`); it also decides the fix result of the RH5109-001 example `N` (`Dictionary<int,⏎int> b`).

## Examples for the tests

_None yet._

## Examples checked

- Question input (`P`, `Q`, `N`, `O` below): `scripts/compile-fixture.sh` compiles; `scripts/apply-fix.sh --diagnostics-only RH5109` reports all four lists; `scripts/apply-fix.sh RH5109` gives the *Before* shown, `fixed (1 action(s), 4 iteration(s))`, LF and CRLF alike; `scripts/format.sh` gives the formatter line shown.
- Option A output: `scripts/compile-fixture.sh` compiles; `scripts/apply-fix.sh --diagnostics-only RH5109` reports nothing. A is not built yet, so it is a prediction. It is how the RH5102 fix behaves today: `scripts/apply-fix.sh RH5102` on `M(x, default(Dictionary<int,⏎     int>), 3)` gives `M(x, default(Dictionary<int, int>), 3)`, and on `M(x, x +⏎       2, 3)` it moves `x +⏎2` as one piece onto its own line, so `2` keeps its offset to `x`.
- The issue's other named shapes (`int⏎a`, `a =⏎1`, `nameof(K⏎)`) behave like `P` and `Q` under today's fix and under the formatter (checked with both scripts): the fix keeps the wrap and splits the list, and the formatter joins it onto one line.

## Output questions

The answer decides how far the requirement reaches. The issue names four joins inside a parameter. The same split also happens for a parameter that spans lines in other ways: the formatter joins a wrapped type argument list (`N`), and the fix leaves the later lines of a multi-line default value where they were instead of moving them with the parameter (`O`). So the question sets the boundary, and `N` and `O` show the neighbours on each side of it.

**1 · RH5109 · Parameters must be on same line or separate lines — fix result for a parameter that spans lines**

Input:
```csharp
using System.Collections.Generic;

class K
{
    public const int V = 1;
}

class C
{
    void P(int a = K
        .V, int b = 0, int c = 0)
    {
    }

    void Q(int a
        = 1, int b = 0, int c = 0)
    {
    }

    void N(int a, Dictionary<int,
           int> b)
    {
    }

    void O(int a, int b = 1 +
                      2, int c = 0)
    {
    }
}
```

Before (`main`):
```csharp
    void P(int a = K
        .V,
           int b = 0,
           int c = 0)
    {
    }

    void Q(int a
        = 1,
           int b = 0,
           int c = 0)
    {
    }

    void N(int a,
           Dictionary<int,
           int> b)
    {
    }

    void O(int a,
           int b = 1 +
                      2,
           int c = 0)
    {
    }
```

(For comparison, formatting the input instead gives `void P(int a = K.V, int b = 0, int c = 0)`, `void Q(int a = 1, int b = 0, int c = 0)`, `void N(int a, Dictionary<int, int> b)`, and for `O` one parameter per line with `int b = 1⏎                   + 2`.)

After, A (recommended): the fix lays out the list the way the formatter does. Each parameter keeps its own code, except for the line breaks the formatter joins, and a parameter that spans lines moves as one piece. This is how the argument-list fix (RH5102) already works.
```csharp
    void P(int a = K.V, int b = 0, int c = 0)
    {
    }

    void Q(int a = 1, int b = 0, int c = 0)
    {
    }

    void N(int a, Dictionary<int, int> b)
    {
    }

    void O(int a,
           int b = 1 +
                   2,
           int c = 0)
    {
    }
```

After, B: only the four joins the issue names are made: a parameter's type and its name, the gap in front of a default value's `=` and behind it, a `nameof(...)` argument, and a member access in a default value. This list is complete. `P` and `Q` become one line, as in A, and `N` and `O` stay as in *Before*.

After, C: no change; every list gets the *Before* result.

Why A: the fix's result then equals the formatter's layout of the list for every parameter, also for shapes the issue does not name, so neither a diagnostic nor a later format pass changes the layout again, and both list-layout fixes behave alike.

## Internal choices

- No spec diff or change doc yet: a draft written before the answer would have to be rewritten under B or C. Alternative: draft on A at once. Rejected, because the role file sends a shape question back first.
- The prompt carried no intended fix or hoped-for verdict. The issue recommends its own Option A, and the triage comment says the layout "should follow the formatter". Both are agent text (see `00-lead.md`), so I treated them as proposals, not decisions.
- Planned for the draft under A (no visible effect beyond the question): mirror RH5102-003. The fix goes through `FormatNodeInDocumentAsync`'s layout-only mode with the parameter list as the construct and its parameters as the parts (SHARED-FIX-013, FMT-PIPE-035). RH5109-003 is rewritten in place under its ID. The "not through the formatter" paragraph goes away. The fix result of the RH5109-001 example `N` follows from it. The analyzer stays as it is: it still reports `N` (P11). The `Uses` row gains SHARED-FIX-013 and FMT-PIPE-035, and possibly FMT-BREAK-059 for the closing parenthesis. A tab in front of a moving line of a multi-line parameter withholds the fix (SHARED-FIX-013); I will put that rare class to the lead with the draft.

## Follow-up candidates

_None._
