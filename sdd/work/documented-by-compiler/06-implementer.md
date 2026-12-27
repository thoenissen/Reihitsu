Role: implementer
Commit: 57b990dda41c8052d6c8286099230f6bc0e162e2
Verdict: test disputed

Every handed-over test passes except three data rows, which contradict the specs (*Disputed tests or scope*). My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `Reihitsu.Core/DocumentingCommentUtilities.cs` | `GetDocumentingComments(token)` and `GetDocumentingCommentsOfDeclarations(root)`; every documentation rule reads its comments from there | SHARED-DOC-004, SHARED-DOC-026 |
| `Reihitsu.Core/XmlDocumentationElementOrderingUtilities.cs` | `GetDocumentationTagName` is the one exact comparison (case, prefix, namespace); `GetName` and `IsInDefaultNamespace` moved here from RH8205; the rank lookup is exact | SHARED-DOC-023, RH8309-001 |
| `Core/DirectDocumentationSyntaxChecker.cs` | reads the owner above; elements across all comments; one walk for nested elements that hands the namespace down | SHARED-DOC-004, -023, -026 |
| `Core/XmlDocumentationExpander.cs` | what counts as documented is read from the compiler's result only; `GetOwnDocumentation` expands the comments of several declarations in one placeholder compilation; `GetDescribedNames` replaces four copies in RH8032, RH8033, RH8101, RH8108 | SHARED-DOC-005, -007, -022, -024 |
| `Core/PartialTypeDocumentation.cs` (new) | documentation, modifiers, and reported part of a partial type | SHARED-DOC-025, -002 |
| `Core/ExtensionDocumentation.cs` (new) | documentation that merged extension declarations share | SHARED-DOC-013, -024, RH8031-001 |
| `Core/DocumentationAnalysisUtilities.cs`, `Base/SplitElementDocumentationAnalyzerBase.cs`, RH8013, RH8014 | group from all parts, one report per type; the two `HasRequiredDocumentation` overloads are one | SHARED-DOC-002, -005, -025 |
| `Core/PartialMemberUtilities.cs` | `IsGeneratedCode` is internal, for the parts of a type | SHARED-DOC-025 |
| RH8030 to RH8033, RH8101 to RH8111, RH8201 to RH8205, RH8305, RH8306, RH8309 analyzers | use the owners above; RH8204 analyzes the tree like RH8205 and RH8309 | their `-001` requirements, RH8309-003 |
| `CodeFixes/Core/DocumentationCommentCodeFixUtilities.cs`, RH8107 and RH8202 fixes | `CanRemoveElement` withholds the fix | SHARED-DOC-027 |
| RH8201 fix | replaces the first comment that documents the member | RH8201-005 |
| RH8309 fix | exact names; the withheld case checks the first documentation comment in the leading trivia, one that documents nothing included, directly | RH8309-007 |
| `sdd/specs/shared/element-documentation.md`, `sdd/specs/README.md` | the two new types under `Code owners` | - |

## Policy owners

