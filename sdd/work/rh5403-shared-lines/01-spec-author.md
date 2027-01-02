Role: spec author
Commit: 54c532b
Verdict: shape question

The question decides which surrounding code withholds the RH5403 fix, so neither the spec diff nor the change doc is written yet.

## Changed requirements

_None yet._ Planned once the question is answered:

- RH5403-005 (added): the fix is withheld inside code that another rule reports for standing on one line. Under A it cannot reference RH5120-008 as it stands, because that requirement also names RH5403 blocks; under B it can.
- RH5403-003 points to it.
- SHARED-FIX-013, the nested RH5403 example: unchanged under A and C; under B its sentence "or a Fix All over both" becomes wrong.

## Examples for the tests

_None yet._ The rows below are the seed.

## Examples checked

All inputs ran through `scripts/apply-fix.sh RH5403` (LF and CRLF, all `fixed`) and `scripts/compile-fixture.sh` (all compile).

- *Before*, report lost or kept: `apply-fix.sh --diagnostics-only` for RH5103, RH5402 to RH5406, RH5417, and RH5120 to RH5123 on the inputs and on the RH5403 results.
- Rows 1, 2, 4: the RH5417 or RH5405 fix ran first, then RH5403 on its result. Both apply and give the layout quoted below.
- Row 3: RH5417 reports and offers no fix (RH5417-004).
- Row 5, inner block fixed first: **derived, not run.** The runner always takes the outer block first, so the fix ran with `checked` in place of `while (a)` (same column), and the header was put back. RH5402 and the other rules ran on that text.
- Row 5, Fix All: not run. Today's result is the SHARED-FIX-013 example. The result under B follows from `DocumentOrderFixAllProvider.GetDiagnosticsWithOfferedFixAsync`, which drops a diagnostic whose fix is withheld on the starting document (SHARED-FIX-002).
- Options A, B, and C are not built; their outputs are today's single-fix outputs, or no fix.

## Output questions

**1 · RH5403 · Statement must not be on a single line — a block inside other code that stands on one line**

Principle: when the code around the block is itself reported for standing on one line, does the RH5403 fix wait until that code has its lines?

- **A (recommended)** — It waits inside code that RH5417 (bodies of functions and accessors) or RH5405 (bodies of `if` and `else` without braces) reports, whether or not that rule offers a fix there. A block inside another RH5403 block is fixed as today.
- **B** — As A, and it also waits inside another RH5403 block. This is what the fixes of RH5120, RH5121, and RH5122 do.
- **C** — As A, except in the bodies of local functions, lambdas, and anonymous methods, which RH5417 reports without offering a fix.

"Waits" means that RH5403 still reports the block and offers no fix until the code around it is laid out.

| Row | Block inside | Input | Before (`main`) | After, A (recommended) | After, B | After, C |
|---|---|---|---|---|---|---|
| 1 | the body of a method, constructor, finalizer, operator, conversion operator, or accessor | `void F(bool a, int c) { if (a) { c--; } }` | fixed; the RH5417 report and its fix are lost | waits | waits | waits |
| 2 | the same, empty block | `void G(bool a) { while (a) { } }` | as row 1 | waits | waits | waits |
| 3 | the body of a local function, lambda, or anonymous method | `Action f = () => { if (a) { c--; } };` | fixed; the RH5417 report is lost (it has no fix) | waits until the body is laid out by hand | as A | as before |
| 4 | the body of an `if` or `else`, on the line of its header | `if (a) while (b) { c--; }` | fixed; the RH5405 report becomes one of RH5406, which offers no fix there | waits | waits | waits |
| 5 | another RH5403 block | `while (a) { if (b) { c--; } }` | Fix All fixes both; fixing the inner block alone first loses the RH5403 report of the outer one | as before | inner block waits; Fix All fixes the outer block, a second Fix All the inner one | as before |
| 6 | code whose rule is turned off or suppressed | row 1 with RH5417 turned off | fixed | waits, so no fix until the body is laid out by hand | as A | as A |
| 7 | the body of an `if` or `else` below its header | `while (b) { c--; }` on the line below `if (a)` | fixed; RH5406 then reports the body and offers its fix | as before | as before | as before |
| 8 | a one-line block no rule reports: `try`, `catch`, `finally`, `checked`, `unchecked`, `unsafe`, a block on its own or in a `switch` section | `try { if (a) { c--; } } finally { c++; }` | fixed | as before | as before | as before |
| 9 | a body whose braces stand on different lines | block `{ c--; }` of an `if` in an ordinary method body | fixed | as before | as before | as before |
| 10 | the body of a loop, without braces | `while (a) if (b) { c--; }` | fixed; RH5120 still reports the `if` and offers its fix | as before | as before | as before |
| 11 | an `else if` | `if (a) { c++; } else if (b) { c--; }` | fixed | as before | as before | as before |

