Role: implementer
Commit: the merge commit of `2803b10` that adds this file
Verdict: tests pass

My prompt carried no suspected cause or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `Analyzer/Core/PartialMemberUtilities.cs` | conflict: `IsGeneratedCode` stays `internal` for this run's `PartialTypeDocumentation`; behind the `generated_code` setting it asks `main`'s `GeneratedFileUtilities` for the file name and the header. The private copies of both checks are gone | SHARED-DIAG-001, SHARED-GEN-001 to SHARED-GEN-003, SHARED-DOC-026 |

Merged without a conflict, read against this run's code, and left as merged:

- `DocumentationAnalysisUtilities`: `main` adds `HoldsXml`, which asks whether a comment holds any XML node and not whether it counts. This run has no copy of it.
- `DocumentationCommentCodeFixUtilities`: `main` changes only `MoveContentToNextDocumentationLineAsync` (tabs); this run changes only the removal of elements.
- RH8401 and its fix: both ask `DocumentingCommentUtilities` which comments document a declaration, through members this run did not change.

## Policy owners

- Which file name or header marks a file as generated: `rg -n 'IsGeneratedFileName\(|HasGeneratedMarker\(' src -g '*.cs'` and `rg -n 'TemporaryGeneratedFile|"<auto-?generated' src -g '*.cs'` — one owner, `GeneratedFileUtilities`.
- Whether a tree of a compilation is generated, the setting first: `rg -n 'IsGeneratedCode\(' src -g '*.cs'` — `PartialMemberUtilities`, used for the parts of partial members and of partial types. `PartialTypeDocumentation` adds only the `[GeneratedCode]` attribute of a part.
- Which comments count: `rg -n 'GetDocumentingCommentsStart|IsDocumentingComment\(|GetDocumentingComments|GetFirstDocumentingIndex' src -g '*.cs'` — one owner, `DocumentingCommentUtilities`; every entry point goes through its `GetFirstDocumentingIndex`.

## Production diff size

`git diff --shortstat origin/main -- src` on the merged tree: 38 files changed, 1115 insertions(+), 533 deletions(-), as before the merge. No new type in the merge.

## Deleted special cases

_N/A._

## Tests run

One Debug build of the solution (0 warnings, 0 errors), then at the same time with `--configuration Debug --no-build`:

- `--project analyzer --filter "FullyQualifiedName~Test.Documentation.|FullyQualifiedName~Test.Core.|FullyQualifiedName~Test.Shared.|FullyQualifiedName~Test.Formatter.Documentation.|FullyQualifiedName~RH0001|FullyQualifiedName~RH5601|FullyQualifiedName~RH6004|FullyQualifiedName~RH6005|FullyQualifiedName~RH6021|FullyQualifiedName~RH7302|FullyQualifiedName~Partial"`, which includes RH8401: 3682 passed, 0 failed
- `--project core`: 1226 passed, 0 failed
- `--project cost --filter "FullyQualifiedName~Documentation"`: 38 and 2 passed, 0 failed
- `--project architecture`, on the `sdd/` of 19-spec-author.md, before this handover was written: 368 passed, 0 failed

`scripts/format.sh` on the edited file: nothing left to format. The formatter, CLI, tooling, and playground projects, which `main` also changed, were not run.

## Disputed tests or scope

No existing test had to change. No test under `Analyzer.Test/Documentation` or `Core` sets `generated_code` for a part of a partial type (`rg -l generated_code tests/Reihitsu.Analyzer.Test` finds only RH5417 and RH7101); that path holds by reading. The optional RH8401 test with malformed XML that 19 names does not exist either.

## Architecture findings

_None._

## Follow-up candidates

_None._
