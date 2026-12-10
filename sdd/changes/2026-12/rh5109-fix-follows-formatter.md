# The RH5109 fix lays out the parameter list the way the formatter does

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH5109-003 (changed), RH5109-004 (wording of `Why:`), FMT-PIPE-035 (the shape bullet names parameter lists) |
| Depends on | [Layout fixes keep the code of the parts inside the construct they lay out](layout-fix-parts-keep-their-code.md) |

## What

- **The fix lays out the list through the formatter.** The RH5109 fix no longer builds the one-parameter-per-line layout itself from the text of the parameters. It lays out the parameter list as the formatter lays it out in place, with the list as the construct and its parameters as the parts (SHARED-FIX-013, FMT-PIPE-035), as the RH5102 fix does for an argument list.
- **The joins inside a parameter are made, and the list is judged after them.** A line break inside a parameter that formatting joins is joined: between a parameter's type and its name, around the `=` of a default value, inside a wrapped type argument list, in front of the `)` of a `nameof(...)`, inside a member access in a default value, and behind a parameter's attribute list. When the parameters then all start on one line and none spans lines, the fix puts the list on one line. Before, it kept the line break and put every parameter on its own line.
- **A parameter that spans lines moves as one piece.** Its later lines move by the same number of columns as its first token. Before, they stayed in their columns. A parameter whose later lines would then start left of the indentation of the line the opening parenthesis stands on is laid out as the formatter lays it out with the list (FMT-PIPE-035).
- **A parameter keeps its own code otherwise**, as before: `1+2` keeps its spacing.
- **New withholding for a rare class.** The fix is withheld when a parameter that spans lines has a tab in the whitespace in front of one of its lines that moves (SHARED-FIX-013, *Withholding*). The diagnostic is still reported.
- **FMT-PIPE-035** names a parameter list in its shape bullet next to an argument list. A parameter list is the second list kind whose one-line-or-one-per-line decision the layout-only mode makes on the parts as kept.

What stays:

- What RH5109 reports (RH5109-001) and where (RH5109-002). A list wrapped only inside a parameter is still reported.
- Every withholding of RH5109-004: a comment or directive in a gap of the list, inside a parameter, or on its own line in front of the opening parenthesis.
- The fix result for a list whose parameters start on different lines and none of which spans lines, such as the rule page's example.
- The rule page `documentation/rules/RH5109.md`. Its example and its "one-parameter-per-line form" are the normal case, which does not change. The changed results are corner cases.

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

## Alternatives considered

- **Only the joins the issue names** (maintainer option B) — rejected by the maintainer's answer. It would leave the fix and the formatter disagreeing on a wrapped type argument list and on a multi-line parameter's later lines.
- **Keep today's result** (maintainer option C) — rejected by the maintainer's answer.
- **Format the whole list, parameters included** — rejected. It would change code inside a parameter that the diagnostic is not about, such as `1+2` (SHARED-FIX-006). SHARED-FIX-013 exists to prevent this.
