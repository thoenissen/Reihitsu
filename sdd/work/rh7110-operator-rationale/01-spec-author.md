Role: spec author
Commit: 621239e
Verdict: text written

## Changed requirements

RH7110-004 — The diagnostic is on the member's name — clarified (the `Why:` only; the normative sentence and the examples are unchanged)

The `Why:` no longer attributes the `public` requirement of every operator to CS0558 alone. It now states that C# allows only `public` on a user-defined operator or conversion operator, that any other accessibility fails with CS9308 on an instance compound assignment, increment, or decrement operator (which C# 14 allows without `static`) and with CS0558 on every other operator and conversion operator, and that a diagnostic at the operator-token or `operator`-keyword location therefore needs an operator or conversion operator of the same group that is not `public`, so it occurs only in code that does not compile.

The old sentence also said the locations occur "only while a declaration carries another accessibility modifier"; a declaration without any modifier inside a type is `private` (RH7110-001) and fails with CS0558 too, so the new sentence says "not `public`" instead. Wording matches the existing change doc `sdd/changes/2026-12/rh2004-operator-public.md`, which states the same CS0558/CS9308 split.

No change doc: intended behavior does not change. No rule page change: `documentation/rules/RH7110.md` does not name either compiler error (checked with `rg`), and what is reported does not change. No other spec or rule page names CS0558 or CS9308 (`rg` over `sdd/specs`, `documentation`, `src`).

Lane: `scripts/lane-check.sh docs --head worktree` printed
`TEXT-ONLY PROOF: PASS — base=268afcf head=worktree — 2 changed file(s) (2 non-compiled, 0 C# comment/layout-only); xml-doc impact: none` and
`LANE CHECK: confirmed — claimed docs, diff needs docs` (before this handover was added; it is a text path too).

## Examples for the tests

None — no example changed and no requirement was added.

## Examples checked

- Compiler claim of the new `Why:` (verified by running the compiler, not copied from the issue): `scripts/compile-fixture.sh <dir> --lang-version 14` on a class and an interface with `private`/`internal`/`protected`/no-modifier operators showed CS9308 for `private void operator +=(int)`, `private void operator ++()`, and `void operator +=(int)` (no modifier), and CS0558 for static binary operators, a non-static binary operator, implicit and explicit conversion operators (including `internal static abstract` ones in an interface) and `static C operator +` without a modifier. With `--lang-version 13` the instance `+=` operator reports CS9260 (feature needs C# 14.0), confirming "C# 14".
- RH7110-004 operator example (unchanged): `scripts/apply-fix.sh --diagnostics-only RH7110 <dir>` reported exactly the two marked spans, `-` at (4,30) and `operator` at (7,28), for LF and CRLF; 0 parse errors.

## Output questions

_None._

## Internal choices

- Replaced "carries another accessibility modifier" with "not `public`" so the no-modifier case (`private` by default, also CS0558/CS9308) is covered; alternative was to change only the compiler-error clause, as the issue literally asks, leaving that imprecision.
- Named both diagnostics instead of dropping the error numbers (the issue allowed either); the numbers match the RH2004 change doc and let a reader look the errors up.

## Follow-up candidates

_None._
