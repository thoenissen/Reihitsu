Role: spec author
Commit: bc0e8e3077acc4a266cfb7eae19fd713c9e74da3, merging e810b121406b019bae5ad17090dd7c40951142d6 (merge in progress, not committed)
Verdict: spec written (textual conflicts resolved; no requirement changed)

## Conflicts resolved

| File | Resolution |
|---|---|
| `sdd/specs/README.md` | The `ReihitsuCodeFixProviderBase` owner of `shared/code-fixes.md` (branch), the `DocumentingCommentUtilities` owner and the `shared/comment-spacing.md` row (`main`) |
| `sdd/specs/formatter/pipeline.md` | `Uses`: union of both sides; added over the other side: FMT-RAW-010, SHARED-FIX-015 (branch); RH5111-006, RH5111-007, RH6025-001, FMT-SPACE-046 (`main`) |
| `sdd/specs/formatter/structural-transforms.md` | `Uses`: union; FMT-PIPE-010, RH5110-003, SHARED-EMPTY-005 (branch); FMT-SPACE-046 (`main`) |
| `sdd/specs/shared/code-fixes.md` | Code owners of the branch. `Uses`: union; FMT-INDENT-008, FMT-RAW-010, RH5202-008, RH5601-001, RH5601-002 (branch); FMT-PIPE-010, FMT-SPACE-046, RH6025-001 (`main`). SHARED-FIX-007: the bullet *A comment next to the changed code* (`main`) is kept in front of *Moved code*, which is the branch's text; `main` had not changed that bullet |

Checked with a script, because nothing is built in this step: every ID in the three `Uses` rows is referenced in the merged body and none is missing; over all specs, no `Uses` row names an ID its text does not reference, every index row matches its header, no type has two owners, and the ledger is sorted and complete. No line that only one side added is lost. `scripts/test.sh --project architecture` has not run.

The merged statements next to the conflicts agree with each other, apart from entries 3 and 4 below: they are in FMT-PIPE-017, which merged without a conflict.

The `<<<<<<<` lines in `sdd/specs/analyzer/RH5113.md` are an example of that spec, not a leftover conflict.

## What `main` added that is no longer true

Nothing below is changed yet. "Withheld" means by SHARED-FIX-015.

| # | Place | What it says | Why it is untrue | Consequence |
|---|---|---|---|---|
| 1 | `sdd/specs/analyzer/RH5111.md`, RH5111-007 | The fix is withheld for a tab inside a line between the chain's start and the assignment; a tab that starts or ends a line, one in front of the chain, and one in the assignment keep the fix. Its last example offers the fix in tab-indented code | Every one of those tabs is a tab RH5601 reports, so all of them withhold the fix. The third bullet (a tab in a comment or a literal) stays true, by SHARED-FIX-015 | Retire it: keep the heading, `Status: Retired` with the reason, drop the text and both examples. The ID stays in `requirement-ids.txt`. Drop FMT-TAB-001, FMT-TAB-003, and SHARED-CHAIN-005 from the spec's `Uses`; only RH5111-007 references them |
| 2 | `sdd/specs/analyzer/RH5111.md`, RH5111-006, last sentence of the first paragraph | "RH5111-007 states which tabs in front of the assignment withhold the fix" | RH5111-007 is retired | Remove the sentence. The sentence in front of it (the anchor's column is the one behind the author's spacing) then holds without an exception. No pointer to SHARED-FIX-015 is needed, since it applies to every fix |
| 3 | `sdd/specs/formatter/pipeline.md`, FMT-PIPE-017, end of the paragraph on `FormatNodeInDocumentWithContextAsync` | A tab in front of the target is an exception to "leaves every gap as written", so a line can miss its anchor; the RH5111 fix "is withheld for the tabs RH5111-007 names" | No code fix passes such a tab any more, and RH5111-007 is retired | Replace the last two sentences with one: no caller passes a tab in the whitespace in front of the target, because it withholds the fix (SHARED-FIX-015), so this requirement does not decide the anchor's column for it. Drop RH5111-007 from `Uses`; SHARED-FIX-015 is there already |
| 4 | Same requirement, second bullet of the ways the layout differs | "the RH5111 fix of a variable declarator behind its type and a tab", which the preparation phase replaces with four spaces | That fix is withheld, so it is no example of the case | Remove the declarator clause. The parameter and the enum member remain as examples, and the sentence on gaps written with spaces stays |
| 5 | `sdd/specs/analyzer/RH6025.md`, RH6025-004, `Why:` | "there is no code in which the fix would have to be withheld for what stands next to the comment" | A tab on the comment's other side, as in `a→/* c */+ b`, is reported by RH5601 and withholds the fix. The normative sentence is not affected: it speaks only of what the formatter supports | Add "apart from a tab (SHARED-FIX-015)" and SHARED-FIX-015 to `Uses`. The provider derives from `ReihitsuCodeFixProviderBase`, whose tab check is on by default, so no code change is expected. A test of RH6025 with a tab in the code is worth adding |
| 6 | `squad/deferred/rh5111-wrapped-link-behind-receiver-the-layout-moves.md`, *Output today*, last sentence | "For a tab in front of the assignment the fix is withheld (RH5111-007)" | Withheld for every reported tab in the file, by another requirement | Name SHARED-FIX-015 instead. The entry's own case, written with spaces, stays open |
| 7 | `sdd/changes/2026-12/comment-touches-code.md`, *What* ("A tab that indents a line withholds nothing") and the decision on the spacing in front of a part ("RH5111-007 states which tabs there withhold the fix") | The decision RH5111-007 recorded | Replaced by this run's change | Do not edit: a merged change doc is history. Record the replacement in our change doc, next entry |
| 8 | `sdd/changes/2026-12/operator-alone-on-line.md`, *What* | A branch of several lines indented with a tab withholds the RH5308 fix "(SHARED-FIX-013)" | The fix is still withheld, but by SHARED-FIX-015; for a tab in a string or a comment, it is now offered | Do not edit: history. The RH5308 and RH5302 specs that `main` changed say nothing about tabs |

