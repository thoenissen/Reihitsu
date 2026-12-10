Role: implementer
Commit: (this commit; see `git log -1 -- sdd/work/rh3201-safe-fix-inputs/06-implementer.md`)
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md` (decisions 1–8), `04-spec-author.md`, `05-test-implementer.md`, the change doc `sdd/changes/2026-12/rh3201-comment-at-line-start-keeps-indentation.md`, `sdd/specs/analyzer/RH3201.md`, and SHARED-FIX-002 in `sdd/specs/shared/code-fixes.md`.

Before the change, the focused RH3201 run failed exactly the 19 RH3201-008 tests the test implementer's handover lists, cell 14 (`FixAllOfACommentFollowedByAnEmptySingleLineCommentRemovesTheLine`) in `Context: Fix all in document`.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3201CommentsMustContainTextCodeFixProvider.cs` | `ApplyCodeFixAsync`: new branch between "alone on its lines" and "code in front". When only spaces and tabs stand between the line start and the comment (and, by the first branch, something else follows on the comment's last line), the removal span is the comment plus the spaces and tabs behind it, up to the end of that line; the indentation stays. Two private helpers, `IsSpacesAndTabs` and `SkipSpacesAndTabs`. The XML summary of `ApplyCodeFixAsync` names the new case (FC-031). | RH3201-008 |
| same file | `GetFixAllProvider` returns `DocumentOrderFixAllProvider.Create(new RH3201CommentsMustContainTextAnalyzer())` instead of `WellKnownFixAllProviders.BatchFixer`. | SHARED-FIX-002 (decision 8, cells 13, 14, 15) |

Why the Fix All provider had to change: with RH3201-008, the fix of the first comment in `        /**/ /**/ x++;` removes `/**/ ` and the fix of the second removes ` /**/` (RH3201-005, code in front, unchanged single-fix output). Both claim the space between the comments, so the batch fixer drops one as a conflict. In cell 14 (`        /**/ //`) no pair of independent, non-overlapping spans can give the line-removed result the single fixes reach, because only the second fix, run on the code the first produced, sees the `//` alone on its line. Applying the fixes one after another in document order on the code the earlier fixes produced is exactly what the existing shared owner `DocumentOrderFixAllProvider` does (used by 36 providers already); no new type, no new check.

## Policy owners
- Fix All one-after-another policy: `rg -n "DocumentOrderFixAllProvider" src` — owner `src/Reihitsu.Analyzer.CodeFixes/Core/DocumentOrderFixAllProvider.cs`; reused, not copied.
- Spaces-and-tabs text scan: `rg -n "is not \(' ' or '\\t'\)|is \(' ' or '\\t'\)" src` and `rg -n "IsSpacesAndTabs|SkipSpacesAndTabs|IsSpaceOrTab|OnlySpacesAndTabs" src` — only RH3201's own provider (the existing backward scan in its `else` branch); no shared text-level helper exists. `SyntaxTriviaUtilities` works on trivia, not on `SourceText` positions.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 48 insertions(+), 2 deletions(-). No new type, no new public member.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3201"` — Passed: 63, Failed: 0.
- `scripts/test.sh --configuration Debug --project analyzer` — Passed: 14610, Failed: 0.
- `scripts/test.sh --configuration Debug --project architecture` — Passed: 282, Failed: 0.
- `scripts/build.sh` (Release) — Build succeeded, no warnings. (A first draft raised RH2009 on `ApplyCodeFixAsync`; extracting `SkipSpacesAndTabs` removed it.)

## Disputed tests or scope
_None._ Decision 8 needed no more than switching to the existing `DocumentOrderFixAllProvider`; no guard or prediction was added.

## Architecture findings
_None._

## Follow-up candidates
_None._
