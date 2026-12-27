Role: implementer
Commit: the merge commit of `46e2083` that adds this file
Verdict: tests pass

My prompt carried no suspected cause or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `Rules/Documentation/RH8205…Analyzer.cs` | conflict: this run's analysis of the whole tree stays; name and namespace come from `main`'s `DocumentationCommentUtilities` | RH8205-003, SHARED-DOC-023 |
| `Rules/Documentation/RH8305…Analyzer.cs` | conflict: `main`'s `IsSummaryElement` | RH8305-001, RH8305-002 |
| `Reihitsu.Core/XmlDocumentationElementOrderingUtilities.cs` | `GetName` and `IsInDefaultNamespace` are gone; `GetTagName` and `GetDocumentationTagName` call `DocumentationCommentUtilities` | SHARED-DOC-023, SHARED-DOC-024 |
| `Analyzer/Core/DirectDocumentationSyntaxChecker.cs` | hands the namespace down through `main`'s helper | SHARED-DOC-023 |
| 8 files with this run's references | SHARED-DOC-023 to -027 are SHARED-DOC-024 to -028 in comments; `main`'s one reference, in `DocumentationCommentUtilities.cs`, stays | - |

The other files under `src/` that `main` changed (RH8402 and its fix, the configuration, the formatter's documentation phase) were not changed by this run and call nothing this run changed. RH8307 takes `main`'s exact inline-element names through `IsInlineElement`.

## Policy owners

- Name and XML namespace of an element: `rg -n 'GetElementName\(|IsInDefaultNamespace\(|IsInXmlNamespace\(' src -g '*.cs'` and `rg -n 'Text: "xmlns"' src -g '*.cs'` — one owner, `DocumentationCommentUtilities`.
- Name by which an element is a documentation element: `rg -n 'GetDocumentationTagName\(' src -g '*.cs'` — `XmlDocumentationElementOrderingUtilities`, which combines the two decisions above and repeats neither.
- Summary for RH8305 and the formatter: `rg -n 'IsSummaryElement' src -g '*.cs'` — `DocumentationCommentUtilities`.

## Production diff size

`git diff --shortstat origin/main -- src` on the merged tree: 38 files changed, 1066 insertions(+), 533 deletions(-). No new type in the merge.

## Deleted special cases

_N/A._

## Tests run

One Debug build of the solution (0 warnings, 0 errors), then with `--configuration Debug --no-build`:

- `--project analyzer --filter "FullyQualifiedName~Test.Documentation.|FullyQualifiedName~Test.Core.|FullyQualifiedName~Test.Shared.|FullyQualifiedName~Test.Formatter.Documentation.|FullyQualifiedName~RH0001"`, which includes RH8205, RH8307, and RH8402: 2995 passed, 0 failed
- `--project core --filter "FullyQualifiedName~Document"`: 166 passed, 0 failed
- `--project formatter --filter "FullyQualifiedName~Documentation"`: 2428 passed, 0 failed
- `--project cost --filter "FullyQualifiedName~Documentation"`: 33 and 2 passed, 0 failed
- `--project architecture`, on the resolved `sdd/`: 368 passed, 0 failed
- `scripts/format.sh --check` on the 55 C# files the merge changes: 0 need formatting

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._
