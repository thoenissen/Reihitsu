Role: implementer
Commit: a2d9410
Verdict: tests pass

My prompt carried no suspected cause. It said that RH8203 must not change; the change keeps to that.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `Analyzer/Core/PartialTypeDocumentation.cs` | new `GetParameterDocumentation`: the compiler's documentation where there is one; when the compiler discards that of a partial type and no hand-written part is malformed, the hand-written parts joined with the well-formed generated parts. The type keeps its generated parts with a comment for this | RH8101-001, decision 21 |
| `Rules/Documentation/RH8101…Analyzer.cs` | calls it instead of `XmlDocumentationExpander.GetExpandedDocumentationOfAllParts` | RH8101-001 |

`GetExpandedDocumentationOfAllParts` is unchanged, so RH8203, now its only rule caller, reads what it read before. The other rules read the same `Documentation` of the hand-written parts as before.

Cost: RH8101 expands generated parts on their own only when the compiler discarded the documentation and the hand-written parts are well-formed; that is one further compilation for the type. It is not cached, because only one part declares the primary constructor.

## Policy owners

`rg -n 'GetExpandedDocumentationOfAllParts\(|GetParameterDocumentation\(|GetOwnDocumentation\(' src -g '*.cs'`

- Which parts are generated, and which hand-written part is malformed: `PartialTypeDocumentation`, reused.
- Whether the XML of a part is malformed: the compiler, through `XmlDocumentationExpander.GetOwnDocumentation`, reused.
- Documentation RH8101 judges parameters by: `PartialTypeDocumentation.GetParameterDocumentation`, one caller.

## Production diff size

From the merge base with `origin/main`, `src`: 38 files changed, 1115 insertions(+), 533 deletions(-). This round: 2 files changed, 58 insertions(+), 9 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

Before the change, `PartialTypeDocumentationTests`: 4 failed, 54 passed, as 17 says. After it, one Debug build of the solution (0 warnings, 0 errors), then at the same time with `--configuration Debug --no-build`:

- `--project analyzer --filter "FullyQualifiedName~Test.Documentation.|FullyQualifiedName~Test.Core.|FullyQualifiedName~Test.Shared.|FullyQualifiedName~Test.Formatter.Documentation.|FullyQualifiedName~RH0001"`, which includes `PartialTypeDocumentationTests`: 3002 passed, 0 failed
- `--project core --filter "FullyQualifiedName~Document"`: 166 passed, 0 failed
- `--project cost --filter "FullyQualifiedName~Documentation"`: 33 and 2 passed, 0 failed
- `--project architecture`: 368 passed, 0 failed, before this handover was written

`scripts/format.sh` on both changed files: nothing left to format. The formatter project was not run; the change does not reach it.

## Disputed tests or scope

No test pins the RH8203 output that 17 describes by reading (a part without a written `<inheritdoc>` next to a malformed generated part stays silent). I did not run that shape either; it holds because the method RH8203 calls is unchanged.

## Architecture findings

_None._

## Follow-up candidates

_None._
