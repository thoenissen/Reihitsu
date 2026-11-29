Role: spec author
Commit: 528f263
Verdict: spec written

Amendment for decision 6 of `00-lead.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict. Inputs: `00-lead.md`, `02-spec-author.md`, `03-skeptic.md` (#1290 and #1295 *Internal choices*, and the #1290 probe fixtures for today's output).

## Changed requirements

- SHARED-EQUAL-002 — A custom comparer argument replaces the equality members — changed (example only): adds `items.{|RH1002:Distinct|}((flag ? null : EqualityComparer<S>.Default)!);`, a `( … )!` line around a composite form.
- SHARED-EQUAL-003 — A nullable value type or a tuple lacks equality members when a type inside it does — changed (example only): the RH1001 example adds `HashSet<{|RH1001:(int, int, int, int, int, int, int, S)|}> l;`, whose `S` sits in `TRest`.
- SHARED-EQUAL-005 — `default` of a type parameter — clarified: a new paragraph leaves a type parameter constrained with `System.Enum` unspecified (it can be an enum, so it is not known to be a reference type, but no enum implements `IEqualityComparer<T>`, so such a method can never run).
- Change doc `sdd/changes/2026-11/struct-equality-comparer-judgement.md` (still `Status: Draft`): the section *a non-custom comparer argument in parentheses* now names the class in one sentence (parentheses, or `!` around parentheses, over a first-list form that is neither a `null` constant nor always `EqualityComparer<T>.Default`) and lists all eight members: `( … )` and `( … )!` over a conditional, a `switch`, a null-conditional access with a `null` receiver, and `null as …`, before not reported, after reported. Its *Unchanged* line now also names the parenthesized `null` constant and the parenthesized always-`Default` `??`, reported before and after. A `Holder` class joins the shared declarations. The `default(T)` decision records the `System.Enum` constraint as unspecified.

## Examples for the tests

SHARED-EQUAL-002 (the added `( … )!` line), SHARED-EQUAL-003 (the 8-element tuple), and the eight members in the change doc's parenthesized section (RH1002; the skeptic asks for each failing member on RH1002). No test pins the `System.Enum` case.

## Examples checked

- SHARED-EQUAL-002 example, SHARED-EQUAL-003 RH1001 example, SHARED-EQUAL-005 example with an added `where TE : System.Enum, IEqualityComparer<S>` probe line, and the change doc's parenthesized input with its declarations: markup stripped, `scripts/compile-fixture.sh <scratchpad>/amend` — 4 fixtures, all compile.
- `scripts/apply-fix.sh RH1002|RH1001` cannot run: no code fix provider declares either rule. Today's output for the new members comes from the skeptic's probes (`03-skeptic.md`, #1290: `p-rh1002-parens.cs` lines 19, 21, 22 and `p1290-rh1002.cs` line 21 not reported today; the 8-tuple is probe line 18 of #1295).
- `scripts/test.sh --project architecture`: 280 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered` names RH1002-006, SHARED-EQUAL-003, SHARED-EQUAL-004, and SHARED-EQUAL-005, the requirements added in 02 that await the test implementer's tagged tests; this amendment adds no requirement.

## Output questions

_None._

## Internal choices

- `System.Enum` is left unspecified in SHARED-EQUAL-005 rather than excluded from "a class type" in the normative sentence, as the skeptic recommended; alternative: decide it (would become an output question).
- The 8-tuple is added to the example only, not to the normative sentence; "one of its element types" already covers it. Alternative: name `TRest` in the sentence.
- The change doc lists both the members and a class sentence (the skeptic offered either).

## Follow-up candidates

_None._
