Role: spec author
Commit: e9be902
Verdict: spec written

Documentation pass on the auditor's findings in `08-auditor.md` and decision 4 in `00-lead.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the auditor's suggested changes, which I followed. Spec and change-doc text only: `git diff a6eee44 -- '*.cs'` is empty, and no test, code, or decided output changed.

## Changed requirements

- RH2004-007 — The fix adds `public` to an operator or conversion operator — clarified:
  - finding 1: the condition now reads "that does not carry the `partial` modifier". A sentence states the other side: a `partial` operator or conversion operator is reported and offered no code fix (CS0267, so the input never compiles). A negative example block (`partial static S operator -`) ends the requirement (FC-002). Per lead decision 3, no test is asked for it.
  - auditor hint: the list of signature positions now begins with "such as" and names "an array or tuple element type" of a parameter or return type, so it reads as explanation of the stated cause.
- RH2004 spec introduction and the non-goal "Whether the declared accessibility is the right one" — clarified (finding 2): both now say the fix states the default, or `public` on an operator or conversion operator (RH2004-007).
- SHARED-FIX-003 — clarified (finding 3, decision 4): a new bounded-condition bullet, *Compile errors*, names the RH2004 fix's exception (CS0056/CS0057 in place of CS0558/CS9308 when the signature names a less accessible type). The bullet names the rule, "the RH2004 fix", and not the requirement ID. That follows the RH7310 precedent in the same requirement. Naming `RH2004-007` would have required RH2004-007 in the shared spec's `Uses` row, and `UsesListsExactlyTheReferencedRequirements` failed on that until I reworded.
- Change doc `sdd/changes/2026-12/rh2004-operator-public.md`: the *Affected requirements* row also lists SHARED-FIX-003 (clarified, no behavior change). Status stays Accepted.
- Rule page `documentation/rules/RH2004.md`: unchanged. The findings concern the spec, and the page's normal-case advice did not change.

## Examples for the tests

None new for testing. The `partial` negative example of RH2004-007 is not tested, per lead decision 3.

## Examples checked

- RH2004-007 `partial` example. Fixture: `/tmp/sa09/p`.
  - `scripts/apply-fix.sh RH2004`: `no-fix-offered`, LF and CRLF.
  - `--diagnostics-only`: one diagnostic at (3,31)-(3,32), the `-`, matching the markup.
  - `scripts/compile-fixture.sh`: parsed only, with CS0267 and CS0558 (inherent to the shape).
- `scripts/test.sh --project architecture`: 282/282 pass.
- `scripts/lane-check.sh behavior-change --head worktree`: confirmed.

## Output questions

_None._

## Internal choices

- SHARED-FIX-003 names the rule ("the RH2004 fix"), not the requirement ID `RH2004-007`. The alternative was to add `RH2004-007` to the `Uses` row of `shared/code-fixes.md`, which would make a shared spec depend on a rule spec.
- The `partial` side of the qualifier gets its own negative example, as FC-002 requires. The alternative was the sentence alone.

## Follow-up candidates

_None._
