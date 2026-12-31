Role: spec author
Commit: d2da06d5
Verdict: spec written

Decisions 33, 34, and 35. The prompt carried no intended fix beyond these.

## Changed requirements

- SHARED-USING-009 — Blocks with preprocessor directives among their directives, with text the parser skips, or with a conditional directive in front of them are not reordered — changed (title, statement, *Why*, examples): skipped text in the leading or trailing trivia of any token of the block decides; the exemption for the text in front of the first using directive is gone. A directive there without such text is still safe.
- FMT-SWITCH-010 — changed: the first condition reads the leading trivia only. No output changes.

FMT-UNSUP-027 and FMT-STRUCT-003 are unchanged; FMT-STRUCT-003 never named trailing trivia.

Change doc: `Affected requirements`, visible output change 16 (the case in front of the block, with before and after), `Special cases`, the decision about the using block, and the last alternative. The statement that `main` had no special case is corrected.

## Decision 34: who reaches the checks

- `ControlFlowBraceTransform` is created only by `StructuralTransformPhase`, and `SwitchCaseBraceRewriter` only by `SwitchCaseBracePhase`. Both phases are created only in `FormattingPipeline.CreatePhases`, behind `PrecheckPhase`. Every entry point that runs them (document, tree, node, node in document with and without context, kept parts, the CLI's trace command) uses that list; a run behind the wrap by width starts with the precheck again. `OrganizeUsingDirectivesInDocumentAsync` and `FormatDocumentationElementInDocumentAsync` run neither rewriter. No code fix calls either type.
- Tried on a disposable clone in which both trailing checks throw: 18,018 generated files (a directive or a group in the gaps of bodies, switches, lambdas, local functions, and initializers, with comments of each kind around it), 10,714 formatted outputs formatted again without parsing them, and 73,937 nodes through `FormatNode`: neither check throws. (13 nodes from files with a syntax error, given to `FormatNode`, failed with another exception in the indentation phase, `LineStartIndex.For`, unrelated to the checks: an expression whose left operand is missing. Only the fixes of RH5401 and RH5419 call `FormatNode`; run on `main` with a missing left operand, neither is offered, so it is not a candidate.) 4,492 formatter tests about braces, switches, directives, skipped text, structural transforms, and kept parts pass on it. Control: each phase run alone, without the precheck, on its input with skipped text throws, and the entry point refuses that input.

Deleted: the trailing-trivia check in `ControlFlowBraceTransform.CanWrap`; the trailing-trivia check in `SwitchCaseBraceRewriter.SectionCarriesDirectives`, with the words in FMT-SWITCH-010. The leading-trivia checks in both stay.

Checked and kept, added to the list: `ModifierOrderingCodeFixProviderBase.ReorderingWouldDropCommentOrDirective`, `ModifierOrderingUtilities.TryWriteModifiersInOrder`, `StatementBracesCodeFixProviderBase.TryCreateChanges`, `EmptyTypeDeclarationSemicolonAnalysisUtilities`, `PrecheckPhase.FindDirectiveInFieldDeclaration`. `UsingDirectiveOrderingSafety.CanSafelyReorder` stays as before, with the wider condition.

## Decision 35

The change doc names `HeaderElementGapUtilities.HoldsSkippedText`. No spec named the method, and no code-owner row changes. The implementer moves the method; the doc names its new place.

## Examples for the tests

SHARED-USING-009: the example with the text in front of the first directive below `#pragma foo`; the one below a malformed reference and a blank line (documentation mode `Diagnose`); the canonical block with the text in front, which RH7207 does not report; and the two other sides without skipped text.

Tests that pin the removed exemption need a new expected value: `SkippedTextOutsideTheBlockOrInsideADocumentationCommentIsSafe` and `SpecExampleBlockBehindSkippedTextAtTheStartOfTheFileIsReportedAndFixed`.

## Examples checked

"After" is a clone of the branch with the condition of decision 33, "before" a clone of `origin/main` (368f1a38); in both, the fixture runner parses with the documentation mode `Diagnose`. `scripts/apply-fix.sh` with RH7203 and RH7207, LF and CRLF:

- SHARED-USING-009, text below `#pragma foo` in front: reported, no fix offered; before, fixed. Compiles.
- SHARED-USING-009 and visible output change 16, text below the malformed reference: reported, no fix offered; before, the result shown in change 16, status `invalid-result`. `scripts/compile-fixture.sh`, which has no option for the mode, reports CS1022 for the input: parsed only there; with `Diagnose` it has no error.
- SHARED-USING-009, canonical block with the text in front: not reported; before, reported by RH7207. Compiles.
- SHARED-USING-009, other sides (`#pragma foo` in front, the malformed reference in front, `#pragma foo` behind): reported and fixed as shown. All three compile.
- The other examples of SHARED-USING-009 and FMT-SWITCH-010 are unchanged.
- `scripts/test.sh --project architecture`: 375 passed.

## Output questions
_None._

## Internal choices

- The deleted checks of `main` stand in `Deleted` apart from those this change wrote and removed. Alternative: one list.
- `Checked and kept` names the checks that also find a directive in trailing trivia, not every method that reads trailing trivia.

## Follow-up candidates
_None._
