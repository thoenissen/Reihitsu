Role: spec author
Commit: 1aae87d
Verdict: spec written

Follow-up that carries out maintainer answer 4 of `00-lead.md` (batch 3, answer A), which replaces decision 2. Inputs: `00-lead.md`, `04-spec-author.md`, `06-implementer.md` (*Disputed tests or scope*). The prompt carried the maintainer's verbatim answer and no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

- SHARED-EQUAL-005 — `default` of a type parameter — changed. The criterion is now "the compiler knows the type parameter to be a reference type". That covers `class`, `class?`, or a class type, either directly or through another type parameter that is itself constrained with a class type. A type parameter constrained only with another type parameter that has `class` or `class?` and no class type now counts as custom. The `Why:` explains why: an interface satisfies `class`, so a struct comparer can satisfy the chain. Example: `items.Distinct(default(TU))` (`TU : TR`, `TR : class, IEqualityComparer<S>`) is now not reported. A new line `items.{|RH1002:Distinct|}(default(TW))` (`TW : TK`, `TK : SComparer`) covers the other side of the qualifier (FC-002).
- Change doc `sdd/changes/2026-11/struct-equality-comparer-judgement.md`: the *What* bullet follows the new criterion. The `default` section of *Visible output changes* adds `TU` (before: reported, after: not reported) and `TW` (reported before and after). The `default(T)` decision records the batch-3 answer A and drops the old "reported before and after" sentence. *Alternatives considered* lists the rejected reading (count the `class`-constrained chain as a reference type).
- `Status: Accepted` is set on all three change docs of this run: `struct-equality-comparer-judgement.md`, `struct-equality-nullable-tuples-collection-expressions.md`, and `rh1002-more-methods-and-query-clauses.md`.
- No other text in the spec diff states the old reading. SHARED-EQUAL-002 lines 89/100 point to SHARED-EQUAL-005 by ID. The RH1001/RH1002 specs and rule pages do not mention the case. The rule pages are unchanged, because this is a corner case.

## Examples for the tests

SHARED-EQUAL-005: the RH1002 test `VerifyDefaultOfTypeParameterIsNoComparerOnlyWhenKnownToBeReferenceType` line `#3` (`default(TU)`) must expect no diagnostic. A `default(TW)` case (`TW : TK`, `TK : SComparer`), reported, is new in the example.

## Examples checked

- SHARED-EQUAL-005 example and the change doc's `default` input with its shared declarations: markup removed, `scripts/compile-fixture.sh <scratchpad>/f07/ok`. Both compile.
- Criterion probe: `scripts/compile-fixture.sh <scratchpad>/f07/probe`. With the same constraints, `TW w = null;` compiles and `TU u = null;` fails with CS0403 ("could be a non-nullable value type"). The compiler knows `TW` to be a reference type and does not know `TU` to be one, which matches the requirement.
- `scripts/apply-fix.sh` cannot run because neither rule has a code-fix provider. The before/after results for `TU` come from `06-implementer.md` and `00-lead.md` (reported on `main`). `TW` is reported on `main` because main treated every type parameter not constrained to a value type as `null`.
- No requirement ID, `Uses` row, or code owner was added or removed, so the architecture tests were not run.

## Output questions

_None._

## Internal choices

- Added the `TW : TK` line to the example so that the class-type chain has an example on the reported side. Alternative: leave it out (the requirement sentence alone would cover it).
- Stated the criterion as "the compiler knows … to be a reference type" with the constraint forms spelled out, rather than naming Roslyn's `IsReferenceType` (an implementation detail).

## Follow-up candidates

_None._
