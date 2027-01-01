Role: implementer
Commit: 286d6ba1830f6978971789553d1d376d329411cb
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Design/RH2005FieldsMustBePrivateCodeFixProvider.cs` | `IsNamedAttributeArgument`: a found reference that is the name of a named attribute argument withholds the fix, in a file with or without a conditional directive | RH2005-007, first case |
| same | `CanAnotherBuildSetFieldInAttribute`: in a file with a conditional directive, a field's name in an attribute's argument list inside the body counts when `=` follows it or a conditional directive stands in front of the next token | RH2005-007, second case |
| same | The filter for excluded code accepts, inside the body, a name that `=` or the end of its excluded text follows; outside, every name as before | RH2005-007, third case; RH2005-004 unchanged |
| same | `IsReferencedOutsideContainingTypeAsync` renamed to `IsPublicAccessNeededAsync`, its documentation rewritten; `HasConditionalDirective` extracted from `CanAnotherBuildRequireField`, whose behavior stays | - |
| `src/Reihitsu.Analyzer.CodeFixes/Core/ExcludedCodeUtilities.cs` | The optional filter of `HasExcludedCodeOccurrenceAsync` judges an occurrence by its disabled text and the token behind it, not the disabled text alone; the scan of one disabled text moved to `HasCountedOccurrence` | RH2005-007, third case |

The registration condition alone changes; the rewrite and the analyzer do not.

## Policy owners

- Names in excluded code: `rg -n "HasExcludedCodeOccurrenceAsync\(" src` and `rg -ln "ParseTokens\(" src`. One owner, `ExcludedCodeUtilities`, extended. Its other callers (RH2001, `CasingRenameSafetyUtilities`) use the overload without a filter and keep their results. The other `ParseTokens` uses are unrelated (`TokenSeparationUtilities`, `TriviaFreeMinifier`).
- "Is a conditional directive": `rg -n "Any\((SyntaxTriviaUtilities\.)?IsConditionalDirective" src`. One owner, `SyntaxTriviaUtilities.IsConditionalDirective`, reused; no whole-file helper existed elsewhere.
- Name of a named attribute argument: `rg -n "NameEquals|AttributeArgumentSyntax" src`. No shared helper decides the position.

## Production diff size

2 files changed, 115 insertions(+), 32 deletions(-). No new type, no new public member.

## Deleted special cases

_N/A._

## Tests run

Before the change, `FullyQualifiedName~RH2005`: 140 failed, 205 passed, as the test handover says. After it, all in Debug:

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2005|FullyQualifiedName~RH2001"`: 795 passed, 0 failed
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Casing|FullyQualifiedName~ExcludedCode|FullyQualifiedName~DisabledText"` (the casing renames share the helper): 1178 passed, 0 failed
- `scripts/test.sh --project architecture`: 375 passed, 0 failed

## Disputed tests or scope

- Scope: the change touches the shared helper `ExcludedCodeUtilities`, which the skeptic named as "may change". Only RH2005 uses the changed overload.
- Cost (FC-046, left open by the test implementer): the second case adds one walk over each body's nodes per reported field, only in a file with a conditional directive, and only when the fix is requested. Nothing is added to the analyzer.

## Architecture findings

_None._

## Follow-up candidates

_None._
