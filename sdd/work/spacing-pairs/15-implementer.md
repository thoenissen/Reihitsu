Role: implementer
Commit: (this commit; its parent is 7420274c)
Verdict: tests pass

Repair round 1: decisions 9 and 10 of `00-lead.md` (audit findings 1 and 2 of `12-auditor.md`), FMT-SPACE-034 and FMT-SPACE-040 as amended in `13-spec-author.md`, tests of `14-test-implementer.md`. The prompt named the two decisions of the worklist and no further fix or hoped-for verdict. I did not run the new range tests before the change; `14-test-implementer.md` reports 14 of 40 failing on f99786e7, and the first build of my change failed to compile, so I have no separate red run of my own.

## thoenissen/Reihitsu#1440

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/ArgumentListSpacingRule.cs` | The private list of argument-list parents and the element-access `[` check are replaced by `right` being `(` or `[` and `AttachedPartGapUtilities.StartsAttachedPart(right)`. The class summary names the shared owner and states that its extra members (the `(` of an implicit object creation and of a `with(…)` element) are decided first by `KeywordSpacingRule` and `WithSpacingRule` with the same 0. Restricting `right` to `(`/`[` keeps the `?` and `!` members of the owner out of this rule, as the test implementer's table requires | FMT-SPACE-034 (decision 10) |

## thoenissen/Reihitsu#2179

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/RangeOperatorSpacingRule.cs` | `IsSpreadOperator` deleted. New private `TouchesWithADot(left, right)`: the range's `..` is on the left and the right token's text starts with `.`, or the range's `..` is on the right and the left token's text ends with `.`. Such a gap returns `null` (FMT-SPACE-002's collapse); every other gap beside a range's `..` is 0. Class summary updated to state the boundary by its cause | FMT-SPACE-040 (decision 9) |

The check is per side: the range's own `..` always ends and starts with a dot, so the test looks only at the token on the other side. The comment and line-break tests of `14-test-implementer.md` pass without further change: with the gap undecided, the comment's trailing gap and the join's separator are kept.

## thoenissen/Reihitsu#2153

No change.

## Whole run

### Policy owners
- Attached-part `(`/`[`: `rg -n "StartsAttachedPart|PrimaryConstructorBaseTypeSyntax" src` — `Reihitsu.Core/AttachedPartGapUtilities.StartsAttachedPart` (used by `PrecheckPhase`, `AttachedPartLineStartRewriter`, `ListElementInteriorJoinRewriter`, `AttachedPartLineBreakCodeFixProviderBase`, RH5115, RH5116, and now `ArgumentListSpacingRule`); `RewriteBindingUtilities` and `AnalysisContextExtensions` use the base-type kind for unrelated decisions. One owner.
- Dot-adjacency of `..`: `rg -n 'StartsWith\("\."|EndsWith\("\."|DotDot' src` — only the new check in `RangeOperatorSpacingRule` and `RH3002ReadingChangeUtilities` (an analyzer's reading-change check of a `..` token kind, a different decision). One owner.

### Production diff size
- `git diff --shortstat origin/main...HEAD -- src` before this round: 11 files changed, 329 insertions(+), 14 deletions(-).
- Delta of this round: 2 files changed, 27 insertions(+), 21 deletions(-).
- No new type, public member, or dependency.

### Deleted special cases
_N/A._ (`IsSpreadOperator`, the cell guard decision 9 replaces, is deleted.)

### Tests run
Every command was prefixed with `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/spacing-pairs/timing.log`, in Debug.
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~RangeOperatorSpacingTests"`: Passed 40 of 40.
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~Spacing"`: Passed 645 of 645.
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~HorizontalSpacingRequirementTests|FullyQualifiedName~MemberAccessSymbolSpacingTests|FullyQualifiedName~WithElementSpacingTests|FullyQualifiedName~ArgumentListSpacingTests|FullyQualifiedName~UsingDirectiveNameValueTests|FullyQualifiedName~TokenPairSpacingAlignmentTests"`: Passed 110 of 110.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests"`: Passed 175 of 175.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 311 of 311.

`scripts/format.sh` over both changed files changed nothing.

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None._
