Role: spec author
Commit: 5e6465e
Verdict: spec written

Decision 13 (`00-lead.md`) is written into the second paragraph of RH3002-004 and recorded in the change doc; `Status` stays Accepted. My prompt named the decision to carry out; it carried no suspected cause or hoped-for verdict beyond it. No code or test touched; `requirement-ids.txt`, `sdd/specs/README.md`, and the rule page unchanged (a narrowed report in a corner case).

## Changed requirements

- RH3002-004 — Parentheses the parser needs are not reported — changed (second paragraph, Why, examples):
  - "range" (the outermost expression, widened to argument, attribute-argument, and tuple lists) is replaced by "span", stated by tokens: two operator tokens are of the same span when (1) the innermost statement, member or accessor declaration, or attribute holding the one also holds the other, and (2) the innermost pair of `(` `)`, `[` `]`, or `{` `}` tokens around the one is also the innermost around the other, or neither stands in one. The parentheses of a parenthesized expression do not count as a pair (the fixes may remove them); every other pair counts. The list of containers is given only as explanation ("for example").
  - "outermost expression" is gone, fixing the auditor's remark: `F(K(a < (b)), (c) > …)` is now plainly two spans (K's argument list versus F's).
  - The tokens between the operators are not read: over-refusal of `&&`, `=`, `=>` shapes is stated as specified behavior, as decision 13 accepts.
  - `>>` is named as another token.
- No other requirement changes; RH3002-002's cross-reference stays valid.

Why parenthesized-expression pairs are excluded from the span (beyond the auditor's suggestion): with them counted, `L(i => (a < b), (c) > (d + 1))` would put `<` and `>` in different spans; the lambda body pair (RH3002-001) and `(c)` would both be reported and Fix All would write `L(i => a < b, c > (d + 1))`, a generic invocation. Excluding them also keeps the first audit's members P7, P8, P10 (`F((a < b), (c) > (d + 1))` etc.) at "neither pair reported", as before.

## Examples for the tests

RH3002-004, the three blocks after the `((_d))()` example:
- Not-reported block (joins): all earlier members plus finding #3's F1 to F7 (`k1`, `K([…])`, `k2` after a spread, `k3` left operand, `k4` receivers, `orderby`, array size `new int[p < (q), (r) > (z ?? p)]` with class `I`) and the members that held before and still hold unreported: list initializer `new List<bool> { … }`, lambda body in an argument `L(i => a < (b), (c) > (d + 1))`.
- Not-reported block (over-refusal, removal would compile): `if (a < (b) && (c) > (d + 1))`, declarators `bool p = a < (b), q = (c) > (d + 1);`, switch arms `a switch { 0 => a < (b), _ => (c) > (d + 1) }`. The head reports the declarator and switch-arm pairs today; the change stops that.
- Reported block and its fixed block: the earlier lines plus `FI(a < (b), (c) >> (d + 1))` (`>>` is not `>`), `if (a == 0) p = a < (b); else q = (c) > (d + 1);` (two statements in one `if`), and `L(i => (a < b), (c) > (d + 1))` (the lambda body pair reported, `(c)` stays; end text `L(i => a < b, (c) > (d + 1))`).
- Each side of each span condition: same statement (declarators, not reported) versus two statements (`var p`/`var q`, if/else, reported); same pair (collection, argument list) versus different pairs (`K(…)`, reported); parenthesized-expression pair not counted (`L(i => (a < b), …)`).
- Fix All tests are needed for F1 to F7 (the auditor's failing members, observed in Fix All) and for the lambda-body line.

## Examples checked

- RH3002-004, all 7 blocks extracted from the spec with markup stripped: `scripts/compile-fixture.sh /tmp/sa19/spec` — 7 compiled.
- Not-reported (joins) block: `/tmp/sa19/nr` compiles; the same file with every operand, receiver, and argument pair of the member lines and both attributes removed (`/tmp/sa19/nrall`) fails on every member line and both attributes with CS0307 (plus CS0246/CS0118/CS7036), so every member joins. `scripts/apply-fix.sh RH3002 /tmp/sa19/nr` on the head: removes one pair of each of F1 to F7 (the defect, not built yet); every other line not reported.
- Over-refusal block: `/tmp/sa19/over` and its all-removed form `/tmp/sa19/overall` both compile. On the head, the declarator and switch-arm pairs are reported (this change removes those reports); the `if` line is not reported.
- Reported block: input and fixed block compile (`/tmp/sa19/repfx`, `/tmp/sa19/repfixed`); `scripts/apply-fix.sh RH3002 … --max-iterations 40` on the head gives `fixed` (15 iterations), and the final text equals the fixed block (only a trailing newline differs). The new lines need no new code: the head already gives these results.
- Change doc, new visible-output section (receivers): `/tmp/sa19/cd` compiles; `scripts/apply-fix.sh RH3002` on a worktree of main 2cd52bd: the collection and `orderby` lines lose only their first `(s)` one fix at a time (both reported; Fix All writes `[a < s.Length, s.Length > (d + 1)]`, the generic reading); the `if`, declarator, and switch-arm lines lose both pairs and compile. That Fix All writes the generic invocation in the collection line is derived from both pairs being reported plus the CS0307 of `nrall` line `k4`, not observed with a Fix All probe.
- `scripts/test.sh --project architecture`: 282 passed.

## Output questions

_None._

For the lead to judge, not asked: the span makes RH3002 stop reporting receiver pairs that `main` reports and fixes correctly: `(s)` in `if (a < (s).Length && (s).Length > (d + 1))`, `bool p = a < (s).Length, q = (s).Length > (d + 1);`, and `a switch { 0 => a < (s).Length, _ => (s).Length > (d + 1) }`. The `if` shape is the over-refusal decision 13 names (and the head already refuses it); the declarator and switch-arm shapes are the same kind. The change doc lists all three under *Visible output changes*. If the lead reads these as in question, they are the only ones.

## Internal choices

- The parentheses of a parenthesized expression are left out of the span's pairs. Alternative: count every `(`…`)` (the auditor's wording read literally), which breaks Fix All on `L(i => (a < b), (c) > (d + 1))` and changes the first audit's P7, P8, P10 outcomes.
- The span's first condition names statement, member or accessor declaration, or attribute. Accessors are added to decision 13's "declaration" so `get`/`set` bodies of one property are separate spans; "attribute" is kept as decision 13 states it, though an attribute's expressions always stand inside its argument list's parentheses, so it decides nothing alone.
- Over-refusal stated in the spec with its own not-reported example, so the tests pin it. Alternative: leave it unstated, which would let either outcome pass.

## Follow-up candidates

_None new._ The middle-receiver safety-rail candidate in `00-lead.md` stands.
