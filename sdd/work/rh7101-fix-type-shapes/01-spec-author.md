Role: spec author
Commit: dd6e162c
Verdict: change doc written

Change doc: `sdd/changes/2026-12/rh7101-fix-type-shapes.md` (Status: Draft). Its `Visible output changes` lists items 1 to 7; items 1 to 6 are fixes offered where `main` withholds them, item 7 shows both sides of the boundary that keeps today's output.

Intake notes:
- The issue names RH7101-007 (comment, directive, or disabled text inside the declaration) and RH7101-008 (documentation comment) as the refusals that stay. The spec numbers them differently: RH7101-005 is the directive and disabled-text refusal, RH7101-006 the documentation comment, RH7101-007 the comment. All three stay as they are for the declaration itself. RH7101-008 is now the new requirement below.
- The issue's only comment is agent text (triage). It places this issue after the partial write-back design (thoenissen/Reihitsu#1774, closed). That design keeps SHARED-FIX-010 for a refused shape inside the formatted node, so it does not decide this issue. The spec does not depend on it.

## Changed requirements

- RH7101-008 — The fix does not depend on the members off the declaration's lines — added
- RH7101-004 — The fix splits the declaration — changed: names the input the context entry point now formats (FMT-PIPE-039, RH7101-008); the layout is unchanged
- RH7101-005 — directive / disabled text — changed: a refused declaration elsewhere in the type, or in a nested type, no longer withholds the fix. Only one that shares the declaration's line does. The example now shows `_p, _q` split next to the refused `_a, _b`
- RH7101-007 — comment inside the declaration — changed: the same narrowing for FMT-UNSUP-004 and for every other refused shape. The Why is updated. Three examples now show the fix offered, with outputs
- FMT-PIPE-039 — A split target's context reaches the phases without the members off the target's lines — added (`formatter/pipeline.md`)
- FMT-PIPE-029 — changed: its supported-input paragraph points to FMT-PIPE-039 for what the phases receive
- FMT-PIPE-023 — changed (wording): the detached root of the context entry point is the copy without the members FMT-PIPE-039 leaves out
- FMT-UNSUP-002 — changed: the context entry point's precheck input for a split target is the context without those members. Why and example extended
- FMT-UNSUP-007 — changed: `FindUnsupportedSyntax` gains a target-and-context form that answers what `FormatNodeInDocumentWithContextAsync` reports for them. Example extended
- SHARED-FIX-010 — changed: the context bullet now says the fix asks with the target and the context together. The RH7101 example is replaced by both sides: a same-line member with a refused shape withholds the fix, and a refused declaration in a method does not

Ledger: FMT-PIPE-039 and RH7101-008 are inserted at their sorted places. `Uses` is updated in `analyzer/RH7101.md` (FMT-PIPE-039, SHARED-FIX-012), `formatter/pipeline.md` (FMT-UNSUP-011, FMT-UNSUP-017), `formatter/unsupported-syntax.md` (FMT-PIPE-039), and `shared/code-fixes.md` (FMT-PIPE-039, FMT-UNSUP-011, RH7101-008). No code owner changed.

Rule page `documentation/rules/RH7101.md` is unchanged: it does not mention when the fix is withheld, and a narrowed withholding is not a change in the normal case. `sdd/formatter-architecture.md` is unchanged: its statements still hold, since the precheck still runs on exactly what the phases receive.

## Examples for the tests

RH7101-008 (all five examples), RH7101-005 (the `_p, _q` beside a refused `_a, _b` example), RH7101-007 (the FMT-UNSUP-004-in-a-method, the binary-operator, and the expression-body examples), FMT-PIPE-039 (four examples, the entry point called directly), FMT-UNSUP-002 (the combined field in place of `N`), FMT-UNSUP-007 (the target-and-context query returning null), SHARED-FIX-010 (both RH7101 examples).

## Examples checked

The fixtures are in `/tmp/rh7101ex/`, outside the repository. `now/` holds the inputs, `noshape/` the same inputs with the refused shape removed, and `after/` the expected outputs.

