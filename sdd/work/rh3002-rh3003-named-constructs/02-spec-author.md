Role: spec author
Commit: 06edcf8
Verdict: change doc written

The full draft follows the maintainer's batch 1 answers (1A, 2A, 3A, 4A) from `00-lead.md`. Change doc: `sdd/changes/2026-12/rh3002-rh3003-named-constructs.md`, `Status: Draft`. No requirement ID is added or retired, so `requirement-ids.txt` and `sdd/specs/README.md` are unchanged.

Writing the answers into the spec showed three siblings that batch 1 did not decide; each changes visible output, so they are output questions below. The draft is written on the recommended answer to each, and the change doc marks the affected lines as pending. They do not block the skeptic; they must be answered before the test implementer starts.

The rule pages `documentation/rules/RH3002.md` and `RH3003.md` are left unchanged on purpose (role file, job step 4): RH3002's page says the rule removes "parentheses that do not change meaning", and RH3003's says to replace `""` "where a compile-time constant is not required"; both already cover the new cases, so nothing a user reads about what is reported or how to fix it changes. The issue's "rule pages are updated" is an `agent-filed` goal; this is the evidence for dropping it. The change doc records it under *Decisions*.

## Changed requirements

- RH3002-001 — Parentheses around a whole expression are reported — changed: adds the attribute argument; the condition of `if`, `while`, `do`, `for`; the expression of `switch` statement, `lock`, `yield return`; the `foreach` collection; the lambda expression body; the switch-expression arm; the `when` condition of a switch-expression arm, a `case` label, and a `catch` clause. A new MUST NOT sentence and a negative example state that the expression of an interpolation, a conditional branch, and an initializer element stay unreported (answer 1A).
- RH3002-002 — retitled "Parentheses around a receiver or an operand are reported only around a primary expression" — changed: adds the operand positions (either operand of a binary operator, left operand of `is`/`as`, operand of prefix `! - + ~ ++ --`), the conditional-access receiver, and the contents `typeof`, `default`, `sizeof`, `checked`, `unchecked`, interpolated string, anonymous object creation; the MUST NOT list gains conditional access, postfix `!`/`++`/`--`, array creation; a negative example for `(int)(a)` (a cast operand is no such position); a coverage sentence leaves the other operator positions unspecified.
- RH3002-006 — Of nested pairs, one stays — changed: both bullets name "a receiver or an operand of RH3002-002"; the example gains `a * (((int)o))` and `a * ((a + b))`.
- RH3003-001 — An empty string literal is reported — changed: the "does not stand inside a `case` label" exclusion is gone; the example gains `case var x when x == ""`.
- RH3003-002 — A literal where a constant is required is not reported — changed: states that a `case` label's `when` clause is not an exempt position, except where the literal is in an exempt position itself (constant pattern); example gains `case "y" when s is "":`.

## Examples for the tests

RH3002-001 (second example block with its fix result, and the negative block), RH3002-002 (the further-contents block, the operands block, both with fix results, and the two negative blocks), RH3002-006 (the two new lines), RH3003-001 (the `case var x when x == ""` line), RH3003-002 (the `case "y" when s is ""` line).

Test implementer: `apply-fix.sh` caps at 10 iterations by default; the first RH3002-001 example needs 12 (`--max-iterations 40` converges), which is why it shows `not-converged` on `main` with the default cap. Not a defect.

## Examples checked

All fixtures under `/tmp/rhd`, extracted from the spec and change-doc blocks with the markup stripped.

- RH3002 spec, all 23 blocks: `scripts/compile-fixture.sh /tmp/rhd/rh3002`: 23 compiled. `scripts/apply-fix.sh RH3002 /tmp/rhd/rh3002`, LF and CRLF:
  - RH3002-001 first block (unchanged): reported and fixed as the requirement shows (12 iterations with `--max-iterations 40`).
  - RH3002-001 second block and the negative block, RH3002-002 further-contents and operands blocks, every result block: `no-diagnostic` on `main` — the new positions are not built yet; the result blocks compile.
  - RH3002-002 first block (unchanged): fixed as shown. RH3002-002 negative blocks: `no-diagnostic`, as they must stay.
  - RH3002-006: today the outer pair of `a * (((int)o))` is not reported (new), and the inner pair of `a * ((a + b))` is reported and fixed to `a * (a + b)` (unchanged; matches). The rest of the block matches.
  - RH3002-003, -004, -005, -008, -009, -010: unchanged, match.
- RH3003 spec, all 4 blocks: compiled. `apply-fix.sh RH3003`: RH3003-001 fixes every literal shown except `when x == ""`, which is not reported on `main` (the change). RH3003-002: `no-diagnostic`, matches. RH3003-004: matches.
- Change doc, all 15 blocks: `scripts/compile-fixture.sh /tmp/rhd/cd`: 15 compiled. Every "Input" block: `no-diagnostic` under RH3002 and RH3003 on `main`, matching each "Before: not reported".
- Output-question inputs below: `compile-fixture.sh /tmp/rhd/oq`: 3 compiled; `apply-fix.sh RH3002`: `no-diagnostic` for all three.
- RH3001 on `return !(c);`: fixed to `return (c) == false;` — the basis for the RH3001/RH3002 convergence note in the change doc.
- `scripts/test.sh --project architecture`: 282 passed.

