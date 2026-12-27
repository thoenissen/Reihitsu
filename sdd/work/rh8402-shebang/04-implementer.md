Role: implementer
Commit: caf740b
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Data/CopyrightHeaderTemplateResolver.cs` | New `GetHeaderStart(SourceText)`: the end of the first line, its line break included, when the file's first two characters are `#!`, otherwise 0 | RH8402-008 |
| `src/Reihitsu.Analyzer/Rules/Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer.cs` | Takes the first line break and the comparison from the text behind that position; the location stays at (1,1) | RH8402-002, -003, -004, -008 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderCodeFixProvider.cs` | The replaced span starts at that position and the trivia in front of it is left out; a `#!` line without a line break gets one. `EnsureHeaderIsSeparatedFromCode` is now `EnsureHeaderIsSeparated`, because it also separates the header from the `#!` line | RH8402-005, -006, -008 |

SHARED-FIX-017 needed no code: `ReihitsuCodeFixProviderBase` compares the result and withholds the fix.

## Policy owners
- Where the header starts: `rg -n "CopyrightHeaderTemplateResolver|'#' *&&|ShebangDirective|\"#!" src` finds one owner, `CopyrightHeaderTemplateResolver.GetHeaderStart`, called by the analyzer and the fix (lead's decision 2).
- What ends a line: `LineEndingUtilities.IsLineTerminator` and `SourceText.Lines`, both reused.
- The line ending the header is written in: `LineEndingUtilities.DetectEndOfLine` on the whole file, unchanged.

## Production diff size
 3 files changed, 58 insertions(+), 27 deletions(-). No new type; one new method on an internal class.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH8402"`: failed 28, passed 157, total 185, as handed over.
- After it, the same with `--filter "FullyQualifiedName~RH8402|FullyQualifiedName~RH0001"`: failed 0, passed 427.
- `scripts/test.sh --configuration Debug --project architecture`: failed 0, passed 368.

`scripts/format.sh` and the Release build were not run; they are the cleaner's.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
