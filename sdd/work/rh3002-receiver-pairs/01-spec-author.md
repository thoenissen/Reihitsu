Role: spec author
Commit: 56f1fcd
Verdict: change doc written

Prompt check: the prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the issue text; the issue's `Affected` paragraph (pair-by-pair parse check) was treated as a proposal and not used.

## Changed requirements
- RH3002-004 — Parentheses the parser needs are not reported — changed: the second paragraph also keeps every pair whose `(` stands between a `<` and a later `>` of the same span (with `(`, `[`, `&`, `^` behind the `>`), wherever it stands there, inside a tuple or an argument list included; a pair inside another pair the paragraph applies to is decided by the other requirements (replaces "A pair inside such a pair is still reported under RH3002-001"); `Why:` and examples extended. No new ID; ledger and `sdd/specs/README.md` unchanged.
- Change doc: `sdd/changes/2026-12/rh3002-pairs-between-type-argument-brackets.md`, `Status: Draft`.
- Rule page `documentation/rules/RH3002.md` left unchanged: the change narrows the report in a corner case.

## Examples for the tests
- RH3002-004: the `M3({|RH3002:(G < A)|}, (E), (B > {|RH3002:(7)|}))` line of the first example (the issue's `(C)` case, final `M3(G < A, E, B > 7)`); the new not-reported example (`F(a < b, (s).Length, (t).Length, c > (d + 1))`, `G(a < b, ((a), (b)), c > (d + 1))`, `H(a < b, K((a)), c > (d + 1))`); the new inner-pair example (`H(a < b, ({|RH3002:(s)|}.Length), c > (d + 1))`, `H(a < b, ({|RH3002:(a)|}), c > (d + 1))`).
- The issue's "Done when" asks for a Fix All test on the issue's input; the int-typed form is in the change doc (the issue's own input has `bool a, bool b`, and `a < b` fails with CS0019).
- Existing tests in `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests.cs` whose first-pass diagnostics the change doc lists as changing (final fixed code unchanged): `ParenthesesAroundTypeShapedMiddleArgumentKeepTheClosingPairUntilTheLiteralIsFixed` (`(C)`), `ParenthesesAroundLiteralMiddleArgumentAreReportedAndFixed` (`(1)`, `(B > (7))`), `ParenthesesAroundMiddleArgumentWithParenthesizedReceiverKeepTheClosingPairUntilTheLiteralIsFixed` (`((_t).B)`). Found by reading the `M3` tests; not an exhaustive search.

## Examples checked
Fixtures under /tmp (outside the repo): every C# block of RH3002-004 extracted with markup stripped; pass-by-pass diagnostics observed with a scratch harness (/tmp/rh3002harness/diag.cs, analyzer from `src/`, removes all reported pairs per pass as Fix All does).
- RH3002-004, all 10 blocks: `scripts/compile-fixture.sh` — 10 compiled; `scripts/apply-fix.sh RH3002 --max-iterations 40` — 0 parse-error, 0 invalid-result.
- RH3002-004 first example (with the new `M3` line): apply-fix diff equals the example's fixed block; today pass 1 reports `(G < A)`, `(E)`, `(7)` on the `M3` line (after the change `(E)` moves to pass 2; final unchanged, verified on the intermediate `M3(G < A, (Cc), (B > 7))`, which today reports `(Cc)` and `(B > 7)`).
- RH3002-004 new not-reported example: compiles; today all five pairs are reported and Fix All gives CS0246/CS0118/CS0307 — the example states the changed behavior, not built yet.
- RH3002-004 new inner-pair example: today reports exactly `(s)` and `(a)`, result equals the fixed block, second pass reports nothing — matches today.
- Change doc inputs (3 full blocks): compile; apply-fix and harness show the stated "before" outputs. The `_t`/`(1)` snippet verified via full fixtures (pass 1 `(G < A)`, `((_t).B)`, `(_t)`, `(7)`; intermediate `M3(G < A, (_t.B), (B > 7))` reports `(_t.B)`, `(B > 7)`; `M3((G < A), (1), (B > (7)))` pass 1 reports `(G < A)`, `(1)`, `(B > (7))`, `(7)`). `M3((G < A), (C), (B > (A + 1)))` today reports `(G < A)`, `(C)`.
- `scripts/test.sh --project architecture` not run: no requirement ID, `Uses` row, or code owner added or removed.

## Output questions
The change doc's *Visible output changes* lists five changes (issue input, `(C)`, literal/member middle argument, tuple and argument list between, `(C)` kept for good before `(B > (A + 1))`); each is the maintainer's. One of them decides between two readings:

Input:
```csharp
class C
{
    int a;
    int b;
    int c;
    int d;

    int K(int x) => x;

    void H(bool w, int x, bool z)
    {
    }

    void M()
    {
        H(a < b, K((a)), c > (d + 1));
    }
}
```
Today (checked with `scripts/apply-fix.sh`): `(a)` in `K((a))` is reported, fix writes `K(a)`, compiles. Requirement: RH3002-004.
- Reading A (drafted, recommended): every pair whose `(` stands between the operators stays — `H(a < b, K((a)), c > (d + 1));` is not reported. Cheap check by token position, covers the tuple case `G(a < b, ((a), (b)), c > (d + 1))`, whose Fix All writes a non-compiling tuple type today.
- Reading B: only pairs whose innermost bracket pair is the operators' span or a chain of tuple parentheses — `(a)` in `K((a))` stays reported and fixed to `H(a < b, K(a), c > (d + 1));`. Models which constructs can become a type.
Recommendation: A.

## Internal choices
- Changed RH3002-004's second paragraph instead of adding a requirement: same decision, same `Why:`. Alternative: a new RH3002-013.
- Kept the existing operand clauses verbatim and added "between" as an extra condition, so a left operand of `>` holding the `<` (e.g. `((a < b).X) > (c)`) keeps today's outcome. Alternative: replace the clauses by "between or left operand of `<`".
- Generalized "a pair inside such a pair is still reported under RH3002-001" to "decided by the other requirements" for pairs inside any pair the paragraph applies to (keeps today's `(s)` in `((s).Length)` and `(_t)` in `((_t).B)` reported).
- Spec example uses `(E)` instead of the issue's `(C)` (a member `C` in `class C` does not compile); the change doc uses the issue's own form.

## Follow-up candidates
_None._

## Amendment 1 (after 02-skeptic.md and 00-lead.md decisions 1 and 2)
Commit: 7e99228
Verdict: change doc written

### Changed requirements
- RH3002-004 — changed again: a pair inside another pair whose `(` stands between the same `<` and `>` loses only the condition of standing between them; the operand conditions and every other `<` and `>` (such as those inside the outer pair) still apply; a pair in a directive's condition is not between the operators and RH3002-011 decides it. `Why:` amended (the outer pair shields only from the operators it stands between). New examples: `H(a < b, (K(p < (q), (r) > (s + 1))), c > (d + 1));` not reported; the directive case `#if {|RH3002:(X)|} && Y` between the operators, reported, no code fix.
- Change doc: *What* updated; new visible-change sections: named arguments (`M(x: (G < A), y: (B > (7)))`, `M(x: (G < A), y: (B > (A + 1)))`), a pair inside an operand that it does not begin (the three `F(a < 1 + (b) …)` / `(s).Length` / `c + (d)` lines), block-bodied lambda / interpolation / element access / collection expression between the operators (reading A), and pairs around a call or a comparison between the operators (skeptic cells 02, 03, 08: today the outer pairs and `(e)`, `(f)` are reported and Fix All breaks the third line; after: nothing reported). Decisions: inner-pair scope (lead decision 1), directive condition. Alternatives: the skeptic's (i)/(ii) and exempting named/non-leading operand pairs. `Status: Draft` kept.

### Examples checked
- RH3002-004, all 12 blocks: `scripts/compile-fixture.sh` — 12 compiled; `scripts/apply-fix.sh RH3002 --max-iterations 40` — 0 parse-error, 0 invalid-result; the directive block `no-fix-offered`. Harness today: the nested block reports only the outer pair (changes under this run), the directive block reports `(X)` (matches).
- Change doc, 7 full input blocks: compile; apply-fix 0 invalid-result. Every "before" from the harness (pass by pass, Fix All rewrite) at c4f9d98 code: named lines pass 1 `(G < A) (B > (7)) (7) (G < A) (B > (A + 1))`; intermediate `M(x: G < A, y: (B > 7))` reports `(B > 7)`; operand lines `(b) (s) (d)`; lambda/interpolation/element access/collection `(x) (s) (x) (s)`; call/comparison lines pass 1 `(K(…)) ((u) < (v) > (w ?? u)) (e) (f)`, pass 2 `(K4(…))`, result CS0246/CS0118/CS0307.

### Output questions
No new one. The added sections are what the skeptic's output questions 1 (reading A additions) and 2 ask the maintainer to decide. Note: the call/comparison section (cells 02, 03, 08) changes output under both readings A and B, since the outer pairs stand at the operators' level.

### Internal choices
- Took the skeptic's recommended scope for the inner-pair rule (lead decision 1) and the directive wording (internal choice 2).
- Issue goal "A Fix All test covers the input above" replaced by a no-diagnostic test on the `int` form (lead decision 2); no spec text depends on it.

## Amendment 2 (after the maintainer's answers in 00-lead.md)
Commit: 330d03a
Verdict: change doc written

- Change doc: `Status: Accepted`. *Decisions*: "Every pair between the operators, by its cause" marked as maintainer answer 1A (reading A); new decision "The further visible changes are accepted (maintainer, answer 2A)" naming changes a–d (`(C)` moves to the second pass, `(C)` stays with `(A + 1)`, named arguments, non-leading operand pairs). *Alternatives considered*: reading B and the named/non-leading exemption noted as rejected by answers 1A and 2A.
- Spec: unchanged; RH3002-004 as amended already states reading A and the changes a–d.
- The task prompt carried no intended fix or hoped-for verdict beyond the answers, which are recorded from 00-lead.md.
