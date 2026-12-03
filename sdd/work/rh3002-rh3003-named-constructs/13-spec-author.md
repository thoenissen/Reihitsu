Role: spec author
Commit: 9a891d1
Verdict: spec written

This round writes decision 9 (`00-lead.md`) into RH3002-004 and records it in the change doc. The audit's finding #1 class is refused by its cause. The change doc keeps `Status: Accepted`. My prompt carried no intended fix or hoped-for verdict beyond the lead's recorded decision 9. No code or test was touched. `requirement-ids.txt`, `sdd/specs/README.md`, `RH3003.md`, and the rule pages are unchanged. The rule page stays because this narrows a report in a corner case.

## Changed requirements

- RH3002-004 — Parentheses the parser needs are not reported — changed:
  - The first paragraph now says how two argument pairs are decided. This covers the arguments of an argument list, a bracketed argument list, an attribute argument list, and the elements of a tuple. They are judged "as if every pair inside them were gone, reported or not", which is what the existing guard does. Attribute arguments are named explicitly, so the audit's P3 is a bug against this text.
  - A new second paragraph covers a pair that is the left or right operand of a `<`, or the left operand of a `>`, or whose `(` is the first token of such an operand. Such a pair is not reported when two things hold:
    - That `<` stands in front of that `>` in the same range.
    - The token directly behind the `>` is `(`, `[`, `&`, or `^`.
  - The range is the outermost expression that holds the operator. When that expression is an argument, an attribute argument, or a tuple element, the range widens to the whole list. Only binary `<` and `>` count. A pair nested inside a kept pair is still reported under RH3002-001. The pair is decided again on the code that the fixes leave.
  - A Why, two new examples, and the sentence "each with a pair of its own" were added to the existing argument sentence.
- RH3002-002 — clarified. "unless RH3002-012 applies" now reads "unless RH3002-004 or RH3002-012 applies".

How the paragraph keeps the maintainer's batch-3 answer: the token behind `>` decides. In `M(a < (b), c > (d))`, `(b)` stays in pass 1 because `(` follows the `>`. Pass 2 reports it, and the fixes still end in `M(a < b, c > d)`. In `var x = a < (b) > (c)` (GR test), the fixes still end in `a < b > c`. Nothing the maintainer answered changes.

Outcomes for the auditor's members, after the change:
- P1, P2, P4, P5, P6, P9, P11: no pair is reported.
- The receiver member `F(a < (s).Length, (s).Length > (d + 1))`: no pair is reported.
- The `^` member `H(u < (v), (w) > ^1)`: no pair is reported.
- P7 `F((a < b), (c) > (d + 1))`: no pair is reported. `(a < b)` stays under the argument rule, and `(c)` stays under the new paragraph.
- P8 `F(a < (b), (c > (d + 1)))`: no pair is reported. `(c > (d + 1))` stays as the closing argument, and `(b)` stays under the new paragraph.
- P10 `[A(G < (X), (B > (Y + 1)))]`: no pair is reported. This is the same as P8, in an attribute.
- P3 `[A((G < X), (B > (Y + 1)))]`: only `(G < X)` is reported. The fix gives `[A(G < X, (B > (Y + 1)))]`.

## Examples for the tests

RH3002-004. Use the two new examples:
- The not-reported block, which covers every failing member from the audit.
- The reported block and its fixed block, which cover the other side of each condition:
  - `d` behind the `>` instead of `(`.
  - A `>` in front of the `<`.
  - A `<` inside a nested argument list (`K(…)`).
  - Two statements.
  - Attribute arguments decided like invocation arguments.

Fix All tests are needed for P1 to P11, as the auditor asked: the not-reported members have no diagnostic, and the P3 attribute is a Fix All scenario with one diagnostic. The `(`, `[`, `&`, `^` qualifier needs a test for each side. The block covers `(` and `^`, and `d` as the other side. `[` and `&` need operator types of their own: a `>` that takes an array, and pointers in `unsafe` code.

## Examples checked

