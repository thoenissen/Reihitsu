Role: implementer
Commit: bb36048
Verdict: tests pass

The prompt carried no intended fix beyond decision 3 of `00-lead.md`, which is a recorded decision.

## Changes

Paths without a directory are in `src/Reihitsu.Analyzer/Core/`; the analyzers are in `src/Reihitsu.Analyzer/Rules/Documentation/`.

| File | What changed | Requirement |
|---|---|---|
| `DocumentationText.cs` (new) | The one definition of text: which characters count, and which elements stand for text. A walk over the written syntax and one over the compiler's XML both use it. Also returns the elements without text, and the `<include>` elements that bring in a summary without text | SHARED-DOC-010, SHARED-DOC-014, RH8030-003, RH8031-002 |
| `XmlDocumentationExpander.cs` | `GetIncludedContents` expands each given `<include>` on its own, through the placeholder compilation that `GetOwnDocumentation` already used. Expanded XML keeps its white space (`<see cref="A"> </see>`). `GetDescribedNames` compares the tag name exactly | SHARED-DOC-010, SHARED-DOC-012, SHARED-DOC-024 |
| `DirectDocumentationSyntaxChecker.cs` | The walk of `GetNestedTags` is now `GetNestedNodes`, which returns every node with its documentation tag name; `GetNestedTags` filters it | SHARED-DOC-010, SHARED-DOC-024 |
| `DocumentationAnalysisUtilities.cs` | `IsEmpty` and `HasMeaningfulContent` removed | SHARED-DOC-010 |
| `ExtensionDocumentation.cs` | `HasContent` removed; a summary without text that an `<include>` brings in documents the declaration and those merged with it | RH8031-001 |
| RH8030 analyzer | Every summary without text in every comment, included ones on the `<include>`, explicit implementations | RH8030-001 to RH8030-003 |
| RH8031 analyzer | The same elements, or the keyword when nothing documents the declaration | RH8031-001 to RH8031-003 |
| RH8101 analyzer | A parameter whose identifier is the `__arglist` keyword is passed over; `@__arglist` is not | RH8101-001 |
| RH8104, RH8106, RH8111 analyzers | Use `DocumentationText.GetElementsWithoutText` | SHARED-DOC-014 |
| RH8306 analyzer | XML comments and processing instructions are left out of the text | RH8306-001 |
| `sdd/specs/shared/element-documentation.md`, `sdd/specs/README.md` | `DocumentationText` added to `Code owners` | - |

## The two inputs open for batch 3

No code was added for either. Results of a temporary test with RH8030, LF and CRLF, now deleted:

- **An included `<see cref=""/>`**: counts as text, because the compiler writes `cref="!:"` and those characters count. `<include file='docs.xml' path='…'/>` that brings in `<summary><see cref=""/></summary>` is not reported, and neither is a written summary whose `<include>` brings in `<see cref=""/>`. A written `<summary><see cref=""/></summary>` is reported.
- **An element whose only attribute is a namespace declaration**: the declaration is judged like any other attribute. `<summary><see xmlns:x="urn:x"/></summary>` has text and is not reported; `<see xmlns="urn:x"/>` is in a namespace and `<see xmlns=""/>` has an empty value, so both are reported. The first two were run written and included, with the same result; the third written only.

Whichever way they are answered, the change is local to `DocumentationText`.

## Uncovered inputs, as implemented

- An `<include>` whose own XML is malformed, such as `<include file='docs.xml' path='doc/*'>a & b</include>`, counts as text, so its element is not reported, as before this change. SHARED-DOC-010 does not cover it. Not run.
- A top-level `<include>` of a file that is not well-formed brings in no summary, so RH8030 does not report it. Read from the code, not run.

## Policy owners

- What counts as text: `rg -n "HasTextCharacter|StandsForText|HasMeaningfulContent|HasContent\b|IsNullOrWhiteSpace\(.*ValueText" src -g '*.cs'` finds `DocumentationText` only, besides RH8304 and the RH8309 fix, which ask whether text stands on a line or between elements (layout), as `DocumentationCommentUtilities.GetContentSpan` does.
- Which tag name counts: `XmlDocumentationElementOrderingUtilities.GetDocumentationTagName`, used through `GetNestedNodes` and `GetDirectTags`; for expanded XML, `XElement.Elements(name)`.
- Placeholder compilation: `rg -n "CSharpCompilation.Create" src/Reihitsu.Analyzer` finds `XmlDocumentationExpander`; `GetOwnDocumentation` and `GetIncludedContents` share it.

## Production diff size

`git diff --shortstat origin/main -- src`: 12 files changed, 404 insertions(+), 141 deletions(-). One new type: `DocumentationText` (internal, static).

## Deleted special cases

_N/A._

## Tests run

All in Debug, on the final code unless stated.

- The focused filter of `05-test-implementer.md` before the change: 122 failed, 586 passed, as it says.
- The same filter with RH8105, RH8107, and RH8201 to RH8205 added, because the shared walk and the expansion serve them: 1391 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project cost --filter "FullyQualifiedName~DocumentationTextAnalysisCostTests"`: 7 passed.
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed.
- Temporary test, deleted: the open inputs above; a `path` that holds `*/`; an `<include>` over several lines in a `/** */` comment, with and without stars; `<see cref="123"/>`; and a comment without a space behind `///`. All as specified.

## Disputed tests or scope

- Cost, for the auditor: each `<include>` is expanded on its own, because the compiler's output does not tell which one brought what in and a malformed one must not discard the others. A declaration with a top-level `<include>`, or with one in an element without written text, costs one placeholder compilation per rule that judges it; a declaration without either costs none. The growth is linear (cost tests), but those tests use a missing file: no measurement was made with a large included file.

## Architecture findings

_None._ The one of `03-skeptic.md` (two owners of what counts as text) is resolved by `DocumentationText`.

## Follow-up candidates

_None._
