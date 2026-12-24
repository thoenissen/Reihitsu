# What counts as a `/** */` comment by its text is stated in several places

| | |
|---|---|
| Kind | cleanup |
| Component | `DocumentingCommentUtilities.IsMultiLineDocumentationText` and the specs that state the same rule |

## Input

- `src/Reihitsu.Core/DocumentingCommentUtilities.cs`, `IsMultiLineDocumentationText`, which `IsDocumentationComment` uses also where the parsed tree already holds the compiler's reading
- `sdd/specs/shared/comment-placement.md`, SHARED-COMMENT-001, its clause for documentation comments that are not parsed
- `sdd/specs/shared/empty-type-declarations.md`, the requirement that withholds the fix for a documentation comment in front of the semicolon
- `sdd/specs/analyzer/RH7501.md`, RH7501-004
- `sdd/specs/analyzer/RH5104.md`, RH5104-009, which follows the compiler
- `src/Reihitsu.Core/CommentTouchUtilities.cs` and `sdd/specs/shared/comment-spacing.md`, SHARED-TOUCH-001, which follow the compiler too

## Output today

The copies disagree on a comment that starts with `/***`. The compiler, RH5104-009, and SHARED-TOUCH-001 read it as an ordinary comment; the other places take it for documentation, because its text starts with `/**`. The test `NoCodeFixWhenADelimitedCommentThatStartsWithThreeStarsStandsAtTheBreak` pins that reading for RH7501, so aligning the copies changes what RH7501 offers. Checked by reading the places and by running RH5034 and RH5104 on such comments; [`three-star-comment-taken-for-documentation.md`](three-star-comment-taken-for-documentation.md) holds the visible result.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | rh5104-comment-kinds | #2441 |
| 2026-12-24 | comment-touches-code | #2451 |