- RH3002-004, all six blocks: I extracted them from the spec file with the markup stripped. `scripts/compile-fixture.sh /tmp/sa13/spec` compiles all 6.
- RH3002-004, the new not-reported block:
  - `scripts/compile-fixture.sh` compiles it.
  - The same file with every operand and receiver pair removed (`/tmp/sa13/allremoved`) fails on each member line and on the attribute of `M` with CS0307, CS0118, or CS0246. So every member really joins.
  - `scripts/apply-fix.sh RH3002` on head 9a891d1 shows `not-converged` and removes pairs. This is the defect; the change is not built yet.
- RH3002-004, the new reported block:
  - `scripts/apply-fix.sh RH3002 /tmp/sa13/af` on the head gives `fixed`, and the final text equals the example's fixed block.
  - Both blocks compile.
  - On the head, the first pass also reports `(B > (Y + 1))` in the attribute. That is P3, the bug this change fixes. The end text is the same.
- The token claim in the Why: `scripts/compile-fixture.sh` on `F(a < b, c > X)`, run for 32 kinds of right operand (`/tmp/sa13/probe`, `/tmp/sa13/probe2`).
  - Only `(`, `[`, `&` (pointers, unsafe), and `^` (a user-defined `>` with `Index`) give CS0307, the generic reading.
  - Identifiers, literals, `-`, `+`, `!`, `~`, `++`, `--`, `*`, `new`, `this`, `typeof`, `default`, interpolated strings, raw strings, and the others do not.
  - `F(a < b, c > d)` and `var t = (a < b, c > d);` compile.
- Change doc, the new visible-output section: the input and the fixed text compile (`/tmp/sa13/cd`). The "Before" for the receiver line comes from a run on main.
  - I ran `scripts/apply-fix.sh RH3002` on a worktree of main 2cd52bd: one iteration removes the first `(s)`.
  - That each `(s)` is reported in the same pass is derived from the per-pair parse check: removing either alone keeps the reading. I did not observe it with a Fix All probe.
- `scripts/test.sh --project architecture`: 282 passed.

## Output questions

_None._

One thing for the lead to judge, not asked: the receiver pair that begins such an operand, `(s)` in `F(a < (s).Length, (s).Length > (d + 1))`, is reported on `main`. After this change it is not. The change doc lists this under *Visible output changes*. I see it as covered by decision 9 as a rare-class refusal, because `main`'s Fix All writes code there that does not compile. If the lead reads it as an output that is in question, it is the only one.

## Internal choices

- The refusal goes into RH3002-004 as a second paragraph, not into a new requirement. The alternative was a new requirement RH3002-013. Its reason is the generic reading that RH3002-004 already owns.
- A receiver pair that begins an operand is refused with the operand pairs. The alternative was operand pairs only, as decision 9 is worded. But `(s)` in `a < (s).Length, (s).Length > (d + 1)` joins the same way, `?.` receivers are new in this run, and leaving them out keeps the class open.
- The behind-`>` condition is `(`, `[`, `&`, `^`, all four verified. The alternative was `(` only, which leaves `[`, `&`, and `^` members failing.
- The range is the outermost expression, widened to the list for arguments and elements. The alternatives were "nearest list", which wrongly joins separate statements, and "any token in the list", which counts nested lists. Both refuse more, and the first also refuses ordinary code like `var p = a < (b); var q = (c) > (d + 1);`.
- I state the argument rule's existing semantics ("as if every pair inside them were gone"), so the outcomes of P7, P8, and P10 are fixed. This is what `CanOpenTypeArgumentList` and `IsTypeShaped` already do. The alternative was to make the implementer change the guard so that `(a < b)` gets reported in P7.

## Follow-up candidates

- A main defect of the same class that this paragraph does not reach (FC-044): receiver pairs that begin middle arguments between a `<` and a `>`, for example `F(a < b, (x).Length, (z).Length, c > (d + 1))` with `F(bool, int, int, bool)`.
  - Removing either pair alone keeps the reading, so both are reported.
  - Removing both writes `F(a < b, x.Length, z.Length, c > (d + 1))`. It fails with CS0246 and CS0118 (`/tmp/sa13/mid/m2.cs`), and that is what Fix All writes.
  - On `main`, the same happens with `c > (d)`, because the operand `(d)` was not reported there.
  - Refusing these pairs by the same cause would change `main`'s reported `(C)` in `M3((G < A), (C), (B > (7)))`, so it is its own change.
  - This is not an output question: it is a Fix All result that does not compile.