The block may stand at any depth in the code around it; where several rows apply, one that waits decides. A comment on the lines the fix changes withholds the fix today and under every option.

The rows are complete for the code around the block: RH5403, RH5405, and RH5417 are the rules whose report on the surrounding code the fix ends. RH5404 (a type on one line), RH5103, RH5120, RH5122, and RH5123 still report after the fix.

Row 1, before:
```csharp
void F(bool a, int c) { if (a)
                        {
                            c--;
                        } }
```

Row 1, after A, B, and C: RH5417 first, then RH5403:
```csharp
void F(bool a, int c)
{
    if (a)
    {
        c--;
    }
}
```

Row 2, before:
```csharp
void G(bool a) { while (a)
                 {
                 } }
```

Row 3, before, and after C:
```csharp
Action f = () => { if (a)
                   {
                       c--;
                   } };
```

Row 4, before:
```csharp
if (a) while (b)
       {
           c--;
       }
```

Row 4, after A, B, and C: RH5405 first, then RH5403:
```csharp
if (a)
{
    while (b)
    {
        c--;
    }
}
```

Row 5, before, and after A and C, with Fix All:
```csharp
while (a)
{
    if (b)
    {
        c--;
    }
}
```

Row 5, before, and after A and C, when the inner block alone is fixed first. RH5402 reports the outer `{` and offers its fix, which moves only that brace; when the outer `{` already starts its own line, no rule reports anything:
```csharp
while (a) { if (b)
            {
                c--;
            } }
```

Row 5, after B, with the first Fix All:
```csharp
while (a)
{
    if (b) { c--; }
}
```

Row 7, input:
```csharp
if (a)
    while (b) { c--; }
```

Row 7, before, and after every option:
```csharp
if (a)
    while (b)
    {
        c--;
    }
```

Row 8, before, and after every option:
```csharp
try { if (a)
      {
          c--;
      } } finally { c++; }
```

Row 9, input:
```csharp
void F(bool a, int c)
{
    if (a) { c--; }
}
```

Why A: no report of another rule is lost, and one Fix All still corrects nested blocks. The price is that a lambda on one line has to be laid out by hand first, and that fixing an inner block alone before the outer one still loses the outer report.

Notes for the skeptic and the lead, not part of the question:

- Row source: `ReportedSingleLineCodeUtilities.IsInsideCodeReportedForOneLine`, the `IsReported` methods of RH5403, RH5405, and RH5417, `RH5417…Analyzer.IsCoveredBody`, and `StatementBlockParentPolicy.IsCovered`.
- Requirements touched: RH5403-003, RH5120-008, RH5405-001, RH5406-001, RH5417-001, RH5417-004, SHARED-BRACE-002, SHARED-BRACE-003, SHARED-FIX-002, SHARED-FIX-013.
- Row 5 is asked because B changes a recorded output: the change doc `layout-fix-parts-keep-their-code.md` (change 10) and the SHARED-FIX-013 example say that a Fix All corrects both nested blocks. Issue #2613 names rows 1, 2, and 4 only; its general sentence ("the rule around it") would also fit row 5.
- Rows 3 and 6 follow what RH5120-008 already decides for RH5120: whether the other rule offers a fix, or is turned off, does not matter.

## Internal choices

- Waiting was chosen over a fix that also lays out the surrounding code. That would change code the diagnostic is not about (SHARED-FIX-006, RH5417-004), so it is not offered as an option.
- No change to `DocumentOrderFixAllProvider` to make B fix both levels at once: SHARED-FIX-002 rules out applying a fix that was not offered.
- The rule page `documentation/rules/RH5403.md` stays as it is under every option, because a withheld fix does not change it.

## Follow-up candidates

- **The RH3208 fix takes away the RH5417 report in the same way.** `void M() { int F() => 1; F(); }` (run with `scripts/apply-fix.sh RH3208`) gives the result below. The braces of `M` are then on different lines, so RH5417-001 no longer covers them; the RH5417 analyzer was not run on this result. Question: does the RH3208 fix wait there too? Recommendation: as row 1 of the answer above. It damages no user code; no corpus hit (a regex search of this repository's `src/` and of `thoenissen/Scruffy` for one-line blocks inside one-line code, which would not find every spelling).

  ```csharp
  void M() { int F()
             {
                 return 1;
             } F(); }
  ```
