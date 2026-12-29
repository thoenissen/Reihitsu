Role: spec author
Commit: c3f8c0c
Verdict: shape question

No spec, change doc, or rule page is written yet. The answer to the question below decides which predecessor RH5103-001 names (the preceding statement of the same list, or also the last one of the previous switch section). It also decides the examples of RH5103-001 and RH5103-003, and whether RH5103-004 covers a label in the gap.

## Changed requirements

_None yet._ To follow on the answer, all from the decision the issue records: RH5103-001 (predecessor's last line, top-level statements), RH5103-003 and SHARED-STMT-007 (top-level statements), FMT-BREAK-006 (names top-level statements), one change doc, and the rule page.

## Examples for the tests

_None yet._

## Examples checked

- The question's input: `scripts/apply-fix.sh RH5103 <dir>`, LF and CRLF. `break;` behind `case 6: M();` is the only diagnostic and is fixed as shown under *Before*; the statements behind `case 5:` and `case 10:` are not reported. `scripts/compile-fixture.sh`: compiles.
- Option C's output: written by hand, since that fix does not exist; the columns follow SHARED-STMT-007. It compiles, and today's rule reports nothing on it.
- Issue premise, `scripts/apply-fix.sh --diagnostics-only RH5103 <dir>`: no diagnostic behind a call, an `if` block, or an embedded statement that ends on a later line than it starts, nor for any top-level statement. `scripts/format.sh` splits all of them.
- For later roles: `scripts/compile-fixture.sh` reports CS8805 for every file with top-level statements, because it compiles a library.

## Output questions

**1 · RH5103 · Code must not contain multiple statements on one line — a statement behind the last statement of the previous switch section**

Input:
```csharp
class C
{
    void N(int x)
    {
        switch (x)
        {
            case 4: break; case 5: M();
                break;
            case 6: M(); break;
            case 7:
                break; case 8:
                M();
                break;
            case 9:
                {
                    M();

                    break;
                } case 10: M();
                break;
        }
    }

    void M()
    {
    }
}
```

Before (`main`): only the `break;` of `case 6` is reported, and the fix moves it to its own line. `M();` behind `case 5:` and behind `case 10:` is not reported.

After, A (recommended): unchanged. A statement is compared only with the statements of its own section.
```csharp
            case 4: break; case 5: M();
                break;
            case 6: M(); {|RH5103:break;|}
            case 7:
                break; case 8:
                M();
                break;
            case 9:
                {
                    M();

                    break;
                } case 10: M();
                break;
```

After, B: the first statement of a section is also reported when it starts on the line on which the previous section's last statement ends. No fix is offered for the two new diagnostics; the `break;` of `case 6` is fixed as today. `M();` of `case 8` starts a line of its own and is not reported.
```csharp
            case 4: break; case 5: {|RH5103:M();|}
                break;
            case 6: M(); {|RH5103:break;|}
            case 7:
                break; case 8:
                M();
                break;
            case 9:
                {
                    M();

                    break;
                } case 10: {|RH5103:M();|}
                break;
```

After, C: the same diagnostics as B, and the fix moves the statement behind its label. All three fixes applied:
```csharp
            case 4: break; case 5:
                M();
                break;
            case 6: M();
                break;
            case 7:
                break; case 8:
                M();
                break;
            case 9:
                {
                    M();

                    break;
                } case 10:
                    M();
                break;
```

Why A: what is out of place is the label `case 5:`, not the statement, which stands directly behind its own label, as the rule allows in `case 6: M();`; moving only the statement would leave `break; case 5:` on one line.

For the lead, not part of the question: the requirement IDs are RH5103-001, RH5103-003, and RH5103-004. The issue's decision (Q1, Q3) names "its predecessor" and does not say whether a statement of another section is one. The issue comment that proposes B or C carries the agent footer, so it settles nothing. RH5103-003's example shows `case 4: break; case 5: M();` without a diagnostic on `M();`, but RH5103-001 is itself being changed.

## Internal choices

- The question goes out before the full draft, because it decides whether the requirement covers a sibling construct. Alternative: draft on A and rewrite if the answer differs.

## Follow-up candidates

_None._
