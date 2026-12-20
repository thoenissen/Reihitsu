# The documentation-comment phase keeps a private copy of the shared "source character" test

| | |
|---|---|
| Kind | cleanup |
| Component | formatter documentation-comment phase, `DocumentationCommentUtilities.IsWrittenBehindSource` |

## Input

- `src/Reihitsu.Formatter/Pipeline/DocumentationComments/DocumentationCommentFormattingPhase.cs`: `HasOwningLeadingSourceOnSameLine` tests each character with `char.IsWhiteSpace(character) == false && character != '\uFEFF'`.
- `src/Reihitsu.Core/DocumentationCommentUtilities.cs`: `IsWrittenBehindSource` holds the shared test, `char.IsWhiteSpace(character) == false && character != ByteOrderMark`.

The phase's method reads only the part of the line that overlaps the owning token's leading trivia; only the character test is the copy.

## Output today

The two character tests agree, checked by reading both on `main` at `e2e198d0`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-10-25 | issue #1461 | #1456 |
