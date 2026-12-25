Role: implementer
Commit: 76a3231
Verdict: tests pass

Repair round 2, code side: finding 1 of 17-auditor.md, members 3 and 4, within decision 24, and finding 2. The prompt and 17-auditor.md carry the form of the change; it is decision 24 of the lead, so it was followed.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/DocumentationComments/DocumentationCommentFormattingPhase.cs` | `BuildChanges`: behind a rebuilt element with a tag that spans lines, the elements that start on its last line wait for the next round. So do the elements that start on the line on which a waiting element ends. `MaximumNormalizationRounds` is 64 instead of 16. `GetCandidate` and `GetLaidOutIndentation` are existing code, extracted for RH2009 | FMT-DOC-019, FMT-DOC-020, FMT-PIPE-004 |
| `src/Reihitsu.Formatter/Pipeline/DocumentationComments/Utilities/DocCommentElementNormalizer.cs` | New `HasTagSpanningLines` | FMT-DOC-019 |
| the phase again, XML documentation only | Finding 2: `<returns>`, `endOfLine` (three methods), and the summary of `NormalizeDocumentationComment` name the separation | - |

## Rounds

A wait costs a round. With the limit of 16, two rare shapes that settled in one run before this repair needed a second one: 16 chained elements (` and ` in between, each start tag on two lines, each joined), and 8 nesting levels with one wait each. The limit is therefore 64. It only stops a rebuild that would not end, and a round without changes still ends the loop.

Formatted twice with `scripts/format.sh`, LF only, nothing committed:

| Input | Settles in one run | Does not |
|---|---|---|
| Chain as above | 4 to 63 elements | 70 |
| Nested, one wait per level | 3 to 30 levels | 35 |
| Nested, wrapped start tags, no wait | 3 to 14 levels (more not tried) | - |
| 1500 generated comments, tags on one line | all; output identical to that before the repair | - |
| 1500 generated comments, with tags that span lines | all; 43 differ from before the repair (counted before the limit was raised) | - |

No text apart from white space and line-start `///` changed in any of them. The layout of the generated comments was not compared with the spec in full: 180 comments with wrapped tags hold an end tag that is indented differently from its start tag's line (212 before the repair), and the three looked at are elements that were not rebuilt (FMT-DOC-010). One example with a chained wait (`</note> and <note>First.` / `  Second.</note> and <note>Third.` / `Fourth.</note>`) was read and is right.

## Policy owners

`grep -rnE --include=*.cs "HasTagSpanningLines|GetLineIndentation|lineIndentations\[" src`

- Indentation of a comment line as written: `DocCommentElementNormalizer.GetLineIndentation` only (the method of that name in `UsingDirectiveOrderingUtilities` is about using directives).
- Indentation of a line as laid out, and the wait: `DocumentationCommentFormattingPhase.BuildChanges` only.

## Production diff size

- This repair: 2 files changed, 82 insertions(+), 22 deletions(-); net +60 lines, more than half of them documentation comments and the two extractions.
- `git diff --shortstat origin/main -- src`: 6 files changed, 345 insertions(+), 258 deletions(-); net +87 lines. No new type.

## Deleted special cases

_N/A._

## Tests run

In Debug, with `--filter`, after the last code change. Before the change: formatter 4 failed, analyzer 2 failed, as 19-test-implementer.md says.

- Formatter, `DocumentationComment`, `DocumentationMovedLine`, `DocCommentElementNormalizerTests`, `ReihitsuFormatterDocumentationElementTests`: 2047 passed, 0 failed.
- Analyzer, RH8304, RH8305, RH8307, RH5205: 219 passed, 0 failed.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.
- `scripts/build.sh` (Release): 0 warnings, 0 errors. `scripts/format.sh` on the changed folder: 0 of 3 files changed.

## Disputed tests or scope

- The higher round limit goes beyond the one condition of decision 24. No test covers it: with 16 the handed-over tests pass as well. A chain of 16 elements, formatted twice, would show the difference.

## Architecture findings

_None._

## Follow-up candidates

_None._