- All inputs (RH7101-008 ×5 including both sides of the shared line, RH7101-005 `_p,_q`, RH7101-007 ×3, FMT-PIPE-039 ×4, which reuse these): `scripts/apply-fix.sh RH7101 /tmp/rh7101ex/now`, 10 fixtures × LF and CRLF, gave `no-fix-offered` for all 20. This is today's output, the "before" of the change doc. `scripts/compile-fixture.sh /tmp/rh7101ex/now`: 10 of 10 compile.
- Expected outputs: `scripts/apply-fix.sh RH7101 /tmp/rh7101ex/noshape` on the inputs without the shape gave `fixed (1 action, 1 iteration)` under LF and CRLF for all 5 fixtures. The field lines match the outputs written into the specs, and the refused shape is then put back. This is the change's claim (FMT-PIPE-039: the fields do not depend on a member left out); it is not measured on built code, because nothing is built yet. `scripts/compile-fixture.sh /tmp/rh7101ex/after`: 7 of 7 compile.
- The negative sides (same-line `_p = 1 + /* c */ 2; private int _x, _y;`, and `class /* c */ C`): `no-fix-offered` today, and they stay so under the new requirements.
- `scripts/test.sh --project architecture`: 301 passed, and 1 failed only on `EveryRequirementOfAnEnforcedSpecIsCovered`, for RH7101-008 and FMT-PIPE-039, which have no test yet. The test implementer adds those tests. Every structure, ledger, `Uses`, and work-folder pointer check passes.

## Output questions

These are the visible changes the change doc lists (items 1 to 6, fix offered). The maintainer's statement in the issue body asks for them. The lead decides whether that statement covers them or whether they are asked.

Two boundary cases are rare shapes, so the lead decides them (`squad/maintainer.md`, rare shapes). Each recommendation is written into the spec:

**1 · RH7101 · Do not combine fields — a member on the declaration's line holds a refused comment**

Input:
```csharp
class C
{
    private int _p = 1 + /* c */ 2; private int _x, _y;
}
```
Before (`main`): no fix offered.
After, A (recommended): no fix offered; the diagnostic stays.
After, B:
```csharp
class C
{
    private int _p = 1 + /* c */ 2;
    private int _x;
    private int _y;
}
```
Why A: whether `_p` or the first field starts the next line is the formatter's layout of `_p`. Offering B would need that member formatted (refused) or the line decision predicted, which FMT-PIPE-029 forbids. The other side of the boundary, `_p` on its own line, is split (change doc item 7).
Follow-up filter facts: no damage to user code (withholding); no corpus hit.

**2 · RH7101 · Do not combine fields — a refused comment among the type's own tokens**

Input:
```csharp
class /* c */ C
{
    private int _a, _b;
}
```
Before (`main`): no fix offered.
After, A (recommended): no fix offered; the diagnostic stays.
After, B:
```csharp
class /* c */ C
{
    private int _a;
    private int _b;
}
```
Why A: the split works only on a member of a type, so the header reaches the formatter. B would need a made-up type standing in for the header. The other side, a comment in front of `class`, is not refused and is split as RH7101-004 states.
Follow-up filter facts: no damage to user code (withholding); no corpus hit.

## Internal choices

- The mechanism is stated at the formatter's contract level, as FMT-PIPE-039: the phases receive the type without the members off the target's lines, and the precheck runs on that. This keeps FMT-UNSUP-001 and FMT-UNSUP-002 true, so no phase sees a refused shape. Alternative: leave the mechanism open, as the issue does. Rejected because FMT-UNSUP-002, FMT-UNSUP-007, and SHARED-FIX-010 would then contradict RH7101.
- FMT-PIPE-039 applies only to a target the field split splits. Alternative: every target of `FormatNodeInDocumentWithContextAsync`. Rejected because RH3208, RH5111, and the fluent-chain fixes pass no such target, and their layout reads the context.
- "Shares a line" means the member directly in front or directly behind, with no line break in the gap as FMT-PIPE-029 counts it. This is exactly where FMT-PIPE-029 asks its line question. Alternative: also include members further away on the same line. Not needed: no requirement reads them.
- A member left out is left out whole, with its trivia. A conditional group that starts in the target's leading trivia and ends in a left-out member (the `#if !RELEASE` example) is a test seed for this.
- `FindUnsupportedSyntax` gets a target-and-context form (FMT-UNSUP-007), so the fix still asks the formatter and has no check of its own (SHARED-FIX-010). Alternative: ask about the declaration and each same-line member separately. Rejected because it cannot ask about the type's header, which is not a node of its own.
- The principle is a new requirement, RH7101-008, rather than more text in RH7101-004. RH7101-005 and RH7101-007 point to it.
- The rule page is not changed.

## Follow-up candidates

_None._
