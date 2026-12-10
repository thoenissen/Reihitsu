Role: implementer
Commit: a965b40 (changes made on it; this handover is committed with them)
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The change follows the skeptic's *Refuse option* and *Internal choices* and decision 7 in `00-lead.md`, by mirroring the RH5102 provider.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider.cs` | `ApplyCodeFixAsync` no longer rebuilds the list's text; it calls `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` with the parameter list as construct and its parameters as parts (new `GetParts`). Registration adds the tab guard `HoldsTabInFrontOfALineOfAPart` and `ReihitsuFormatter.FindUnsupportedSyntax(parameterList)` next to the unchanged comment/directive guard. `FormatsThroughFormatter => true`. Fix All switches from `WellKnownFixAllProviders.BatchFixer` to `DocumentOrderFixAllProvider.Create(new RH5109…Analyzer())` (decision 7 adjacent fix). Summaries and the guard comment rewritten to describe the new code (FC-031); the old comment explaining the text rebuild is gone | RH5109-003, RH5109-004, SHARED-FIX-002, SHARED-FIX-010, SHARED-FIX-011, SHARED-FIX-013, FMT-PIPE-035 |

No formatter change was needed: the layout-only mode already decides a parameter-list target correctly (the two formatter tests passed before and after).

## Policy owners
- Layout of a construct around its parts: `rg -l "ConstructPartsCodeFixUtilities.FormatAroundPartsAsync" src` — owner `src/Reihitsu.Analyzer.CodeFixes/Core/ConstructPartsCodeFixUtilities.cs`; consumers RH5101, RH5102, RH5109 (new), RH5303, RH5304, RH5305, RH5306, RH5307, RH5308, RH5403, RH5404, RH5417. Reused, no private copy.
- Tab withholding: `rg -l "HoldsTabInFrontOfALineOfAPart" src` — owner `ConstructPartsCodeFixUtilities` (delegating to `SyntaxIndentationUtilities.HoldsTabInFrontOfMovingLine`); same consumers. Reused.
- Fix All in document order: `DocumentOrderFixAllProvider` (CodeFixes/Base), as RH5102 uses. Reused.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` before this commit: empty. This commit: 1 file changed, 32 insertions(+), 47 deletions(-). No new type, no new public member.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5109"`: Passed 108, Failed 0 (was 35 failed, 73 passed).
- `scripts/test.sh --configuration Debug --project analyzer`: Passed 14629, Failed 0.
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~ReihitsuFormatterLayoutOnlyModeTests"`: Passed 4, Failed 0.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 282, Failed 0.
- `scripts/build.sh --configuration Debug`: 0 errors; the one RH5603 warning (final newline) seen on the first build was removed by `scripts/format.sh` on the changed file.

## Disputed tests or scope
_None._

## Architecture findings
_None._ The change removes the fix's own text-based layout decision; the fix now reads the formatter's result through the layout-only mode and predicts no phase.

## Follow-up candidates
_None new._ The two in `00-lead.md` (RH5102 rule page sentence, RH5102-003 join wording) stand.
