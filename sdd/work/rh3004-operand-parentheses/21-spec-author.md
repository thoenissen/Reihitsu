Role: spec author
Commit: bee8382
Verdict: needs a test

This pass carries out Decision 18 of `00-lead.md` (option b), following `20-implementer.md`'s report. The prompt named the decision and carried no other intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

- **RH3004-013 — The fix is withheld where the lambda changes what the code binds to — clarified (narrowed).**
  - The sentence about code that already has an error keeps the CS9342 case, where the fix is offered. A new sentence follows it: where the anonymous method converts to no type in its position, the lambda converts to no type either, and the fix is withheld. That happens when the target type does not bind, such as `Func<int, int>` without `using System;` (CS0246), or is not a delegate type (CS1660). The sentence says this class of code that does not compile is left to correction by hand. That is the place `sdd/policy.md`, *Code-fix coverage*, names for recording such a gap: the rule's spec, where it reads as a decision.
  - `Why:` gains one sentence. With no type, nothing tells the compiler whether the code binds as before. Withholding costs only code that does not compile, and once the type binds, the fix is offered.
  - A new negative example comes before the Fix All example. It has two lines without `using System;`: `Func<int, int> a = delegate…` and `int b = delegate…`. Both are reported and no fix is offered.
  - This states what `RewriteBindingUtilities.BindsAsBefore` decides: its absolute check `replacedModel.GetConversion(replacedExpression).Exists == false`. The shared owner is unchanged.
- **Change doc `sdd/changes/2026-12/rh3004-parenthesizes-operands.md`.** Status stays `Accepted`.
  - New *Visible output changes* **entry 9**, "An anonymous method whose target type does not bind". It uses the same two lines. Before, on 2e9d7af, the fix was offered and wrote lambdas that kept the same errors. After, no fix is offered.
  - The intro now says "entries 6 to 9 on 2e9d7af".
  - The decision paragraph "The fix is withheld where the lambda changes what the code binds to" gains one sentence. It names the class, gives the reason (rare, does not compile), and names the rejected alternative: a relative conversion check in the shared owner, which would also change RH3106 on code that does not compile.
  - The *Unchanged* sentence about the rule page now says what the page states is unchanged, and that its example gains `using System;` so it compiles (entry 9).
  - The lead lists entry 9 in the PR, per Decision 18.
- **Rule page `documentation/rules/RH3004.md`.** `using System;` and a blank line were added at the top of both the Violation block and the Correction block. Both are needed: the Correction must equal the fix's output on the Violation. Nothing else on the page changed.
- No requirement ID was added or removed. No `Uses` row or code owner changed.

## Examples for the tests

**Needs a test:** RH3004-013, new example "Code whose target type does not bind, or is not a delegate type". The test implementer writes one test per line. Each is reported with no code fix offered.
- **Test 1:** `Func<int, int> a = delegate (int value) { return value + 1; };` in a class with no `using System;`. It must expect CS0246.
- **Test 2:** `int b = delegate (int value) { return value + 1; };`. It must expect CS1660.

Tag both RH3004-013. No existing RH3004 test mentions CS0246 or CS1660.

The near side, with `using System;` and the fix offered, is already covered by RH3004-003's tests. `RuleDocumentationExampleTests` now covers the rule page again.

## Examples checked

All fixtures are under `/tmp/sa21`.
- **New RH3004-013 example (`/tmp/sa21/d`, markup stripped):**
  - `scripts/apply-fix.sh RH3004` at bee8382: no-fix-offered, on LF and CRLF.
  - `scripts/compile-fixture.sh`: parsed only, by design. It gives exactly CS0246 (`Func<,>`) and CS1660 (`int`).
- **Change-doc entry 9, per line, at bee8382** (`/tmp/sa21/a`, `/tmp/sa21/b`): both no-fix-offered.
- **Change-doc entry 9, "before" on 2e9d7af** (temporary worktree, since removed): both fixed, giving `Func<int, int> a = (int value) => value + 1;` and `int b = (int value) => value + 1;`, on LF and CRLF.
- **Near side** (`/tmp/sa21/c`, with `using System;`):
  - At bee8382 it is fixed to `(int value) => value + 1`.
  - It compiles.
- **Rule page.** `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RuleDocumentationExampleTests"`: Passed 2, Failed 0. Before this change it failed for RH3004 (`20-implementer.md`).

## Output questions

_None._ Decision 18 settles the withheld class as a rare class.

## Internal choices

- **The narrowing is stated by its cause, "converts to no type in its position", not as "target type does not bind" alone.** The check also withholds the fix for a non-delegate target (CS1660), which used to be fixed on `main` into code that still did not compile. Naming only the unresolved type would leave that member unstated. The alternative was to name only CS0246.
- **The change doc gets visible-output entry 9, and the class is not left to the PR alone.** A change of a code-fix result belongs in the doc's list (spec-author job 1). The alternative was to list it only in the PR.

## Follow-up candidates

_None._
