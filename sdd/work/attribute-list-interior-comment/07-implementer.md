Role: implementer
Commit: see the commit that adds this file (subject "Implementer: place attribute lists with a comment or directive between their brackets like every other list [skip ci]")
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. I found the two conditions myself by `rg InteriorContainsCommentOrDirective src`; they are the same two that 02 names from its scratch copy, which I did not use.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/AttributeTargetFormattingRewriter.cs` | `TryApplyPlacementToList` no longer skips a list whose interior holds a comment or directive; the line of the `]` decides the placement as for every other list. XML summary updated (FC-031). | FMT-BREAK-069, FMT-BREAK-027 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributePlacementCodeFixProviderBase.cs` | `TryGetFixableAttributeList` no longer withholds the fix for such a list; the guard on the gap behind `]` (`WouldJoinAcrossUnjoinableTrivia`) stays, and its comment, which pointed at the removed interior guard, now says interior trivia is outside the rewritten gap. | SHARED-ATTR-029 (retires SHARED-ATTR-011), RH55xx fix requirements |

The formatter-based fixes (RH5401, RH5419, RH5408, RH5412 family, RH5111) needed no change: they follow the formatter.

## Policy owners
- Attribute-list placement: `rg -n "TryApplyPlacementToList" src/Reihitsu.Formatter` — one owner, `AttributeTargetFormattingRewriter`; the fix side is `TargetAttributePlacementCodeFixProviderBase` (the only placement fix base).
- Interior-trivia guard on attribute lists: `rg -n "InteriorContainsCommentOrDirective\(attributeList\)" src --type cs` — after the change, the remaining owners are the list-shape side only: `AttributeListShapeUtilities.cs:102` (FMT-STRUCT-028) and `TargetAttributeListShapeCodeFixProviderBase.cs:87,242` (SHARED-ATTR-019/020). They are kept: the change doc says the list-shape fixes stay withheld.

## Production diff size
`git diff --shortstat -- src` (uncommitted, before this commit): 2 files changed, 8 insertions(+), 8 deletions(-). No new type, member, or dependency.

## Deleted special cases
_N/A._ No shape is declared unsupported (answer A held). The two removed conditions are the skip the change doc's *Declaring the shape unsupported stays the fallback* names.

## Tests run
All in Debug, after `scripts/build.sh --configuration Debug` (0 warnings, 0 errors) and `scripts/format.sh` on both files (0 of 2 changed).
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~AttributeListInteriorTriviaPlacementTests|FullyQualifiedName~UnionDeclarationStructuralTests"` — Passed 40/40.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~PlacementRules|FullyQualifiedName~RH5401ExpressionStyle|FullyQualifiedName~RH5419ExpressionStyle|FullyQualifiedName~RH5408SimpleAuto|FullyQualifiedName~RH5412EmptyClasses|FullyQualifiedName~RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests"` — Passed 1126/1126 (05 had 61 red).
- `--project formatter` — Passed 10434/10434.
- `--project analyzer` — Passed 16920/16920.
- `--project cli` — Passed 509, Skipped 1, of 510.
- `--project architecture` — Passed 302/302.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None new._ The two in `00-lead.md` stand.
