Role: implementer
Commit: 07a1ea9 plus this commit
Verdict: tests pass

Carries out batch 4 of `Maintainer answers` and row 18 of `Decisions taken`. The background messages copied into the prompt were not used; the answer comes from `00-lead.md`.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `Reihitsu.Core/LineEndingUtilities.cs` | `TrimLineEnds` takes whitespace as Unicode defines it (`char.IsWhiteSpace`, line terminators excluded), so `U+FEFF` and `U+001A` are text without being named | FMT-CLEAN-012, FMT-CLEAN-013 |
| `Pipeline/Cleanup/CleanupPhase.cs` | The end of a directive's message or comment is trimmed with the phase's own `TrimEnd` again, as on `origin/main` | FMT-CLEAN-011 |
| `Pipeline/DocumentationComments/Utilities/DocCommentElementNormalizer.cs` | `StartsBesideStartTag` is deleted; both callers compare the line of `GetContentSpan` again, as on `origin/main` | FMT-DOC-009, FMT-DOC-010 |
| `RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer.cs` | `StartsWith` trims the file's first lines, as many as the header has, with `TrimLineEnds` and compares them. The character loop with its own definition of whitespace is gone | RH8402-002, RH8402-003 |

What stays of 5755e41, because it is needed without the two characters:

- `DocumentationCommentFormattingPhase.LayOutElement` removes the whitespace at the end of the element's lines first, with its summary and that of `FormatDocumentationElementInDocumentAsync`. FMT-PIPE-032 demands it for ordinary whitespace; `CanonicalElementLosesTheWhitespaceAtTheEndOfItsLines` checks it with three spaces.
- Row 15: `TriviaListUtilities.ChangeText` is the one owner; `RawStringLineShifts` calls it.

RH8402: the alternative was a public predicate in `LineEndingUtilities` for the loop. Comparing trimmed lines needs no new member and leaves one definition.

## Policy owners
- Whitespace in the text of a comment and in disabled text — `rg 'TrimLineEnds|SyntaxFacts\.IsWhitespace' src`: `LineEndingUtilities.TrimLineEnds`. The remaining uses of `SyntaxFacts.IsWhitespace` are about code, directive lines (`CleanupPhase.TrimEnd`), and the end of the file (RH5603), all as on `origin/main`.
- Content of an element — `rg 'GetContentSpan\(' src`: `DocumentationCommentUtilities.GetContentSpan`, for the RH8307 analyzer and the normalizer, now without a further condition.

## Production diff size
Run: 17 files changed, 376 insertions(+), 120 deletions(-). This change: 4 files changed, 10 insertions(+), 52 deletions(-).
No new type, no new public member in this change.

## Deleted special cases
_N/A._ No shape was declared unsupported.

## Tests run
- Before the change (Release build of 07a1ea9): 6 of 155 formatter tests and 6 of 239 analyzer tests failed, as `21-test-implementer.md` says.
- After it, in Debug, without build warnings:
  - formatter, `--filter` on `Documentation`, `RawString`, `CommentLineEnd`, `DisabledText`, `DirectiveLineEnd`, `Cleanup`, `ReihitsuFormatterNode`, `TriviaListUtilities`, `LineEnding`, `ByteOrderMark`, `KeptDocumentation`: 3435 of 3435 passed;
  - analyzer, `RH83`, `RH84`, `DocumentationComment`, `CommentLineEnd`, `ReportedCommentLine`, `CopyrightHeader`, `RH5604`: 1737 of 1737;
  - core, `LineEnding` and `DocumentationCommentUtilities`: 107 of 107;
  - architecture: 368 of 368.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
