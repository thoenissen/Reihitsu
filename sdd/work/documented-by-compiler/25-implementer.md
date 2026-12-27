Role: implementer
Commit: 0df1f9a
Verdict: tests pass

Repair round 1: decisions 22 and 23, findings 1 to 3 of 22-auditor.md. Decision 25 needed no code. My prompt carried no suspected cause.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `Analyzer.CodeFixes/Core/DocumentationCommentCodeFixUtilities.cs` | `CanRemoveElement` withholds the fix when the leading trivia holds more than one documentation comment and one of them does not document the declaration or is a `/** */` comment. It no longer takes the source text and the tag name. `GetTextWithoutElements` and the simulation of the trivia left are deleted | SHARED-DOC-028, decision 22 |
| `Analyzer.CodeFixes/Rules/Documentation/RH8107…`, `RH8202…CodeFixProvider.cs` | call it with two arguments; the source text they read only for it is gone | RH8107-006, RH8202-003 |
| `Analyzer/Core/PartialTypeDocumentation.cs` | `Create` decides the group once per type; `IsPrivate` replaces the list `Modifiers` | SHARED-DOC-002, decision 23 |
| `Analyzer/Core/DocumentationAnalysisUtilities.cs` | `MatchesAccessibilityGroup` reads `IsPrivate`; `IsPurePrivateDeclaration` is `internal` for `Create` and stands with the internal methods, body unchanged | same |

No other helper lost its last caller: `GetDocumentingTags`, `GetFirstDocumentingIndex`, and `IsExteriorOnly` have others.

## Timing of finding 3

RH8002 on one `public partial class` in one file, with the auditor's harness outside the repository, Debug builds, nothing else of mine running. Median of three processes, cold / warm run in ms, range over all six runs in brackets.

| Parts | Before | After |
|---|---|---|
| 1,000 | 289 / 324 (220 to 434) | 223 / 288 (194 to 319) |
| 8,000 | 5,791 / 5,917 (5,639 to 6,792) | 4,346 / 4,414 (3,907 to 5,183) |

At 1,000 parts the difference is within the noise. At 8,000 parts the change saves about 1.5 s, but the rule stays slower than on `main`, which took 2,983 / 2,306 ms (2,267 to 3,086) in its Release build in the same session. The branch before this change took 6,399 to 8,523 ms in Release, so Debug does not explain the gap. I did not profile the rest. By reading, `PartialTypeDocumentation.Get` calls `GetDeclaredSymbol` and `DeclaringSyntaxReferences` for every part, the two Roslyn calls that finding 3 measured at 767 and 600 ms for 8,000 parts. I left them, because decision 23 covers the group only.

## Policy owners

`rg -n 'CanRemoveElement\(|IsPurePrivateDeclaration\(|\.IsPrivate\b|GetDocumentingComments\(' src -g '*.cs'`

- Which comments document a declaration: `DocumentingCommentUtilities.GetDocumentingComments`, reused.
- Whether the removal fix is offered: `CanRemoveElement`, one owner, one call in each of the two providers.
- Private group: `IsPurePrivateDeclaration`, one owner; called for a partial type from `Create` and for every other declaration from `MatchesAccessibilityGroup`.

## Production diff size

From the merge base with `origin/main`, `src`: 38 files changed, 1056 insertions(+), 561 deletions(-). This round: 5 files changed, 59 insertions(+), 146 deletions(-). No new type.

## Deleted special cases

_N/A._ The run declares no shape unsupported; the prediction decision 22 names is deleted.

## Tests run

One Debug build of the solution, and a second one after I removed a `using` the first one warned about (0 warnings, 0 errors). Then at the same time, with `--configuration Debug --no-build`:

- `--project analyzer` with the filter of 18: 3092 passed, 0 failed; it includes the 35 tests that 24 reports as failing. I did not run them before the change
- `--project core`: 1226 passed, 0 failed
- `--project cost --filter "FullyQualifiedName~Documentation"`: 38 and 2 passed, 0 failed
- `--project architecture`: 368 passed, 0 failed, before this handover was written

`scripts/format.sh` ran on the five changed files before the builds; it changed the indentation of one line. The formatter project was not run apart from its cost tests; the change does not reach it.

## Disputed tests or scope

_None._

## Architecture findings

_None._ The one of 22-auditor.md is closed: no code predicts what the removal leaves.

## Follow-up candidates

_None._
