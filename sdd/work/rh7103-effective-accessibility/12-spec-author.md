Role: spec author
Commit: d986bfb9eccfb0473b42a7366dc765fd546b22c7
Verdict: text written

Repair of the auditor's text findings (`11-auditor.md` #1, #2, and the change-doc hint), per `00-lead.md` decision 11. My prompt carried no intended fix or hoped-for verdict beyond the routing of the findings; the auditor's suggested changes were treated as suggestions and the wording derived from the specs. No maintainer answer changes; no `.cs` file touched (the `GetAccessibilityGroup` summary hint is routed to the cleaner).

## Changed requirements
- SHARED-ORDACC-006 — A `partial` type declaration without a stated accessibility is not compared — clarified (`Why:` only): the false "no other rule asks the user to add the modifier, since RH2004 skips partial types" is replaced by the fact that RH7104 reports the shape and its fix writes out the accessibility, after which SHARED-ORDACC-001 applies; plus the reason the parts are not resolved (semantic model). The rule is named, not its requirement IDs: a shared spec does not list an analyzer spec under `Uses` (the architecture test `UsesListsExactlyTheReferencedRequirements` demands that for any referenced ID).

Change doc `sdd/changes/2026-11/ordering-effective-accessibility.md`:
- *Why*: the partial-type sentence now says RH2004 skips partial types but RH7104 reports them (RH7104-001, RH7104-004), so code that follows RH7104 never has the shape.
- *Visible output changes* intro: no longer says the "after" is not built; it says how the fix results were checked before the build and that the change's tests now pin each "after".
- Section 9 (rule pages): containers now "class, struct, record, or union"; two bullets added for the RH7103 and RH7110 exceptions below.

Rule pages:
- `documentation/rules/RH7102.md`, `RH7109.md`: container list gains "union" (same finding class as #2; the sentence is identical on all four pages). Static constructors and explicit implementations cannot be fields, so no exception sentence is needed there.
- `documentation/rules/RH7103.md`: union; explicit interface implementations are compared only with each other (SHARED-ORDACC-004); extension blocks and `partial` nested types without a modifier are not compared (SHARED-ORDACC-005, -006).
- `documentation/rules/RH7110.md`: union; static constructors, explicit interface implementations, extension blocks, and `partial` nested types without a modifier are not compared (RH7110-005, SHARED-ORDACC-005, -006).

## Examples for the tests
_None._ No requirement's normative text or example changed.

## Examples checked
- SHARED-ORDACC-006 rationale claim about RH7104: `scripts/apply-fix.sh RH7104 <scratchpad>/audit/rh7104` (the auditor's fixtures of both SHARED-ORDACC-006 examples) — 4 fixed of 2 fixtures x 2 endings; `partial class N` becomes `public partial class N` in the multi-part example.
- `scripts/test.sh --project architecture`: 281/281 passed (after dropping the RH7104 IDs from the shared spec; with them, `UsesListsExactlyTheReferencedRequirements` failed).
- `scripts/verify-text-only.sh --base d986bfb --head worktree`: `TEXT-ONLY PROOF: PASS — base=d986bfb head=worktree — 8 changed file(s) (8 non-compiled, 0 C# comment/layout-only); xml-doc impact: none` (run before this handover was written; the handover adds one more non-compiled file).
- `scripts/lane-check.sh behavior-change --head worktree`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

## Output questions
_None._ The pages describe outputs answers 1A, 2A, 3A, and batch-2 1A, 2A, 3B already decide.

## Internal choices
- Extended the "union" correction to RH7102.md and RH7109.md, which carry the same sentence; alternative: touch only the two pages the auditor named, leaving four pages inconsistent.
- Named extension blocks and modifier-less `partial` nested types on the RH7103 and RH7110 pages too, not only the two exceptions the auditor named, so the default-accessibility sentence has no unstated exception; alternative: leave these corner cases off the pages (spec-author step 4 allows it), which would leave the sentence inaccurate for them.
- Shared spec names RH7104 by rule without requirement IDs (see above); alternative: add RH7104-001/-004 to the shared spec's `Uses` row, making a shared spec depend on an analyzer spec.

## Follow-up candidates
_None._
