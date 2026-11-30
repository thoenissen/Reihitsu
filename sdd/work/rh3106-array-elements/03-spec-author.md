Role: spec author
Commit: 78657ab
Verdict: spec written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The maintainer's answers (1A, 2A, 3A) were taken from `00-lead.md`, *Maintainer answers*.

## Changed requirements

- RH3106-003 — An anonymous method that takes its natural type is not reported — changed (amended on the maintainer's answers and `02-skeptic.md`; no output beyond the answers):
  - The array item now names the argument of a generic method or of overloaded methods, and an element of an array creation that names its element type (p22), as positions where the array creation still decides (answer 3).
  - The returned-anonymous-method item covers a lambda or anonymous method that is itself such an array element (p10, p28), with an example.
  - The sentence on arrays that name their element type now states both sides: `new Action[] { delegate () { } }` is reported, an inner `new[]` inside `new Action[][] { … }` is not.
  - "a method group" is now "a method group that has a natural type, such as the name of a method that is not overloaded". The text also lists what gives the array no delegate type: `null`, `default`, an overloaded method group, `System.Delegate`, and a type that is not a delegate type.
  - New sentence on the RH3106-002 boundary: an overload or a type argument that the array creation decides, as the argument, does not choose among candidates for its element.
  - Examples:
    - a new not-reported block covers the further positions p03–p08, p11–p16, p27, p23, and p24;
    - the "not reported either" block gains `default`, `System.Delegate`, an overloaded method group, p22, p10, and p28;
    - the reported pair gains q02 (`new[] { () => delegate () { }, () => someAction }`);
    - the two-anonymous-methods pair gains q04 (`Action[] a = …`).
- Change doc `sdd/changes/2026-11/rh3106-array-elements.md`:
  - `Status: Accepted`.
  - `What` covers returned functions and generic or overloaded arguments.
  - New visible output changes:
    - 3: p10, p28 (both lists), and p22;
    - 4: the further positions;
    - 5: the generic and overloaded arguments;
    - 6: q04, where the second list stays reported today and is not reported after.
  - The *Unchanged* claim is corrected: the `var u` output is today's under `var` only, and entry 6 is new. That section also gains q02 and the further non-giving siblings.
  - `Decisions` records the maintainer's answers 1A, 2A, and 3A, the method-group and `default` wording, the RH3106-002/003 boundary, and the returned-function reasoning.
- No new requirement ID, no ledger, `Uses`, or code-owner change. The rule page `documentation/rules/RH3106.md` is left alone (a corner-case narrowing; the page shows no arrays).

## Examples for the tests

RH3106-003 in `sdd/specs/analyzer/RH3106.md`, the array blocks:
- the uses block (`Run(Action)`, …);
- the new positions block (field, property, `return`, `yield return`, lambda body, cast, conditional, tuple, collection initializer, spread, switch arm, `??`, `params`, `Id<T>`, the overloaded `Run`);
- the "either" block (`null`, `default`, `Delegate`, overloaded `O`, parentheses, nested, `new Action[][]`, returned by a lambda or anonymous-method element, `new[,]`);
- the reported pair (lambda, method group, delegate-typed sibling, q02);
- the two-anonymous-methods pair (`var u`, `Action[] a`).

The issue's four examples are among these (FC-034): `var u` (two-anonymous-methods pair), `new[] { delegate () { } }[0]();`, `Action[] arr = …`, and `IEnumerable<Action> e = …` (uses block).

## Examples checked

- RH3106-003: extracted all 13 blocks, markup stripped.
  - `scripts/compile-fixture.sh`: 13 compiled, 0 with errors.
  - `scripts/apply-fix.sh RH3106` at 78657ab:
    - b00–b03 and b10: `no-diagnostic`.
    - b04 and b05: `fixed`, as before.
    - Reported pair (b09): `fixed (4 iterations)`. The result equals b10, including q02 → `() => delegate { }`.
    - Two-anonymous-methods block (b11): `no-fix-offered`. The result equals b12: `var u` is fixed, `Action[] a` is fixed once and its second list stays reported today, which is entry 6 of the change.
    - Not-reported blocks b06–b08: `no-fix-offered` today. That is the change, not built yet.
- Per cell, one file each, at 78657ab:
  - `no-fix-offered`: p03–p08, p10–p16, p22–p24, p27, p28, q04.
  - `no-diagnostic`: p18 (`default`), p20 (`Delegate`), p21 (overloaded `O`). These are unchanged.
  - p28: both lists reported, confirmed with two variants that each leave only one empty list.
- Change doc: its 8 full blocks compile. The inputs of entries 1–6 give `no-fix-offered` today. The *Unchanged* block is `fixed`, and its result matches the shown output.
- `scripts/test.sh --project architecture`: 281 passed.

## Output questions

_None._ Each visible change added here is covered by answers 1A, 2A, and 3A.

## Internal choices

- Method-group wording is "a method group that has a natural type, such as the name of a method that is not overloaded" (skeptic's recommendation). The alternative was "a method group with one candidate method"; I rejected it because overloads with identical signatures across generic arity complicate it.
- The RH3106-002/003 boundary is stated as one sentence in RH3106-003 rather than as a change to RH3106-002, whose text is unchanged.
- The new positions get their own example block, instead of more lines in the uses block, because they need member declarations.
- Entry 6 of the change doc shows the state after the first fix as its before and after, because the code-fix result is the same and only the remaining diagnostic differs.

## Follow-up candidates

_None._