- Which comments count: `rg -n 'GetFirstDocumentingIndex\(|GetDocumentingComments\(|GetDocumentingCommentsStart\(' src` — one owner, `DocumentingCommentUtilities`. The copies in `DirectDocumentationSyntaxChecker`, the RH8201 analyzer and fix, and the expander are gone. The RH8309 fix looks at all documentation comments on purpose (RH8309-007).
- Exact tag name of a written element: `rg -n 'GetDocumentationTagName\(|IsInDefaultNamespace\(' src` — one owner, `XmlDocumentationElementOrderingUtilities`. For expanded XML, `XElement.Element(name)` is exact by itself.
- Comparison without regard to case stays in: `GetTagsIncludingNested` (SHARED-DOC-019), the sample tags, RH8204, RH8205 (its subject), `GetDescribedNames` (thoenissen/Reihitsu#1449), and the formatter.
- Generated file: `rg -n 'IsGeneratedCode\(' src` — one owner, `PartialMemberUtilities`.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 39 files changed, 1124 insertions(+), 572 deletions(-). New types: `PartialTypeDocumentation` (202 lines) and `ExtensionDocumentation` (178 lines), both analysis code only.

## Deleted special cases

_N/A._

## Tests run

All in Debug, on the final code unless noted.

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Test.Documentation.|FullyQualifiedName~Test.Core.|FullyQualifiedName~Test.Shared."`: 3 failed (below), 2640 passed. Afterwards only `lines.All` became `Array.TrueForAll` in the fix helper; RH8107 and RH8202 ran again and pass.
- `scripts/test.sh --project core --filter "FullyQualifiedName~Document"`: 135 passed (before that same edit).
- `scripts/test.sh --project cost --filter "FullyQualifiedName~Documentation"`: 35 passed (before that same edit).
- `scripts/test.sh --project architecture`: 368 passed.
- Before the change: 419 of the documentation tests failed, as 05 says.
- `scripts/apply-fix.sh` on a fixture: the RH8107 fix is withheld for `/** <returns>A</returns>*/` and for two elements on one `///` line below `// Note`, and offered for two elements in `/** … */` and for one on its own line in a longer `/** */` comment. RH8030 does not fail on a union with a `<param>` element, and stays silent when that comment is malformed.

## Disputed tests or scope

Disputed tests, for the test implementer; I changed none:

1. `PartialMemberDocumentationTests.VerifySpecificationExampleOrdinaryCommentBetweenDocumentationCommentsIsJudgedAsInOnePart("RH8020")` expects no RH8020 on `Close` and on both parts of `Stop`. Their `<summary>` stands in front of `// Note`, and only a `<param>` stands behind it, so SHARED-DOC-004 and SHARED-DOC-005 (entry 5 of the change doc, decision 6) make them undocumented. **The test copies the example of SHARED-DOC-022, which lacks the same three marks**, so the spec author has to correct the example as well: `{|RH8020:Close|}` and `{|RH8020:Stop|}` twice.
2. `PartialTypeDocumentationTests.VerifySpecificationExampleModifiersOfEveryPartDecideTheGroup("RH8001")` holds the RH8002 example of SHARED-DOC-002 without a partial type, not the partial example its summary names. `Shared` (`private protected`) and `Derived` (`protected`) have no documentation, so RH8001 reports them, before the change as well. The source should be the example with `Visible`, `Shown`, and `Hidden`. That example is therefore untested; other tests of the class cover the group of partial types.
3. `PartialMemberInheritdocTests.VerifyImplementingPartOfConstructorIsJudgedAsInOnePart`, row `<remarks>First</remarks>`, `// Note`, `{|RH8203:<inheritdoc/>|}`: the inserted comments contain the placeholder text `/// <remarks>First</remarks>` themselves, so the second `Replace` also changes the defining parts and puts marks there. RH8203-004 and SHARED-DIAG-013 say that a defining part is not reported. The other four diagnostics are reported as marked.

Scope:

- `HasTag(documentationComment, …)` and the branch of `HasRequiredDocumentation` without a semantic model have no production caller. Only `XmlDocumentationExpanderTests` and `DocumentationAnalysisUtilitiesTests` call them, and removing them breaks the build of those tests, so I kept them (decision 15). If the test implementer moves these tests to `HasTag(XElement, …)` and to a semantic model, both can go.
- RH8101 on the primary constructor of a partial type reads the documentation of all parts, generated ones included, as before. One result differs: a part with `<inheritdoc/>` next to a malformed other part is now reported, because the compiler discards the `<inheritdoc/>` too. SHARED-DOC-025 does not cover it; keeping the old result would need a special case.
- RH8030 on a part of a partial type is silent when another hand-written part is malformed. RH8030-001 does not cover parts; it follows the reason of SHARED-DOC-024.
- A written `<summary></summary>` on a merged extension declaration counts for the others, and RH8031 reports it on that element; an included one without text does not count. This is my reading of RH8031-001 with SHARED-DOC-005; no test covers the written case.

For the auditor, on quadratic cost: the documentation of a partial type is computed once per type symbol and that of merged extension declarations once per static class, each in a `ConditionalWeakTable`, and one placeholder compilation serves all parts. The walk over all declarations of a union in `IsUnjudgedUnion` runs for each part and rule, as before. The compiler's result is now read for every documented declaration, because only it tells whether the XML is well-formed; for the defining part of a partial member with comments on both parts, that costs a placeholder compilation per rule.

## Architecture findings

_None._ The two of 03 are resolved as decision 9 asks.

## Follow-up candidates

_None._