Our own `sdd/changes/2026-12/tabs-withhold-fixes.md` needs, in the same step: RH5111-007 (retired), RH5111-006, FMT-PIPE-017, and RH6025-004 (wording) under *Affected requirements*, and RH5111-007 in the decision *This change replaces earlier decisions about tabs*. Its section 1 already covers the visible change. For the RH5111 fix behind a `?.`: tab-indented code had the fix and loses it; a tab inside a line had none and has none.

Outside the specs, for the other roles:

- `RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider`: the tab check and its documentation comment name RH5111-007 (decision 28).
- `RH5111AssignmentsMustHaveProperLineBreaksTabFixGuardTests`: every tag names RH5111-007, and a retired requirement must not be tagged. The tests that keep the fix with a tab in the code now expect no fix: `SpecExampleIndentingTabsAndATabInTheAssignmentKeepTheFix`, `WrappedReceiverIndentedWithTabsKeepsTheFix`, `TabInsideAnAssignmentThatIsNotBehindAConditionalAccessKeepsTheFix`, `InnerFixIsOfferedWhileATabWithholdsTheOuterFix`, and the rows of `TabElsewhereKeepsTheFix` whose tab is in the code. Judged by name and spec, not run.
- `squad/notes/2026-12-24-comment-touches-code.md` names the tab refusal: a run's note is history, no change.

Checked and still true: the tab statements in `region-formatting.md`, `tab-replacement.md`, `horizontal-spacing.md`, the `#region` example with tabs in `pipeline.md`, and `formatter-architecture.md` (all on what the formatter or its entry points do with a tab, not on when a fix is offered); RH7308's word separators and the white space of `element-documentation.md` and SHARED-TOUCH-001 (diagnostics). No rule page `main` added or changed says anything about a tab, and `documentation/rules/general-notes.md` stays right for RH6025.

## Changed requirements
_None in this step._

## Examples for the tests
_None in this step._

## Examples checked
_None: no example was written or changed, and nothing is built in this step._

## Output questions
_None._ The maintainer's answer on the complete list of exceptions decides entries 1 to 5.

## Internal choices
- Entry 1: retire RH5111-007 rather than reduce it to its third bullet, which SHARED-FIX-015 already states.
- Entry 3: keep one sentence on the undecided tab rather than none, so nobody reads "leaves every gap as written" as covering a tab the preparation phase replaces.
- Entry 5: change only the `Why:`; the alternative is to leave it, since SHARED-FIX-015 applies to every fix anyway.

## Follow-up candidates
_None._
