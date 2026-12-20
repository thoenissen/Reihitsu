Role: implementer
Commit: (the commit that adds this handover; base 87902ad)
Verdict: tests pass

Repair round 1, auditor findings #1 and #2 of `11-auditor.md`, as `00-lead.md` decision 11 decides them (#1559 only). My prompt named the change asked for, and that is decision 11 itself, so I worked from it and the handovers. It carried no suspected cause and no hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rewriter/HorizontalSpacingRewriter.cs` | Both label branches (`VisitToken` and `NormalizeGapBehindLeadingComment`) now read the space count from `SpacingPolicy.GetDesiredSpacesAfter` and take the label branch only when the policy has decided. `LabelColonSpacingUtilities.IsGapBehindLabelColon` now chooses only *which* whitespace the decided count applies to: every run in the gap, around comments too. It no longer chooses the count. `BuildTrailingTriviaBehindLabelColon` and `BuildLeadingTriviaBehindLabelColon` take the decided count, and the new private `AddSpaces` writes it, adding nothing for 0. In `VisitToken`, the policy call moved in front of the label branch and the comment exemption. It is computed once and used by both. Finding #2: the class summary now says the rewriter rebuilds the gap behind a label's colon itself. The `NormalizeGapBehindLeadingComment` summary now says that in that case the whole leading trivia is rebuilt. The builder summaries and the remarks say "the decided spaces" where they said "one space". | FMT-SPACE-042, FMT-SPACE-002; FC-015, FC-031 |
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/LabelColonSpacingRule.cs` | Summary only: states that the rule is the one decision of the count and that the rewriter applies it to every run of whitespace in the gap. The existing "decides before the no-space rule" sentence is true now. | FMT-SPACE-042 (FC-031) |

No output changes. Mutation check: I set the rule to `return 2`, and 15 of the 18 `LabelColonSpacingTests` failed. Then I restored the file. So the rule's value now reaches the output, which is what finding #1 said was missing. Its registration in `SpacingPolicy._rules` and the *Code owners* entries are unchanged and now accurate.

## Policy owners
`rg -n "IsGapBehindLabelColon|LabelColonSpacingRule" src` finds:
- `Reihitsu.Core/LabelColonSpacingUtilities.cs`: the shared predicate (decision 6), also used by RH6003-005.
- `SpacingPolicy.cs:30`: the rule's registration.
- `LabelColonSpacingRule.cs`: the one count decision.
- `HorizontalSpacingRewriter.cs:143` and `:206`: these call sites now choose only the scope of the trivia rebuild, gated on the policy's value.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` (before this commit): 6 files changed, 165 insertions(+), 16 deletions(-). This round: 2 files changed, 52 insertions(+), 32 deletions(-). No new type. One new private helper (`AddSpaces`).

## Deleted special cases
_N/A._

## Tests run
All with `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/fmt-space-empty-ref-tuple/timing.log`:
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~Spacing|FullyQualifiedName~Label"`: Passed 785, Failed 0
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH6003|FullyQualifiedName~RH5417|FullyQualifiedName~RH5403"`: Passed 427, Failed 0
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3202"`: Passed 247, Failed 0
- `scripts/test.sh --configuration Debug --project architecture`: Passed 331, Failed 0
- After the mutation check was restored, `--filter "FullyQualifiedName~LabelColonSpacingTests|FullyQualifiedName~SpacingPolicyTests"`: Passed 37, Failed 0
- `scripts/format.sh` on both files changed nothing.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._

Memory: I used no user memory. The snapshot held no notes.
