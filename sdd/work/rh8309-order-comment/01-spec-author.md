Role: spec author
Commit: f0f9dc430d57f266fcf6298c86d1fbdc7f01f28a
Verdict: text written

## Changed text
The comment at the start of `CreateReorderChanges` in `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixProvider.cs` named `<inheritdoc>`, `<seealso>`, and `<include>` as unknown elements; `XmlDocumentationElementOrderingUtilities.CanonicalElementOrder` lists all three. It now says that the elements `CanonicalElementOrder` lists are reordered and every other element, such as a custom one, keeps its position, as RH8309-002 and RH8309-004 state. The issue names the method `ReorderElements`; the comment stands in `CreateReorderChanges`.

The other RH8309 comments in the analyzer, the code fix, and the test class that mention unknown or custom elements were searched for; none names a canonical element as unknown.

## Proof
- `scripts/verify-text-only.sh --head worktree`: `TEXT-ONLY PROOF: PASS — base=6890905 head=worktree — 2 changed file(s) (1 non-compiled, 1 C# comment/layout-only); xml-doc impact: none`
- `scripts/lane-check.sh docs --head worktree`: `LANE CHECK: confirmed — claimed docs, diff needs docs`
- `scripts/format.sh` on the file: `Formatted 0 of 1 file(s).`
- No build or test was run by this role.

## Changed requirements
_None._ No intended behavior changes, so no spec diff and no change doc.

## Examples for the tests
_None._

## Examples checked
_None._

## Output questions
_None._

## Internal choices
- The comment points to `CanonicalElementOrder` instead of listing elements; the alternative, listing the canonical elements, would go stale when the order changes.

## Follow-up candidates
_None._
