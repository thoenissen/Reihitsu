Role: implementer
Commit: bf620cfa
Verdict: tests pass

Repair round 1.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Data/CopyrightHeaderTemplateResolver.cs` | `ResolveHeader` fills in the placeholders through the new private `FillInPlaceholders`: it fills in each setting's value on its own before inserting it, does not search the result again, and leaves a placeholder without a setting or inside its own value as written. New pattern `_fillablePlaceholderPattern`: a name is any text without a brace. Three summaries describe the new code | RH8402-010, RH8402-002, RH0001-006 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderCodeFixProvider.cs` | The comment on the withheld fix names RH8402-009 | - |

Comments that cite RH8402-005: `rg -n 'RH8402-005' src --glob '*.cs'` leaves two, on the line ending of the header and the line break behind it. RH8402-005 still states both.

## Policy owners
- Filling in placeholders: `rg -n 'ResolveHeader\(|FillInPlaceholders\(' src --glob '*.cs'` finds one implementation, in `CopyrightHeaderTemplateResolver`; its callers are the RH8402 analyzer, the RH8402 code fix, and `ConfigurationManager` (RH0001).
- What a placeholder's name is: two patterns in the same class. `_placeholderPattern` (identifiers only, unchanged) serves only RH0001's check for a missing setting; `_fillablePlaceholderPattern` serves the filling-in. They differ as today: the registered candidate of `10-spec-author.md` is that difference.

## Production diff size
Run: 3 files changed, 129 insertions(+), 55 deletions(-). This round: 2 files changed, 54 insertions(+), 13 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
Debug. Before the change, the first command gave 29 failed, 503 passed of 532, as `11-test-implementer.md` says. After it:

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH0001ConfigurationFile|FullyQualifiedName~RH8402FileMust"`: 532 passed
- `scripts/test.sh --project architecture`: 368 passed
- `scripts/test.sh --project cli --filter "FullyQualifiedName~Configuration"`: 91 passed
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~CodeFixRunCommandConfigurationTests"`: 15 passed

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
