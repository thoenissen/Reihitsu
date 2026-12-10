# The RH5109 fix lays out the parameter list the way the formatter does

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5109-003 (changed), RH5109-004 (wording of `Why:`), FMT-PIPE-035 (the shape bullet names parameter lists); rule page `documentation/rules/RH5109.md` (*How to fix it*) |
| Depends on | [Layout fixes keep the code of the parts inside the construct they lay out](layout-fix-parts-keep-their-code.md) |

## What

- **The fix lays out the list through the formatter.** The RH5109 fix no longer builds the one-parameter-per-line layout itself from the text of the parameters. It lays out the parameter list as the formatter lays it out in place, with the list as the construct and its parameters as the parts (SHARED-FIX-013, FMT-PIPE-035), as the RH5102 fix does for an argument list.
- **The joins inside a parameter are made, and the list is judged after them.** Every line break inside a parameter that formatting joins is joined (FMT-PIPE-035, *Joins inside a part*), for example between a parameter's type and its name, around the `=` of a default value, inside a wrapped type argument list, inside the parentheses of a `nameof(...)`, inside a member access in a default value, behind a parameter's attribute list, behind a modifier such as `ref`, `this`, or `params`, in front of an array rank or a `?`, inside a qualified or alias-qualified name, behind a prefix operator or a cast, between two attribute lists, and inside a case type of a union. The list is not complete: the joins are the formatter's. When the parameters then all start on one line and none spans lines, the fix puts the list on one line. Before, it kept the line break and put every parameter on its own line.
- **A parameter that spans lines moves as one piece.** Its later lines move by the same number of columns as its first token. Before, they stayed in their columns. A parameter whose later lines would then start left of the indentation of the line the opening parenthesis stands on is laid out as the formatter lays it out with the list (FMT-PIPE-035).
- **A parameter keeps its own code otherwise**, as before: `1+2` keeps its spacing, and `[A]⏎[B]` becomes `[A] [B]`, not `[A, B]`.
- **A blank line behind the comma of a parameter is kept.** Before, the fix removed it.
- **No fix in a document with a syntax error.** Because the fix now lays out through the formatter, SHARED-FIX-011, unchanged, applies to it: the fix is not offered, and Fix All leaves the document unchanged, when the document holds a syntax error anywhere. The diagnostic is still reported. Before, the fix was offered. The RH5102 fix behaves the same way.
- **New withholding for a rare class.** The fix is withheld when a parameter that spans lines has a tab in the whitespace in front of one of its lines that moves (SHARED-FIX-013, *Withholding*). The diagnostic is still reported.
- **The rule page `documentation/rules/RH5109.md`** says in *How to fix it* that the fix puts each parameter on its own line, or the list on one line when the only line breaks inside the parameters are ones that formatting removes, such as one between a parameter's type and its name. Before, it said that the fix applies the one-parameter-per-line form.
- **FMT-PIPE-035** names a parameter list in its shape bullet next to an argument list. A parameter list is the second list kind whose one-line-or-one-per-line decision the layout-only mode makes on the parts as kept.

What stays:

- What RH5109 reports (RH5109-001) and where (RH5109-002). A list wrapped only inside a parameter is still reported.
- Every withholding of RH5109-004: a comment or directive in a gap of the list, inside a parameter, or on its own line in front of the opening parenthesis.
- The fix result for a list whose parameters start on different lines and none of which spans lines, such as the rule page's example.
- The rule page's example: its violation and correction do not change.

The code fix is the only caller that reaches the change. It is applied in the IDE through the analyzer package (`sdd/policy.md`, *Supported inputs*).

## Why

The fix and the formatter laid out the same reported list in two different ways. For a list wrapped only inside a parameter, the formatter joined the wrap and gave one line, while the fix kept the wrap and split the list. Formatting the fix's result then joined the wrap but kept one parameter per line, so the user got a layout neither the fix nor the formatter would have chosen on its own. The RH5102 fix already delegates to the formatter's layout-only mode, so the two list-layout fixes now behave alike. The maintainer chose this (Decisions).

## Visible output changes

