Role: skeptic
Commit: db44545
Verdict: table checked

Table check of question 1 in `01-spec-author.md`. The principle is the right opening question and the eleven rows are right about which blocks wait under each option. Before it is asked, change these five things; *Question tables* gives the evidence:

1. Option A's text contradicts row 7: limit it to an `if` or `else` body **on the last line of its header**.
2. Split row 3: an anonymous method differs from a local function and a lambda. Today RH5207 takes over there, with a fix.
3. Add row 4b: RH5405 reports the body but offers no fix.
4. State option C by its cause; as written it does not decide row 4b as its reason does.
5. Correct the sentence about row 5 that no rule reports anything, and "by hand" in rows 3 and 6.

## Output questions

**1 · RH5403 · Statement must not be on a single line — a block inside other code that stands on one line**

Replace the options and the named rows as follows; everything not named here stays as the spec author wrote it.

Principle: when the code around the block is itself reported for standing on one line, does the RH5403 fix wait until that code has its lines?

- **A (recommended)** — It waits inside a body of a function or accessor that RH5417 reports, and inside a body without braces of an `if` or `else` that RH5405 reports and that starts on the last line of its header. Whether that rule offers a fix there does not matter. A block inside another RH5403 block is fixed as today.
- **B** — As A, and it also waits inside another RH5403 block. This is what the fixes of RH5120, RH5121, and RH5122 do.
- **C** — As A, but it waits only where that rule (RH5417 or RH5405) offers a fix.

| Row | Block inside | Input | Before (`main`) | After, A (recommended) | After, B | After, C |
|---|---|---|---|---|---|---|
| 3a | the body of a local function or a lambda | `Action f = () => { if (a) { c--; } };` | fixed; the RH5417 report is lost (it has no fix) | waits until the body is laid out by hand or the file is formatted | as A | as before |
| 3b | the body of an anonymous method | `Action f = delegate { if (a) { c--; } };` | fixed; the RH5417 report, which has no fix, becomes one of RH5207, which lays out the whole body | waits as in row 3a, so no fix is offered for this line | as A | as before |
| 4 | the body of an `if` or `else`, on the last line of its header, where RH5405 offers a fix | `if (a) while (b) { c--; }` | fixed; the RH5405 report becomes one of RH5406, which offers no fix there; RH5407 loses its fix too when the other branch has braces | waits | waits | waits |
| 4b | the same, where RH5405 offers no fix because other code stands in front of the `if` on its line | `try { if (a) while (b) { c--; } } finally { c++; }` | fixed; the RH5405 report becomes one of RH5406, neither with a fix | waits until the `if` starts its line: by hand or by formatting the file here; behind another statement or a `case` label, or in the body of a loop, the fix of RH5103, RH5123, or RH5120 does it | as A | as before |
| 6 | code whose rule is turned off or suppressed | row 1 with RH5417 turned off | fixed | waits, so no fix until the body is laid out by hand or the file is formatted | as A | as A |

Row 3b, before, and after C: the RH5403 fix gives the first block, then the RH5207 fix the second:
```csharp
Action f = delegate { if (a)
                      {
                          c--;
                      } };
```
```csharp
Action f = delegate
           {
               if (a)
               {
                   c--;
               }
           };
```

Row 4b, before, and after C:
```csharp
try { if (a) while (b)
             {
                 c--;
             } } finally { c++; }
```

Why A: no report of another rule is lost, and one Fix All still corrects nested blocks. The price: a lambda, a local function, or an anonymous method on one line gets no fix until it is laid out by hand or the file is formatted, which for the anonymous method gives up two fixes that lay it out today; and fixing an inner block alone before the outer one still loses the outer report.

I recommend A for row 3b and row 4b too: one condition, the one the fixes of RH5120, RH5121, and RH5122 already have for this surrounding code, and the shapes are rare because RH5417 or RH5405 reports them. The maintainer can depart with `1A, row 3b: C`; the exception would be a check of one node kind.

## Question tables

**Question 1 — incomplete; the five points above.** Rows checked against `ReportedSingleLineCodeUtilities.IsInsideCodeReportedForOneLine`, `IsReported` of RH5403, RH5405, and RH5417, `RH5417…Analyzer.IsCoveredBody`, `StatementBlockParentPolicy.IsCovered`, and the registrations of RH5103, RH5120 to RH5123, RH5207, RH5402, RH5404, RH5406, and RH5407.

