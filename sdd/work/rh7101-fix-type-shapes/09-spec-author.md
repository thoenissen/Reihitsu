Role: spec author
Commit: e1f600c6
Verdict: spec written

Repair round 1. The lead decided auditor finding 1 (`08-auditor.md`) with option (b) (`00-lead.md`, Decisions taken, row 6). The spec now says what the context fixes do. My prompt carried that decision. I followed it as the lead's routing, and it carried no suspected cause or hoped-for verdict beyond that. The source doc comment of `ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)` goes to the cleaner, so it is not touched here.

Edits (text only, no requirement added or removed):
- `sdd/specs/shared/code-fixes.md`, SHARED-FIX-010, context bullet. Old wording: every fix through `FormatNodeInDocumentWithContextAsync` asks the target and the context together. New wording: such a fix asks about the context (FMT-UNSUP-002). Only where the field split splits the target (FMT-PIPE-029) does it ask the target and the context together (FMT-UNSUP-007), because for such a target that entry point gives the phases the context without the members FMT-PIPE-039 leaves out. This matches the callers. RH7101 uses the pair form. RH5111 (`GetFormattingContextNode`), RH3208 (`ExpressionBodyToBlockCodeFixProviderBase{TNode}.GetFormattingInput`), and `FluentChainCodeFixHelper.IsFormattingRefused` ask the single-node form with the context. None of them passes a target the split splits (change doc, Alternatives considered, "Change the context entry point for every target").
- Same spec, `Uses` row: added FMT-PIPE-029, which the bullet now references. `UsesListsExactlyTheReferencedRequirements` requires it.
- `sdd/specs/formatter/unsupported-syntax.md`, FMT-UNSUP-007, the sentence on the inputs fixes pass. It said "the node, or the target and the context". It now says "the node or the context a fix formats, or, where the field split splits the fix's target, the target and the context". This is the same claim, repaired the same way.
- Checked and left alone: the change doc `sdd/changes/2026-12/rh7101-fix-type-shapes.md` (Accepted). Its statements about the query name only "the fix", meaning RH7101, so they stay true. The RH7101 spec and FMT-PIPE-039 speak only of RH7101 or of a split target.

`scripts/test.sh --project architecture`: 302 passed, 0 failed.

## Changed requirements
- SHARED-FIX-010 — A fix whose formatting the formatter refuses is withheld — clarified (context bullet)
- FMT-UNSUP-007 — The formatter answers whether it refuses a node — clarified (sentence on the inputs fixes pass)

## Examples for the tests
_None._ No example changed, and no visible behavior changed.

## Examples checked
_None changed._ The edits touch no example.

## Output questions
_None._

## Internal choices
- I wrote the context bullet as "the context, and, where the split splits the target, the target and the context together". The alternative was to allow either query form for every context fix. I rejected it because the auditor's point is that the spec should name one form per case.

## Follow-up candidates
_None._

Memory: I used none and wrote none.
