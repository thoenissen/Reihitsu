Role: implementer
Commit: 58b9935828fec425c007067c3195f125c754989b
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict; scope follows `00-lead.md` decisions 1 and 6.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3103UseShorthandForNullableTypesCodeFixProvider.cs` | `ApplyCodeFixAsync` builds the nullable type with an explicit `?` from the new `CreateQuestionToken` instead of `SyntaxFactory.NullableType(type)`, whose `?` carried a leading elastic marker. When the type's trailing trivia ends its line (`SyntaxTriviaUtilities.EndsLine`), the `?` takes that trivia unchanged and carries no elastic trivia, so the cleanup leaves directives, comment lines, whitespace-only lines, and line endings behind the type as written. When the next token is on the same line, the gap holds only whitespace and the `?` gets the type's trailing trivia plus one elastic marker behind it, so the cleanup keeps writing today's same-line spacing (`int? _n` for a gap of 0/1/2 spaces, `int? ?? 0`) | SHARED-FIX-006, SHARED-FIX-008; RH3103-004 |
| same file, `ContainsUnsupportedComment` | Returns `true` when the type's trailing trivia (the closing `>`'s) holds any comment, so the fix is withheld; this also removes the comment duplication (`int /* c */? /* c */`) on that input. Summary updated to list the cases | RH3103-005 (decision 6) |

No elastic-trivia removal was added, so RH2001's `RemoveElasticTrivia` stays where it is (decision 1).

## Policy owners
- `rg -n "ElasticMarker|RemoveElasticTrivia|IsElastic" src --glob '*.cs'` finds two places. One is RH2001's private `RemoveElasticTrivia`, which is a removal and is not reused. The other is the new `ElasticMarker` in `RH3103...CreateQuestionToken`. Neither is a shared owner.
- Comment-withhold policy for RH3103: `ContainsUnsupportedComment` is its only owner, and it was extended in place.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 28 insertions(+), 3 deletions(-). No new type. There is one new private method, `CreateQuestionToken`.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3103UseShorthandForNullableTypes"`: before the change, Failed 39, Passed 62, Total 101 (as `04-test-implementer.md` says). After: Passed 101, Failed 0.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed 15382, Failed 0.

## Disputed tests or scope
- **Decision 1 says the fix "builds its tokens with explicit trivia". In the same-line case, one elastic marker deliberately remains.** It sits on the `?`'s trailing side, and only when the next token stands on the same line. In that case the gap behind the `?` is the type's own trailing whitespace, and the next token's leading trivia is empty: a comment there now withholds the fix, and a directive or line break would have ended the line. So the cleanup can only lay out that one same-line gap.
  - Writing that gap fully explicitly would mean predicting the workspace formatter's spacing for every token that can follow a type. Examples: a name or keyword gets a space, `??` and a conditional `?` need one, `>`, `)`, `,`, `[`, and `;` get none, and binary operators get spaces. That is a prediction of another component (`sdd/policy.md`, *Code-fix coverage*).
  - So I kept the cleanup as the owner of the same-line gap. The lead may judge this against decision 1.
  - The alternative is a fully explicit `?` with a spacing table. It would need its own decision, because any cell it gets wrong changes a visible output that the existing same-line tests pin.

## Architecture findings
_None._ This is the instance of the skeptic's FC-015 finding that is already recorded (decision 5). Nothing new.

## Follow-up candidates
_None._
