Role: spec author
Commit: 4bbbd823
Verdict: shape question

One shape question decides the full draft: where the later lines of a part that spans lines go. It is an output question, so this handover holds only it, the inputs it needs, and the escalation the issue already names. No spec diff and no change doc are written yet; they are written once, on the answer.

## What is already decided

- The maintainer's answers recorded in `sdd/changes/2026-11/fix-layout-scope.md` (*Decisions*, "The code inside the reported construct"): once the write-back step exists, a list element keeps its spacing, and the members of a reported type body and the statements of a reported block keep their own shape, with no blank line inserted between them. The issue's "maintainer decided the target behavior" refers to these answers; I checked them there. The same doc leaves "where the later lines of a part that spans lines go" open for this change.
- Nested constructs of the same rule (`if (a > 0) { if (a > 1) { a++; } }`, `class A { class B { int  _x; } }`): the inner one is a part, so after one application of the outer fix it keeps its own code and stays reported until its own fix runs; Fix All still corrects both in one application (SHARED-FIX-002, unchanged). I read this as the answered pattern of "the statements of a reported block and the members of a reported type body keep their own shape" — the reason gives one output — and recommend the lead record it so, not ask it. Today the outer fix corrects the inner one too (measured below).

## Where the question arises

Measured on `main` (f487f27d source, branch commit 4bbbd823) with `scripts/apply-fix.sh`, LF and CRLF alike (the arms differ only in line endings):

- RH5403 and RH5417 never meet a multi-line part: a block or body that spans lines is not reported (`if (a > 0) { Q(x =>⏎{ … }); a++; }`, `if (a > 0) { a = a⏎+ b; a++; }`, and `int M(int a) { int y = a⏎+ 1; return y; }` are all `no-diagnostic`). For them, the answered single-line case decides everything.
- RH5101, RH5102, RH5303–RH5308 (list elements, branches) and RH5404 (a member in a one-line type body that continues on the next line, RH5404-005) do meet it.

## Output questions

**1 · RH5101 · First argument should be on the same line as the opening parenthesis — an argument that spans lines (the same question for RH5102, RH5303–RH5308, and the members of RH5404)**

Input:
```csharp
        M(
            a+b
                + c,
            3);
```

Before (`main`): the argument is formatted again.
```csharp
        M(a + b
          + c,
          3);
```

After, A (recommended): the argument keeps its code, and its later lines move by as many columns as its first line (two to the left).
```csharp
        M(a+b
              + c,
          3);
```

After, B: the argument keeps its code, and the fix lays out its later lines in the columns formatting the document gives them.
```csharp
        M(a+b
          + c,
          3);
```

After, C: as `main` — the argument is formatted again, and the step that keeps the parts' code is not built (the earlier answers that parts keep their spacing are then not carried out for any part).

Why A: the argument moves as one piece by one rule, which is defined for every argument; B needs a line-by-line mapping that does not exist where the formatter would join, split, or add lines inside the argument.

Further inputs for the same question, to show the options are one rule across the rules and part kinds:

- RH5101, the issue's lambda argument. Input `Q(⏎x =>⏎{⏎int  y = x;⏎return y;⏎},⏎3);` with the lambda at column 12. Before (`main`, measured): `int y = x;` and a blank line inserted in front of `return y;`. A and B give the same output here, because the input's lines are already where formatting puts them relative to the first line:
  ```csharp
          Q(x =>
            {
                int  y = x;
                return y;
            },
            3);
  ```
- RH5404, a member that spans lines. Input:
  ```csharp
  class C { int M(int a,
              int  b) => a; }
  ```
  Before (`main`, measured):
  ```csharp
  class C
  {
      int M(int a,
            int b)
      {
          return a;
      }
  }
  ```
  After, A (the member moves six columns to the left with its first line):
  ```csharp
  class C
  {
      int M(int a,
        int  b) => a;
  }
  ```
  After, B:
  ```csharp
  class C
  {
      int M(int a,
            int  b) => a;
  }
  ```
  The expression body staying is the answered "members keep their own shape"; only the column of `int  b) => a;` is in question.