Every change is an RH5109 code-fix result. The "before" outputs were measured with `scripts/apply-fix.sh RH5109` (LF and CRLF alike) on 6c899438. The "after" outputs are derived from the requirements, because the change is not built yet. Each was checked to compile and not to be reported again by RH5109, and the "after" of 1, 2, 4, and 5 equals the output of `scripts/format.sh` on the input for the list.

### 1. A list wrapped only inside a parameter

```csharp
// input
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

    void R(int
        a, int b, int c)
    {
    }

    void S(int a =
        1, int b = 0, int c = 0)
    {
    }

    void T(string a = nameof(K
        ), int b = 0, int c = 0)
    {
    }
}
```

```csharp
// before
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

    void R(int
        a,
           int b,
           int c)
    {
    }

    void S(int a =
        1,
           int b = 0,
           int c = 0)
    {
    }

    void T(string a = nameof(K
        ),
           int b = 0,
           int c = 0)
    {
    }
```

```csharp
// after
    void P(int a = K.V, int b = 0, int c = 0)
    {
    }

    void Q(int a = 1, int b = 0, int c = 0)
    {
    }

    void R(int a, int b, int c)
    {
    }

    void S(int a = 1, int b = 0, int c = 0)
    {
    }

    void T(string a = nameof(K), int b = 0, int c = 0)
    {
    }
```

### 2. A wrapped type argument list and a parameter's attribute list above it

```csharp
// input
    void M(int a, Dictionary<int,
           int> b)
    {
    }

    void N([A]
        int a, int b, int c)
    {
    }
```

```csharp
// before
    void M(int a,
           Dictionary<int,
           int> b)
    {
    }

    void N([A]
        int a,
           int b,
           int c)
    {
    }
```

```csharp
// after
    void M(int a, Dictionary<int, int> b)
    {
    }

    void N([A] int a, int b, int c)
    {
    }
```

### 3. A parameter that spans lines moves as one piece

```csharp
// input
    void N(int a, int b = 1 +
                          2, int c = 0)
    {
    }

    void O(int a, int b = 1 +
           2, int c = 0)
    {
    }
```

```csharp
// before
    void N(int a,
           int b = 1 +
                          2,
           int c = 0)
    {
    }

    void O(int a,
           int b = 1 +
           2,
           int c = 0)
    {
    }
```

```csharp
// after
    void N(int a,
           int b = 1 +
                   2,
           int c = 0)
    {
    }

    void O(int a,
           int b = 1 +
    2,
           int c = 0)
    {
    }
```

### 4. A parameter whose later line would move left of the list's line

```csharp
// input
    void M(int a, int b = 1 +
    2, int c = 0)
    {
    }
```

```csharp
// before
    void M(int a,
           int b = 1 +
    2,
           int c = 0)
    {
    }
```

```csharp
// after
    void M(int a,
           int b = 1
                   + 2,
           int c = 0)
    {
    }
```

### 5. A raw string literal default value whose lines would move left of the list's line

```csharp
// input
    void D(int a, string b = """
        x
        """, int c = 0)
    {
    }
```

```csharp
// before
    void D(int a,
           string b = """
        x
        """,
           int c = 0)
    {
    }
```

```csharp
// after
    void D(int a,
           string b = """
                      x
                      """,
           int c = 0)
    {
    }
```

### 6. A tab in front of a moving line of a parameter that spans lines

A parameter that spans lines and has a tab in front of one of its lines that moves gets no fix. Before, the fix was offered. This withholds the fix for a rare input class: RH5601 reports a tab (`squad/maintainer.md`, *What reaches the maintainer*).

### 7. Further joins inside a parameter

These are examples, not a complete list: every line break inside a parameter that formatting joins is joined, and the list is judged after the joins. The "before" outputs of 7 to 9 were measured with `scripts/apply-fix.sh RH5109` (LF and CRLF alike) on 821c033; the "after" outputs are derived from RH5109-003 and checked to compile and not to be reported again by RH5109. Each "after" equals the output of `scripts/format.sh` on the input for the list, apart from `TwoAttr`: the fix keeps both attribute lists as written, where formatting the document merges them into `[A, B]`. The input declares `AAttribute`, `BAttribute`, and an empty class `K` in front of `C`.

