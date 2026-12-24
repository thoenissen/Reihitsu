Role: spec author
Commit: f84cc67 (the merge of e810b121406b019bae5ad17090dd7c40951142d6)
Verdict: spec written

Works through entries 1 to 5, 7, and 8 of `01-spec-author.md`. Entry 6 is the lead's (below).

## Changed requirements

- RH5111-007 — A tab inside a line in front of the assignment withholds the fix — retired; replaced by SHARED-FIX-015. The ID stays in `requirement-ids.txt`.
- RH5111-006 — The fix lays out an assignment inside a conditional access as the document does — clarified: the pointer to RH5111-007 is gone.
- FMT-PIPE-017 — Node-level targets take their columns from the indentation phase — clarified, in the part on `FormatNodeInDocumentWithContextAsync`: a code fix passes a tab in front of the target only inside a comment, a literal, or disabled text; the column of a line aligned to a token behind another tab is not decided. In the second way the layouts differ, the declarator behind its type and a tab is gone, and with it "or changes the width of the whitespace in front of it", which had no other example.
- RH6025-004 — The fix puts one space on each side that lacks it — clarified: the `Why:` names the tab as the exception.
- `Uses`: RH5111 loses FMT-TAB-001, FMT-TAB-003, and SHARED-CHAIN-005 and gains SHARED-FIX-015; `pipeline.md` loses RH5111-007; RH6025 gains SHARED-FIX-015.

Change doc `sdd/changes/2026-12/tabs-withhold-fixes.md`: the affected requirements, a sentence in *What*, section 1 (an RH5111 example with before and after, and a table of 7 rows for RH5111, RH5308, and RH6025), and the replaced decision, which links `comment-touches-code.md`. Status is unchanged (`Accepted`): each new row is SHARED-FIX-015 applied to one rule.

## Checked for the same position in what `main` added

- RH5308 and RH5302 specs: no statement on tabs, no change. RH5308 uses SHARED-FIX-013 only for the parts of the construct (RH5308-004).
- Every added line of the diff 2ad336e..e810b12 outside `binaries/` that names a tab, RH5601, FMT-TAB, or SHARED-FIX-013, and every added spec line that says when a fix is offered or withheld: nothing beyond the list of `01-spec-author.md` and the RH5308 tests.
- The only code-fix provider `main` added is RH6025's; it derives from `ReihitsuCodeFixProviderBase` and is withheld for a tab in the code today (run, below).
- Rule pages: no change; the withheld fix is covered by `documentation/rules/general-notes.md`.

## For the lead

`squad/deferred/rh5111-wrapped-link-behind-receiver-the-layout-moves.md`, *Output today*, last sentence, still names RH5111-007; SHARED-FIX-015 decides it now. Not changed here.

## Examples for the tests

SHARED-FIX-015, with the inputs of section 1 of the change doc.

## Tests that need a change

`RH5111AssignmentsMustHaveProperLineBreaksTabFixGuardTests` — nine methods carry the retired tag (lines 72, 132, 183, 255, 305, 328, 341, 358, 448), and the red architecture test names exactly these:

| Test | What the specs say now |
|---|---|
| `SpecExampleTabInsideALineInFrontOfTheAssignmentWithholdsTheFix`, `TabInsideALineOfTheChainInFrontOfTheAssignmentWithholdsTheFix` | Result unchanged; SHARED-FIX-015. The example the first is named after is no longer in the spec |
| `SpecExampleIndentingTabsAndATabInTheAssignmentKeepTheFix`, `WrappedReceiverIndentedWithTabsKeepsTheFix`, `TabInsideAnAssignmentThatIsNotBehindAConditionalAccessKeepsTheFix` | No fix; SHARED-FIX-015 |
| `TabElsewhereKeepsTheFix` | Rows *In a line comment*, *In a block comment*, *In a literal*: result unchanged, SHARED-FIX-015. The other nine rows: no fix |
| `SpacesInFrontOfTheAssignmentKeepTheFix` | Result unchanged. No tab in the input: RH5111-006 for the rows with a wrapped link in the assignment, RH5111-004 for *No wrapped link* and *Wrapped link in front of the assignment only* |
| `FixAllLeavesAnAssignmentBehindATabAsWritten`, `InnerFixIsOfferedWhileATabWithholdsTheOuterFix` | No fix for any diagnostic of the document, the inner one included; SHARED-FIX-015 |
| `GetFixAllScenario` (`FixAllCorrectsEveryDiagnostic`) | Its document is indented with tabs, so no fix is offered; the base class requires a scenario with a fix |

`RH5308ConditionalExpressionsShouldBeFormattedCorrectlyLoneOperatorTests`:

- `TabInFrontOfABranchThatSpansLinesWithholdsTheFix`: result unchanged; SHARED-FIX-015 instead of SHARED-FIX-013. RH5308-008 (reported) stays.
- `TabInFrontOfABranchOnOneLineDoesNotWithholdTheFix`: no fix; SHARED-FIX-015 instead of SHARED-FIX-013. RH5308-008 stays.

RH6025 (new, decision 29): a tab in the code withholds the fix, and a tab inside the comment does not; SHARED-FIX-015.

In production code, only `RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider` names RH5111-007 (documentation comment of `HasTabInsideLineInFrontOfAssignment`).

## Examples checked

*Before* was run on an export of e810b12, *after* on f84cc67, under LF and CRLF, with `scripts/apply-fix.sh`. The provider's own tab check is still in f84cc67.

- RH5111, RH5308, and RH6025, all inputs new in section 1 (8 fixtures): the results are the ones the change doc shows. All compile (`scripts/compile-fixture.sh`: 4, 2, and 2 compiled, 0 with errors).
- The older examples of the change doc whose code `main`'s spacing and joining changes could have reached were run again on both trees: the first examples of sections 1, 2, 4, 5, 7, and 9, the RH7004 examples of 4 and 8, the RH8304 example of 8, and both C# examples of 6 and of 10. Every result is still the documented one. Not run again: the inputs in the older tables, section 3, the second raw-string input of section 4, and the tabbed variant of section 9.
- `scripts/test.sh --project architecture --configuration Debug`: 366 passed, 1 failed, `EveryRequirementReferenceNamesAnActiveRequirement`, only for the nine RH5111-007 tags.

## Output questions

_None._

## Internal choices

- FMT-PIPE-017 leaves the tab between tokens undecided instead of stating today's result; no code fix reaches it. The alternative is to say nothing.
- RH6025-004 changes only its `Why:`; the alternative is an example of its own, which would restate SHARED-FIX-015.
- The new rows are in section 1 of the change doc, not in a section of their own, because they are the same change.

## Follow-up candidates

_None._
