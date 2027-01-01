Role: spec author
Commit: adf7d8e
Verdict: spec written

Repair round 1, worklist item 1. The prompt carried no intended fix beyond the lead's recorded decisions 7 and 10.

## Changed requirements

- RH5309-002 — A combinator that starts a line outside its column is reported — changed: a combinator behind the end of a comment that starts on the line the left pattern ends on is judged as one on that line, by RH5309-001 to RH5309-004 (SHARED-COMMENT-012; decision 10)
- RH5309-004 — A combinator in the middle of a line is reported in a wrapped chain — clarified: either cause wraps the whole chain, so a combinator further along it is reported too (decision 7); a line break inside a comment in front of a combinator wraps no chain (SHARED-COMMENT-012)
- `Uses` lists SHARED-COMMENT-012. No ID added.
- Change doc: decision 7 is recorded under *Decisions*, *A combinator in the middle of a line is reported in a wrapped chain*, with a before/after pair under `Visible output changes`.

## Examples for the tests

Decision 10, new examples:

| Requirement | Side | Input |
|---|---|---|
| RH5309-002, SHARED-COMMENT-012 | not reported, **red today** | `b`: `x is 1 /* one⏎two */ or 2` |
| RH5309-002, SHARED-COMMENT-012 | reported | `a`: the comment starts on a line of its own below `1` |
| RH5309-001, SHARED-COMMENT-012 | reported | `c` of the same block: `x is 1 /* one⏎two */ or⏎2` |
| RH5309-004, SHARED-COMMENT-012 | reported | `a`: `x is 1 /* one⏎two */ or 2⏎or 3` |
| RH5309-004, SHARED-COMMENT-012 | not reported, **red today** | `b`: `x is 1 /* one⏎two */ or 2 or 3` |

No fix is offered for any reported one.

Decision 7, new examples of RH5309-004: both `or` of the property pattern over several lines followed by `or null or Q` are reported; the same chain on one line, and in a tuple, is not. The change doc has the fixed output.

## Examples checked

Run with `scripts/apply-fix.sh RH5309`, also with `--diagnostics-only`, LF and CRLF, and `scripts/compile-fixture.sh`; all compile.

- RH5309-002, comment example: `a` and `c` reported, no fix offered: matches. `b` is reported today: the defect of decision 10.
- RH5309-004, comment example: `a` reported, no fix offered: matches. The first `or` of `b` is reported today: the same defect.
- RH5309-004, decision 7: both reported; one application gives the change doc's output, which has no diagnostic. The one-line chain and the tuple: no diagnostic.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.

## Output questions

**1. A comment that spans several lines behind the combinator.** Found while writing decision 10; it does not block the tests or the code for decision 10.

```csharp
class C
{
    void M(int x, int y)
    {
        var a = x is 1 or /* one
                             two */ 2;
        var b = x is 1
                  or /* one
                        two */ 2;
    }
}
```

Today both `or` are reported, without a fix (run as above). Two rows named "Block comment that spans lines" in the withheld-fix tests pin it: `TriviaBehindACombinatorAtTheEndOfItsLineWithholdsTheFix` and `TriviaBehindALoneCombinatorWithholdsTheFix`.

Why it looks wrong: SHARED-COMMENT-012 lets a token behind such a comment stand on the line the comment starts on, so `2` would be on the line of its `or`. RH5309-001 and RH5309-003 say that a comment between the two does not matter, and answer 5 of batch 1 reports a combinator with a comment behind it, but its example is `// one` with `2` on a line of its own. The answers conflict here.

- A (recommended): neither `or` is reported. It is the reading decision 10 takes for the comment in front of the combinator, and RH5305 and RH5306 read a comma behind such a comment the same way. RH5309-001 and RH5309-003 then get a reference to SHARED-COMMENT-012, and the two test rows change.
- B: both stay reported. RH5309-001 and RH5309-003 then name the comment that spans several lines as an exception to SHARED-COMMENT-012.

The spec's text on this case is unchanged, so it still gives B.

## Internal choices

- The rule for the comment in front of the combinator stands once, in RH5309-002, which decides what starts a line; RH5309-004 states only its effect on "wrapped". Alternative: repeat it in all four requirements.
- Decision 10 is not in the change doc: an unchanged requirement decides it. Alternative: a line under *Decisions*.
- The rule page is unchanged: both are corner cases.

## Follow-up candidates

_None._
