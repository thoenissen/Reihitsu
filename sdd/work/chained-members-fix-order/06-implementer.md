Role: implementer
Commit: 4629c68
Verdict: tests pass

Worked from `00-lead.md` (*Maintainer answers*; *Decisions taken*, row 2 carried out), `03-skeptic.md` (*Architecture findings*), `04-spec-author.md`, `05-test-implementer.md`, the change doc `sdd/changes/2026-12/chained-members-fix-order.md`, and `git diff origin/main...HEAD -- sdd/specs` (SHARED-FIX-007, SHARED-EMPTY-006, SHARED-EMPTY-011). The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs` | `LineBeginsWithMember` replaced by `TryGetMemberColumn(SourceText, SyntaxNode, MemberDeclarationSyntax, out string indentation)`: follows the chain from the member's line back (a line whose first token does not begin a member of the list and lies inside a sibling of the same list that starts on an earlier line is replaced by that sibling's line), returns whether the chain's line begins with a member and, if so, that line's whitespace. `FormatMemberOnLinesOfItsOwnAsync` takes both the separation decision and the column from it. Summaries rewritten. | SHARED-FIX-007 (*The line begins with a member*, *Where the separated code starts*) |
| `src/Reihitsu.Analyzer.CodeFixes/Base/EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase.cs` | The guard (`PutsWhatFollowsSemicolonAtLineStartOutsideMemberColumn`) and the column of `RemoveSemicolonBehindClosingBrace` both come from `TryGetMemberColumn`, read on the document before the removal; the method's own read of the declaration line's whitespace is deleted (decision 2: one owner of the chain line). Summaries rewritten. | SHARED-EMPTY-006, SHARED-EMPTY-011 |

The walk reads a line's first token with the existing `GetLineStartToken` (the first token that starts on the line; a token reaching in from an earlier line is skipped). The spec names the reaching-in token; as `03-skeptic.md` internal choice 4 states, both lie in the same member, because a member's last token is `;` or `}`, so the walk reaches the same line. The method's summary says so; no separate reader was added.

When the chain's line does not begin with a member, `RemoveSemicolonBehindClosingBrace` now receives `null` (keep the whitespace as written) instead of the declaration line's whitespace. That column is applied only where the removal puts something at a line start, and exactly then the guard withholds the fix, so no reachable output differs.

## Policy owners
- `rg -n "LineBeginsWithMember|TryGetMemberColumn" src` — the one owner is `BlankLineCodeFixUtilities.TryGetMemberColumn`; its callers are `FormatMemberOnLinesOfItsOwnAsync` and the two uses in `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase`. `LineBeginsWithMember` no longer exists anywhere outside `sdd/work/`.
- `rg -n "GetLineFromPosition\((member|typeDeclaration|declaration)\.SpanStart\)" src/Reihitsu.Analyzer.CodeFixes` — one hit, the start of the walk in `TryGetMemberColumn`; the empty-type base's private read is gone.
- `rg -ln "FormatMemberOnLinesOfItsOwnAsync\(" src` — the three bases and the direct callers RH2001, RH3202, RH3203, RH5110, RH5111, RH5113, RH5401, RH5404, RH5408, RH5417, RH5419 all reach the decision only through the helper.
- `rg -n "line on which the (member|declaration|method|property) starts|begins with a member" src` outside the helper — no stale caller comments.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 65 insertions(+), 34 deletions(-). No new type. The public method `LineBeginsWithMember` of the internal class is replaced by the public method `TryGetMemberColumn` (same class, the same callers plus the column read).

## Deleted special cases
_N/A._

## Tests run
- `scripts/build.sh --configuration Debug` — 0 warnings, 0 errors.
- `scripts/test.sh --project analyzer --configuration Debug --filter "FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsed|FullyQualifiedName~RH5417FunctionAndAccessor|FullyQualifiedName~RH3209GetOnly|FullyQualifiedName~RH5408Simple|FullyQualifiedName~RH5113Declaration|FullyQualifiedName~RH5412EmptyClasses|FullyQualifiedName~RH5110Generic|FullyQualifiedName~ChainedMemberFixCostTests|FullyQualifiedName~RH541"` — Passed: 1356, Failed: 0 (the 86 handed-over failing cases included, O3's RH5113 orders bca and cba among them).
- `scripts/test.sh --project analyzer --configuration Debug` — Passed: 15443, Failed: 0 (run before the last summary-only rewrap; the focused run above is after it).
- `scripts/test.sh --project architecture --configuration Debug` — Passed: 282, Failed: 0.
- `scripts/format.sh` over both changed files — no further change.

## Disputed tests or scope
_None._

## Architecture findings
_None._ The finding of `03-skeptic.md` (two reads of the member column) is resolved by decision 2 as implemented above.

## Follow-up candidates
_None._
