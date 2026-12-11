Role: spec author
Commit: 8dd704c
Verdict: shape question

The issue's readings decide the shape of the whole draft: reading A changes no output and needs only a clarification of the Why of SHARED-FIX-002; reading B is a changed condition of SHARED-FIX-007 (*The line begins with a member*) with a change doc; reading C needs a new diagnostic (escalation 5); reading D adds a withholding guard and narrows Fix All. So only the question and its inputs are written here; no spec, change doc, or requirement ID is touched yet.

## Changed requirements

_None yet — written after the answer._

## Examples for the tests

_None yet._

## Examples checked

All with `scripts/apply-fix.sh RH3202 <dir>` (LF and CRLF agree) and `scripts/compile-fixture.sh /tmp/sa/ex`, which reported all 10 files of the question as compiling.

- Document order (P, Q, R) on the input: `fixed (3 iterations)`, output = *Final* block below. Matches.
- Q's single fix on the original document, before P and R: simulated with `int P => 1` (property, so RH3202 does not report P; Q's line still begins with P's `=>`) and `int R => 3` (property, so R is not reported): output = *Before, Q's fix* block. Matches.
- Order Q, R, then P: Q and R fixed in the simulation above (`int P` a property), then P made a method again and RH3202 run on that text: P's fix separates Q from P's `;` but leaves Q's body in its old columns and R behind Q's `}`; no RH3202 diagnostic remains. Output = *Before, order Q, R, P* block. Matches; this also confirms the issue's premise for RH3202.
- Reading B, Q's fix: not built; the *After B* text compiles, and RH3202 applied to it afterwards (P and R) gives the document-order *Final* block exactly, so B makes the result order-independent for this input.
- Boundary, one-line type header: input `hdr_in.cs`, today's output `hdr_out.cs`, compiles; B leaves it unchanged.
- Boundary, closing brace of a sibling's body: input `brace_in.cs`, today's output `brace_a.cs`; B's output `brace_b.cs` (not built) compiles.

## Output questions

**1 · Code fixes that give a member lines of its own — a member that starts behind the end of the member in front of it**

Shown with RH3202 · Expression style methods should not be used. The same holds for every fix that separates the member it changes from a member on its line: RH2001, RH3202, RH3203, RH3205, RH3206, RH3207, RH3209, RH3210, RH5110, RH5111, RH5113, RH5401, RH5404, RH5408, RH5412, RH5413, RH5414, RH5415, RH5416, RH5417, RH5418, RH5419 (complete as far as the callers of the shared helper go; the attribute-placement fixes RH5505 to RH5525 already separate on any line and are not affected, contrary to the issue's list).

Input:
```csharp
class C
{
    int P()
        => 1; int Q()
        => 2; int R() => 3;
}
```

The user applies the fix on `Q` first, then `R`, then `P`.

Before (`main`), the fix on `Q`:
```csharp
class C
{
    int P()
        => 1; int Q()
              {
                  return 2;
              } int R() => 3;
}
```

Before (`main`), after the fixes on `R` and then `P` — no diagnostic is left:
```csharp
class C
{
    int P()
    {
        return 1;
    }
    int Q()
              {
                  return 2;
              } int R()
                {
                    return 3;
                }
}
```

Applied top to bottom (P, Q, R), and with Fix All, `main` gives instead:
```csharp
class C
{
    int P()
    {
        return 1;
    }
    int Q()
    {
        return 2;
    }
    int R()
    {
        return 3;
    }
}
```

After, A: as *Before*; the result depends on the order the fixes are applied in.

After, B (recommended): the fix on `Q` already gives `Q` its own lines, in the column of the line where the member in front of it starts, and puts `R` on the next line:
```csharp
class C
{
    int P()
        => 1;
    int Q()
    {
        return 2;
    }
    int R() => 3;
}
```
The fixes on `R` and `P` then give the top-to-bottom result above, in any order.

After, C: as *Before*, and a new rule reports `R` because it shares its line with `Q`; its fix gives `R` its own line. (No rule reports two members on one line today; this is a new rule.)

After, D: no fix offered on `Q` and `R` while `P` is unfixed; once `P` is fixed, the fix on `Q` is offered, then the one on `R`. Fix All on the input fixes only `P` in one step.

Both sides of B's boundary — B decides by where the chain of members on that line starts:

- The chain starts on a line that begins with a member (the input above, and also a sibling's closing brace):
  ```csharp
  class C
  {
      void P()
      {
      } int Q() => 2;
  }
  ```
  Before (`main`) and A:
  ```csharp
  class C
  {
      void P()
      {
      } int Q()
        {
            return 2;
        }
  }
  ```
  B:
  ```csharp
  class C
  {
      void P()
      {
      }
      int Q()
      {
          return 2;
      }
  }
  ```
- The chain starts on the header of a type written on one line — unchanged under every option:
  ```csharp
  class C { int P()
          => 1; int Q()
          => 2; }
  ```
  ```csharp
  class C { int P()
            {
                return 1;
            } int Q()
              {
                  return 2;
              } }
  ```

Why B: it is the only option under which every order of the single fixes gives what Fix All gives, without a new rule and without taking fixes away; the member in front of the chain already gives the column to use.

Inputs the question needs, for the lead: the readings in the issue are its own proposals (`agent-filed`). Its wording of B — "decide the condition in the document without the other pending fixes' text" — cannot be decided by a single fix, which does not know which other fixes are pending; on the original document `Q`'s line does not begin with a member either. The B shown above is the decidable form: a line that begins with part of a member in front of the changed member in the same list (its continuation, body, closing brace, or the last line of its multi-line literal) is traced back to the line where that member starts, and the condition and the column are taken from there. That makes B a principle, not one case: it also separates the closing-brace example, which involves no fix order at all, and it changes the RH5412 to RH5418 guard of SHARED-EMPTY-011, which reads the same condition. Option C is the issue's own and is shown as written; it is escalation 5 if chosen. Option D is added by me as the remaining way to make the order irrelevant; it contradicts the purpose of SHARED-FIX-002 for this input.

## Internal choices

- If the answer is A: SHARED-FIX-002's `Why:` claims that equal results make "the outcome independent of the order in which the diagnostics are fixed", which is false for this input; I would reword it to document order and add a clarification to SHARED-FIX-007 that the condition is read on the document the fix is applied to. Alternative: leave the Why as it stands.
- If the answer is B: one change doc (`sdd/changes/2026-12/chained-members-fix-order.md`), the condition of SHARED-FIX-007 rewritten by cause (the line's first token belongs to a member in front of the changed member in the same list; the line where that member starts decides), its *As explanation only* list updated, SHARED-EMPTY-011 checked for the same condition, and every spec example that shows a member behind a sibling's tail updated. Alternative: a new requirement beside the condition; rejected because it would state the same decision twice.

## Follow-up candidates

- Observed while checking the order Q, R, P on `main`: when the fix on `P` separates `Q` from `P`'s `;`, it moves only `Q`'s first line to column 4 and leaves `Q`'s body in its old columns (block *Before, after the fixes on R and then P*). Under B this state no longer arises from these fixes; under A it stays. It is within this issue's case, so it is decided by question 1, not filed.
