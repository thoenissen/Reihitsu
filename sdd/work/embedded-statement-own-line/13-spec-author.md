Role: spec author
Commit: c11e755c
Verdict: change doc written

Repair round 2, items 1 and 3 of the worklist. No code, test, or resource text changed. The prompt carried no intended fix, cause, or hoped-for verdict.

## Changed requirements

- RH5120-009 — A statement keeps its code only where its later lines are written from it — added
- RH5120-004, RH5120-005 — point to RH5120-009 for the condition; RH5120-005 no longer says that FMT-PIPE-035 alone decides — changed
- FMT-PIPE-045 — the target's embedded statement also loses its code where RH5120-009 says so — changed; FMT-PIPE-035 (*A part that cannot keep its lines*) — points there — clarified. Both are unchanged for every other part and every other fix.
- Change doc — item 3 of `Visible output changes` has the new inputs on both sides; `Decisions` holds the answer and its reason; one alternative added.
- `sdd/formatter-architecture.md`, row `LineBreakPhase` — now `SyntaxNodeUtilities.GetEmbeddedStatement`; `LineBreakContainedBlockRewriter.EnsureEmbeddedStatementStartsLine` (finding 3). `rg` shows both members on these types.

No number beyond the assigned ones is needed: RH5120-009 is under the run's rule ID. The rule page stays: what is reported, and how to fix it, is unchanged.

## The condition

With the columns as written before the fix, and counting only later lines that move by the same number of columns as the statement's first token, the statement does not keep its code when

1. a later line starts left of the statement's first token, or
2. the leftmost later line starts exactly 4 or 8 columns right of the owner's first token, or of the first token or comment on the owner's line, and is not 0, 4, 8, … columns right of the statement's first token.

Otherwise it keeps its code, apart from the two cases of FMT-PIPE-035 that hold for every part.

## The class table of finding 1

"Laid out" is the result of option B. Every row was run.

| Member | Today | RH5120-009 | Decided by |
|---|---|---|---|
| `do` + `if`, `if`/`else`, `foreach`, `switch`, `try` with braces in the owner's column | one column off | laid out (1) | shown in batch 5 |
| `do` + lambda block in the owner's column | one column off | laid out (1) | reason of batch 5: a `while` with this body is laid out |
| `do` + wrapped argument, or unbraced `if` body, one level deeper | one column off | laid out (2) | shown; the `if` body by the reason |
| `do` + braces one level deeper | one column off | laid out (2) | shown |
| `do  if (b)`, two spaces, braces in the owner's column | braces left of the `if` | laid out (1) | reason: as with one space |
| `do  if (b)`, two spaces, braces one level deeper, which is the column of the `if` | keeps its code | keeps its code | shown: aligned with its own first token |
| `c++; do if (b)`, braces where the line starts | one column right of the line start | laid out (1) | reason |
| `c++; c++; while (a) if (b)`, braces under the `while` | braces left of the `while` | laid out (1) | reason |
| `do` + later lines written from its own first token | keeps its code | keeps its code | shown |
| `while (a)` and the other owners, lines in the owner's column | laid out | laid out | unchanged |

Members the table does not hold, or states wrongly:

| Member | Today | RH5120-009 | Decided by |
|---|---|---|---|
| `for(;;)`, `lock(d)`: body one level deeper than the owner. The table says `for(;;)` holds with every body; it does not | braces in the owner's column, left of the `if` | laid out (1) | reason: a `while (a)` with this body is laid out |
| `while (a)`, `using(d)`, `for (;;)`: body two levels deeper | lands left of the body | laid out (1) | reason: under `while (a && b)` the same body is laid out today |
| `do` + body two levels deeper | one column off | laid out (2) | reason, as above |
| `for(;;)`, `lock(d)`: body two levels deeper, which is the column of the body's first token | keeps its code | keeps its code | shown: aligned with its own first token |
| `L: do if (b)`: braces at the label, one or two levels right of it, under the `do`, or one level right of the `do` | one or more columns off | laid out | reason |
| Later lines in no such column, such as an argument under the first one | keeps its code | keeps its code | RH5120-004 |

## Examples for the tests

- RH5120-009, all six examples. They hold both sides of each boundary: a line one column left of the statement's first token and one in its column; one level right of the `do` and one column more or less; the leftmost line against a deeper one; the lines that count and those that do not.
- **An existing test asserts the other output.** `LaterLineInTheColumnOfTheOwnerDecidesWhetherTheBodyKeepsItsLines` in `RH5120EmbeddedStatementsMustStartOnTheirOwnLineLaidOutBodyTests` expects a `while (a)` body whose later line stands six columns right of the `while` to keep its code, with `c+1);` under the `while`. Under RH5120-009 it is laid out, like the second loop of the test. The value came from the general boundary of FMT-PIPE-035, and no maintainer question showed it.
- `EmbeddedStatementRuleOrderTests` holds no `do`; RH5120-009 gives one layout for `do if (b) { c--; } while (a);` in every order of RH5120, RH5403, and RH5204. Checked step by step: the branch's fixes give the states with braces under the `if` and one level right of the `do`, and the prototype gives the same result from both.

## Examples checked

Every example ran in a throwaway worktree with a prototype of the condition, now deleted; the code on the branch gives the *Today* column.

- RH5120-004, RH5120-005, RH5120-009: `scripts/compile-fixture.sh` on all inputs and outputs: all compile. `scripts/apply-fix.sh RH5120`, LF and CRLF: every result is the example's; the example of RH5120-004 without a fix offers none.
- The new examples of change doc item 3: the same, all match and compile. On the branch's code, the input of the first pair gives other output, and the second pair matches already.
- 280 fixtures, seven headers × ten bodies × four places of the later lines, and 51 single shapes, with labels, nested `do`, joins, raw and verbatim strings, and comments: each gives what the tables above state.
- With the prototype: analyzer tests of RH5120, RH5121, and the rule order, 136 passed, 2 failed, both runs of the test named above; formatter tests of the layout-only and in-document modes, 132 passed; analyzer tests of RH540x, RH5204, and RH5417, 2017 passed.
- `scripts/test.sh --project architecture`: 374 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, because RH5120-009 has no test yet.

## Output questions

_None._ The answer also changes output for owners other than `do`, which the question did not show. I read its reason, the same body gets the same layout under every statement the rule covers, as giving exactly one output there; the lead records this as an answered pattern or asks. The inputs, and the results under the two readings:

```csharp
for(;;) if (b)
    {
        c--;
    }
while (a) N(c,
        c);
```

```csharp
// RH5120-009
for(;;)
    if (b)
    {
        c--;
    }
while (a)
    N(c,
      c);
```

```csharp
// today
for(;;)
    if (b)
{
    c--;
}
while (a)
    N(c,
  c);
```

## Internal choices

- A column that fits both readings counts as written from the owner: `do Push(c+1,` with the next argument under `c`, which is two levels right of the `do`, is laid out. The columns are the same either way; only `c+1` becomes `c + 1`. Telling the two apart needs the layout of the statement, for a rare shape (`sdd/policy.md`, *Code-fix coverage*).
- At most two levels count. With three, the common `while (a) N(c,` with an argument under the first one would be laid out instead of keeping its code.
- The condition stands in RH5120-009 and the formatter specs point to it; the alternative was to state it in FMT-PIPE-045.
- The header, and the code from the `while` of a `do`, keep the condition of FMT-PIPE-035 alone: the answer is about the body, and the two conditions differ for that `while` only when the owner does not start its line, which RH5103 or RH5104 reports.

## Follow-up candidates

_None._
