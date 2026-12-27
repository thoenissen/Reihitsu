Role: implementer
Commit: 66e8a2d
Verdict: tests pass

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer.cs` | `StartsWith`, now `StartsWithHeader`, compares the file's first lines, as many as the header has, for equality; a header that ends with a line terminator is still compared as a prefix, because its own line break ends its last line. XML summary and returns text updated | RH8402-003 |

The code fix is unchanged (RH8402-005, RH8402-006, SHARED-FIX-017 hold through the existing provider).

## Policy owners

`rg -n "StartsWith\(sourceText|CopyrightHeaderTemplateResolver|TrimLineEnds\(" src`, run before the rename:

- Header comparison: only the analyzer above.
- Header text and its line breaks: `CopyrightHeaderTemplateResolver`.
- White space at line ends, line splitting, and the final-terminator check: `LineEndingUtilities` (`TrimLineEnds`, `SplitLines`, `EndsWithLineTerminator`), all reused.

## Production diff size

`1 file changed, 12 insertions(+), 7 deletions(-)`; no new type.

## Deleted special cases

_N/A._

## Tests run

All in Debug, with `scripts/test.sh --configuration Debug`:

- Before the change, `--project analyzer --filter "FullyQualifiedName~RH8402"`: 27 failed, 99 passed, as handed over.
- After it, the same command: 126 passed.
- `--project architecture`: 368 passed.
- Self-hosting tests not run: the diff touches no rule page and no package README.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None new._
