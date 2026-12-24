Role: implementer
Commit: 3c7bec9
Verdict: test disputed

Every RH8205 test passes. One architecture test fails because of a literal in a new test file, not because of the production code.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Documentation/RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer.cs` | new analyzer | RH8205-001 to RH8205-007 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixProvider.cs` | new code fix with Fix All | RH8205-008 |
| `src/Reihitsu.Analyzer/AnalyzerResources.resx` | title and message | change doc, *Severity and texts* |
| `src/Reihitsu.Analyzer.CodeFixes/CodeFixResources.resx`, `CodeFixResources.cs` | code-fix title | change doc, *Severity and texts* |
| `.editorconfig`, `Reihitsu.sln` | the rule's severity; its page | registration |

The rule page and the package README row were already there.

- The analyzer visits each comment once, from the outside to the inside, with an explicit stack; namespace and unclosed names are handed down.
- The fix replaces only tag names in the text and formats nothing. One fix and Fix All share one method, which finds the elements of all diagnostics in one walk.

## Policy owners
- Which comment documents a declaration: `rg "GetDocumentingCommentsStart" src -g '*.cs'` — owner `DocumentingCommentUtilities`, reused as RH8309 does.
- Documentation mode: `rg "WithDocumentationModeCheck" src -g '*.cs'` — owner `AnalysisContextExtensions`, reused.
- Whether a fix may be offered in a document: `rg "CreateFixAllProvider\(" src -g '*.cs'` — owner `ReihitsuCodeFixProviderBase`, reused for registration and Fix All.
- End tag of an element: `rg "HasOwnEndTag" src -g '*.cs'` — owner `DocumentationCommentUtilities`, exact comparison. RH8205-004 deviates from it, so the analyzer has a private comparison ignoring case.
- Known tags and namespaces: `rg 'xmlns|"paramref"|"code"' src -g '*.cs'` — no owner of a complete tag list or of namespaces. `DirectDocumentationSyntaxChecker` has a list of `code` and `example` for another decision.

## Production diff size
 6 files changed, 427 insertions(+); two new types, the analyzer and the code-fix provider.

## Deleted special cases
_N/A._

## Tests run
Debug configuration:
- before the change, `--project analyzer --filter "FullyQualifiedName~RH8205"`: does not compile, two CS0246 for the two missing types, as 04-test-implementer.md states
- `--project analyzer --filter "FullyQualifiedName~RH8205|FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"`: 98 passed, 0 failed
- `--project cost --filter "FullyQualifiedName~RH8205"`: 10 passed, 0 failed
- `--project architecture`: 367 passed, 1 failed (`TestSourcesQuoteNoResourceText`, below)
- `scripts/apply-fix.sh RH8205` on one `<Summary>` fixture: fixed under LF and CRLF

## Disputed tests or scope
- Test `FixIsOneActionWithItsTitle`, `RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzerTests.cs` line 1212, asserts the literal "Write documentation tag in lower case". The value is the specified one and the test passes. The architecture test `ResourceTextLiteralTests.TestSourcesQuoteNoResourceText` forbids a test to quote a resource text and names `CodeFixResources.RH8205Title` as the way to read it, as the RH5112 tests do. It could not fail before the resource entry existed. For the test implementer; no visible output is in question.
- No scope growth.

## Architecture findings
_None._

## Follow-up candidates
_None._
