Role: implementer
Commit: c0d8e54
Verdict: tests pass

Repair round 2, finding 1 of `10-auditor.md` with decisions 7 and 8. `05-implementer.md` still holds for the analyzer. The prompt carried no intended fix; the auditor's suggestion was checked against the spec and the tests before it was used.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderCodeFixProvider.cs` | `EnsureHeaderIsSeparatedFromCode` and the call of `GetLeadingHeaderSpan` ask `LineEndingUtilities`; the private `EndsWithLineBreak` is deleted; XML summary rewritten | RH8402-005, RH8402-006 |
| `src/Reihitsu.Analyzer/Data/CopyrightHeaderTemplateResolver.cs` | `NormalizeLineEndings(string, string)` uses `LineEndingUtilities.WriteLineBreaks`; summary updated. The analyzer's comparison goes through the same method | RH8402-002, RH8402-005 |

## Policy owners

`rg -n "'\\\\r'|\"\\\\r|EndsWithLineTerminator|IsLineTerminator\(" src/Reihitsu.Analyzer src/Reihitsu.Analyzer.CodeFixes`

- What a line terminator is, and writing the line breaks of a text: `LineEndingUtilities`. RH8402's analyzer, code fix, and header resolver now all use it.
- Copy left next to them: `ConfigurationManager.IsSupportedCopyrightHeader` (RH0001), see *Disputed tests or scope*. The other hits belong to other rules.

## Production diff size

Run: 3 files changed, 20 insertions(+), 33 deletions(-). This round: 2 files changed, 8 insertions(+), 26 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

In Debug, with `scripts/test.sh --configuration Debug`:

- Before, `--project analyzer --filter "FullyQualifiedName~RH8402"`: 16 failed, 127 passed, as handed over.
- After, `--project analyzer --filter "FullyQualifiedName~RH8402|FullyQualifiedName~CopyrightHeader|FullyQualifiedName~RH0001"`: 374 passed, 0 failed; it includes every RH8402 test.
- `--project architecture`: 368 passed.
- Self-hosting tests not run: the round touches no rule page and no package README.

## Disputed tests or scope

No disputed test. Not taken in: `ConfigurationManager.IsSupportedCopyrightHeader` splits the configured header only at `\r` and `\n`. From reading, not run: it accepts `// a` + U+2028 + `b`, whose second line is no comment. The fix writes that line as code, before this round behind U+2028 and now behind a normal line break. This is what RH0001 accepts, not finding 1, and changing it would add an RH0001 problem.

## Architecture findings

_None._

## Follow-up candidates

- `cleanup`: the copy in `IsSupportedCopyrightHeader`, already in `squad/deferred/line-start-and-line-terminator-copies.md`. That entry's lines for the RH8402 code fix and `NormalizeLineEndings` are now done; the lead updates it at publishing.
