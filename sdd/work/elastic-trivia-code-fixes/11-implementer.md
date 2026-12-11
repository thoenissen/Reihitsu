Role: implementer
Commit: d6a91f7c7571b02399720f6aa3a308e3126c8e57
Verdict: tests pass

Repair round 1 (`00-lead.md` decision 9; audit finding #1 against RH3103-005 as restated in 5fd906e). My prompt carried no intended fix, suspected cause, or hoped-for verdict. Decisions 1, 6 and 8 still hold: no elastic-trivia removal was added, and the same-line elastic marker behind the `?` stays. Finding #2 was a test-only finding, and the test implementer repaired it.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3103UseShorthandForNullableTypesCodeFixProvider.cs`, new `ContainsCommentBehindType` | Returns `true` when a comment starts behind the closing `>` and before the next token, on the line the type ends on. It checks two places. First, a comment in the `>`'s trailing trivia, as before. Second, only when that trailing trivia does not end the line, a comment in the next token's leading trivia (`GetLastToken().GetNextToken(includeZeroWidth: true)`), scanned up to its first trivia that ends the line (`SyntaxTriviaUtilities.EndsLine`). That second place is where `Parse`/`Diagnose` put a `/** */` or `///` comment. A comment that starts on a later line is not reached, so the own-line rows keep the fix | RH3103-005 (cells a–d, every documentation mode); FC-001, FC-002, FC-040 |
| same file, `ContainsUnsupportedComment` | Calls `ContainsCommentBehindType` instead of reading only the trailing trivia. The summary now says "any comment behind the type on its line" | RH3103-005 |
| same file, `CreateQuestionToken` (summary only) | The summary now states why the same-line gap holds only whitespace: a comment there withholds the fix. This restores the premise of decision 8 | FC-031 |

## Policy owners
- `rg -n "ElasticMarker|RemoveElasticTrivia|IsElastic" src --glob '*.cs'` finds two places, unchanged since round 0. One is RH2001's private `RemoveElasticTrivia`. The other is RH3103's same-line `ElasticMarker` (line 73). Neither is a shared removal.
- RH3103 comment withholding: `ContainsUnsupportedComment` stays the only gate; it is called only from `CanApplyCodeFix`. `ContainsCommentBehindType` is its private part, and it has no other caller.
- Shared gap helper checked: `rg -n "public static .*(Behind|SameLine|OnLine|Gap)\w*\(" src/Reihitsu.Core` finds `SyntaxNodeUtilities.GapContainsComment(first, second)`. That helper scans the whole gap, including later lines, so it would withhold the own-line rows (`/* c */`, `/** */`, `//`, `///` on a line of their own). Those rows must keep the fix (RH3103-005, SHARED-FIX-006), so it is not reusable here. The other matches are unrelated.
- Similar same-line scans live privately in other fixes: RH7501 `SplitIntoLines(...)[0]`, and RH5107's loop over `comma.GetNextToken().LeadingTrivia`. They answer a different question for a different token, so they are not a copy of this policy.

## Production diff size
- Run total: `git diff --shortstat origin/main...HEAD -- src` gives 1 file changed, 68 insertions(+), 3 deletions(-).
- This round: 1 file, +45/−5 (`git diff --shortstat HEAD~1 HEAD -- src` on d6a91f7). That is one new private method and one changed call; no new type and no new public member.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3103UseShorthandForNullableTypes"`: Passed! Failed: 0, Passed: 123, Total: 123. Before the change, 16 failed, as `10-test-implementer.md` reports.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed! Failed: 0, Passed: 15404, Total: 15404.
- `scripts/build.sh --configuration Debug`: Build succeeded, 0 warnings.

## Disputed tests or scope
_None._

## Architecture findings
_None._ This round adds nothing beyond the auditor's note: finding #1 is an instance of the structure the skeptic recorded, already a follow-up under decision 5. Refusing the class by its cause makes the same-line gap whitespace-only, so the narrow fix holds.

## Follow-up candidates
_None._