## Output questions

**1 · RH3002 · Statement must not use unnecessary parentheses — an operand around `typeof(…)` and the other forms added for receivers**

Batch 1 added `typeof(…)`, `default(…)`, `sizeof(…)`, `checked(…)`, `unchecked(…)`, an interpolated string, and an anonymous object creation to what a receiver's pair is reported around, and made operands reported around "the forms already accepted". Whether an operand's pair is also reported around the added forms was not asked.

Input:
```csharp
using System;

class C
{
    void M(int a, Type t)
    {
        var x1 = a * (sizeof(int));
        var x2 = "a" + ($"b{a}");
        var x3 = (typeof(int)) == t;
        var x4 = !(checked(a + 1) > 0);
    }
}
```

Before (`main`): not reported.

After, A (recommended). Operands and receivers are reported around the same forms; the operand of `await`, which today shares the receivers' list, keeps sharing it, so `await (default(ValueTask))` is reported too:
```csharp
using System;

class C
{
    void M(int a, Type t)
    {
        var x1 = a * {|RH3002:(sizeof(int))|};
        var x2 = "a" + {|RH3002:($"b{a}")|};
        var x3 = {|RH3002:(typeof(int))|} == t;
        var x4 = !(checked(a + 1) > 0);
    }
}
```

After, B. Operands and the operand of `await` keep the batch-1 list only; `x1` to `x4` stay unreported.

Why A: each added form is closed by its own parentheses or quotes, so it binds as tightly next to an operator as next to a `.`, and two lists for one reason would read as a gap.

**2 · RH3002 · Statement must not use unnecessary parentheses — the left operand of `as` and `is`**

Input:
```csharp
class C
{
    void M(object o)
    {
        var x1 = (o) as string;
        var x2 = (o) is string;
        var x3 = (o) is null;
        var x4 = (o) is string t;
    }
}
```

Before (`main`): not reported.

After, A (recommended). The left operand of `as` and `is` is reported like any other operand, whatever follows `is`:
```csharp
class C
{
    void M(object o)
    {
        var x1 = {|RH3002:(o)|} as string;
        var x2 = {|RH3002:(o)|} is string;
        var x3 = {|RH3002:(o)|} is null;
        var x4 = {|RH3002:(o)|} is string t;
    }
}
```

After, B. Not reported; `x1` to `x4` keep their parentheses.

Why A: to a reader, `as` and `is` are operators like `==`, and `(o) is null` groups nothing.

**3 · RH3002 · Statement must not use unnecessary parentheses — the receiver of `?.` and `?[]`**

Batch 1's answer showed `(default(T))?.ToString()` reported. Today no receiver of `?.` or `?[]` is reported, whatever it holds, so that line also decides the siblings below.

Input:
```csharp
class C
{
    void M<T>(string s, int[] xs)
    {
        var r1 = (s)?.Length;
        var r2 = (xs)?[0];
        var r3 = (default(T))?.ToString();
        var r4 = (s?.Length)?.ToString();
    }
}
```

Before (`main`): not reported.

After, A (recommended). The receiver of `?.` and `?[]` is reported around the same forms as the receiver of `.` and `[]`; `r4` stays, because its content is itself a `?.` access:
```csharp
class C
{
    void M<T>(string s, int[] xs)
    {
        var r1 = {|RH3002:(s)|}?.Length;
        var r2 = {|RH3002:(xs)|}?[0];
        var r3 = {|RH3002:(default(T))|}?.ToString();
        var r4 = (s?.Length)?.ToString();
    }
}
```

After, B. No receiver of `?.` or `?[]` is reported; `r1` to `r4` stay, `r3` included (which departs from the line batch 1 showed).

Why A: `(s)?.Length` is the same redundant pair as `(s).Length`, which is already reported.

## Internal choices

- The operand positions are written into RH3002-002 (retitled) rather than a new requirement: same content check, same reason; one list keeps receivers and operands from drifting. Alternative: a new RH3002-011 restating the list.
- The rule pages are left unchanged (reason above). Alternative: add examples of the new positions to the RH3002 page.
- RH3003 written as a principle: only the `case` label's value or pattern is exempt; a constant pattern inside the `when` clause stays exempt as every constant pattern does.
- RH3006's non-goal "RH3002 never reports them in a binary operand" stays true — a pair around mixed `&&`/`||` holds a binary expression, which RH3002-002 never reports — so RH3006 is unchanged.

## Follow-up candidates

- RH3002 — other operator positions, which RH3002-002's coverage sentence leaves unspecified and `main` does not report: the operand of a prefix `&`, `*`, or `^` (`^(a)`), an operand of a range (`(a)..(b)`), the expression in front of `switch` (`(a) switch { … }`), and in front of `with` (`(r) with { }`). Same form as question 2 of batch 1, recommendation: report around the same primary forms. Outside the issue's instances; not asked in this run.
