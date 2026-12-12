Role: spec author
Commit: f5686c4
Verdict: spec written

My prompt carried the lead's decision 12 and the fact that the repository's only `FormatNode` callers are the RH5401 and RH5419 fixes, which format properties and indexers. I checked that fact (`rg "FormatNode\(" src/Reihitsu.Analyzer.CodeFixes`), and I checked that RH5110 and RH5404 format through `FormatNodeInDocumentAsync` (RH5110 directly, RH5404 through `ConstructPartsCodeFixUtilities`). The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

- FMT-STRUCT-018 — An empty body with trivia keeps its braces — changed (narrowed).
  - The *Outside the formatted node* bullet now covers only the node-level entry points that see the document, `FormatNodeInDocumentAsync` and `FormatNodeInDocumentWithContextAsync`.
  - The bullet adds that `FormatNode` reads nothing behind the node (FMT-PIPE-012), so what follows the node's last token is decided as at the end of a file (FMT-PIPE-024).
  - The Why gains the reason and notes that no repository code fix formats an empty type through `FormatNode`.
  - The node-level example now names `FormatNodeInDocumentAsync`. A one-line counter-example follows it: `FormatNode` on the same attached class returns `class C<T>⏎    where T : class;`. That gives the qualifier an example on each side (FC-002).
- FMT-PIPE-024 — Node-level input facts are plain values — changed.
  - New table row *Followed by disabled text*: whether disabled text lies, in the document, in the leading trivia of the token behind the root's last token, the end-of-file token included. `FormatNode` gets none; `FormatNodeInDocumentAsync` reads it from the target and `FormatNodeInDocumentWithContextAsync` from the context. This matches `ReihitsuFormatterHelpers.ComputeFollowedByDisabledText` and its two call sites.
  - New entry in the decision list: the structural phase reads the fact for FMT-STRUCT-018, where the next token that stays lies behind the root.
  - The *What follows the root's last token* paragraph now names this fact as its one exception, with the reason, and says that for `FormatNode` the root is followed by nothing.
- Uses rows: `pipeline.md` gains FMT-STRUCT-018; `structural-transforms.md` gains FMT-PIPE-012 and FMT-PIPE-024.
- Change doc `sdd/changes/2026-12/type-semicolon-other-builds.md` (Accepted; wording only, nothing visible changes):
  - *Affected requirements* adds FMT-PIPE-024.
  - The *What* bullet for FMT-STRUCT-018 names the two entry points and says that `FormatNode` keeps its contract.
  - A new *What* bullet for FMT-PIPE-024.
  - The question-2 decision says the fixes format through `FormatNodeInDocumentAsync`.
  - No visible output change is added or removed.

## Examples for the tests

- FMT-STRUCT-018:
  - The `FormatNodeInDocumentAsync` example is unchanged in content and is already tested.
  - The `FormatNode` sentence is the converted text. Decision 12 says to drop the disputed test's `FormatNode` leg. The leg can be dropped, or its expectation can become `class C<T>⏎    where T : class;`. The second option tests the boundary; that choice belongs to the test implementer and the lead.

## Examples checked

- FMT-STRUCT-018 `FormatNode` sentence: `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~EmptyClassTargetKeepsItsBracesWhereDisabledTextBehindItLiesOutsideTheTarget"` on the current branch shows that `FormatNode` on the attached class gives `"class C<T>\n    where T : class;"`. That is the sentence's output.
- FMT-STRUCT-018 `FormatNodeInDocumentAsync` example: the content is unchanged since 04-spec-author.md, which checked it. The same test's `FormatNodeInDocumentAsync` leg passes (06-implementer.md).
- `scripts/test.sh --configuration Debug --project architecture`: Passed 282, Failed 0.

## Output questions

_None._ Nothing visible changes: the RH5110 and RH5404 results (answer 2A) come from `FormatNodeInDocumentAsync`, and the only callers of `FormatNode` format properties and indexers.

## Internal choices

- I added a one-line `FormatNode` counter-example to FMT-STRUCT-018 instead of only narrowing the bullet. FC-002 asks for an example on each side of a qualifier. The alternative was to state the narrowing without an example.
- I stated the new fact's exception in FMT-PIPE-024's *What follows the root's last token* paragraph instead of leaving that paragraph as it was. Left alone, the paragraph would contradict the new row. The alternative was a note under FMT-STRUCT-018 only.
- I did not change FMT-PIPE-012. Decision 12 keeps `FormatNode`'s contract as written.

## Follow-up candidates

_None_ new. The RH5404-003 wording candidate from 02-spec-author.md stands.
