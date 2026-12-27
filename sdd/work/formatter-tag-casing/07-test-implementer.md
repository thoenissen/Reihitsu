Role: test implementer
Commit: 45fa251 (production code as of `c72c138`)
Verdict: tests written

Row 10 of *Decisions taken*: direct tests for the public members `c72c138` added to `DocumentationCommentUtilities`. My prompt carried no intended fix or hoped-for verdict. No production code changed.

Counted in executed cases (one per `DataRow`): 31 new, all green, as expected for existing behavior; 0 red. The class has 107 cases, all green.

## Tests

All in `tests/Reihitsu.Core.Test/DocumentationCommentUtilitiesTests.cs`, by direct call.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `IsInlineElementDecidesByTheNamespace` (4 rows) | FMT-DOC-017, SHARED-DOC-023 | `ParseInnermostElement` (new) | green |
| `IsInlineElementUsesTheNamespaceResultOfTheCaller` (3 rows) | FMT-DOC-017 | `ParseInnermostElement` | green |
| `IsSummaryElementDecidesByTheNameAndTheNamespace` (8 rows) | FMT-DOC-008, SHARED-DOC-023 | `ParseInnermostElement` | green |
| `IsSummaryElementRejectsNullElement` | none (documented exception) | direct call | green |
| `IsInDefaultNamespaceFollowsTheInnermostDeclaration` (8 rows) | SHARED-DOC-023 | `ParseInnermostElement` | green |
| `IsInXmlNamespaceDecidesByThePrefixAndTheDefaultNamespace` (4 rows) | SHARED-DOC-023 | `ParseInnermostElement` | green |
| `GetElementNameReadsTheTagOfTheElement` (2 rows) | none (helper contract) | `ParseInnermostElement` | green |
| `GetElementNameReturnsNullForText` | none (helper contract) | `ParseElement` | green |

To check that the tests can fail, I ran the class once in a throwaway worktree with six defects put into the owner together: no null check in `IsSummaryElement`, ancestors not read, prefix ignored, the caller's namespace result ignored, the element's own declaration ignored, no name for an element of one tag. 14 cases failed, at least one in every new test except `GetElementNameReturnsNullForText`, which no defect targeted. The worktree is removed.

## Not covered, and why

- Inline names and their casing: pinned by `IsInlineElementDecidesByTheName`.
- `<summary/>` in `IsSummaryElement`: FMT-DOC-008 speaks of the name in the start tag only and does not decide it, and all three call sites (`RequiresNormalization`, `BuildReplacement`, RH8305) pass an `XmlElementSyntax`, so no caller reaches it.
- A prefixed name handed to `IsInlineElement(element, false)`: contradicts the parameter's contract, and no caller passes it.
- Line endings, idempotency, Fix All: these members lay nothing out; pinned by the tests of `05-test-implementer.md`.

## Commands

```shell
scripts/test.sh --project core --filter "FullyQualifiedName~DocumentationCommentUtilitiesTests"
scripts/test.sh --project architecture
```

Results: 107 passed; 368 passed; 0 failed.

## Follow-up candidates
_None._
