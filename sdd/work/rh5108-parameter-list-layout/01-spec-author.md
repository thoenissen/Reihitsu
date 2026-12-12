Role: spec author
Commit: 34c07ffddacd8dad5d2b14786637581997d4e834
Verdict: shape question

The issue's own output question (A: the RH5108 fix lays out the whole list; B: it keeps moving only the first parameter) is unanswered, and two further output questions decide the shape of the spec diff: whether RH5105 and RH5106 are in scope (sibling rules sharing `CollapseTokenGapCodeFixProviderBase`, the only three users of that base), and what the fix does when a comment sits elsewhere in the list. No spec, change doc, or requirement ID is written yet; the full draft follows the answers.

## Changed requirements

_None yet._ Planned on answer A: RH5108-003 changed (and, per question 2, RH5105-003 and RH5106-003), each naming the parameter list as the construct and its parameters as the parts under SHARED-FIX-013, with a withholding requirement per question 3, and one change doc covering the rules that change.

## Examples for the tests

_None yet._

## Examples checked

Fixtures in `/tmp/sa5108`, run on this commit (equal to `main` for the code):

- Q1 input — `scripts/apply-fix.sh RH5108`: fixed, `void M(int a,` / `        int b)` (LF and CRLF); `scripts/format.sh`: `void M(int a,` / `           int b)`; `scripts/compile-fixture.sh`: compiles.
- Q1 boundary inputs (`one.cs`, `mix.cs`) — `apply-fix.sh RH5108` and `format.sh` give the outputs shown below; parse and fix without errors.
- Q2 inputs — `apply-fix.sh RH5105` and `apply-fix.sh RH5106`: fixed, continuation stays at 8 columns; `format.sh`: aligned at 11; compile.
- Q3 input — `apply-fix.sh RH5108`: fixed, `void M(int a, // first` / `        int b)`; `format.sh`: `void M(int a, // first` / `           int b)`; compiles.

## Output questions

**1 · RH5108 · Parameter list must follow declaration — rest of the list**

Input:
```csharp
class C
{
    void M(
        int a,
        int b)
    {
    }
}
```

Before (`main`):
```csharp
class C
{
    void M(int a,
        int b)
    {
    }
}
```

After, A (recommended): the fix lays out the whole parameter list, as the RH5107 and RH5109 fixes and whole-document formatting do.
```csharp
class C
{
    void M(int a,
           int b)
    {
    }
}
```

After, B: the fix keeps moving only the first parameter (the *Before* output).

Both sides of the boundary under A: a list whose remaining parameters all stay on the first parameter's line gives the same result under A and B, and a list where parameters share a line among wrapped ones is split under A only.
```csharp
// Input                     // A                        // B (today)
void M(                      void M(int a, int b)        void M(int a, int b)
    int a, int b)

void N(                      void N(int a,               void N(int a, int b,
    int a, int b,                   int b,                   int c)
    int c)                          int c)
```

Why A: one application gives the layout formatting gives and the sibling fixes give on the same list.

**2 · RH5105 · Opening parenthesis must be on declaration line, and RH5106 · Closing parenthesis must be on line of last argument — rest of the list**

Input (RH5105, then RH5106):
```csharp
class C
{
    void M
        (int a,
        int b)
    {
    }

    void N(int a,
        int b
        )
    {
    }
}
```

Before (`main`):
```csharp
class C
{
    void M(int a,
        int b)
    {
    }

    void N(int a,
        int b)
    {
    }
}
```

After, A (recommended): both fixes lay out the whole parameter list, as in question 1.
```csharp
class C
{
    void M(int a,
           int b)
    {
    }

    void N(int a,
           int b)
    {
    }
}
```

After, B: both fixes keep moving only the parenthesis (the *Before* output); only RH5108 changes.

The list is complete: RH5105, RH5106, and RH5108 are the only fixes that move a single token of a parameter list. Under A, RH5106 applies to every list it reports, including those of lambdas, anonymous methods, and primary constructors.

Why A: the three fixes share one implementation and showed the same divergence on this list; fixing one leaves the other two disagreeing with formatting.

**3 · RH5108 (and RH5105/RH5106 under 2A) — comment elsewhere in the list**

Input:
```csharp
class C
{
    void M(
        int a, // first
        int b)
    {
    }
}
```

Before (`main`):
```csharp
class C
{
    void M(int a, // first
        int b)
    {
    }
}
```

After, A: no fix offered; the diagnostic stays. This is what the RH5107 and RH5109 fixes do for any comment or directive in the list.

After, B (recommended): the fix is offered with today's output (the *Before* output), moving only the first parameter; it lays out the whole list only when the list holds no comment or directive.

Why B: a trailing comment on a parameter is common code, and today's single-gap edit corrects it without touching the comment, so withholding would take away a fix that works.

(A comment in the reported gap itself, between `(` and `int a`, keeps the diagnostic from being reported at all, as today; that does not change under any option.)

## Internal choices

- The full draft will reference SHARED-FIX-013 and the RH5107-003/RH5109-003 wording for the layout, rather than restating it. Alternative: restate the bullets per rule.

## Follow-up candidates

_None._

Note: the issue's text recommends A and proposes the comment guard; it is agent-filed, so I treated those as proposals, not decisions, and put both to the maintainer above.
