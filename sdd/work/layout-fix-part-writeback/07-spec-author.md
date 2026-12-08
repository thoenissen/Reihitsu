Role: spec author
Commit: e1d6dfd0
Verdict: spec written

This round writes the batch-4 answer into the specs, as `00-lead.md` (*Maintainer answers*, batch 4) records it. Batch 3 still holds: `int _x⏎= 1+2;` becomes `int _x = 1+2;`, because the join moves no token that a later line is aligned with. The question's "Why" wording ("a part whose line breaks are joined is laid out as on `main`") is not adopted as the rule. The prompt carried no intended fix or hoped-for verdict beyond the requested edits.

While checking the general case, I found a case the answers give no single output for. It is below under *Output questions*. The spec states only the answered case, and says explicitly that it does not decide the open one.

## Changed requirements

- FMT-PIPE-035 — The layout-only mode lays out a target around parts that keep their code — **changed**.
  - New bullet, *A line aligned with a token a join moves*. A *joined token* is a token behind a joined line break that moves by a different number of columns than the part's first token. A later line meets the bullet when both hold:
    - the indentation phase aligns the line with a joined token (FMT-INDENT-012 argument under the first argument, FMT-INDENT-029 chain link under its anchor);
    - the line is written in that token's column.
  - Such a line takes the token's column after the join (FMT-INDENT-030), not the part's shift. Its code stays as written.
  - Every other line that the phase lays out from a joined token, directly or through other lines, is left undecided, and the bullet says so (the open question below).
  - *The later lines of a part*: lines that the new bullet places or leaves undecided are excepted from the shift rule.
  - *A part that cannot keep its lines* (Q1 M): a line aligned with a joined token does not count toward the measure.
  - `Why:` gains one sentence on the joined token.
  - New example: the batch-4 input in the layout-only mode.
  - `Uses` gains FMT-INDENT-029.
- SHARED-FIX-013 — **clarified**. "Moves as one piece with its first token" now names the exception and points to FMT-PIPE-035.
- RH5101-003 — **changed**. The same exception is added to the normative sentence, and there is a new example, the batch-4 case with both diagnostics marked. `Uses` gains FMT-PIPE-035.
- Change doc `sdd/changes/2026-12/layout-fix-parts-keep-their-code.md` (stays `Accepted`):
  - the batch-4 answer is added under *Answers of the maintainer*, with why its "Why" wording is not the rule;
  - the *What* bullet on parts that span lines states the exception;
  - change 10 gets a last block with the batch-4 input and its output, which is the same before and after.

No rule page changed: the normal case of what RH5101 reports or how to fix it does not change.

## Examples for the tests

- RH5101-003: the new example. It is the existing RH5101 `GetFixAllScenario` with `private` and `internal` dropped. That test already expects this output (06, decision item 1), so no new test is needed.
- FMT-PIPE-035: the new layout-only example (the same input), once the mode has a test API.

## Examples checked

- The new example of FMT-PIPE-035 and RH5101-003. Input and output were written as fixtures in `/tmp/s07/ex`.
  - `scripts/compile-fixture.sh`: both compile.
  - `scripts/apply-fix.sh RH5101 --max-iterations 1`: one action. Under LF and CRLF, the diff equals the example output exactly. This is the same as `main`, because the code is unchanged.
  - `--diagnostics-only`: the input gives the two marked diagnostics, and the output gives `no-diagnostic`.
- Output-question inputs (`/tmp/s07/c`): all four compile. `main`'s outputs below were measured with `scripts/apply-fix.sh --max-iterations 1` (`/tmp/s07/p`, `/tmp/s07/q`, `/tmp/s07/r4`).
- The chain sentence in the bullet (`s⏎.Trim()⏎.ToUpper()`) was measured in `/tmp/s07/p/p3.cs`. `main` gives `Outer(s.Trim()⏎.ToUpper()` with `.ToUpper()` under `.Trim()`, which is what the bullet states.
- `scripts/test.sh --project architecture`: 282 passed, 0 failed.

## Output questions

**1 · RH5101 (and every rule whose part can hold a join: RH5102, RH5303–RH5305, RH5308, RH5403, RH5404, RH5417) · a later line that hangs from a token a join moved, at an offset, or that was not written in that token's column**

Batch 4 answered one case: the line written exactly in the column of the token the join moved (`"b"` under `"a"`) takes that token's column. Every other line the indentation phase lays out from such a token, or from a line placed that way, has no single output under the answers:

