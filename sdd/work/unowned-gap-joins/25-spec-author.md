Role: spec author
Commit: e24be02
Verdict: text written

Documentation item after the passing audit 2 (`24-auditor.md`, thoenissen/Reihitsu#1927 hint 2). My prompt carried a named edit; it was the auditor's hint, which I checked against the code (`QueryKeywordSpacingRule` calls `JoinedGapUtilities.IsQueryKeywordGap`) before writing it.

`sdd/formatter-architecture.md`, `PrecheckPhase` row: the closing sentence now reads "the gaps of the eleventh are stated once in `JoinedGapUtilities.GetGap`, which the line-break phase's joins read as well, and the horizontal-spacing phase reads the query-keyword part of them through `JoinedGapUtilities.IsQueryKeywordGap` (FMT-SPACE-030)". Nothing else changed.

Text-only proof (`scripts/verify-text-only.sh --base ab531045139d19e711dfce59288ef2ee54e18db1 --head worktree`):

    TEXT-ONLY PROOF: PASS — base=ab53104 head=worktree — 3 changed file(s) (3 non-compiled, 0 C# comment/layout-only); xml-doc impact: none

## Changed requirements
_None._ (architecture doc only)

## Examples for the tests
_None._

## Examples checked
_None._ (no examples written)

## Output questions
_None._

## Internal choices
- Placed the statement in the `PrecheckPhase` row next to the existing line-break sentence, as the hint names; alternative: also list `JoinedGapUtilities.IsQueryKeywordGap` in the `HorizontalSpacingPhase` row's owner column — not done, to touch nothing else.

## Follow-up candidates
_None._
