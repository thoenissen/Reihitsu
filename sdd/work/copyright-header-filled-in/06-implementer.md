Role: implementer
Commit: f95a7e90
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Data/CopyrightHeaderTemplateResolver.cs` (+63 −1) | New `IsCommentHeader`, the one owner of the check: the two forms, and for the `/* */` form a parse of the text (`HoldsOnlyComments`). New overload `ResolveHeader(configuration)`, which fills in the settings and leaves `{fileName}` as written | RH0001-006 |
| `src/Reihitsu.Analyzer/Data/ConfigurationManager.cs` (+1 −28) | Validates the filled-in header with `IsCommentHeader`; the private `IsSupportedCopyrightHeader` and an unused `using` are removed | RH0001-006 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderCodeFixProvider.cs` (+14 −16) | Fills in the header when the fix is registered and registers nothing when it is no comment header; the registered action receives that header instead of reading the configuration again. The early returns for a missing configuration or an empty header are covered by the same condition | RH8402-005 |

## Policy owners
- "Is this filled-in text a comment header": `rg -n 'StartsWith\("(//|/\*)' src --glob '*.cs'` finds `CopyrightHeaderTemplateResolver.IsCommentHeader` only; the other hits (`RegionDirectiveUtilities`, `DocumentingCommentUtilities`) decide other questions. `rg -n 'IsCommentHeader'` shows its two callers, `ConfigurationManager` and the RH8402 code fix.
- Filling in placeholders: `rg -n 'ResolveHeader\(' src --glob '*.cs'` finds one implementation; the new overload calls it.

## Production diff size
3 files changed, 78 insertions(+), 45 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
Debug. On the unchanged production code, the first command gave 36 failed, 455 passed of 491, as `05-test-implementer.md` says. After the change:

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH0001ConfigurationFile|FullyQualifiedName~RH8402FileMust"`: 491 passed
- `scripts/test.sh --project architecture`: 368 passed
- `scripts/test.sh --project cli --filter "FullyQualifiedName~Configuration"`: 91 passed
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~CodeFixRunCommandConfigurationTests"`: 15 passed

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