```csharp
// input
static class C
{
    static void Ref(ref
        int a, int b, int c)
    {
    }

    static void This(this
        int a, int b, int c)
    {
    }

    static void Params(int b, int c, params
        int[] a)
    {
    }

    static void Arr(int
        [] a, int b, int c)
    {
    }

    static void Nul(int
        ? a, int b, int c)
    {
    }

    static void Qual(System
        .Int32 a, int b, int c)
    {
    }

    static void Glob(global::
        System.Int32 a, int b, int c)
    {
    }

    static void NameofOpen(string a = nameof(
        K), int b = 0, int c = 0)
    {
    }

    static void Neg(int a = -
        1, int b = 0, int c = 0)
    {
    }

    static void Cast(long a = (long)
        1, int b = 0, int c = 0)
    {
    }

    static void TwoAttr([A]
        [B] int a, int b, int c)
    {
    }
}
```

```csharp
// before
static class C
{
    static void Ref(ref
        int a,
                    int b,
                    int c)
    {
    }

    static void This(this
        int a,
                     int b,
                     int c)
    {
    }

    static void Params(int b,
                       int c,
                       params
        int[] a)
    {
    }

    static void Arr(int
        [] a,
                    int b,
                    int c)
    {
    }

    static void Nul(int
        ? a,
                    int b,
                    int c)
    {
    }

    static void Qual(System
        .Int32 a,
                     int b,
                     int c)
    {
    }

    static void Glob(global::
        System.Int32 a,
                     int b,
                     int c)
    {
    }

    static void NameofOpen(string a = nameof(
        K),
                           int b = 0,
                           int c = 0)
    {
    }

    static void Neg(int a = -
        1,
                    int b = 0,
                    int c = 0)
    {
    }

    static void Cast(long a = (long)
        1,
                     int b = 0,
                     int c = 0)
    {
    }

    static void TwoAttr([A]
        [B] int a,
                        int b,
                        int c)
    {
    }
}
```

```csharp
// after
static class C
{
    static void Ref(ref int a, int b, int c)
    {
    }

    static void This(this int a, int b, int c)
    {
    }

    static void Params(int b, int c, params int[] a)
    {
    }

    static void Arr(int[] a, int b, int c)
    {
    }

    static void Nul(int? a, int b, int c)
    {
    }

    static void Qual(System.Int32 a, int b, int c)
    {
    }

    static void Glob(global::System.Int32 a, int b, int c)
    {
    }

    static void NameofOpen(string a = nameof(K), int b = 0, int c = 0)
    {
    }

    static void Neg(int a = -1, int b = 0, int c = 0)
    {
    }

    static void Cast(long a = (long)1, int b = 0, int c = 0)
    {
    }

    static void TwoAttr([A] [B] int a, int b, int c)
    {
    }
}
```

### 8. A case type of a union that spans lines

```csharp
// input
union U(System
    .String, int, long);
```

```csharp
// before
union U(System
    .String,
        int,
        long);
```

```csharp
// after
union U(System.String, int, long);
```

### 9. A blank line behind the comma of a parameter

```csharp
// input
class C
{
    void M(int a, int b,

           int c)
    {
    }
}
```

```csharp
// before
class C
{
    void M(int a,
           int b,
           int c)
    {
    }
}
```

```csharp
// after
class C
{
    void M(int a,
           int b,

           int c)
    {
    }
}
```

### 10. A syntax error elsewhere in the document

```csharp
// input
class C
{
    void M(int a, int b,
           int c)
    {
    }

    void N()
    {
        int x = 1
    }
}
```

Before, RH5109 reported `M` and offered the fix, which gave `void M(int a,⏎           int b,⏎           int c)`, as for the same list in a document without an error; nothing in the fix checked for a syntax error. After, RH5109 still reports `M`, but the fix is not offered, and Fix All leaves the document unchanged (SHARED-FIX-011). `scripts/apply-fix.sh` stops at the syntax error (`parse-error`), so the "before" is read from `ReihitsuCodeFixProviderBase`, which checks for a syntax error only for a fix that formats through the formatter.

### 11. The rule page

`documentation/rules/RH5109.md`, *How to fix it*:

Before:

> Either keep all parameters on one line or put each parameter on its own line. The code fix applies the one-parameter-per-line form.

After:

