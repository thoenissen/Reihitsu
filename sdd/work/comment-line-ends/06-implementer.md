Role: implementer
Commit: f331130b plus this commit
Verdict: test disputed

Two tests fail, both because of the test (*Disputed tests or scope*). Every other test I ran passes. The prompt's copied background messages were not used; the answers come from `00-lead.md`.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/LineEndingUtilities.cs` | `TrimLineEnds`, the one removal of whitespace at the end of a text's lines; `WriteLineBreaks`; `KeepsDisabledText`, the search for the openings; `GetTriviaWithLineBreaksInText` and `GetLineBreaksInText`, which `DetectEndOfLine` now counts. `NormalizeLineEndings` stays as it is for RH5604 | FMT-CLEAN-012, FMT-CLEAN-013, FMT-PIPE-007, FMT-PIPE-043, SHARED-FIX-008 |
| `src/Reihitsu.Core/DocumentationCommentUtilities.cs` | A line with only whitespace behind `///` becomes a bare `///`. `NormalizeExteriorSuffix` keeps accepting one space for RH8301 | FMT-DOC-006 |
| `Pipeline/Cleanup/CleanupPhase.cs` | `CleanTextLineEnds` for comments of every kind and disabled text; the static `Execute(root, token)` is gone, because the phase now reads the context | FMT-CLEAN-012, FMT-CLEAN-013, FMT-PIPE-043 |
| `Pipeline/LineEndings/LineEndingNormalizationPhase.cs` | Rewrites the line breaks in block comments and, where allowed, in disabled text | FMT-EOL-005, FMT-EOL-006 |
| `Pipeline/Core/Utilities/TriviaListUtilities.cs` | `ChangeText`, which rebuilds a comment or disabled text with a changed text | FMT-CLEAN-012, FMT-EOL-005 |
| `Pipeline/DocumentationComments/Utilities/DocCommentElementNormalizer.cs` | A rebuilt element has no whitespace at the end of any line, tags included | FMT-DOC-008, FMT-DOC-011, FMT-PIPE-032 |
| `Utilities/TargetWriteBackUtilities.cs`, `ReihitsuFormatter.cs` | The comment behind a target loses the whitespace and gets the detected line ending, also at the end of the document; the three node-level contexts set `NormalizesDisabledText = false` | FMT-PIPE-010, FMT-PIPE-043 |
| `Data/FormattingContext.cs` | `NormalizesDisabledText`, `true` by default | FMT-PIPE-043 |
| `RH5604…Analyzer.cs` | The line breaks inside comments and disabled text count when deciding whether a file is mixed | RH5604-001, RH5604-006 |
| `CopyrightHeaderTemplateResolver.cs`, `RH8402…Analyzer.cs` | The header is trimmed behind the placeholders; the comparison skips whitespace at the end of the file's lines | RH8402-002, RH8402-003, RH8402-005 |
| `ReportedCommentLineUtilities.cs`, `ReihitsuCodeFixProviderBase.cs` | Both texts are compared without the whitespace at the end of their comments' lines | SHARED-FIX-017 |
| `sdd/formatter-architecture.md` | The cleanup row names the new method and the shared helper | - |
| `CleanupPhaseTests`, `CleanupPhaseWholeFileTests`, `CleanupPhaseTrailingDirectiveAtEndOfFileTests`, `CleanupPhaseDirectiveLineEndCostTests`, `CommentLineEndCostTests` | Only the call: `CleanupPhase.Execute(root, token)` became a whole-document run with a context, as `05-test-implementer.md` allows. No input or expectation changed | - |

Row 5 of *Decisions taken* is carried out: the cleanup phase, the write-back, the documentation-comment phase, RH8402, and the SHARED-FIX-017 comparison all call `LineEndingUtilities.TrimLineEnds`. No new type.

## Policy owners
- Whitespace at the end of a comment's line — `rg 'SyntaxFacts\.IsWhitespace' src`: `LineEndingUtilities.TrimLineEnds`; `CleanupPhase.TrimEnd(string)`, which finds where a directive's content ends (FMT-CLEAN-011, unchanged; its comments now go through `TrimLineEnds`); and RH8402's comparison, which skips such whitespace in the file without copying the file.
- Which line breaks count — `rg 'DetectEndOfLine|GetLineBreak' src`: `LineEndingUtilities` alone; `ReihitsuFormatterHelpers.DetectEndOfLine` delegates to it.
- Openings of a string that spans lines — `rg 'KeepsDisabledText' src`: `LineEndingUtilities` alone.

## Production diff size
14 files changed, 370 insertions(+), 87 deletions(-): net +283, much of it XML documentation. No new type. New public members in `Reihitsu.Core`: `TrimLineEnds`, `WriteLineBreaks`, `KeepsDisabledText`, `GetTriviaWithLineBreaksInText`, `GetLineBreaksInText`.

## Deleted special cases
_N/A._

## Tests run
- Before the change, on the Release build of the test implementer's commit: formatter 139 failed, 1126 passed; analyzer 34 failed, 2042 passed, as `05-test-implementer.md` says.
- After it, in Debug:
  - formatter, the changed classes and those for cleanup, comments, regions, the pipeline, and the node-level entry points: 8427 of 8428 passed, with the first disputed assertion switched off for that run only; the second assertion of that test passed.
  - formatter, every class whose file holds a foreign line break, disabled text, or whitespace at a line's end: 7167 of 7169 passed; the two failures are the disputed tests.
  - analyzer, the changed classes and those of the affected fixes: 6309 of 6309; the classes selected as in the previous line: 16677 of 16677.
  - core 1195 of 1195; architecture 368 of 368; cli (`Trace`, `Format`) 296 of 296.
- `scripts/format.sh --force`, two passes: the skeptic's XML fixture extended by disabled branches, `/** */`, and comments that document nothing, under LF and CRLF, the comment-only `\r\n` file, and `/* a␍⏎   b */ enum E { A }`. The second pass changes nothing, and LF and CRLF give the same lines.

## Disputed tests or scope
1. **`ReihitsuFormatterNodeTrailingLineEndTests.WhitespaceAtTheEndOfACommentBehindATargetThatEndsTheDocumentIsRemoved`, first assertion.** The input `class C { int _a; } // c···` holds no line break, so its CRLF variant is the same text as the LF one, yet `\r\n` is expected. FMT-PIPE-007 falls back to `Environment.NewLine` there, which is `\n` on Linux; no implementation can pass both variants. The whitespace is removed as asserted. An input with a line break in front of the class keeps what the test is for.
2. **`CommentBelowMultiLineTrailingBlockCommentTests.InsertsBlankLineWhenTrailingBlockCommentBreaksWithLineSeparator`** (existing, not in the test implementer's list). It expects a `U+2028` inside a `/* */` comment to stay. FMT-EOL-005 with FMT-EOL-001 rewrites it to the file's line ending. The blank line the test is about is inserted; only the expected `<LS>` is outdated.
3. **Scope, spec reading.** `private int _x, _y; /* c···⏎ d */ private int _z;` with the field split: FMT-PIPE-010 keeps a comment as it stands when code follows it on its line, so I left it, although FMT-PIPE-029 puts a line break behind it, and the next format removes the whitespace. Deduced from the code, not run. Cleaning it would be a one-line change in `WriteBackSplitFields` and needs a word in FMT-PIPE-010.

## Architecture findings
_None._

## Follow-up candidates
_None._