Both sides of the boundary under A (the boundary is the string, not the option): a multi-line raw string moves with its first line, as SHARED-FIX-007's RH5101 example already shows (all its lines move two columns to the left, its value unchanged); a line inside a multi-line verbatim string, a multi-line comment, or disabled text cannot move without changing it (SHARED-FIX-003) and keeps its column, as on `main` today:
```csharp
        M(
            @"a
b",
            2);
```
gives, on `main` (measured) and under A alike:
```csharp
        M(@"a
b",
          2);
```

Under A, a later line that would have to move further left than the whitespace in front of it allows (fewer spaces than the shift) cannot move; the fix is withheld for that input, as SHARED-ORDER-010 does for moved members. That is a rare class withheld locally (`sdd/policy.md`, *Code-fix coverage*) and needs no question.

## Escalations

- **Escalation 9 — structural change.** The issue names it and I confirm it from the specs: keeping the parts' code under any of A or B needs one shared step in the code-fix layer that lets the formatter lay out the construct and writes each part's own code back into that layout; FMT-PIPE-009 forbids a fix from reaching a phase directly, and computing the parts' columns inside each fix predicts the indentation phase (rejected in `fix-layout-scope.md`, *Alternatives considered*, and on thoenissen/Reihitsu#1140). The step is likely a new type of more than about 100 production lines, so it needs the maintainer's confirmation before it is built. Options: build it (recommended; it carries out answers the maintainer already gave), or keep `main`'s output (option C of question 1). Refusing the class instead — withholding these fixes, or leaving the construct as written, for every list, block, or body that holds a part — would withhold fixes for code people commonly write, so it is not a viable option; a refused shape (declaring it unsupported) does not fit either, since nothing here is a shape the formatter cannot lay out.
- **Escalation 10 — declaring a shape unsupported.** I see no shape worth declaring: the only candidate is "a multi-line verbatim string, multi-line comment, or disabled text inside a part", and the formatter handles it today; declaring it would refuse whole files with a multi-line verbatim string in an argument, which is common code, and would delete no special case (the line simply keeps its column under A, as it does today).

## Changed requirements

_None yet._ The full draft will change RH5101-003, RH5102-003, RH5303-005, RH5304-004, RH5305-004, RH5306-004, RH5307-004, RH5308-004, RH5403-003, RH5404-003, and RH5417-003 (their scope over the parts), possibly add a shared requirement for the write-back of a part, and add a change doc listing the visible outputs.

## Examples for the tests

_None yet._

## Examples checked

- Question 1 inputs (RH5101 `a+b⏎+ c`, the lambda argument; RH5404 multi-line member): `scripts/apply-fix.sh RH5101 /tmp/f1774/q1a`, `scripts/apply-fix.sh RH5404 /tmp/f1774/q1b` — `fixed`, LF and CRLF alike; the "Before" blocks are the measured diffs. `scripts/compile-fixture.sh` on both input directories: compiles.
- Option outputs A and B of question 1 (whole files in `/tmp/f1774/q1out`): `scripts/compile-fixture.sh /tmp/f1774/q1out` — all 5 compile. Not run through a fix: the step is not built; they are derived from the options' rules.
- Verbatim-string boundary: `scripts/apply-fix.sh RH5101 /tmp/f1774/rh5101` (`c_verbatim.cs`) — `fixed`, output as shown.
- RH5403 `if (a > 0) { int  y = a; a++; }` and nested `if (a > 0) { if (a > 1) { a++; } }`, RH5404 `class C { int  _x; int M() => _x; [System.Obsolete] void N() { } }` and `class A { class B { int  _x; } }`, RH5417 `int M(int a) { int  y = a; return y; }`: `scripts/apply-fix.sh` — `fixed`; on `main` the parts are formatted (spacing collapsed, a blank line inserted between statements, the expression body turned into a block, the attribute split onto its own line, and the nested construct laid out by the outer fix).
- RH5403/RH5417 multi-line block or body inputs listed above: `no-diagnostic`.

## Internal choices

- The nested-construct case is treated as the answered pattern, not a new question (see *What is already decided*); alternative: ask it as its own question.
- Shape questions about the scope of "a part" per rule (a list element, a conditional's condition and branches, a statement of a block or body, a member of a type body) change no output beyond what the answers already decide; I will write them in the full draft without asking.

## Follow-up candidates

_None._ The RH5110 and RH5403/RH5404 header narrowing that could reuse the step is already tracked on thoenissen/Reihitsu#1140 and becomes a non-goal of this change.
