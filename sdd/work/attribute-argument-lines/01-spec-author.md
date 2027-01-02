Role: spec author
Commit: ce4b724
Verdict: shape question

No spec or change doc is written yet. Both questions decide the shape of the draft: the first whether there are one or two specs, the second what the line-sharing requirement states as its cause. Everything below was run on the commit above.

## Changed requirements

_None yet._ Planned after the answers: the new spec or specs (next free IDs on `main`: RH5126, RH5127), the `Why` sentence of FMT-BREAK-012, the non-goals of RH5101 and RH5102, and one change doc.

## Examples for the tests

_None yet._

## Examples checked

- Issue inputs, and `[A(⏎1, 2,⏎3)]`, `[A(1, 2, 3)]`, `[A(1,⏎2,⏎3)]`, `[A(⏎1,⏎2)]`, `[A(⏎1, 2)]`, on methods: `scripts/compile-fixture.sh` compiles; `scripts/apply-fix.sh RH5101` and `RH5102` give `no-diagnostic`; `scripts/format.sh` writes the *After* layouts shown below.
- The inputs of question 2, and the same with a raw string as first argument: `scripts/compile-fixture.sh` compiles; `scripts/format.sh` puts the last argument on its own line.
- `M(new[]⏎{⏎…⏎}, 3)` and `M("""⏎…⏎""", 3)` as calls: `scripts/apply-fix.sh RH5102` gives `no-diagnostic`; `scripts/format.sh` puts `3` on its own line.
- `[A(1⏎, 2)]`: `scripts/apply-fix.sh RH5125` reports it and writes `[A(1,⏎2)]`.

## Output questions

`A` is an attribute with a `params object[]` constructor in every example.

**1 · New rule · attribute argument lists — one rule or two**

Input:
```csharp
class C
{
    [A(
        1)]
    void First()
    {
    }

    [A(1, 2,
       3)]
    void Second()
    {
    }

    [A(
        1, 2,
        3)]
    void Both()
    {
    }
}
```

Before (`main`): not reported.

After, A (recommended) — two rules, RH5126 `The first attribute argument should be on the same line as the opening parenthesis` and RH5127 `Attribute arguments should either all be on one line or each on its own line`; each can be turned off alone, and the last list gets two diagnostics:
```csharp
class C
{
    [A(
        {|RH5126:1|})]
    void First()
    {
    }

    [A{|RH5127:(1, 2,
       3)|}]
    void Second()
    {
    }

    [A{|RH5127:(
        {|RH5126:1|}, 2,
        3)|}]
    void Both()
    {
    }
}
```

After, B — one rule, RH5126 `Attribute arguments should start on the line of the opening parenthesis and be on one line or one per line`; one diagnostic per list, always on the whole list:
```csharp
class C
{
    [A{|RH5126:(
        1)|}]
    void First()
    {
    }

    [A{|RH5126:(1, 2,
       3)|}]
    void Second()
    {
    }

    [A{|RH5126:(
        1, 2,
        3)|}]
    void Both()
    {
    }
}
```

The fix writes the same under A and B, in one application, also for the last list:
```csharp
class C
{
    [A(1)]
    void First()
    {
    }

    [A(1,
       2,
       3)]
    void Second()
    {
    }

    [A(1,
       2,
       3)]
    void Both()
    {
    }
}
```

Not reported under A and B: `[A(1, 2, 3)]`, and a list with one argument per line whose first argument is on the line of the opening parenthesis.

Why A: it is what calls (RH5101, RH5102) and parameters (RH5108, RH5109) have, so a project can configure attributes the same way.

**2 · New rule · attribute arguments on one line or each on its own line — an argument behind the last line of a multi-line argument**

The rule's ID follows from question 1; the marks use RH5127.

Input:
```csharp
class C
{
    [A(new[]
       {
           1,
           2
       }, 3)]
    void Behind()
    {
    }

    [A(3, new[]
       {
           1,
           2
       })]
    void InFront()
    {
    }

    [A(1
       , 2)]
    void LeadingComma()
    {
    }
}
```

Before (`main`): the first two lists are not reported; RH5125 reports the comma of the third.

After, A (recommended) — reported whenever two neighbouring arguments share a line of a multi-line list, also the last line of the one in front:
```csharp
class C
{
    [A{|RH5127:(new[]
       {
           1,
           2
       }, 3)|}]
    void Behind()
    {
    }

    [A{|RH5127:(3, new[]
       {
           1,
           2
       })|}]
    void InFront()
    {
    }

    [A(1
       , 2)]
    void LeadingComma()
    {
    }
}
```
The fix writes:
```csharp
class C
{
    [A(new[]
       {
           1,
           2
       },
       3)]
    void Behind()
    {
    }

    [A(3,
       new[]
       {
           1,
           2
       })]
    void InFront()
    {
    }
}
```

After, B — reported only when two arguments start on the same line, exactly as RH5102 does for a call today; `Behind` is not reported, `InFront` is reported and fixed as under A:
```csharp
class C
{
    [A(new[]
       {
           1,
           2
       }, 3)]
    void Behind()
    {
    }

    [A{|RH5127:(3, new[]
       {
           1,
           2
       })|}]
    void InFront()
    {
    }
}
```

Under A and B the third list is not reported by the new rule; RH5125 keeps reporting its comma. The same holds for every argument that spans lines, such as a raw string: `""", 3)` is reported under A and not under B.

Why A: `3` is neither on one line with the whole list nor on a line of its own, and `reihitsu-format` moves it to its own line; the cost is that a call with the same layout stays unreported by RH5102.

## Internal choices

- The two shape questions are handed over without the other output questions, as the role file asks. Two more follow with the draft's change doc, because RH5101/RH5102 and the newer RH5118, RH5124, and RH5125 differ there, so "mirror" gives no single output: whether a file with a syntax error is reported, and whether a comment inside an argument withholds the fix (RH5118 and RH5125 offer it for an array with a `//` comment in an attribute, as run; RH5101-004 and RH5102-004 withhold it for calls). The lead may have them drafted for the first batch instead; neither changes the structure of the specs.
- A first argument that a comment or a directive holds below the opening parenthesis is planned as not reported, as in RH5101-001. SHARED-JOIN-001 and SHARED-DIAG-010 decide it: the formatter keeps that layout (FMT-BREAK-012). Alternative: report it without a fix, as RH5124-002 does, whose shape the formatter refuses instead of keeping.
- The column of a wrapped attribute argument stays a non-goal; the issue asks only for line breaks.

## Follow-up candidates

- **RH5102 · Arguments should either all be on one line or each on its own line — an argument behind the last line of a multi-line argument.** Input: `M(new[]⏎{⏎1,⏎2⏎}, 3);`. Today: not reported; `reihitsu-format` puts `3` on its own line. It looks wrong because `3` does not start its own line. Touches RH5102-001. After, A (recommended if question 2 is answered A): the list is reported, and the fix writes `M(new[]⏎{⏎1,⏎2⏎},⏎3);`. After, B: not reported, as today. Damages no user code; no corpus hit (searched `src/` and `thoenissen/Scruffy` at 0a4f3f0 for an argument behind a line that starts with `}`, `"""`, or `)`).
- **New rule · the column of a wrapped attribute argument.** Input: `[A(1,⏎      2)]` with `2` right of the column of `1`. Today: no rule reports it (RH5203 excludes attributes, run: `no-diagnostic`). After, A (recommended): a rule of its own, as RH5203 for calls, reports `2` and aligns it under `1`. After, B: not reported, as today. Damages no user code; no corpus hit.
