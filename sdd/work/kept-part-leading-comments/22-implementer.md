Role: implementer
Commit: the commit that contains this handover (parent 4d36d1e)
Verdict: tests pass

This repairs the tab guard by its cause, as `00-lead.md` row 20 decides and `20-spec-author.md` describes. The prompt said "as row 20 decides", and I took the row's text as the decision. It carried no suspected cause or hoped-for verdict beyond that.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Core/ConstructPartsCodeFixUtilities.cs` | `HoldsTabInFrontOfALineOfAPart` now takes the construct and its `getParts` function instead of the part spans, the same pair `FormatAroundPartsAsync` takes. Where the lines above the parts stay with them, it skips the part whose first token is the construct's first token: that token's leading trivia belongs to the construct, not to a part. The summary and parameters are updated (FC-031) | SHARED-FIX-013 *Withholding*, FMT-PIPE-037, RH3005-009 |
| The 14 callers (RH3005, RH5101, RH5102, RH5107, RH5109, RH5303, RH5304, RH5305, RH5306, RH5307, RH5308, RH5403, RH5404, RH5417 providers) | They pass `construct, GetParts` instead of `GetParts(construct)`. No caller changes its construct or its `keepsLinesAboveParts` value. RH3005's inline comment now says that the lines above the comparison are the comparison's own and that a tab there withholds nothing | SHARED-FIX-013, RH3005-009 |

Only RH3005 and RH5308 behave differently, because only their construct starts with a part's first token. `21-test-implementer.md` names the other callers' first tokens (`(`, `[`, keyword, modifier, `{`), and none of those can be a part's first token. RH5303 and RH5304 pass `false`, so the skip does not apply to them.

## Policy owners
- Which lines are a part's lines above: `rg -n "TryGetLinesAbove|targetFirstToken|constructFirstToken" src --type cs` finds `SyntaxIndentationUtilities.TryGetLinesAbove` (owner, Core). Its consumers are `KeptParts.Mark` (formatter, which already excludes `targetFirstToken`), `HoldsTabInFrontOfMovingLineAbove` (Core), and now the guard's `constructFirstToken` exclusion. See *Architecture findings*.
- Whether lines above stay with the parts: `rg -n "keepsLinesAboveParts" src --type cs` finds the same owners as in `19-implementer.md`, with each caller's value unchanged.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` before this commit: 23 files changed, 778 insertions(+), 230 deletions(-). Delta of this round: 15 files changed, 30 insertions(+), 21 deletions(-). The one-line argument change in each of 14 providers is most of it. The signature of an internal helper changed. There is no new type and no new public member.

## Deleted special cases
_N/A._

## Tests run
All in Debug. `scripts/format.sh` over the 15 changed files gave `Formatted 0 of 15 file(s).` `scripts/build.sh --configuration Debug` gave 0 warnings and 0 errors.
- Before the change, `--project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3005UseReadableConditionsLinesAboveComparisonTests|FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5308"` gave `Failed!  - Failed: 16, Passed: 75, Total: 91`, as the test handover says.
- After the change, the same filter gave `Passed!  - Failed: 0, Passed: 91, Total: 91`.
- `--project analyzer`: `Passed!  - Failed: 0, Passed: 16174, Total: 16174`.
- `--project formatter`: `Passed!  - Failed: 0, Passed: 9334, Total: 9334`.
- `--project core`: `Passed!  - Failed: 0, Passed: 1007, Total: 1007`.
- `--project cli`: `Passed!  - Failed: 0, Passed: 482, Skipped: 1, Total: 483`.
- `--project architecture`: `Passed!  - Failed: 0, Passed: 295, Total: 295`.

## Disputed tests or scope
_None._ The scope is larger than "one guard" only by the signature change. The guard needs the construct to know the construct's first token, and taking the same `(construct, getParts)` pair as `FormatAroundPartsAsync` lets each caller name its construct once for both calls.

## Architecture findings
- **One rule stated in two places: "the leading trivia of the target's first token is no line above a part".** Components: `KeptParts.Mark` (formatter, `partTokens[0] != targetFirstToken`) decides which parts keep their lines above, and `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart` (code fixes) predicts that decision to withhold a fix for a tab on a moving line above. The regression this round repairs is exactly the drift between them: the formatter had the exclusion and the guard did not (RH3005 and RH5308 inputs in `20-spec-author.md`). The guard now carries the same exclusion, so the two statements agree. They are still two statements. The guard also still reads `TryGetLinesAbove` without `KeptLinesAbove.MarkersLineUp`. This is the prior rounds' design and the tests pass, but it is a further place where the two predicates could differ. A structural cure would be one shared predicate in Core, for example "the token whose lines above stay with the part, given the target", used by both. I made the narrow change. The lead decides.

## Follow-up candidates
_None._
