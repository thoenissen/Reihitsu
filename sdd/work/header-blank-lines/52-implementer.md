Role: implementer
Commit: 9b62a7ba
Verdict: tests pass

Decisions 33, 34, and 35. The prompt carried no intended fix beyond these decisions.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/UsingDirectiveOrderingSafety.cs` | Skipped text in the leading or trailing trivia of any token makes the block unsafe; the exception for the first token now holds for directives only. Summary rewritten | SHARED-USING-009 |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/ControlFlowBraceTransform.cs` | `CanWrap` no longer reads trailing trivia for a directive | FMT-UNSUP-027 |
| `src/Reihitsu.Formatter/Pipeline/SwitchCaseBraces/Rewriter/SwitchCaseBraceRewriter.cs` | `SectionCarriesDirectives` likewise | FMT-SWITCH-010, FMT-UNSUP-027 |
| `src/Reihitsu.Core/GapSeparationPoints.cs`, `src/Reihitsu.Analyzer/Core/HeaderElementGapUtilities.cs` | `HoldsSkippedText` moved to its one caller, now private | SHARED-HEADER-006 |

**Code owners and index:** unchanged; no new type.

## Policy owners

- `rg "HoldsSkippedText|SkippedTokensTrivia|ContainsSkippedText" src -g '*.cs'`: for a using block, only `UsingDirectiveOrderingSafety`; for the gap behind a header element, only `HeaderElementGapUtilities`; in the formatter, only `PrecheckPhase.FindSkippedText`. The other hits are on `main` for other gaps and are unchanged.
- `rg "CanSafelyReorder" src -g '*.cs'`: one owner; the using phase, RH7207, and `UsingDirectiveCodeFixUtilities` ask it.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 24 files changed, 1265 insertions(+), 396 deletions(-). This round: 5 files changed, 29 insertions(+), 31 deletions(-). No new type.

## Deleted special cases

The two checks the change doc lists first under *Deleted*: the trailing trivia in `ControlFlowBraceTransform.CanWrap` and in `SwitchCaseBraceRewriter.SectionCarriesDirectives`.

**No code fix reaches either check without the precheck, so neither stays.** Each rewriter is created only by its phase, each phase only by `FormattingPipeline.CreatePhases`, and that list starts with `PrecheckPhase`. The using fixes run the using phase's rewriter alone and reach neither. That no earlier phase puts a directive into such trailing trivia was read from the runs in `47-auditor.md` and `51-test-implementer.md`, in which both checks threw; it was not run again.

## Tests run

Debug; the build shows no warning, and `scripts/format.sh` changed none of the five files. The failing state was taken from `51-test-implementer.md` and not run again before the change.

- `--project core`, filter `~UsingDirectiveOrderingSafety|~GapSeparationPoints`: 91 passed.
- `--project analyzer`, filter `~RH720|~SkippedText|~Formatting.RH505`: 1718 passed.
- `--project formatter`, filter `~SkippedText|~Brace|~Switch|~StructuralTransform|~UsingDirective`: 2537 passed.
- `--project architecture`: 375 passed.

The 20 cases that failed are in the core and analyzer runs.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._
