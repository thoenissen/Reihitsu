Role: implementer
Commit: fc33a1592a820b20327d7c5484962f208c170350
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/XmlDocumentationExpander.cs` | `GetExpandedDocumentation(MemberDeclarationSyntax, ...)` expands a part of a partial member on its own when both parts have a documentation comment, and reads the symbol otherwise. `GetExpandedDocumentationOfPart` is private now and moved behind the internal methods; its body is unchanged | SHARED-DOC-020, SHARED-DOC-001, SHARED-DOC-005, SHARED-DOC-011, SHARED-DOC-012, SHARED-DIAG-004, and the first requirement of each rule the change doc names |
| `src/Reihitsu.Analyzer/Core/PartialMemberUtilities.cs` | New overload `TryGetParts(MemberDeclarationSyntax, SemanticModel, ...)`, which replaces RH8203's private `IsPartOfPartialMember` | SHARED-DOC-020 |
| `src/Reihitsu.Analyzer/Rules/Documentation/RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.cs` | Uses both shared methods; the private part detection is deleted | RH8203-001 (reports unchanged) |

RH8017, RH8018, RH8020 to RH8025, RH8028, RH8029, RH8101, RH8105, and RH8108 get the behavior through their existing call; their files are unchanged. RH8032 and RH8033 make the same call for an extension declaration, which has no defining and implementing part and still reads the symbol.

The expansion on its own costs one compilation of the part's comments, so it runs only when both parts have a comment. Where the other part has none, the symbol holds the part's own documentation: checked with `scripts/apply-fix.sh --diagnostics-only` (LF and CRLF) for an indexer (RH8101, RH8024), a property (RH8022), and an event (RH8028), with the element partly in a later comment; only the bare parts were reported.

## Policy owners
- Which documentation a part is judged by: `rg "GetExpandedDocumentation\(|GetExpandedDocumentationOfPart|IsPartOfPartial" src` — one owner, `XmlDocumentationExpander.GetExpandedDocumentation`; every other hit is a caller.
- Whether a declaration is a part of a partial member: `rg "TryGetParts|PartialDefinitionPart|PartialImplementationPart" src` — `PartialMemberUtilities`. `DocumentationAnalysisUtilities` (interface mapping) and `CognitiveComplexityWalker` (recursion) read the symbols' part properties for other decisions.
- RH8203 still reads a part's later comments from the syntax when none of them holds an `<include>`. It is the part's own documentation by construction.

## Production diff size
 3 files changed, 86 insertions(+), 62 deletions(-). No new type; about 35 of the lines on each side are the moved method.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~PartialMemberDocumentationTests"`: 42 failed, 20 passed, as handed over.
- After the change, the same project with one filter over `PartialMemberDocumentationTests`, the test classes of RH8017, RH8018, RH802x, RH803x, RH8101, RH8105, RH8108, RH8203, RH2002, and RH2004, `XmlDocumentationExpanderTests`, `DocumentationAnalysisUtilitiesTests`, and `PartialMemberUtilities`: 531 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 367 passed, 0 failed.

## Disputed tests or scope
No disputed test. For the lead's information, not a request: RH8203's syntax reading of later comments could be replaced by the shared expansion too, which would delete `GetInheritdocOfPart`. It was kept because the replacement would change reports on inputs RH8203-001 does not cover (derived from the code, not run): a part with `<inheritdoc/>` followed by a later `<inheritdoc cref="..."/>` would become reported, and a later `<inheritdoc/>` next to a malformed comment would no longer be. Decision 5 keeps RH8203's reports.

## Architecture findings
None new. The finding of `02-skeptic.md` is resolved as decision 5 states.

## Follow-up candidates
_None._