- 1A, the part's lines keep their relative columns, gives the part's shift;
- batch 4 suggests following the moved token.

Four inputs, each from its own fixture. In the first three, the part's first token moves +9 and `"a"` moves +11.

Input:
```csharp
        // (1) an operator line under a realigned argument
        return Outer(
            Inner(
                "a",
                "b"
                    +"x"),
            "c");
        // (2) the block of a lambda that starts a realigned line
        return Outer(
            Inner(
                "a",
                () =>
                {
                    return  1;
                }),
            () => 2);
        // (3) a line one column off the token it is aligned with
        return Outer(
            Inner(
                "a",
                 "b"),
            "c");
// (4) RH5404: an operator line under the joined value of a field
class C { string _x
        = "a"
            +"b"; }
```

Before (`main`, measured; the code inside the part is formatted):
```csharp
        return Outer(Inner("a",
                           "b"
                           + "x"),
                     "c");
        return Outer(Inner("a",
                           () =>
                           {
                               return 1;
                           }),
                     () => 2);
        return Outer(Inner("a",
                           "b"),
                     "c");
class C
{
    string _x = "a"
                + "b";
}
```

After, A (recommended): a line follows the token it hangs from and keeps its offset to it. Batch 4's line is the offset-0 instance.
```csharp
        return Outer(Inner("a",
                           "b"
                               +"x"),
                     "c");
        return Outer(Inner("a",
                           () =>
                           {
                               return  1;
                           }),
                     () => 2);
        return Outer(Inner("a",
                            "b"),
                     "c");
class C
{
    string _x = "a"
                  +"b";
}
```

After, B: only batch 4's exact case is realigned; every other line keeps the part's shift.
```csharp
        return Outer(Inner("a",
                           "b"
                             +"x"),
                     "c");
        return Outer(Inner("a",
                           () =>
                         {
                             return  1;
                         }),
                     () => 2);
        return Outer(Inner("a",
                          "b"),
                     "c");
class C
{
    string _x = "a"
      +"b";
}
```

After, C: every such line takes the indentation phase's column, as on `main`, and the code inside stays.
```csharp
        return Outer(Inner("a",
                           "b"
                           +"x"),
                     "c");
        return Outer(Inner("a",
                           () =>
                           {
                               return  1;
                           }),
                     () => 2);
        return Outer(Inner("a",
                           "b"),
                     "c");
class C
{
    string _x = "a"
                +"b";
}
```

Requirement IDs: FMT-PIPE-035 (the new bullet's undecided sentence and the exception in *The later lines of a part*), SHARED-FIX-013, and the parts sentence of each rule spec.

Why A:
- It is answer 1A applied to the piece a join cut off: the lines keep their relative columns, now relative to the token they hang from.
- Batch 4 is its offset-0 case, so the two answers give one rule.
- B puts a lambda's block two columns left of its own `()` (2), and an operator line far left of the value it continues (4).
- C sets lines the author laid out to the formatter's columns, which answer 1A rejected for later lines.

Whatever the answer, once it is given, the undecided sentence in FMT-PIPE-035's new bullet is replaced by the chosen rule, and the change doc gets the entry. No existing test depends on it: the RH5101 `GetFixAllScenario` is batch 4's exact case. So I see no need to block the implementer. The lead decides whether the implementer waits.

## Internal choices

- **Scope of the batch-4 rule.** The rule is stated by its cause: a token a join moves by a different number of columns than the part's first token, plus a line the indentation phase aligns with that token. The rule does not name RH5101 or argument lists. A chain link under its anchor (FMT-INDENT-029) falls under it too (`s⏎.Trim()⏎.ToUpper()` → `.ToUpper()` under `.Trim()`), as `main` does. I recorded that case as the answer's own class, not as an extension, because the lead's statement of the answer ("a later line of the part that was aligned to a token behind the joined break is aligned by the formatter") covers it. Alternative: limit the rule to argument alignment and add the chain to the output question.
- **"Written in that token's column" is part of the condition.** The answered input had `"b"` exactly under `"a"`. A line off by one column has three outputs (question 1, case 3), so I did not decide it.
- **The other rule specs' "moves as one piece with its first token" sentences** (RH5102, RH5303–RH5306, RH5308, RH5403, RH5404, RH5417) are left unchanged. Each defers to SHARED-FIX-013, which now names the exception, and RH5101 got the exception because its example is the answered case. Alternative: add the same clause to all eight. That is churn, and it can wait for the answer to question 1, which may reword the exception.

## Follow-up candidates

_None new._