How: about 30 fixtures, one per kind of surrounding code, each run with `scripts/apply-fix.sh RH5403` (LF and CRLF); then every analyzer of `Reihitsu.Analyzer` ran over the inputs and over the results (a temporary project that loads the analyzer assembly), and the two lists of diagnostics were compared. Each rule with a difference that matters below was run again with `scripts/apply-fix.sh`. All fixtures compile (`scripts/compile-fixture.sh`).

- **Row 3, anonymous method.** Fixture:

  ```csharp
  using System;

  class C
  {
      void M(bool a, bool b, int c)
      {
          Action f = delegate { if (a) { c--; } };

          f();
      }
  }
  ```

  `apply-fix.sh RH5417`: `no-fix-offered`. `apply-fix.sh RH5403`: `fixed`, the first block of row 3b. `apply-fix.sh RH5207` on that result: `fixed`, the second block. The same with `() =>` or as a local function: RH5207 and RH5205 report nothing on the result, so there the report is lost.
- **Row 4b.** The input above in an ordinary method body, and `c++; if (a) while (b) { c--; }`, `case 1: if (a) while (b) { c--; }`, and `while (b) if (a) while (b) { c--; }`: `apply-fix.sh RH5405` gives `no-fix-offered` on all four (SHARED-BRACE-003, code in front of the `if`), `apply-fix.sh RH5403` `fixed`, and RH5406 then reports with `no-fix-offered`. On the inputs, the fix of RH5103, RH5123, and RH5120 puts the `if` of the second, third, and fourth at the start of its line; the steps behind that were not run.
- **Row 4, RH5407.** `if (a) while (b) { c--; }` with an `else` block below it, and a block with `else while (b) { c--; }` below it: `apply-fix.sh RH5407` fixes both inputs and gives `no-fix-offered` on both RH5403 results. This needs no row: RH5407 names such a body only where RH5405 reports it too. The spec author's sentence "RH5403, RH5405, and RH5417 are the rules whose report on the surrounding code the fix ends" stays right, since RH5407 still reports.
- **Option A and row 7.** RH5405 reports the body in row 7 as well, so A's text ("inside code that … RH5405 … reports") says it waits, while the row says "as before".
- **Row 5, inner block first.** "When the outer `{` already starts its own line, no rule reports anything" is wrong: RH5204 reports the three lines of the inner block there, and also on the result of row 1. Its fix only changes their indentation; on a text with that indentation RH5204, RH5402, RH5403, and RH5417 report nothing (run), and the code around the block keeps its shared line. So say "then only RH5204 still reports, and its fix corrects only the indentation".
- **"By hand" in rows 3 and 6.** `format.sh --force` lays out the lambda, the anonymous method, and row 4b completely, so "or the file is formatted" belongs there.

Checked and complete, no row needed:

- Accessors (`int P { get { if (_x > 0) { _x--; } return _x; } set { … } }`): as row 1; RH5417 fixes the whole property.
- RH5103, RH5117, RH5120, RH5122, RH5123, and RH5404 report the same surrounding code before and after the RH5403 fix, and offer or withhold their fix alike.
- A comment in the body of the method, in the `else` branch, or behind the line (`void F(bool a, int c) { if (a) { c--; } c++; /* x */ }`, `{ … } // x`, `if (a) while (b) { c--; } else /* x */ c++;`, `while (a) { if (b) { c--; } c++; /* x */ }`, `if (a) /* x` ⏎ `y */ while (b) { c--; }`): the RH5403 fix is withheld today, so the sentence below the table holds.
- A block in an interpolation that cannot hold a line break is not reported by RH5403 (RH5403-004), so there is no fix to decide.

Rows to drop: none. The code fix and Fix All reach every row.

## Internal choices

- **Waiting instead of laying out the surrounding code too** (spec author) — `yes`, it is visible: for row 1 the alternative would give the fully laid-out method in one step instead of no fix. It is not asked, because an unchanged requirement resolves it: SHARED-FIX-006 forbids a fix to format the member or statement around its node. Record it as resolved by SHARED-FIX-006, not as internal.
- **No change to `DocumentOrderFixAllProvider`** (spec author) — `no` under A and C, where no nested block waits for an RH5403 block. Under B `yes`: for row 5, one Fix All would fix both blocks instead of the outer one. SHARED-FIX-002 resolves it, because the result must equal that of the fixes offered on the starting code; B's column already shows that output.
- **The rule page stays as it is** (spec author) — `no`: `sdd/policy.md`, *Code-fix coverage*, keeps a withheld fix out of the rule page under every option, and `documentation/rules/general-notes.md` covers it.