> Either keep all parameters on one line or put each parameter on its own line. The code fix puts each parameter on its own line. When the only line breaks inside the parameters are ones that formatting removes, for example between a parameter's type and its name, the code fix removes them and keeps the list on one line instead.

The violation and correction examples of the page do not change.

## Decisions

### The fix follows the formatter (maintainer, output question 1, A)

The fix lays out the list the way the formatter does. Each parameter keeps its own code, apart from the formatter's joins, and a parameter that spans lines moves as one piece, as the RH5102 fix does. The alternatives were to make only the four joins the issue names (B) or to keep today's result (C).

### The answered pattern covers the shapes the question did not show

The answer's reason is that the fix lays out the list as the formatter does, keeping each parameter's code as SHARED-FIX-013 and FMT-PIPE-035 state. That reason gives exactly one output for each further shape listed above: the type-name join, the gap behind `=`, `nameof(K⏎)`, the attribute-list join (1, 2), the part that cannot keep its lines (4, 5), and the tab withholding (6). Those requirements already decide them for the RH5102 fix.

### Correction of the column shown in the question

Option A in the question showed `O`, input `int b = 1 +⏎2` with `2` in column 22, with `2` in column 19 after the fix. Under the chosen rule the line moves by the shift of `int b`, seven columns to the left, so `2` lands in column 15. The examples in this doc and in RH5109-003 use inputs whose columns show the rule plainly: `2` aligned under `1`, and `2` that lands exactly in the column of `void`.

### RH5109-003 is changed in place

The requirement still decides the fix result, so it keeps its ID and gets the new text and title. It is modelled on RH5102-003.

### FMT-PIPE-035 names the parameter list

The shape bullet of FMT-PIPE-035 listed the constructs whose one-line decision it makes on the parts. The parameter list becomes the second list kind there, so the list is stated as complete for the callers it has.

### The further visible changes are covered by the answer (lead, decisions 2 to 4)

The skeptic found visible changes the draft did not list: the further joins of 7 and 8, the blank line of 9, and the withheld fix of 10. The answer's reason, that the fix lays out the list as the formatter does and each parameter keeps its code apart from the formatter's joins, gives exactly one output for 7, 8, and 9: the formatter's, and for `TwoAttr` the part's own code with the line break joined. Case 10 is decided by SHARED-FIX-011, an unchanged requirement that holds for every fix that lays out through the formatter. The lead accepted all four as covered.

### RH5109-003 names every join inside a parameter (lead, decision 5)

The draft judged the list after "the joins inside a parameter that FMT-BREAK-012 names", which leaves out the joins of FMT-BREAK-041, FMT-BREAK-050, FMT-BREAK-052, and FMT-BREAK-054 and conflicts with the requirement's own first sentence. The requirement now names every join inside a parameter (FMT-PIPE-035, *Joins inside a part*), with the old joins as examples, and its `Uses` row is unchanged.

### The rule page describes both results (lead, decision 6)

The page said the fix applies the one-parameter-per-line form, which no longer describes what the fix does for a list wrapped only inside a parameter. The page now names both results, without listing the joins.

### The rule page states the condition of the one-line result (maintainer, output question 2, A)

The first text of the page said the fix gives one line "when the parameters wrap only inside a single parameter". That is not the condition of RH5109-003, which judges the list once the joins are made: a list wrapped inside one parameter at a break formatting keeps, such as `int b = 1 +⏎2`, still gets one parameter per line, and a list wrapped inside two parameters at breaks formatting removes, such as `int a = -⏎1` and `int c = -⏎1`, gets one line. The maintainer chose the sentence of visible change 11, which names the condition by the line breaks formatting removes. The alternative was to leave the page as it was on `main` in this run.

## Alternatives considered

- **Only the joins the issue names** (maintainer option B) — rejected by the maintainer's answer. It would leave the fix and the formatter disagreeing on a wrapped type argument list and on a multi-line parameter's later lines.
- **Keep today's result** (maintainer option C) — rejected by the maintainer's answer.
- **Format the whole list, parameters included** — rejected. It would change code inside a parameter that the diagnostic is not about, such as `1+2` (SHARED-FIX-006). SHARED-FIX-013 exists to prevent this.
