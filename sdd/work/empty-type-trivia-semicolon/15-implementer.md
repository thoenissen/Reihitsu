Role: implementer
Commit: afcd24e8c44656f4781f7c8aa0608ad1949229b5
Verdict: tests pass

Repair round 1, for decisions 15 to 17 of `00-lead.md` and findings #1 to #3 of `12-auditor.md`. I re-derived the auditor's suggested changes from SHARED-EMPTY-006, -009, -010, and -011 instead of copying them. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond pointing at the inputs; it did tell me that finding #3 names an existing owner, which I checked against the code (`lineBeginsWithMember` in `BlankLineCodeFixUtilities`). Before the change, the 12 handed-over tests were red, as 14-test-implementer.md reports (`Failed: 12, Passed: 17`).

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/EmptyTypeDeclarationSemicolonAnalysisUtilities.cs` | New public `PutsWhatFollowsSemicolonAtLineStart(BaseTypeDeclarationSyntax)`. It returns true when the gap's last comment, directive, or disabled text ends its line (the existing private `EndsAtLineBreak`) and something stands behind the semicolon on its line: in the semicolon's trailing trivia, or, when that trivia is whitespace only, in the next token's leading trivia or as the next token itself. The end-of-file token with no trivia does not count. This reads the same in every documentation mode. `PutsContainingClosingBraceAtLineStart` now builds on it and also requires that the next token is `}` and that **both** the semicolon's trailing trivia and the `}`'s leading trivia are whitespace only. In Parse/Diagnose mode a `///` or `/** */` comment behind the `;` is the `}`'s leading trivia, so the comment is what lands at the line start and the fix stays offered. Its summary now describes this check (FC-031, finding #1). | SHARED-EMPTY-006, SHARED-EMPTY-009, SHARED-EMPTY-011 |
| `src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs` | The `lineBeginsWithMember` computation in `FormatMemberOnLinesOfItsOwnAsync` moved unchanged into the new public `LineBeginsWithMember(SourceText, SyntaxNode, MemberDeclarationSyntax)`. `FormatMemberOnLinesOfItsOwnAsync` now calls it, so it behaves as before. | SHARED-FIX-007 (*The line begins with a member*), reused by SHARED-EMPTY-011 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase.cs` | Registration is also withheld (a) when `HasRegionDirectiveInFrontOfSemicolon` holds. This is new and decides by directive kind through the existing `SyntaxTriviaUtilities.IsRegionDirective`. (b) It is also withheld when `PutsWhatFollowsSemicolonAtLineStartOutsideMemberColumn` holds, meaning `PutsWhatFollowsSemicolonAtLineStart` is true and `LineBeginsWithMember` is false. The gap scan that SHARED-EMPTY-008 already used became the private `GapInFrontOfSemicolonContains(declaration, predicate)`, shared by the documentation-comment and region checks. An inline comment at the registration states why the unsupported-syntax check stays on the original declaration. The `RegisterCodeFixesCoreAsync` body reads the source text once. | SHARED-EMPTY-010, SHARED-EMPTY-011 |

About SHARED-EMPTY-010 (finding #2, decision 16): the output does not change. These inputs were already withheld through `FindUnsupportedSyntax(typeDeclaration)`. The spec now says "The fix decides this from the kind of the directives in the gap, not from the node it hands to the formatter", so the withholding is now an explicit kind check. `FindUnsupportedSyntax` is still asked about the original declaration. The original declaration and the rebuilt one differ only by the gap trivia and the `;`, and with region directives withheld first, no other declared shape can stand in the gap (12-auditor.md, finding #2). So for the inputs that reach that check, it gives the same answer as the rebuilt node would.

All three guards are cheap syntactic checks: trivia kinds, one token lookup, and one `FindToken` plus an ancestor walk on the declaration's line.

## Policy owners

- **Whether the gap ends its line.** `rg -n 'EndsAtLineBreak' src --glob '*.cs'` finds one owner, the private `EmptyTypeDeclarationSemicolonAnalysisUtilities.EndsAtLineBreak`. Its callers are `BuildTriviaBehindRemovedSemicolon` and the new `PutsWhatFollowsSemicolonAtLineStart`, which `PutsContainingClosingBraceAtLineStart` now calls.
- **Whether the removal puts what followed the semicolon at a line start.** `rg -n 'PutsWhatFollowsSemicolonAtLineStart|IndentLineStart' src --glob '*.cs'` finds `PutsWhatFollowsSemicolonAtLineStart`, which is the guard's statement, and `BuildTriviaBehindRemovedSemicolon`/`IndentLineStart`, which do the edit. Both decide by `EndsAtLineBreak` and by the first non-whitespace trivia behind the semicolon. The guard adds the end-of-file case that `IndentLineStart` writes nothing for. I left the edit path unrefactored so that the formatter's transform (`lineStartIndentation == null`) does not change in this round.
- **The line begins with a member (SHARED-FIX-007).** `rg -n 'lineBeginsWithMember|LineBeginsWithMember|StartsLineBehindComments' src --glob '*.cs'` finds one owner, now `BlankLineCodeFixUtilities.LineBeginsWithMember`. Its callers are `FormatMemberOnLinesOfItsOwnAsync` and the empty-type fix base. `StartsLineBehindComments` stays private there, and its statement-level callers are unchanged.
- **Region directive kind.** `rg -n 'IsRegionDirective' src --glob '*.cs'` finds one owner, `SyntaxTriviaUtilities.IsRegionDirective`, which is reused.
- **Documentation comment by text.** `CommentPositionUtilities.IsDocumentationComment`, reused unchanged.

## Production diff size

- `git diff --shortstat origin/main...HEAD -- src` before this round: 3 files changed, 317 insertions(+), 115 deletions(-).
- This round (`git diff --shortstat HEAD~1 -- src` after the commit): 3 files changed, 121 insertions(+), 26 deletions(-). Most of that is XML documentation.
- No new type. There are two new public members on existing shared helpers: `EmptyTypeDeclarationSemicolonAnalysisUtilities.PutsWhatFollowsSemicolonAtLineStart` and `BlankLineCodeFixUtilities.LineBeginsWithMember`. The second is a shared helper with another consumer (see *Disputed tests or scope*).

## Deleted special cases

_N/A._

## Tests run

- Before: the handed-over filter (14-test-implementer.md, *Commands*, first line) gave `Failed: 12, Passed: 17`.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests"` gives `Passed! - Failed: 0, Passed: 143`.
- `scripts/test.sh --configuration Debug --project analyzer` gives `Passed! - Failed: 0, Passed: 14986`.
- `scripts/test.sh --configuration Debug --project core` gives `Passed! - Failed: 0, Passed: 1006`.
- `scripts/test.sh --configuration Debug --project formatter` gives `Passed! - Failed: 0, Passed: 9152`.
- `scripts/test.sh --configuration Debug --project architecture` gives `Passed! - Failed: 0, Passed: 282`.
- `scripts/build.sh --configuration Debug`: Build succeeded, no warnings in the changed files. `scripts/format.sh` on the three files changed nothing.
- I ran `scripts/apply-fix.sh RH5412 /tmp/impl15 --lang-version 12` (a copy of the auditor's `/tmp/au2066/sw`, Parse mode). s02 and s03 are now `fixed`, where they were `no-fix-offered`. s05 (finding #3) is now `no-fix-offered`, where it was fixed with `class E` in column 0. s06 (region) and s14 (`;  }`) stay `no-fix-offered`. Every other fixture is `fixed`. There were 0 invalid-result and 0 line-ending-drift across 30 arms.

## Disputed tests or scope

- **Scope, a shared helper with another consumer:** I made `BlankLineCodeFixUtilities.LineBeginsWithMember` public by extracting the existing inline computation from `FormatMemberOnLinesOfItsOwnAsync`. This is the reuse decision 17 asks for (FC-015). The other consumer's behavior is unchanged, because the extraction is verbatim. The lead decides whether this stays.
- **SHARED-EMPTY-010 as an explicit guard:** I added an explicit kind check where decision 16 says "no change in the code's output". The output is unchanged, but the reason is the spec's sentence above. If the lead reads decision 16 as "retag only", the check can go, and the withholding then rests on `FindUnsupportedSyntax` on the original declaration.

## Architecture findings

_None._

## Follow-up candidates

_None_ beyond those already in `00-lead.md`.
