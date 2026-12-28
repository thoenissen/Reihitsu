Role: implementer
Commit: a8ab7dc7857567c5e23c8386928dba71f24c6a35
Verdict: tests pass

The production change is in the commit that adds this handover. The prompt carried no intended fix or suspected cause.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixProvider.cs` | New private `WouldMoveUnclosedAttributeValue`: the last top-level element is an empty element whose last attribute is a text attribute with a written opening and a missing closing quote, and the last block changes its position. `RegisterCodeFixesCoreAsync` registers no fix then | RH8309-010, SHARED-FIX-003 |
| same | The stable sort of the blocks moved from `CreateReorderChanges` into the private `SortBlocks`, which the new check reads too, so "moves" is decided by the sort the fix applies | RH8309-004, RH8309-009 |

The check relies on 01-skeptic.md's statement that such an element is always the last top-level node of its comment.

## Policy owners

- Rank and order of the elements: `rg -n "OrderBy\(.*[Rr]ank|GetCanonicalElementRank" src` finds `XmlDocumentationElementOrderingUtilities` as the owner of the rank, read by the RH8309 analyzer and this provider. The sort of the blocks is in this provider only (`SortBlocks`).
- Unclosed quotes: `rg -n "StartQuoteToken|EndQuoteToken" src` finds, besides this provider, only `DocumentationText`, which reads a value. `DocumentationCommentCodeFixUtilities.IsRepairedTag` decides the wider SHARED-DOC-029 question and is unchanged.

## Production diff size

1 file changed, 41 insertions(+), 6 deletions(-). No new type or public member.

## Deleted special cases

_N/A._

## Tests run

All in Debug.

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8309"`, on the original provider: 33 failed, the rows 03-test-implementer.md marks red. This run came after the first run with the change, with the original file put back for it.
- The same with the change: 171 passed, 0 failed.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH8309"`: 3 passed, 0 failed (Analyzer project; the filter matches nothing in the Formatter project).

`scripts/format.sh` was run on the changed file. The Release build was not run.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._
