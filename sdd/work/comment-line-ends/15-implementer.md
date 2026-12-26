Role: implementer
Commit: 6824e9d plus this commit
Verdict: tests pass

Repair round 2: finding 1 of `12-auditor.md` (rows 14 and 15 of `Decisions taken`). The prompt's copied background messages were not used; the answers come from `00-lead.md`.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `Pipeline/DocumentationComments/Utilities/DocCommentElementNormalizer.cs` | `StartsBesideStartTag`: the content starts beside the start tag only when `LineEndingUtilities.TrimLineEnds` leaves something behind the tag on its line. `BuildReplacement` and `NeedsLineAlignmentNormalization` both ask it | FMT-DOC-009, FMT-DOC-010, FMT-DOC-016 |
| `Pipeline/DocumentationComments/DocumentationCommentFormattingPhase.cs` | `LayOutElement`, the entry point of the RH8305 and RH8307 fixes, removes the whitespace at the end of the element's lines before it lays the element out, also when nothing is rebuilt | FMT-PIPE-032, RH8307-004 |
| `ReihitsuFormatter.cs` | Summary of `FormatDocumentationElementInDocumentAsync` only | FMT-PIPE-032 |
| `KeptDocumentationComments.cs`, `RawStringLineShifts.cs`, `TriviaListUtilities.cs` | Row 15: `KeptDocumentationComments.ChangeText` is deleted; `MoveLineInsideTrivia` calls `TriviaListUtilities.ChangeText` for settled comments and disabled text | - |

`DocumentationCommentUtilities.GetContentSpan` is unchanged, so what RH8307 reports is unchanged.

Row 15: the two did not differ on purpose. A settled comment is an ordinary comment without structure, so the shared method builds it the same way and keeps its annotations. The disabled text in `MoveLineInsideTrivia` was a third copy; it now keeps its annotations too, which the copy dropped.

## Policy owners
- Whitespace at the end of a comment's line — `rg 'TrimLineEnds|SyntaxFacts\.IsWhitespace' src`: `LineEndingUtilities.TrimLineEnds`; the new check and `LayOutElement` call it.
- Content of an element — `rg 'GetContentSpan\(' src`: `DocumentationCommentUtilities.GetContentSpan`; consumers are the RH8307 analyzer and `DocCommentElementNormalizer`, which alone applies the end-of-line condition of FMT-DOC-009.
- Changed text of a comment or disabled text — `rg 'SyntaxFactory\.(DisabledText|Comment)\(' src/Reihitsu.Formatter`: `TriviaListUtilities.ChangeText`. The other hits create a trivia of another kind or from other parts (`KeptDocumentationComments.CreateOrdinaryComment`, `KeptParts`) or belong to directives (`CleanupPhase`).

## Production diff size
Run: 17 files changed, 413 insertions(+), 115 deletions(-). This round: 6 files changed, 44 insertions(+), 29 deletions(-), net +15. No new type, no new public member.

## Deleted special cases
_N/A._

## Tests run
All in Debug.
- Before the change: `DocumentationInvisibleCharacterTests` and `ReihitsuFormatterDocumentationElementTests` 28 of 60 failed; RH8305 and RH8307 20 of 195 failed, as `14-test-implementer.md` says.
- After it:
  - formatter, `--filter` on `Documentation`, `RawString`, `Hole`, `IndentationRewriter`, `TabReplacement`, `CommentLineEnd`, `DisabledText`, `Cleanup`, `ReihitsuFormatterNode`, `TriviaListUtilities`: 3637 of 3637 passed;
  - analyzer, `RH83` and `DocumentationComment`: 1567 of 1567;
  - core, `DocumentationCommentUtilities` and `LineEnding`: 107 of 107;
  - architecture: 368 of 368.
- Two documentation comments were reworded after these runs; the build has no warnings, and the 60 tests of the first line pass on the final code.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
