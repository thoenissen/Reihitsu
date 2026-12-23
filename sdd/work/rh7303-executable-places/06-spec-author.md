Role: spec author
Commit: ef16e92
Verdict: change doc written

Decisions 13 and 14 are in RH7303-006, RH7310-005, and the change doc (*What*, change 19, *Alternatives considered*). The answers to batches 1 and 2 are in its `Decisions`; nothing in it or the specs calls one of them open. `Status: Accepted`. Nothing visible changed against `04-spec-author.md` beyond fixes withheld, or offered, as listed below.

## Changed requirements

- RH7303-006 — No fix where a comment of the region would stand with the code behind it — changed: read from the `#endregion`, up over lines that hold a `#region` or `#endregion`, and down over lines that hold an `#endregion` (decision 13); a comment over several lines counts (decision 14)
- RH7310-005 — No fix where a comment above the region would stand with the code below it — clarified: a comment over several lines counts, as on `main` (decision 14)

## Examples for the tests

RH7303-006 (the last four blocks) and RH7310-005 (the `/* The methods follow */` block).

Inputs to pin for decision 13, in a method body unless stated; each offered case with single fix and Fix All:

| Input, line by line | Expected |
|---|---|
| `// c`, `#region A`, `#region B`, `#endregion`, `#endregion`, code | four diagnostics, no fix for either region |
| the same with `}` in place of the code | both fixes; the comment stands above `}` |
| the same with a blank line in place of the code's line, code behind it | both fixes |
| `#region A`, code, `#region B`, code, `// c`, `#endregion`, `#endregion`, code | no fix for either region: the outer one is withheld only by the walk up |
| the same with `}` in place of the last code | both fixes: the inner one is offered only by the walk down |
| `// c`, `#region A`, `#endregion`, `#region B`, `#endregion`, code | no fix for either: regions behind each other, not nested |
| `// c`, `#region A`, `#region B`, `#endregion`, code, `#endregion` | no fix for `B`; fix for `A` |
| `#region A`, code, `// c`, `#endregion`, `#region B`, blank line, code, `#endregion` | no fix for `A` (a `#region` below is not walked over); fix for `B` |
| an expression body in a group: `#region Members`, `int F() =>`, `#region Value`, `1;`, `// c`, `#endregion`, `#endregion`, next member directly below | `Value` reported without a fix, although the second `#endregion` is not reported |

Inputs to pin for decision 14, with code directly below the `#endregion`:

| Input | RH7303, comment directly above the `#endregion` | RH7310, comment directly above the `#region` |
|---|---|---|
| `/* a`, `   b */` | no fix | no fix (as on `main`) |
| `/** a`, `    b */` | no fix | no fix (as on `main`) |
| the comment starts behind code and ends on the line above: `x; /* a`, `   b */` | fix offered, comment unchanged | fix offered (as on `main`) |

## Examples checked

Every block of RH7303-006 and RH7310-005, LF and CRLF, with `scripts/compile-fixture.sh` and `scripts/apply-fix.sh` on the code as it stands:

- All 15 blocks compile, and the reported diagnostics are the examples'.
- RH7303-006, `Setup` and `Inner` in front of `}`: the fix gives the example's output.
- RH7303-006, `Setup` and `Inner` in front of code, and the comment over two lines: `main` still offers the fix; the withheld fix is not built yet.
- RH7310-005: every block matches, the new one included (`no-fix-offered`). `x; /* a`, `b */` gives a fix.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.

## Output questions

_None._

## Internal choices

- **The walk down passes `#endregion` lines only; a `#region` below withholds the fix**, as before this amendment. Decision 13 names both kinds of line. With `// c`, `#endregion`, `#region B`, blank line, code, reading it for both would offer the fix and leave the comment as the heading of `B`. Every input decision 13 withholds is still withheld.
- **In front of `}` or a blank line behind several `#endregion` lines, every fix is offered.** Before, the inner one was withheld and the outer one offered, so Fix All and single fixes ended differently. `main` offers both.
- The rule pages stay as they are: a withheld fix in a corner case.

## Follow-up candidates

- **The RH7310 check misses a second comment on the line.** `/* a */ // b` directly above `#region`, code directly below `#endregion`: the fix is offered on `main` (run), although a comment starts the line, which RH7310-005 names as withheld. The cause is that `StartsLineDirectlyBelowComment` looks only at the last comment of the line. The run shares this check with RH7303, whose requirement reads the same, so I recommend that the implementer corrects it there (walk back over every comment of the line) instead of filing it. No open question: the spec decides it.

The prompt carried no intended fix and no hoped-for verdict.
