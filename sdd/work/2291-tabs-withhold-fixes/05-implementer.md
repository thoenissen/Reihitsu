Role: implementer
Commit: the commit that adds this file, on top of b3164c4
Verdict: tests pass

The handed-over tests were already green before the change, as `04-test-implementer.md` says, so there was no red state to reproduce.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider.cs` | `HasTabInsideLineInFrontOfAssignment`, `IsInsideLine` (its only caller was the former), the condition and the source text in `RegisterCodeFixesCoreAsync` are gone. The file is again the one of 2ad336e | RH5111-007 retired; SHARED-FIX-015 |

## Policy owners

- **Which tabs withhold a fix:** `git grep -n "IsWithheldForReportedTabs\|GetReportedTabs" -- src`. Owners: `ReihitsuCodeFixProviderBase` (whether a fix is offered) and `FormattingTextAnalysisUtilities.GetReportedTabs` (which tabs count). Only the RH5601 fix overrides `IsWithheldForReportedTabs`.
- **Other tab checks from `main`:** the added lines of `git diff 2ad336e origin/main -- src`, searched for tabs, `\t`, RH5601, and FMT-TAB. The only hits are the RH5111 lines removed here. Nothing in `src/` names RH5111-007 now.
- **Tab checks that stay:** none came from `main` since 2ad336e. The RH5202 fix keeps its own (RH5202-008, the exception SHARED-FIX-015 names).

Providers, checked by reading and searching:

- **Single fix:** `src/` has 234 exported providers. The only class that derives directly from `CodeFixProvider` is `ReihitsuCodeFixProviderBase`; every other provider base derives from it, directly or through another base. Its `RegisterCodeFixesAsync` is sealed, so no provider can go around the check. `main` added one provider, RH6025, which derives from it.
- **Fix All:** `BatchFixer` (RH6025 too) and `DocumentOrderFixAllProvider` (RH5111 too) register each fix through the sealed method. `CreateFixAllProvider` (RH7303 and RH7310 too) asks `MayOfferFixesAsync` for each document. `CasingFixAllProvider` asks it for the document of each diagnostic.

## Production diff size
This step: 1 file, 45 deletions. The branch against `origin/main`, this step included: 42 files changed, 374 insertions, 588 deletions in `src`. No new type in this step.

## Deleted special cases
_N/A._ No shape is declared unsupported.

## Tests run

- `scripts/build.sh --configuration Debug`: 0 errors, 1 warning (S1172, `tests/Reihitsu.Analyzer.Test/Base/AnalysisCostVerifier.cs` line 202, not touched here).
- `scripts/test.sh --project analyzer --configuration Debug --filter "FullyQualifiedName~.RH5111|FullyQualifiedName~.RH5308|FullyQualifiedName~.RH5302|FullyQualifiedName~.RH6025|FullyQualifiedName~.RH7303|FullyQualifiedName~.RH7309|FullyQualifiedName~.RH7310"`: 1584 passed, 0 failed.
- `scripts/test.sh --project architecture --configuration Debug`: 367 passed, 0 failed.
- `scripts/format.sh` on the changed file: nothing to format.

The tab tests for RH7303 and RH7310 (decision 30, `04b-test-implementer.md`) were not in this checkout and were not run.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
