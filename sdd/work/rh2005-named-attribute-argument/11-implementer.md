Role: implementer
Commit: a0cb2e9ebde053d3649f2b5576eac6cb176ecf5f
Verdict: tests pass

Repair round 1, 07-auditor.md finding 1, built from RH2005-008. The suggested change in the finding and the refusal in 00-lead.md row 10 were not used as a source.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Design/RH2005FieldsMustBePrivateCodeFixProvider.cs` | `CanAnotherBuildDeclareOtherFields`, new: a conditional directive between the end of the first modifier and the start of the `;`. `RegisterCodeFixesCoreAsync` withholds the fix for it, in front of the reference search | RH2005-008 |
| same | Summary of `IsPublicAccessNeededAsync`: the fields are those the analyzed build declares | RH2005-004, RH2005-007 (text only) |

The check reads no reference and no name, so it covers every member of finding 1's table by the cause; the members not pinned by a test (10-test-implementer.md, *Not covered*) were not run separately.

## Policy owners

Conditional directive within a span: `rg -n "ContainsConditionalCompilationBoundary|Any\((SyntaxTriviaUtilities\.)?IsConditionalDirective" src`. Owner: `SyntaxTriviaUtilities.ContainsConditionalCompilationBoundary`, reused unchanged. It also counts disabled text; within this span, which starts and ends at a token, disabled text stands only next to a conditional directive, so the result is the one RH2005-008 states. The other hits check one trivia list or, `HasConditionalDirective` in the same provider, the whole file.

## Production diff size

Run: 2 files changed, 131 insertions(+), 32 deletions(-). This round: 1 file changed, 17 insertions(+), 1 deletion(-). No new type, no new public member.

## Deleted special cases

_N/A._

## Tests run

All in Debug:

- Before the change, `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2005FieldsMustBePrivateConditionalDirectiveTests"`: 40 failed, 16 passed, as the test handover says
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2005"`: 401 passed, 0 failed; no existing test expects a fix that RH2005-008 withholds
- `scripts/test.sh --project architecture`: 375 passed, 0 failed

`scripts/format.sh` on the changed file changed nothing.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._
