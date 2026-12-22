Role: implementer
Commit: f12434be01887a65f0db3b4081835b77f8957144
Verdict: tests pass

One change serves thoenissen/Reihitsu#2040 and thoenissen/Reihitsu#1556. The prompt carried no intended fix, cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/NoSpaceSpacingRule.cs` | The one check of both tokens is split. `TakesNoSpaceInFront` answers for the right token and decides first. Behind `(`, `[`, a generic `<`, or a pointer `->` (`IsOpeningBracketOrPointerArrow`), the rule then gives one space when the left token's trailing trivia holds a comment, and none otherwise. The remaining left tokens (dot, `?`, prefix operators) stay tight. | FMT-SPACE-045, FMT-SPACE-013 |
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rewriter/HorizontalSpacingRewriter.cs` | Comment only: it said that spacing is decided from the token pair alone, which no longer holds for the left token's trivia. | none |

## Policy owners
- `rg -l "NoSpaceSpacingRule|GetDesiredSpacesAfter|HasNoSpaceBefore|HasNoSpaceAfter"`: in the formatter, `NoSpaceSpacingRule` is the only statement of these tight tokens, and `HorizontalSpacingRewriter` the only caller of `SpacingPolicy.GetDesiredSpacesAfter`. The other matches concern the comma (`CommaSpacingUtilities`, RH6002).
- The right-hand tokens are stated once and serve both decisions, as the skeptic recommended. The precedence order of `SpacingPolicy` is unchanged; because this rule stands in front of `RangeOperatorSpacingRule`, `b[/* c */ ..2]` gets its space.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 48 insertions(+), 27 deletions(-). No new type, no public member.

## Deleted special cases
_N/A._

## Tests run
All in Debug.

- Before the change, the four commands of `04-test-implementer.md`: 158 failures (formatter 143, analyzer 13, CLI 2), as that handover says.
- After the change, the same filters, with every formatter test whose name contains `Spacing` added: formatter 2168 passed, analyzer 556 passed, CLI 17 passed, none failed. Afterwards only the wording of the comment in `HorizontalSpacingRewriter` changed.
- `scripts/test.sh --configuration Debug --project architecture`: 367 passed.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
